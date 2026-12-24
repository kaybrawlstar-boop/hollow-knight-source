using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HutongGames.PlayMaker;
using Modding;
using UnityEngine;

namespace EnemyFighting
{
    public class EnemyFightingMod : Mod, ITogglableMod
    {
        private static EnemyFightingMod instance;
        private GameObject overlayObject;

        public override string GetVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        public override void Initialize()
        {
            if (instance != null)
                return;

            instance = this;
            overlayObject = new GameObject("EnemyFighting_DebugOverlay");
            UnityEngine.Object.DontDestroyOnLoad(overlayObject);
            overlayObject.AddComponent<EnemyDebugOverlay>();
            Log("Enemy Fighting FSM diagnostics loaded.");
        }

        public void Unload()
        {
            if (overlayObject != null)
                UnityEngine.Object.Destroy(overlayObject);

            overlayObject = null;
            instance = null;
        }
    }

    internal class EnemyDebugOverlay : MonoBehaviour
    {
        private const float RefreshInterval = 0.5f;
        private float nextRefresh;
        private readonly List<HealthManager> enemies = new List<HealthManager>();
        private HealthManager selectedTarget;
        private HealthManager fightOpponent;
        private GameObject falseKnightHeadApproachTarget;
        private HealthManager falseKnightHeadApproachOwner;
        private FighterTargetBindingSet selectedFighterBindings;
        private readonly List<HealthManager> selectedOpponents = new List<HealthManager>();
        private readonly List<FightOpponentTargetRecord> fightOpponentRecords = new List<FightOpponentTargetRecord>();
        private Vector2 targetSelectionScrollPosition;
        private bool fightTestActive;
        private bool fightLayerCollisionOverridesActive;
        private bool originalLayer22To11Ignored;
        private bool originalLayer22To22Ignored;
        private readonly List<DamageBridgeRecord> damageBridgeRecords = new List<DamageBridgeRecord>();
        private readonly List<string> damageBridgeDiagnostics = new List<string>();
        private RuntimeHitboxScanner runtimeHitboxScanner;
        private string lastCombatEventLog = "";
        private float nextCombatLogSnapshot;
        private HornetLifestealTracker hornetLifestealTracker;
        private float nextSpawnedAttackScan;
        private readonly HashSet<int> inspectedSpawnedAttackColliders = new HashSet<int>();
        private readonly HashSet<int> bridgedSpawnedAttackColliders = new HashSet<int>();
        private string fightStatus = "Test mode stopped.";
        private Vector2 enemyScrollPosition;
        private Vector2 resultScrollPosition;
        private Vector2 actionScrollPosition;
        private int selectedFsmIndex;
        private int selectedStateIndex;
        private string searchText = "";
        private bool visible = true;
        private bool showFsmExportPicker;
        private bool[] fsmExportSelection;
        private HealthManager exportSelectionTarget;
        private readonly List<GameObject> arenaWalls = new List<GameObject>();
        private bool wallPlacementMode;
        private bool wallDragging;
        private Vector2 wallDragStart;
        private GameObject wallPreview;

                private void Update()
        {
            HandleArenaWallPlacement();
            if (fightTestActive && runtimeHitboxScanner != null
                && Time.unscaledTime >= nextCombatLogSnapshot)
            {
                CacheCombatEventLog();
                nextCombatLogSnapshot = Time.unscaledTime + 0.15f;
            }
            if (Time.unscaledTime >= nextRefresh)
            {
                RefreshEnemies();
                nextRefresh = Time.unscaledTime + RefreshInterval;
            }
            if (selectedTarget == null || !IsValidEnemy(selectedTarget))
            {
                bool wasFightActive = fightTestActive;
                CacheCombatEventLog();
                StopFightTest();
                if (wasFightActive)
                    fightStatus = "Fight ended: selected fighter was defeated. Combat log saved.";
                selectedTarget = null;
                selectedFsmIndex = 0;
                selectedStateIndex = 0;
                return;
            }
            if (!fightTestActive) return;

            for (int i = fightOpponentRecords.Count - 1; i >= 0; i--)
            {
                FightOpponentTargetRecord record = fightOpponentRecords[i];
                if (record == null || !IsValidEnemy(record.enemy))
                {
                    if (record != null)
                        RestoreTargetBindings(record.targetBindings);
                    if (record != null && record.enemy != null)
                        selectedOpponents.Remove(record.enemy);
                    fightOpponentRecords.RemoveAt(i);
                }
            }
            if (fightOpponentRecords.Count == 0)
            {
                CacheCombatEventLog();
                StopFightTest();
                fightStatus = "Fight ended: all selected opponents were defeated. Combat log saved.";
                return;
            }
            if (!ApplyFightTarget())
            {
                CacheCombatEventLog();
                StopFightTest();
                fightStatus = "Fight stopped: a boss target adapter failed to update. Combat log saved.";
                return;
            }
            ScanSpawnedAttackObjects();
        }

        private void HandleArenaWallPlacement()
        {
            if (!wallPlacementMode || Camera.main == null)
                return;

            Vector3 mouseGui = new Vector3(Input.mousePosition.x, Screen.height - Input.mousePosition.y, 0f);
            if (Input.GetMouseButtonDown(0))
            {
                // Keep clicks on the diagnostics panel from placing a wall.
                if (mouseGui.x <= 472f && mouseGui.y <= 712f)
                    return;

                wallDragStart = ScreenToWorld(Input.mousePosition);
                wallDragging = true;
                CreateWallPreview();
            }

            if (wallDragging && wallPreview != null)
                UpdateWallVisual(wallPreview, wallDragStart, ScreenToWorld(Input.mousePosition));

            if (wallDragging && Input.GetMouseButtonUp(0))
            {
                UpdateWallVisual(wallPreview, wallDragStart, ScreenToWorld(Input.mousePosition));
                BoxCollider2D collider = wallPreview != null ? wallPreview.GetComponent<BoxCollider2D>() : null;
                if (collider != null && collider.size.x * wallPreview.transform.localScale.x >= 0.5f
                    && collider.size.y * wallPreview.transform.localScale.y >= 0.5f)
                {
                    wallPreview.name = "EnemyFighting_ArenaWall";
                    arenaWalls.Add(wallPreview);
                    wallPreview = null;
                }
                else if (wallPreview != null)
                {
                    UnityEngine.Object.Destroy(wallPreview);
                    wallPreview = null;
                }

                wallDragging = false;
            }
        }

        private Vector2 ScreenToWorld(Vector3 screenPosition)
        {
            Camera camera = Camera.main;
            screenPosition.z = -camera.transform.position.z;
            Vector3 world = camera.ScreenToWorldPoint(screenPosition);
            return new Vector2(world.x, world.y);
        }

        private void CreateWallPreview()
        {
            if (wallPreview != null)
                UnityEngine.Object.Destroy(wallPreview);

            wallPreview = new GameObject("EnemyFighting_ArenaWall_Preview");
            wallPreview.layer = 8;
            SpriteRenderer renderer = wallPreview.AddComponent<SpriteRenderer>();
            renderer.sprite = Sprite.Create(Texture2D.whiteTexture,
                new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            renderer.color = new Color(0.2f, 0.8f, 1f, 0.35f);
            renderer.sortingOrder = 500;
            wallPreview.AddComponent<BoxCollider2D>();
        }

        private void UpdateWallVisual(GameObject wall, Vector2 start, Vector2 end)
        {
            if (wall == null)
                return;

            Vector2 size = new Vector2(Mathf.Max(Mathf.Abs(end.x - start.x), 0.1f),
                Mathf.Max(Mathf.Abs(end.y - start.y), 0.1f));
            wall.transform.position = new Vector3((start.x + end.x) * 0.5f,
                (start.y + end.y) * 0.5f, 0f);
            wall.transform.localScale = new Vector3(size.x, size.y, 1f);
            BoxCollider2D collider = wall.GetComponent<BoxCollider2D>();
            if (collider != null)
                collider.size = Vector2.one;
        }

        private void ClearArenaWalls()
        {
            if (wallPreview != null)
                UnityEngine.Object.Destroy(wallPreview);
            wallPreview = null;
            wallDragging = false;

            foreach (GameObject wall in arenaWalls)
                if (wall != null)
                    UnityEngine.Object.Destroy(wall);
            arenaWalls.Clear();
        }

        private void OnDestroy()
        {
            // Restore test-only physics settings and remove temporary arena objects when the mod unloads.
            StopFightTest();
            ClearArenaWalls();
        }

        private void RefreshEnemies()
        {
            enemies.Clear();
            HealthManager[] found = UnityEngine.Object.FindObjectsOfType<HealthManager>();
            foreach (HealthManager health in found)
                if (IsValidEnemy(health) && !enemies.Contains(health))
                    enemies.Add(health);

            enemies.Sort((a, b) => DistanceFromKnight(a).CompareTo(DistanceFromKnight(b)));
        }

        private bool IsValidEnemy(HealthManager health)
        {
            return health != null && health.gameObject != null
                && health.gameObject.activeInHierarchy && !health.isDead && health.hp > 0;
        }

        private float DistanceFromKnight(HealthManager health)
        {
            if (health == null || HeroController.instance == null)
                return float.MaxValue;

            return Vector2.Distance((Vector2)HeroController.instance.transform.position,
                (Vector2)health.transform.position);
        }

        internal static string GetHierarchyPath(Transform current)
        {
            if (current == null) return "(missing)";
            string path = current.name;
            while (current.parent != null)
            {
                current = current.parent;
                path = current.name + "/" + path;
            }
            return path;
        }

        internal static object ReadMember(object target, params string[] names)
        {
            if (target == null)
                return null;

            Type type = target.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (string name in names)
            {
                try
                {
                    PropertyInfo property = type.GetProperty(name, flags);
                    if (property != null && property.GetIndexParameters().Length == 0)
                        return property.GetValue(target, null);

                    FieldInfo field = type.GetField(name, flags);
                    if (field != null)
                        return field.GetValue(target);
                }
                catch
                {
                    // Try the next possible member name.
                }
            }
            return null;
        }

        private static string ReadName(object target)
        {
            object value = ReadMember(target, "Name", "name");
            return value != null ? value.ToString() : target.GetType().Name;
        }

        private static List<object> ToObjectList(object value)
        {
            List<object> result = new List<object>();
            IEnumerable enumerable = value as IEnumerable;
            if (enumerable == null)
                return result;

            foreach (object item in enumerable)
                if (item != null)
                    result.Add(item);

            return result;
        }

        internal static string GetCurrentState(object fsmData)
        {
            object active = ReadMember(fsmData, "ActiveStateName", "activeStateName");
            if (active != null)
                return active.ToString();

            object activeState = ReadMember(fsmData, "ActiveState", "activeState");
            return activeState != null ? ReadName(activeState) : "(not exposed)";
        }

        private static bool ContainsIgnoreCase(string value, string query)
        {
            return !string.IsNullOrEmpty(value)
                && value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool StateMatches(object state, string query, out string matchingActions)
        {
            matchingActions = "";
            if (string.IsNullOrEmpty(query))
                return true;

            string stateName = ReadName(state);
            if (ContainsIgnoreCase(stateName, query))
                return true;

            List<object> actions = ToObjectList(ReadMember(state, "Actions", "actions"));
            List<string> matches = new List<string>();
            foreach (object action in actions)
            {
                string actionName = action.GetType().Name;
                if (ContainsIgnoreCase(actionName, query))
                    matches.Add(actionName);
            }

            if (matches.Count > 0)
            {
                matchingActions = "  matches: " + string.Join(", ", matches.ToArray());
                return true;
            }

            return false;
        }


        private static string FormatDiagnosticValue(object value, int depth)
        {
            if (value == null)
                return "null";

            if (value is string || value is bool || value is int || value is float
                || value is double || value is long || value.GetType().IsEnum)
                return value.ToString();

            UnityEngine.Object unityObject = value as UnityEngine.Object;
            if (unityObject != null)
                return unityObject.name + " (" + value.GetType().Name + ")";

            Type type = value.GetType();
            if (depth <= 0)
                return "<" + type.Name + ">";

            // PlayMaker variable wrappers commonly expose their useful value
            // through a Value/value property or field.
            if (type.Namespace != null && type.Namespace.StartsWith("HutongGames.PlayMaker"))
            {
                object inner = ReadMember(value, "Value", "value", "Name", "name");
                if (inner != null && !ReferenceEquals(inner, value))
                    return type.Name + " = " + FormatDiagnosticValue(inner, depth - 1);
            }

            return "<" + type.Name + ">";
        }

        private static void AppendActionDetails(System.Text.StringBuilder output, object action)
        {
            Type type = action.GetType();
            output.AppendLine("    - " + type.Name);

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
                | BindingFlags.DeclaredOnly;
            int shown = 0;
            for (Type current = type; current != null && current != typeof(object); current = current.BaseType)
            {
                FieldInfo[] fields = current.GetFields(flags);
                foreach (FieldInfo field in fields)
                {
                    if (field.IsStatic || field.Name == "fsm" || field.Name == "Owner")
                        continue;
                    if (shown++ >= 30)
                    {
                        output.AppendLine("      ... (additional fields omitted)");
                        return;
                    }

                    try
                    {
                        object value = field.GetValue(action);
                        output.AppendLine("      " + field.Name + ": " + FormatDiagnosticValue(value, 2));
                    }
                    catch
                    {
                        output.AppendLine("      " + field.Name + ": <unreadable>");
                    }
                }
            }
        }

        private void CopySelectedEnemyFsmData(bool[] selection)
        {
            if (selectedTarget == null || !IsValidEnemy(selectedTarget))
            {
                GUILayout.Label("Select an enemy first.");
                return;
            }

            System.Text.StringBuilder output = new System.Text.StringBuilder();
            output.AppendLine("Enemy Fighting FSM dump");
            output.AppendLine("Enemy: " + selectedTarget.gameObject.name);
            output.AppendLine("Health: " + selectedTarget.hp);
            output.AppendLine();

            PlayMakerFSM[] fsms = selectedTarget.GetComponentsInChildren<PlayMakerFSM>(true);
            int copiedCount = 0;
            for (int f = 0; f < fsms.Length; f++)
            {
                if (selection == null || f >= selection.Length || !selection[f])
                    continue;

                copiedCount++;
                PlayMakerFSM fsm = fsms[f];
                object fsmData = ReadMember(fsm, "Fsm", "fsm");
                output.AppendLine("FSM " + (f + 1) + "/" + fsms.Length + ": " + fsm.FsmName
                    + " | Object: " + fsm.gameObject.name);
                if (fsmData == null)
                {
                    output.AppendLine("  <FSM data unavailable>");
                    output.AppendLine();
                    continue;
                }

                output.AppendLine("  Current state: " + GetCurrentState(fsmData));
                List<object> states = ToObjectList(ReadMember(fsmData, "States", "FsmStates", "states"));
                foreach (object state in states)
                {
                    output.AppendLine("  State: " + ReadName(state));
                    List<object> actions = ToObjectList(ReadMember(state, "Actions", "actions"));
                    if (actions.Count == 0)
                        output.AppendLine("    (no actions)");
                    foreach (object action in actions)
                        AppendActionDetails(output, action);
                }
                output.AppendLine();
            }

            if (copiedCount == 0)
            {
                GUILayout.Label("Select at least one FSM.");
                return;
            }

            // Do not truncate the dump: a single FSM can exceed 60,000
            // characters, which would silently remove every later selected FSM.
            string dump = output.ToString();
            GUIUtility.systemCopyBuffer = dump;
            GUILayout.Label("Copied " + copiedCount + " FSM(s) to clipboard (" + dump.Length + " characters).");
            showFsmExportPicker = false;
        }

        private void DrawExportPicker()
        {
            if (!showFsmExportPicker)
                return;

            if (selectedTarget == null || !IsValidEnemy(selectedTarget))
            {
                showFsmExportPicker = false;
                return;
            }

            PlayMakerFSM[] fsms = selectedTarget.GetComponentsInChildren<PlayMakerFSM>(true);
            if (exportSelectionTarget != selectedTarget || fsmExportSelection == null
                || fsmExportSelection.Length != fsms.Length)
            {
                exportSelectionTarget = selectedTarget;
                fsmExportSelection = new bool[fsms.Length];
            }

            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("Choose which FSMs to copy:");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Select all"))
                for (int i = 0; i < fsmExportSelection.Length; i++) fsmExportSelection[i] = true;
            if (GUILayout.Button("Select none"))
                for (int i = 0; i < fsmExportSelection.Length; i++) fsmExportSelection[i] = false;
            GUILayout.EndHorizontal();

            for (int i = 0; i < fsms.Length; i++)
            {
                PlayMakerFSM fsm = fsms[i];
                string label = "FSM " + (i + 1) + ": " + fsm.FsmName
                    + " | " + fsm.gameObject.name;
                fsmExportSelection[i] = GUILayout.Toggle(fsmExportSelection[i], label);
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Copy selected FSMs"))
                CopySelectedEnemyFsmData(fsmExportSelection);
            if (GUILayout.Button("Cancel"))
                showFsmExportPicker = false;
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }

        private static BossTargetAdapter GetBossTargetAdapter(HealthManager enemy)
        {
            if (enemy == null) return null;
            string name = GetHierarchyPath(enemy.transform).ToLowerInvariant();
            if (name.Contains("broken vessel"))
                return new BossTargetAdapter("Broken Vessel", new string[] { "IK Control" },
                    new TargetActionRule[] { new TargetActionRule("FaceObject", "objectB") });
            if (name.Contains("crystal guardian"))
                return new BossTargetAdapter("Crystal Guardian", new string[] { "Beam Miner" },
                    new TargetActionRule[] { new TargetActionRule("GetAngleToTarget2D", "target"), new TargetActionRule("FaceObject", "objectB") });
            if (name.Contains("false knight") || name.Contains("falsey"))
                return new BossTargetAdapter("False Knight", new string[] { "FalseyControl" },
                    new TargetActionRule[] { new TargetActionRule("GetHero", "storeResult"), new TargetActionRule("CheckTargetDirection", "target"), new TargetActionRule("GetDistance", "target") });
            if (name.Contains("god tamer"))
                return new BossTargetAdapter("God Tamer", new string[] { "Control" },
                    new TargetActionRule[] { new TargetActionRule("FaceObject", "objectB") });
            if (name.Contains("gruz mother"))
                return new BossTargetAdapter("Gruz Mother", new string[] { "Big Fly Control" },
                    new TargetActionRule[] { new TargetActionRule("GetHero", "storeResult"), new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("GetAngleToTarget2D", "target") });
            if (name.Contains("hive knight"))
                return new BossTargetAdapter("Hive Knight", new string[] { "Control" },
                    new TargetActionRule[] { new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("CheckTargetDirection", "target") });
            if (name.Contains("hornet"))
                return new BossTargetAdapter("Hornet", new string[] { "Control" },
                    new TargetActionRule[] { new TargetActionRule("SetGameObject", "variable"), new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("GetAngleToTarget2D", "target"), new TargetActionRule("FireAtTarget", "target"), new TargetActionRule("CheckTargetDirection", "target") });
            if (name.Contains("mantis lord"))
                return new BossTargetAdapter("Mantis Lord", new string[] { "Mantis Lord" },
                    new TargetActionRule[] { new TargetActionRule("SetGameObject", "variable"), new TargetActionRule("ChaseObjectGround", "target"), new TargetActionRule("FireAtTarget", "target") });
            if (name.Contains("moss charger"))
                return new BossTargetAdapter("Moss Charger", new string[] { "Mossy Control" },
                    new TargetActionRule[] { new TargetActionRule("GetHero", "storeResult") });
            if (name.Contains("nailmaster mato"))
                return new BossTargetAdapter("Nailmaster Mato", new string[] { "nailmaster" },
                    new TargetActionRule[] { new TargetActionRule("GetHero", "storeResult"), new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("GetXDistance", "target"), new TargetActionRule("CheckTargetDirection", "target") });
            if (name.Contains("nailmaster oro"))
                return new BossTargetAdapter("Nailmaster Oro", new string[] { "nailmaster" },
                    new TargetActionRule[] { new TargetActionRule("GetHero", "storeResult"), new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("GetXDistance", "target"), new TargetActionRule("CheckTargetDirection", "target") });
            if (name.Contains("nosk"))
                return new BossTargetAdapter("Nosk", new string[] { "Mimic Spider" },
                    new TargetActionRule[] { new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("ChaseObjectGround", "target") });
            if (name.Contains("paintmaster sheo"))
                return new BossTargetAdapter("Paintmaster Sheo", new string[] { "nailmaster_sheo" },
                    new TargetActionRule[] { new TargetActionRule("GetHero", "storeResult"), new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("GetXDistance", "target"), new TargetActionRule("CheckTargetDirection", "target") });
            if (name.Contains("soul warrior"))
                return new BossTargetAdapter("Soul Warrior", new string[] { "Mage Knight" },
                    new TargetActionRule[] { new TargetActionRule("SetGameObject", "variable"), new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("DistanceWalk", "target"), new TargetActionRule("CheckTargetDirection", "target") });
            if (name.Contains("hollow knight"))
                return new BossTargetAdapter("The Hollow Knight", new string[] { "Control" },
                    new TargetActionRule[] { new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("ChaseObjectGround", "target") });
            if (name.Contains("traitor lord"))
                return new BossTargetAdapter("Traitor Lord", new string[] { "Mantis", "FSM" },
                    new TargetActionRule[] { new TargetActionRule("GetHero", "storeResult"), new TargetActionRule("FaceObject", "objectB"), new TargetActionRule("ChaseObjectGround", "target"), new TargetActionRule("GetXDistance", "target"), new TargetActionRule("CheckTargetDirection", "target") });
            if (name.Contains("uumuu"))
                return new BossTargetAdapter("Uumuu", new string[] { "Mega Jellyfish" },
                    new TargetActionRule[] { new TargetActionRule("ChaseObjectV2", "target") });
            if (name.Contains("watcher knight"))
                return new BossTargetAdapter("Watcher Knight", new string[] { "Black Knight" },
                    new TargetActionRule[] { new TargetActionRule("CheckTargetDirection", "target"), new TargetActionRule("FaceObject", "objectB") });
            return null;
        }

        private FighterTargetBindingSet FindBossTargetBindings(HealthManager enemy)
        {
            if (enemy == null) return null;
            BossTargetAdapter adapter = GetBossTargetAdapter(enemy);
            FighterTargetBindingSet result = new FighterTargetBindingSet();
            result.fighter = enemy;
            result.adapterName = adapter != null ? adapter.bossName : "legacy GetHero/Knight-variable";
            if (adapter != null)
            {
                PlayMakerFSM[] fsms = enemy.GetComponentsInChildren<PlayMakerFSM>(true);
                foreach (PlayMakerFSM fsm in fsms)
                {
                    if (fsm == null || GetHierarchyPath(fsm.transform).ToLowerInvariant().Contains("corpse"))
                        continue;
                    bool allowedFsm = false;
                    foreach (string fsmName in adapter.fsmNames)
                        if (string.Equals(fsm.FsmName, fsmName, StringComparison.OrdinalIgnoreCase))
                        { allowedFsm = true; break; }
                    if (!allowedFsm) continue;

                    object fsmData = ReadMember(fsm, "Fsm", "fsm");
                    foreach (object state in ToObjectList(ReadMember(fsmData, "States", "states")))
                        foreach (object action in ToObjectList(ReadMember(state, "Actions", "actions")))
                        {
                            string actionType = action.GetType().Name;
                            foreach (TargetActionRule rule in adapter.rules)
                            {
                                if (!string.Equals(actionType, rule.actionType, StringComparison.Ordinal)) continue;
                                object variable = ReadMember(action, rule.fieldName);
                                GameObject current = ReadMember(variable, "Value", "value") as GameObject;
                                if (variable == null || current == null
                                    || !string.Equals(current.name, "Knight", StringComparison.OrdinalIgnoreCase))
                                    continue;
                                bool duplicate = false;
                                foreach (TargetVariableBinding existing in result.bindings)
                                    if (ReferenceEquals(existing.variable, variable)) { duplicate = true; break; }
                                if (!duplicate)
                                    result.bindings.Add(new TargetVariableBinding {
                                        variable = variable, originalTarget = current,
                                        description = fsm.FsmName + "/" + ReadName(state) + "/" + actionType + "." + rule.fieldName
                                    });
                            }
                        }
                }
            }

            if (result.bindings.Count == 0)
            {
                PlayMakerFSM targetFsm;
                object variable = FindHeroTargetVariable(enemy, out targetFsm);
                GameObject current = ReadMember(variable, "Value", "value") as GameObject;
                if (variable != null && current != null)
                    result.bindings.Add(new TargetVariableBinding {
                        variable = variable, originalTarget = current,
                        description = (targetFsm != null ? targetFsm.FsmName : "legacy") + "/target"
                    });
            }
            return result.bindings.Count > 0 ? result : null;
        }

        private static bool TryWriteTargetBinding(object variable, GameObject newValue)
        {
            if (variable == null) return false;
            Type type = variable.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            try
            {
                PropertyInfo property = type.GetProperty("Value", flags);
                if (property != null && property.CanWrite)
                {
                    property.SetValue(variable, newValue, null);
                    return ReferenceEquals(ReadMember(variable, "Value", "value"), newValue);
                }
                for (Type current = type; current != null && current != typeof(object); current = current.BaseType)
                {
                    FieldInfo field = current.GetField("value", flags | BindingFlags.DeclaredOnly)
                        ?? current.GetField("Value", flags | BindingFlags.DeclaredOnly);
                    if (field != null)
                    {
                        field.SetValue(variable, newValue);
                        return ReferenceEquals(ReadMember(variable, "Value", "value"), newValue);
                    }
                }
            }
            catch (Exception ex)
            {
                Modding.Logger.Log("[EnemyFighting] Could not write target binding: " + ex.GetType().Name);
            }
            return false;
        }

        private static bool SetTargetBindingSet(FighterTargetBindingSet bindings, GameObject newTarget)
        {
            if (bindings == null || newTarget == null || bindings.bindings.Count == 0) return false;
            bool allSet = true;
            foreach (TargetVariableBinding binding in bindings.bindings)
                if (binding == null || !TryWriteTargetBinding(binding.variable, newTarget)) allSet = false;
            return allSet;
        }

        private static void RestoreTargetBindings(FighterTargetBindingSet bindings)
        {
            if (bindings == null) return;
            foreach (TargetVariableBinding binding in bindings.bindings)
                if (binding != null && binding.originalTarget != null)
                    TryWriteTargetBinding(binding.variable, binding.originalTarget);
        }

        private HealthManager GetNearestFightOpponent()
        {
            if (selectedTarget == null) return null;
            HealthManager nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (FightOpponentTargetRecord record in fightOpponentRecords)
            {
                if (record == null || !IsValidEnemy(record.enemy)) continue;
                float distance = Vector2.Distance(selectedTarget.transform.position, record.enemy.transform.position);
                if (distance < nearestDistance) { nearestDistance = distance; nearest = record.enemy; }
            }
            return nearest;
        }

        private HealthManager FindOpponentForTransform(Transform candidate)
        {
            if (candidate == null) return null;
            foreach (FightOpponentTargetRecord record in fightOpponentRecords)
                if (record != null && IsValidEnemy(record.enemy)
                    && (candidate == record.enemy.transform || candidate.IsChildOf(record.enemy.transform)))
                    return record.enemy;
            return null;
        }

        private static object FindHeroTargetVariable(HealthManager enemy, out PlayMakerFSM targetFsm)
        {
            targetFsm = null;
            if (enemy == null) return null;

            PlayMakerFSM[] fsms = enemy.GetComponentsInChildren<PlayMakerFSM>(true);
            foreach (PlayMakerFSM fsm in fsms)
            {
                if (fsm == null) continue;
                object fsmData = ReadMember(fsm, "Fsm", "fsm");
                object statesValue = ReadMember(fsmData, "States", "states");
                foreach (object state in ToObjectList(statesValue))
                {
                    foreach (object action in ToObjectList(ReadMember(state, "Actions", "actions")))
                    {
                        string actionType = action.GetType().Name;

                        // GetHero also appears in unrelated helper/effect actions.
                        // Only use the result variable that currently contains Knight.
                        if (actionType == "GetHero")
                        {
                            object result = ReadMember(action, "storeResult", "StoreResult");
                            GameObject currentTarget = ReadMember(result, "Value", "value") as GameObject;
                            if (result != null && currentTarget != null
                                && string.Equals(currentTarget.name, "Knight", StringComparison.OrdinalIgnoreCase))
                            {
                                targetFsm = fsm;
                                return result;
                            }
                        }

                        // Hornet Protector initializes its shared Knight target with SetGameObject.
                        // The same FsmGameObject variable is then referenced by her movement/attack actions.
                        if (actionType == "SetGameObject")
                        {
                            object variable = ReadMember(action, "variable", "Variable");
                            GameObject currentTarget = ReadMember(variable, "Value", "value") as GameObject;
                            if (variable != null && currentTarget != null
                                && string.Equals(currentTarget.name, "Knight", StringComparison.OrdinalIgnoreCase))
                            {
                                targetFsm = fsm;
                                return variable;
                            }
                        }
                    }
                }
            }

            // Generic fallback for bosses whose target is stored in an FSM
            // GameObject variable but is not assigned by GetHero or SetGameObject.
            // Search all FSM-owned GameObject variables for the live Knight object.
            foreach (PlayMakerFSM fsm in fsms)
            {
                if (fsm == null) continue;
                object fsmData = ReadMember(fsm, "Fsm", "fsm");
                object variables = ReadMember(fsmData, "Variables", "FsmVariables", "variables");
                object gameObjectVariables = ReadMember(variables,
                    "GameObjectVariables", "gameObjectVariables");
                foreach (object variable in ToObjectList(gameObjectVariables))
                {
                    GameObject currentTarget = ReadMember(variable, "Value", "value") as GameObject;
                    if (currentTarget != null
                        && string.Equals(currentTarget.name, "Knight", StringComparison.OrdinalIgnoreCase))
                    {
                        targetFsm = fsm;
                        return variable;
                    }
                }
            }

            return null;
        }

        private static bool SetEnemyTarget(HealthManager enemy, GameObject newValue,
            ref object cachedVariable, out GameObject oldValue, out PlayMakerFSM targetFsm)
        {
            oldValue = null;
            object variable = cachedVariable;
            if (variable == null)
            {
                variable = FindHeroTargetVariable(enemy, out targetFsm);
                cachedVariable = variable;
            }
            else
            {
                targetFsm = null;
            }
            if (variable == null)
                return false;

            oldValue = ReadMember(variable, "Value", "value") as GameObject;
            Type type = variable.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            try
            {
                PropertyInfo property = type.GetProperty("Value", flags);
                if (property != null && property.CanWrite)
                {
                    property.SetValue(variable, newValue, null);
                    return ReferenceEquals(ReadMember(variable, "Value", "value"), newValue);
                }

                for (Type current = type; current != null && current != typeof(object);
                    current = current.BaseType)
                {
                    FieldInfo field = current.GetField("value", flags | BindingFlags.DeclaredOnly)
                        ?? current.GetField("Value", flags | BindingFlags.DeclaredOnly);
                    if (field != null)
                    {
                        field.SetValue(variable, newValue);
                        return ReferenceEquals(ReadMember(variable, "Value", "value"), newValue);
                    }
                }
            }
            catch (Exception ex)
            {
                Modding.Logger.Log("[EnemyFighting] Could not set enemy target variable: " + ex);
            }

            return false;
        }

        private void EnableFightLayerCollisions()
        {
            if (fightLayerCollisionOverridesActive)
                return;

            // Preserve the game's current matrix so stopping the test restores it exactly.
            originalLayer22To11Ignored = Physics2D.GetIgnoreLayerCollision(22, 11);
            originalLayer22To22Ignored = Physics2D.GetIgnoreLayerCollision(22, 22);

            // Hornet's attack hitboxes use layer 22. Enemy body and Hitter colliders
            // may use layers 11 and 22 respectively.
            Physics2D.IgnoreLayerCollision(22, 11, false);
            Physics2D.IgnoreLayerCollision(22, 22, false);
            fightLayerCollisionOverridesActive = true;

            Modding.Logger.Log("[EnemyFighting] Temporarily enabled collision pairs L22<->L11 and L22<->L22.");
        }

        private void RestoreFightLayerCollisions()
        {
            if (!fightLayerCollisionOverridesActive)
                return;

            Physics2D.IgnoreLayerCollision(22, 11, originalLayer22To11Ignored);
            Physics2D.IgnoreLayerCollision(22, 22, originalLayer22To22Ignored);
            fightLayerCollisionOverridesActive = false;

            Modding.Logger.Log("[EnemyFighting] Restored the original L22<->L11 and L22<->L22 collision settings.");
        }

        private static bool HasMantisLordName(Transform transform)
        {
            if (transform == null)
                return false;

            string objectName = transform.name.ToLowerInvariant()
                .Replace(" ", "").Replace("_", "").Replace("-", "");
            return objectName.Contains("mantislord");
        }

        private static HealthManager GetMantisLordRoot(HealthManager candidate)
        {
            if (candidate == null || !HasMantisLordName(candidate.transform))
                return null;

            HealthManager currentHealth = candidate;
            Transform parent = candidate.transform.parent;
            while (parent != null)
            {
                if (HasMantisLordName(parent))
                {
                    HealthManager parentHealth = parent.GetComponent<HealthManager>();
                    if (parentHealth != null)
                        return parentHealth;
                }
                parent = parent.parent;
            }
            return currentHealth;
        }

        private List<HealthManager> FindLiveMantisLords()
        {
            List<HealthManager> result = new List<HealthManager>();
            HealthManager[] found = UnityEngine.Object.FindObjectsOfType<HealthManager>();
            foreach (HealthManager health in found)
            {
                if (!IsValidEnemy(health))
                    continue;

                HealthManager root = GetMantisLordRoot(health);
                if (root != null && IsValidEnemy(root) && !result.Contains(root))
                    result.Add(root);
            }
            result.Sort((a, b) => a.GetInstanceID().CompareTo(b.GetInstanceID()));
            return result;
        }

        private bool IsMantisLordGroupTransform(Transform candidate)
        {
            if (!mantisLordGroupMode || candidate == null)
                return false;

            foreach (MantisLordTargetRecord member in mantisLordGroupMembers)
            {
                if (member == null || !IsValidEnemy(member.enemy))
                    continue;

                if (candidate == member.enemy.transform
                    || candidate.IsChildOf(member.enemy.transform))
                    return true;
            }
            return false;
        }

        private HealthManager GetNearestLivingMantisLord()
        {
            if (!IsValidEnemy(fightOpponent))
                return null;

            HealthManager nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (MantisLordTargetRecord member in mantisLordGroupMembers)
            {
                if (member == null || !IsValidEnemy(member.enemy))
                    continue;

                float distance = Vector2.Distance(fightOpponent.transform.position,
                    member.enemy.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = member.enemy;
                }
            }
            return nearest;
        }

        private int GetLivingMantisLordCount()
        {
            int count = 0;
            foreach (MantisLordTargetRecord member in mantisLordGroupMembers)
                if (member != null && IsValidEnemy(member.enemy))
                    count++;
            return count;
        }

        private void AddMantisLordToGroup(HealthManager enemy)
        {
            if (!mantisLordGroupMode || !IsValidEnemy(enemy) || !IsValidEnemy(fightOpponent))
                return;

            HealthManager root = GetMantisLordRoot(enemy);
            if (root == null || !IsValidEnemy(root))
                return;

            foreach (MantisLordTargetRecord existing in mantisLordGroupMembers)
                if (existing != null && existing.enemy == root)
                    return;

            MantisLordTargetRecord record = new MantisLordTargetRecord();
            record.enemy = root;
            if (!SetEnemyTarget(root, fightOpponent.gameObject,
                ref record.targetVariable, out record.originalTarget, out record.targetFsm))
            {
                string skipped = "GROUP MEMBER SKIPPED: " + root.gameObject.name
                    + " | reason=no supported Knight target variable";
                damageBridgeDiagnostics.Add(skipped);
                if (runtimeHitboxScanner != null)
                    runtimeHitboxScanner.RecordDynamicBridge(skipped);
                return;
            }

            mantisLordGroupMembers.Add(record);
            int bridges = InstallDamageBridges(root.gameObject, fightOpponent);
            foreach (DamageBridgeRecord bridge in damageBridgeRecords)
                if (bridge != null && bridge.probe != null)
                    bridge.probe.SetScanner(runtimeHitboxScanner);

            if (runtimeHitboxScanner != null)
                runtimeHitboxScanner.WatchFighter(root);

            string added = "GROUP MEMBER ADDED: " + root.gameObject.name
                + " | now targeting " + fightOpponent.gameObject.name
                + " | damage bridges=" + bridges;
            damageBridgeDiagnostics.Add(added);
            if (runtimeHitboxScanner != null)
                runtimeHitboxScanner.RecordDynamicBridge(added);
        }

        private void RefreshMantisLordGroup()
        {
            foreach (HealthManager lord in FindLiveMantisLords())
                AddMantisLordToGroup(lord);
        }

        private void UpdateMantisLordGroupTest()
        {
            if (!fightTestActive || !mantisLordGroupMode)
                return;

            if (!IsValidEnemy(fightOpponent))
            {
                CacheCombatEventLog();
                StopFightTest();
                fightStatus = "Group fight ended: opponent was defeated. Combat log saved.";
                return;
            }

            if (Time.unscaledTime >= nextMantisLordGroupRefresh)
            {
                RefreshMantisLordGroup();
                nextMantisLordGroupRefresh = Time.unscaledTime + 0.5f;
            }

            int livingCount = GetLivingMantisLordCount();
            if (livingCount == 0)
            {
                if (noLivingMantisLordSince <= 0f)
                    noLivingMantisLordSince = Time.unscaledTime;

                // The second and third Lords can spawn a short time after the
                // first one dies. Keep the group controller alive during that transition.
                if (Time.unscaledTime - noLivingMantisLordSince > 6f)
                {
                    CacheCombatEventLog();
                    StopFightTest();
                    fightStatus = "Group fight ended: no living Mantis Lords remain. Combat log saved.";
                }
                return;
            }

            noLivingMantisLordSince = 0f;
            GameObject ignored;
            PlayMakerFSM ignoredFsm;

            foreach (MantisLordTargetRecord member in mantisLordGroupMembers)
            {
                if (member == null || !IsValidEnemy(member.enemy))
                    continue;

                if (!SetEnemyTarget(member.enemy, fightOpponent.gameObject,
                    ref member.targetVariable, out ignored, out ignoredFsm))
                {
                    string message = "GROUP TARGET UPDATE FAILED: " + member.enemy.gameObject.name;
                    if (runtimeHitboxScanner != null)
                        runtimeHitboxScanner.RecordDynamicBridge(message);
                }
            }

            HealthManager nearestLord = GetNearestLivingMantisLord();
            if (nearestLord == null
                || !SetEnemyTarget(fightOpponent, nearestLord.gameObject,
                    ref opponentTargetVariable, out ignored, out ignoredFsm))
            {
                CacheCombatEventLog();
                StopFightTest();
                fightStatus = "Group fight stopped: opponent target could not be updated. Combat log saved.";
                return;
            }

            ScanSpawnedAttackObjects();
        }

        private bool StartMantisLordGroupTest()
        {
            if (!IsValidEnemy(selectedTarget) || !IsValidEnemy(fightOpponent)
                || selectedTarget == fightOpponent)
            {
                fightStatus = "Select one Mantis Lord and one non-Mantis opponent first.";
                return false;
            }

            HealthManager selectedLord = GetMantisLordRoot(selectedTarget);
            HealthManager opponentLord = GetMantisLordRoot(fightOpponent);

            if (selectedLord == null && opponentLord == null)
            {
                fightStatus = "Neither selected enemy was recognized as a Mantis Lord.";
                return false;
            }

            if (selectedLord != null && opponentLord != null)
            {
                fightStatus = "Select a Mantis Lord on one side and a different enemy on the other.";
                return false;
            }

            // Accept either selection order. The group controller always stores
            // a Mantis Lord in selectedTarget and the single opposing fighter in fightOpponent.
            if (selectedLord == null)
            {
                HealthManager nonMantisOpponent = selectedTarget;
                selectedTarget = opponentLord;
                fightOpponent = nonMantisOpponent;
                selectedLord = opponentLord;
            }

            StopFightTest();
            fightTargetVariable = null;
            opponentTargetVariable = null;
            originalFightTarget = null;
            originalOpponentFightTarget = null;
            mantisLordGroupMembers.Clear();
            damageBridgeDiagnostics.Clear();
            lastCombatEventLog = "";

            List<HealthManager> candidates = FindLiveMantisLords();
            if (!candidates.Contains(selectedLord))
                candidates.Add(selectedLord);

            List<MantisLordTargetRecord> configured = new List<MantisLordTargetRecord>();
            foreach (HealthManager lord in candidates)
            {
                if (!IsValidEnemy(lord))
                    continue;

                MantisLordTargetRecord record = new MantisLordTargetRecord();
                record.enemy = lord;
                if (!SetEnemyTarget(lord, fightOpponent.gameObject,
                    ref record.targetVariable, out record.originalTarget, out record.targetFsm))
                {
                    damageBridgeDiagnostics.Add("GROUP MEMBER SKIPPED: " + lord.gameObject.name
                        + " | reason=no supported Knight target variable");
                    continue;
                }

                configured.Add(record);
                mantisLordGroupMembers.Add(record);
            }

            if (configured.Count == 0 || !configured.Exists(record => record.enemy == selectedLord))
            {
                foreach (MantisLordTargetRecord record in configured)
                {
                    GameObject ignoredTarget;
                    PlayMakerFSM ignoredFsm;
                    if (IsValidEnemy(record.enemy))
                        SetEnemyTarget(record.enemy, record.originalTarget,
                            ref record.targetVariable, out ignoredTarget, out ignoredFsm);
                }
                mantisLordGroupMembers.Clear();
                fightStatus = "Could not configure a target variable for the selected Mantis Lord.";
                return false;
            }

            HealthManager nearest = GetNearestLivingMantisLord();
            // Group mode is not active yet, so choose the closest from the configured list.
            if (nearest == null)
            {
                float nearestDistance = float.MaxValue;
                foreach (MantisLordTargetRecord record in configured)
                {
                    if (!IsValidEnemy(record.enemy))
                        continue;
                    float distance = Vector2.Distance(fightOpponent.transform.position,
                        record.enemy.transform.position);
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearest = record.enemy;
                    }
                }
            }

            if (nearest == null || !SetEnemyTarget(fightOpponent, nearest.gameObject,
                ref opponentTargetVariable, out originalOpponentFightTarget, out opponentFightFsm))
            {
                foreach (MantisLordTargetRecord record in configured)
                {
                    GameObject ignoredTarget;
                    PlayMakerFSM ignoredFsm;
                    if (IsValidEnemy(record.enemy))
                        SetEnemyTarget(record.enemy, record.originalTarget,
                            ref record.targetVariable, out ignoredTarget, out ignoredFsm);
                }
                mantisLordGroupMembers.Clear();
                fightStatus = "Could not set the opponent's target to a Mantis Lord.";
                return false;
            }

            mantisLordGroupMode = true;
            fightTestActive = true;
            noLivingMantisLordSince = 0f;
            nextMantisLordGroupRefresh = Time.unscaledTime + 0.5f;
            nextSpawnedAttackScan = 0f;
            inspectedSpawnedAttackColliders.Clear();
            bridgedSpawnedAttackColliders.Clear();
            RemoveDamageBridges();
            int bridges = 0;
            foreach (MantisLordTargetRecord record in mantisLordGroupMembers)
                if (record != null && IsValidEnemy(record.enemy))
                    bridges += InstallDamageBridges(record.enemy.gameObject, fightOpponent);
            bridges += InstallDamageBridges(fightOpponent.gameObject, nearest);
            EnableFightLayerCollisions();

            RemoveRuntimeHitboxScanner();
            runtimeHitboxScanner = gameObject.AddComponent<RuntimeHitboxScanner>();
            runtimeHitboxScanner.Configure(mantisLordGroupMembers[0].enemy,
                fightOpponent, damageBridgeDiagnostics);
            foreach (MantisLordTargetRecord record in mantisLordGroupMembers)
                if (record != null && IsValidEnemy(record.enemy))
                    runtimeHitboxScanner.WatchFighter(record.enemy);
            runtimeHitboxScanner.WatchFighter(fightOpponent);
            foreach (DamageBridgeRecord record in damageBridgeRecords)
                if (record != null && record.probe != null)
                    record.probe.SetScanner(runtimeHitboxScanner);

            CacheCombatEventLog();
            nextCombatLogSnapshot = Time.unscaledTime + 0.15f;
            fightStatus = "Mantis Lords group active: " + mantisLordGroupMembers.Count
                + " Lord(s) target " + fightOpponent.gameObject.name
                + "; opponent targets the nearest living Lord. Damage bridges: " + bridges;
            return true;
        }

                private bool StartFightTest()
        {
            if (!IsValidEnemy(selectedTarget)) { fightStatus = "Select a live attacker first."; return false; }
            List<HealthManager> targets = new List<HealthManager>();
            foreach (HealthManager candidate in selectedOpponents)
                if (IsValidEnemy(candidate) && candidate != selectedTarget && !targets.Contains(candidate))
                    targets.Add(candidate);
            if (targets.Count == 0) { fightStatus = "Select at least one live opponent with a checkbox."; return false; }

            FighterTargetBindingSet attackerBindings = FindBossTargetBindings(selectedTarget);
            if (attackerBindings == null)
            { fightStatus = "No target adapter found for attacker: " + selectedTarget.gameObject.name; return false; }

            List<FightOpponentTargetRecord> configuredTargets = new List<FightOpponentTargetRecord>();
            foreach (HealthManager target in targets)
            {
                FighterTargetBindingSet targetBindings = FindBossTargetBindings(target);
                if (targetBindings == null)
                { fightStatus = "No target adapter found for selected opponent: " + target.gameObject.name; return false; }
                configuredTargets.Add(new FightOpponentTargetRecord { enemy = target, targetBindings = targetBindings });
            }

            HealthManager nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (HealthManager target in targets)
            {
                float distance = Vector2.Distance(selectedTarget.transform.position, target.transform.position);
                if (distance < nearestDistance) { nearestDistance = distance; nearest = target; }
            }
            if (nearest == null || !SetTargetBindingSet(attackerBindings, nearest.gameObject))
            {
                RestoreTargetBindings(attackerBindings);
                fightStatus = "Could not redirect " + selectedTarget.gameObject.name
                    + " using its " + attackerBindings.adapterName + " FSM adapter.";
                return false;
            }
            foreach (FightOpponentTargetRecord record in configuredTargets)
                if (!SetTargetBindingSet(record.targetBindings, selectedTarget.gameObject))
                {
                    RestoreTargetBindings(attackerBindings);
                    foreach (FightOpponentTargetRecord configured in configuredTargets)
                        RestoreTargetBindings(configured.targetBindings);
                    fightStatus = "Could not redirect " + record.enemy.gameObject.name
                        + " using its " + record.targetBindings.adapterName + " FSM adapter.";
                    return false;
                }

            selectedFighterBindings = attackerBindings;
            fightOpponentRecords.Clear();
            fightOpponentRecords.AddRange(configuredTargets);
            fightOpponent = nearest;
            lastCombatEventLog = "";
            fightTestActive = true;
            nextSpawnedAttackScan = 0f;
            inspectedSpawnedAttackColliders.Clear();
            bridgedSpawnedAttackColliders.Clear();
            RemoveDamageBridges();
            damageBridgeDiagnostics.Clear();

            int bridges = InstallDamageBridges(selectedTarget.gameObject,
                configuredTargets.Count == 1 ? nearest : null);
            foreach (FightOpponentTargetRecord record in configuredTargets)
                bridges += InstallDamageBridges(record.enemy.gameObject, selectedTarget);
            InstallHornetLifesteal();
            EnableFightLayerCollisions();
            InstallRuntimeHitboxScanner(selectedTarget, nearest, damageBridgeDiagnostics);
            if (runtimeHitboxScanner != null)
                foreach (FightOpponentTargetRecord record in fightOpponentRecords)
                    if (record != null && IsValidEnemy(record.enemy))
                        runtimeHitboxScanner.WatchFighter(record.enemy);
            foreach (DamageBridgeRecord record in damageBridgeRecords)
                if (record != null && record.probe != null)
                    record.probe.SetScanner(runtimeHitboxScanner);

            CacheCombatEventLog();
            nextCombatLogSnapshot = Time.unscaledTime + 0.15f;
            fightStatus = "Active: " + selectedTarget.gameObject.name + " versus "
                + configuredTargets.Count + " selected opponent(s). Closest target: "
                + nearest.gameObject.name + ". Damage bridges: " + bridges;
            if (bridges == 0) fightStatus += " (no compatible DamageHero/collider pairs found)";
            return true;
        }

                private void InstallHornetLifesteal()
        {
            RemoveHornetLifesteal();
            HealthManager hornet = IsHornet(selectedTarget) ? selectedTarget : null;
            HealthManager target = null;
            if (hornet != null)
            {
                foreach (FightOpponentTargetRecord record in fightOpponentRecords)
                    if (record != null && IsValidEnemy(record.enemy) && IsFalseKnight(record.enemy))
                    { target = record.enemy; break; }
            }
            else
            {
                foreach (FightOpponentTargetRecord record in fightOpponentRecords)
                    if (record != null && IsValidEnemy(record.enemy) && IsHornet(record.enemy))
                    { hornet = record.enemy; target = selectedTarget; break; }
            }
            if (hornet == null || target == null) return;
            hornetLifestealTracker = hornet.GetComponent<HornetLifestealTracker>();
            if (hornetLifestealTracker == null)
                hornetLifestealTracker = hornet.gameObject.AddComponent<HornetLifestealTracker>();
            hornetLifestealTracker.Configure(hornet, target);
            damageBridgeDiagnostics.Add("HORNET LIFESTEAL: 30% of confirmed damage restored as HP.");
        }

        private void RemoveHornetLifesteal()
        {
            if (hornetLifestealTracker == null)
                return;

            hornetLifestealTracker.enabled = false;
            UnityEngine.Object.Destroy(hornetLifestealTracker);
            hornetLifestealTracker = null;
        }

        private int InstallDamageBridges(GameObject enemyRoot, HealthManager damageTarget)
        {
            DamageHero[] damageSources = enemyRoot.GetComponentsInChildren<DamageHero>(true);
            damageBridgeDiagnostics.Add("DamageHero components found: " + damageSources.Length);

            foreach (DamageHero source in damageSources)
            {
                if (source == null)
                {
                    damageBridgeDiagnostics.Add("DAMAGEHERO: null component entry.");
                    continue;
                }

                Collider2D sameObjectCollider = source.GetComponent<Collider2D>();
                Collider2D parentCollider = source.GetComponentInParent<Collider2D>();
                Collider2D[] childColliders = source.GetComponentsInChildren<Collider2D>(true);
                DamageEnemies existingDamage = source.GetComponent<DamageEnemies>();
                string sourcePath = GetHierarchyPath(source.transform);
                string colliderInfo = sameObjectCollider != null
                    ? sameObjectCollider.GetType().Name + " '" + sameObjectCollider.name
                        + "' layer=" + sameObjectCollider.gameObject.layer
                        + " trigger=" + sameObjectCollider.isTrigger
                    : "none";

                damageBridgeDiagnostics.Add("DAMAGEHERO: " + sourcePath
                    + " | enabled=" + source.enabled
                    + " | active=" + source.gameObject.activeInHierarchy
                    + " | damageDealt=" + source.damageDealt
                    + " | same-object collider=" + colliderInfo
                    + " | parent collider=" + (parentCollider != null
                        ? GetHierarchyPath(parentCollider.transform) + " [L" + parentCollider.gameObject.layer + "]"
                        : "none")
                    + " | subtree colliders=" + childColliders.Length
                    + " | existing DamageEnemies=" + (existingDamage != null
                        ? ("yes, enabled=" + existingDamage.enabled + ", damage=" + existingDamage.damageDealt)
                        : "no"));

                // Keep the current installation rule unchanged in this diagnostic build.
                if (sameObjectCollider == null)
                {
                    damageBridgeDiagnostics.Add("BRIDGE SKIPPED: " + sourcePath
                        + " | reason=DamageHero and Collider2D are not on the same GameObject"
                        + " | parent collider=" + (parentCollider != null
                            ? GetHierarchyPath(parentCollider.transform) : "none")
                        + " | child collider count=" + childColliders.Length);
                    continue;
                }

                DamageEnemies damage = existingDamage;
                bool created = damage == null;
                if (created)
                    damage = source.gameObject.AddComponent<DamageEnemies>();

                DamageBridgeContactProbe probe = source.GetComponent<DamageBridgeContactProbe>();
                bool createdProbe = probe == null;
                bool originalProbeEnabled = createdProbe ? false : probe.enabled;
                if (createdProbe)
                    probe = source.gameObject.AddComponent<DamageBridgeContactProbe>();

                bool originalEnabled = created ? false : damage.enabled;
                int originalAmount = created ? 0 : damage.damageDealt;
                AttackTypes originalAttackType = created ? AttackTypes.Generic : damage.attackType;
                bool originalIgnoreInvuln = created ? true : damage.ignoreInvuln;
                float originalMagnitudeMultiplier = created ? 1f : damage.magnitudeMult;
                HealthManager damageOwner = enemyRoot.GetComponent<HealthManager>();
                int balancedDamage = GetBalancedAttackDamage(
                    source, source.gameObject, damageOwner, damageTarget);
                damage.attackType = AttackTypes.Generic;
                damage.damageDealt = balancedDamage;
                damage.ignoreInvuln = true;
                damage.magnitudeMult = 1f;
                // Keep all attacks on the native DamageEnemies path. Do not install
                // a custom repeating shockwave hitbox: its bounds are not trustworthy.
                damage.enabled = true;
                probe.enabled = false;
                DamageHeroEnemyMirror mirror = source.GetComponent<DamageHeroEnemyMirror>();
                bool createdMirror = mirror == null;
                if (createdMirror)
                    mirror = source.gameObject.AddComponent<DamageHeroEnemyMirror>();
                mirror.Configure(damage, balancedDamage, damageTarget, damageOwner);

                damageBridgeDiagnostics.Add("BRIDGE INSTALLED: " + sourcePath
                    + " | DamageEnemies=" + (created ? "created" : "reused")
                    + " | stock DamageEnemies enabled=" + damage.enabled
                    + " | native DamageEnemies contact handling"
                    + " | no custom repeating shockwave probe"
                    + " | stagger events use the normal game damage path"
                    + " | IgnoreInvulnerable=true"
                    + " | collider=" + sameObjectCollider.name
                    + " [L" + sameObjectCollider.gameObject.layer
                    + (sameObjectCollider.isTrigger ? ", trigger]" : ", solid]"));

                damageBridgeRecords.Add(new DamageBridgeRecord
                {
                    damageHero = source,
                    damageEnemies = damage,
                    probe = probe,
                    mirror = mirror,
                    createdMirror = createdMirror,
                    createdDamageEnemies = created,
                    createdProbe = createdProbe,
                    originalDamageEnabled = originalEnabled,
                    originalDamageAmount = originalAmount,
                    originalAttackType = originalAttackType,
                    originalIgnoreInvuln = originalIgnoreInvuln,
                    originalMagnitudeMultiplier = originalMagnitudeMultiplier,
                    originalProbeEnabled = originalProbeEnabled
                });
            }

            if (damageSources.Length == 0)
                damageBridgeDiagnostics.Add("No DamageHero components found under attacker.");

            return damageBridgeRecords.Count;
        }


        private bool IsSupportedDamageFallbackAttack(Collider2D attackCollider)
        {
            if (attackCollider == null)
                return false;

            string attackName = GetHierarchyPath(attackCollider.transform).ToLowerInvariant();
            return attackName.Contains("shockwave wave")
                || attackName.Contains("thread")
                || attackName.Contains("silk")
                || attackName.Contains("spike");
        }

        private bool FighterHasFsmState(HealthManager fighter, string fsmName, string stateName)
        {
            if (fighter == null)
                return false;

            PlayMakerFSM[] fsms = fighter.GetComponentsInChildren<PlayMakerFSM>(true);
            foreach (PlayMakerFSM fsm in fsms)
            {
                if (fsm == null || !string.Equals(fsm.FsmName, fsmName,
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                object fsmData = ReadMember(fsm, "Fsm", "fsm");
                if (string.Equals(GetCurrentState(fsmData), stateName,
                    StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private HealthManager ResolveSpawnedAttackOwner(Collider2D sourceCollider,
            out float ownerDistance)
        {
            ownerDistance = float.MaxValue;
            if (sourceCollider == null || fightOpponent == null)
                return null;

            Transform sourceTransform = sourceCollider.transform;
            if (mantisLordGroupMode)
            {
                if (sourceTransform == fightOpponent.transform
                    || sourceTransform.IsChildOf(fightOpponent.transform))
                {
                    ownerDistance = Vector2.Distance(sourceTransform.position, fightOpponent.transform.position);
                    return fightOpponent;
                }

                foreach (MantisLordTargetRecord member in mantisLordGroupMembers)
                {
                    if (member == null || !IsValidEnemy(member.enemy))
                        continue;
                    if (sourceTransform == member.enemy.transform
                        || sourceTransform.IsChildOf(member.enemy.transform))
                    {
                        ownerDistance = Vector2.Distance(sourceTransform.position, member.enemy.transform.position);
                        return member.enemy;
                    }
                }

                HealthManager nearestOwner = null;
                float nearestDistance = float.MaxValue;
                foreach (MantisLordTargetRecord member in mantisLordGroupMembers)
                {
                    if (member == null || !IsValidEnemy(member.enemy))
                        continue;
                    float distance = Vector2.Distance(sourceTransform.position, member.enemy.transform.position);
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearestOwner = member.enemy;
                    }
                }
                float opponentDistance = Vector2.Distance(sourceTransform.position, fightOpponent.transform.position);
                if (opponentDistance < nearestDistance)
                {
                    nearestDistance = opponentDistance;
                    nearestOwner = fightOpponent;
                }
                if (nearestOwner != null && nearestDistance <= 20f)
                {
                    ownerDistance = nearestDistance;
                    return nearestOwner;
                }
                return null;
            }

            if (selectedTarget == null)
                return null;

            bool belongsToSelected = sourceTransform.IsChildOf(selectedTarget.transform);
            bool belongsToOpponent = sourceTransform.IsChildOf(fightOpponent.transform);

            // Runtime-created attacks parented under a fighter have an unambiguous owner.
            if (belongsToSelected && !belongsToOpponent)
            {
                ownerDistance = Vector2.Distance(sourceTransform.position, selectedTarget.transform.position);
                return selectedTarget;
            }
            if (belongsToOpponent && !belongsToSelected)
            {
                ownerDistance = Vector2.Distance(sourceTransform.position, fightOpponent.transform.position);
                return fightOpponent;
            }

            string attackName = GetHierarchyPath(sourceTransform).ToLowerInvariant();

            // False Knight creates this pooled projectile in S Attack Recover, then it
            // travels away from its owner. Nearest-fighter attribution becomes wrong
            // once the projectile crosses the midpoint.
            if (attackName.Contains("shockwave wave"))
            {
                bool selectedOwnsShockwave = FighterHasFsmState(selectedTarget,
                    "FalseyControl", "S Attack Recover");
                bool opponentOwnsShockwave = FighterHasFsmState(fightOpponent,
                    "FalseyControl", "S Attack Recover");

                if (selectedOwnsShockwave && !opponentOwnsShockwave)
                {
                    ownerDistance = Vector2.Distance(sourceTransform.position, selectedTarget.transform.position);
                    return selectedTarget;
                }
                if (opponentOwnsShockwave && !selectedOwnsShockwave)
                {
                    ownerDistance = Vector2.Distance(sourceTransform.position, fightOpponent.transform.position);
                    return fightOpponent;
                }
            }

            // For fast pooled projectiles, the fighter behind the projectile's travel
            // direction is the owner. This remains correct after it passes the midpoint.
            Rigidbody2D body = sourceCollider.attachedRigidbody;
            if (body == null)
                body = sourceCollider.GetComponentInParent<Rigidbody2D>();

            if (body != null && body.velocity.sqrMagnitude >= 25f)
            {
                Vector2 direction = body.velocity.normalized;
                Vector2 position = sourceCollider.bounds.center;
                float selectedProjection = Vector2.Dot(
                    (Vector2)selectedTarget.transform.position - position, direction);
                float opponentProjection = Vector2.Dot(
                    (Vector2)fightOpponent.transform.position - position, direction);

                if (selectedProjection <= 0f && opponentProjection > 0f)
                {
                    ownerDistance = Vector2.Distance(position, selectedTarget.transform.position);
                    return selectedTarget;
                }
                if (opponentProjection <= 0f && selectedProjection > 0f)
                {
                    ownerDistance = Vector2.Distance(position, fightOpponent.transform.position);
                    return fightOpponent;
                }
                if (selectedProjection < 0f && opponentProjection < 0f
                    && Mathf.Abs(selectedProjection - opponentProjection) > 0.5f)
                {
                    HealthManager owner = selectedProjection < opponentProjection
                        ? selectedTarget : fightOpponent;
                    ownerDistance = Vector2.Distance(position, owner.transform.position);
                    return owner;
                }
            }

            float distanceToSelected = Vector2.Distance(sourceTransform.position,
                selectedTarget.transform.position);
            float distanceToOpponent = Vector2.Distance(sourceTransform.position,
                fightOpponent.transform.position);

            if (distanceToSelected <= distanceToOpponent && distanceToSelected <= 20f)
            {
                ownerDistance = distanceToSelected;
                return selectedTarget;
            }
            if (distanceToOpponent < distanceToSelected && distanceToOpponent <= 20f)
            {
                ownerDistance = distanceToOpponent;
                return fightOpponent;
            }

            return null;
        }

        private void ScanSpawnedAttackObjects()
        {
            if (!fightTestActive || fightOpponent == null
                || (!mantisLordGroupMode && selectedTarget == null)
                || Time.unscaledTime < nextSpawnedAttackScan)
                return;

            // Pooled attacks and runtime-created child hitboxes may appear after the
            // initial DamageHero scan. Inspect them frequently while the fight runs.
            nextSpawnedAttackScan = Time.unscaledTime + 0.05f;
            Collider2D[] sceneColliders = UnityEngine.Object.FindObjectsOfType<Collider2D>();

            foreach (Collider2D sourceCollider in sceneColliders)
            {
                if (sourceCollider == null || !sourceCollider.enabled
                    || !sourceCollider.gameObject.activeInHierarchy)
                    continue;

                Transform sourceTransform = sourceCollider.transform;
                bool isFighterRoot = sourceTransform == fightOpponent.transform;
                if (!mantisLordGroupMode && selectedTarget != null
                    && sourceTransform == selectedTarget.transform)
                    isFighterRoot = true;
                if (mantisLordGroupMode)
                {
                    foreach (MantisLordTargetRecord member in mantisLordGroupMembers)
                        if (member != null && IsValidEnemy(member.enemy)
                            && sourceTransform == member.enemy.transform)
                        {
                            isFighterRoot = true;
                            break;
                        }
                }
                if (isFighterRoot)
                    continue;

                DamageHero damageHero = sourceCollider.GetComponent<DamageHero>();
                if (damageHero == null)
                    damageHero = sourceCollider.GetComponentInParent<DamageHero>();
                if (damageHero == null)
                    damageHero = sourceCollider.GetComponentInChildren<DamageHero>(true);

                bool supportedFallback = IsSupportedDamageFallbackAttack(sourceCollider);
                bool belongsToSelected = !mantisLordGroupMode && selectedTarget != null
                    && sourceTransform.IsChildOf(selectedTarget.transform);
                bool belongsToGroup = mantisLordGroupMode && IsMantisLordGroupTransform(sourceTransform);
                bool belongsToOpponent = sourceTransform.IsChildOf(fightOpponent.transform);

                // Do not reinstall bridges created by the startup scan. Do allow new
                // thread/silk hitboxes parented under any group member or the opponent.
                if ((belongsToSelected || belongsToGroup || belongsToOpponent)
                    && sourceCollider.GetComponent<DamageBridgeContactProbe>() != null)
                    continue;

                string objectName = sourceCollider.gameObject.name;
                bool looksLikeSpawnedAttack = objectName.IndexOf("(Clone)",
                    StringComparison.OrdinalIgnoreCase) >= 0
                    || objectName.IndexOf("Shockwave", StringComparison.OrdinalIgnoreCase) >= 0
                    || supportedFallback || damageHero != null;
                if (!looksLikeSpawnedAttack)
                    continue;

                float ownerDistance;
                HealthManager owner = ResolveSpawnedAttackOwner(sourceCollider, out ownerDistance);
                if (owner == null)
                    continue;

                HealthManager intendedTarget = mantisLordGroupMode
                    ? (owner == fightOpponent ? GetNearestLivingMantisLord() : fightOpponent)
                    : (owner == selectedTarget ? fightOpponent : selectedTarget);
                if (intendedTarget == null)
                    continue;
                bool ownerIsSelected = mantisLordGroupMode
                    ? owner != fightOpponent : owner == selectedTarget;
                int colliderId = sourceCollider.GetInstanceID();
                bool newlyInspected = inspectedSpawnedAttackColliders.Add(colliderId);

                if (newlyInspected && runtimeHitboxScanner != null)
                    runtimeHitboxScanner.RecordSpawnedAttackInspection(
                        sourceCollider, damageHero, ownerDistance, ownerIsSelected, intendedTarget);

                if (damageHero == null && !supportedFallback)
                {
                    if (newlyInspected)
                    {
                        string skipped = "SPAWNED BRIDGE SKIPPED: "
                            + GetHierarchyPath(sourceCollider.transform)
                            + " | reason=no DamageHero and no recognized thread/silk/spike/shockwave fallback"
                            + " | owner=" + owner.gameObject.name
                            + " | mapped target=" + intendedTarget.gameObject.name;
                        damageBridgeDiagnostics.Add(skipped);
                        if (runtimeHitboxScanner != null)
                            runtimeHitboxScanner.RecordDynamicBridge(skipped);
                    }
                    continue;
                }

                if (bridgedSpawnedAttackColliders.Contains(colliderId))
                    continue;

                InstallSpawnedDamageBridge(damageHero, sourceCollider, owner, intendedTarget);
                if (sourceCollider.GetComponent<DamageEnemies>() != null)
                    bridgedSpawnedAttackColliders.Add(colliderId);
            }
        }

        private void InstallSpawnedDamageBridge(DamageHero source, Collider2D sourceCollider,
            HealthManager damageOwner, HealthManager damageTarget)
        {
            if (sourceCollider == null || damageOwner == null || damageTarget == null)
                return;

            GameObject bridgeObject = sourceCollider.gameObject;
            DamageEnemies existingDamage = bridgeObject.GetComponent<DamageEnemies>();
            DamageBridgeContactProbe probe = bridgeObject.GetComponent<DamageBridgeContactProbe>();

            bool createdDamage = existingDamage == null;
            bool createdProbe = probe == null;
            bool originalProbeEnabled = createdProbe ? false : probe.enabled;
            DamageEnemies damage = existingDamage;
            if (createdDamage) damage = bridgeObject.AddComponent<DamageEnemies>();
            if (createdProbe) probe = bridgeObject.AddComponent<DamageBridgeContactProbe>();

            bool originalEnabled = createdDamage ? false : damage.enabled;
            int originalAmount = createdDamage ? 0 : damage.damageDealt;
            AttackTypes originalAttackType = createdDamage ? AttackTypes.Generic : damage.attackType;
            bool originalIgnoreInvuln = createdDamage ? true : damage.ignoreInvuln;
            float originalMagnitudeMultiplier = createdDamage ? 1f : damage.magnitudeMult;
            int balancedDamage = GetBalancedAttackDamage(
                source, sourceCollider.gameObject, damageOwner, damageTarget);
            float hitInterval = GetContactDamageInterval(source, sourceCollider.gameObject);
            damage.attackType = AttackTypes.Generic;
            damage.damageDealt = balancedDamage;
            damage.ignoreInvuln = true;
            damage.magnitudeMult = 1f;
            // Spawned attacks also stay on the native bridge. No custom shockwave
            // repeat collider is allowed to apply damage outside the game's hitbox.
            damage.enabled = true;
            probe.enabled = false;
            DamageHeroEnemyMirror mirror = bridgeObject.GetComponent<DamageHeroEnemyMirror>();
            bool createdMirror = mirror == null;
            if (createdMirror)
                mirror = bridgeObject.AddComponent<DamageHeroEnemyMirror>();
            mirror.Configure(damage, balancedDamage, damageTarget, damageOwner);

            string path = GetHierarchyPath(bridgeObject.transform);
            string message = "SPAWNED BRIDGE INSTALLED: " + path
                + " | DamageHero=" + (source != null ? GetHierarchyPath(source.transform) : "missing; fallback bridge")
                + " | owner=" + damageOwner.gameObject.name
                + " | target=" + damageTarget.gameObject.name
                + " | collider=L" + bridgeObject.layer
                + (sourceCollider.isTrigger ? " trigger" : " solid")
                + " | contact damage=" + balancedDamage
                + " | native DamageEnemies contact handling"
                + " | no custom repeating shockwave probe"
                + " | stock DamageEnemies enabled=" + damage.enabled
                + " | IgnoreInvulnerable=true";

            damageBridgeDiagnostics.Add(message);
            if (runtimeHitboxScanner != null)
                runtimeHitboxScanner.RecordDynamicBridge(message);

            damageBridgeRecords.Add(new DamageBridgeRecord
            {
                damageHero = source,
                damageEnemies = damage,
                probe = probe,
                mirror = mirror,
                createdMirror = createdMirror,
                createdDamageEnemies = createdDamage,
                createdProbe = createdProbe,
                originalDamageEnabled = originalEnabled,
                originalDamageAmount = originalAmount,
                originalAttackType = originalAttackType,
                originalIgnoreInvuln = originalIgnoreInvuln,
                originalMagnitudeMultiplier = originalMagnitudeMultiplier,
                originalProbeEnabled = originalProbeEnabled
            });
        }

        internal static bool IsFalseKnight(HealthManager fighter)
        {
            if (fighter == null)
                return false;

            string fighterName = GetHierarchyPath(fighter.transform).ToLowerInvariant();
            return fighterName.Contains("false knight") || fighterName.Contains("falsey");
        }

        internal static bool IsHornet(HealthManager fighter)
        {
            return fighter != null
                && GetHierarchyPath(fighter.transform).IndexOf("hornet",
                    StringComparison.OrdinalIgnoreCase) >= 0;
        }

        internal static bool IsTargetAirborne(HealthManager fighter)
        {
            if (fighter == null)
                return false;

            PlayMakerFSM[] fsms = fighter.GetComponentsInChildren<PlayMakerFSM>(true);
            foreach (PlayMakerFSM fsm in fsms)
            {
                if (fsm == null || !string.Equals(fsm.FsmName, "Control",
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                string state = GetCurrentState(ReadMember(fsm, "Fsm", "fsm"));
                if (state.IndexOf("air", StringComparison.OrdinalIgnoreCase) >= 0
                    || state.IndexOf("jump", StringComparison.OrdinalIgnoreCase) >= 0
                    || state.IndexOf("fall", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            Rigidbody2D body = fighter.GetComponent<Rigidbody2D>();
            if (body == null)
                body = fighter.GetComponentInChildren<Rigidbody2D>();
            return body != null && Mathf.Abs(body.velocity.y) > 0.35f;
        }

        internal static HealthManager FindExposedFalseKnightHead(HealthManager fighter)
        {
            if (fighter == null)
                return null;

            string fighterPath = GetHierarchyPath(fighter.transform).ToLowerInvariant();
            if (!fighterPath.Contains("false knight") && !fighterPath.Contains("falsey"))
                return null;

            HealthManager[] childHealth = fighter.GetComponentsInChildren<HealthManager>(true);
            foreach (HealthManager child in childHealth)
            {
                if (child == null || child.gameObject.name != "Head"
                    || !child.gameObject.activeInHierarchy || child.isDead || child.hp <= 0)
                    continue;

                PlayMakerFSM[] fsms = child.GetComponentsInChildren<PlayMakerFSM>(true);
                foreach (PlayMakerFSM fsm in fsms)
                {
                    if (fsm == null || !string.Equals(fsm.FsmName, "Health Check",
                        StringComparison.OrdinalIgnoreCase))
                        continue;

                    object fsmData = ReadMember(fsm, "Fsm", "fsm");
                    if (string.Equals(GetCurrentState(fsmData), "State 1",
                        StringComparison.OrdinalIgnoreCase))
                        return child;
                }
            }

            return null;
        }

        private string GetAttackName(DamageHero source, GameObject attackObject)
        {
            string attackName = "";
            if (source != null)
                attackName += GetHierarchyPath(source.transform) + " ";
            if (attackObject != null)
                attackName += GetHierarchyPath(attackObject.transform);
            return attackName.ToLowerInvariant();
        }

        private int GetBalancedAttackDamage(DamageHero source, GameObject attackObject,
            HealthManager damageOwner, HealthManager damageTarget)
        {
            string attackName = GetAttackName(source, attackObject);
            bool falseKnightAttacking = IsFalseKnight(damageOwner);
            int damage;

            if (falseKnightAttacking && attackName.Contains("shockwave"))
            {
                // Roll once when this native DamageEnemies bridge is installed.
                // Keep the game's original collider and contact handling unchanged.
                damage = UnityEngine.Random.Range(1, 3);
            }
            else if (falseKnightAttacking && attackName.Contains("spike"))
            {
                damage = 4;
            }
            else if (falseKnightAttacking
                && (attackName.Contains("armour smash") || attackName.Contains("armor smash")
                    || attackName.Contains("overhead slam")))
            {
                damage = 6;
            }
            else if (attackName.Contains("shockwave") || attackName.Contains("spike"))
            {
                damage = 8;
            }
            else if (attackName.Contains("armour smash") || attackName.Contains("armor smash")
                || attackName.Contains("overhead slam"))
            {
                damage = 6;
            }
            else if (attackName.Contains("sphere") || attackName.Contains("thread")
                || attackName.Contains("silk"))
            {
                damage = 4;
            }
            else
            {
                damage = 2;
            }

            // False Knight's armour reduces incoming damage from every opponent.
            // Apply the multiplier to damage aimed at him, never to his own attacks.
            if (damageTarget != null && damageTarget != damageOwner
                && IsFalseKnight(damageTarget))
                damage *= 3;

            return damage;
        }

        private float GetContactDamageInterval(DamageHero source, GameObject attackObject)
        {
            string attackName = "";
            if (source != null)
                attackName += GetHierarchyPath(source.transform) + " ";
            if (attackObject != null)
                attackName += GetHierarchyPath(attackObject.transform);
            attackName = attackName.ToLowerInvariant();

            if (attackName.Contains("thread") || attackName.Contains("silk"))
                return 0.25f;
            if (attackName.Contains("shockwave") || attackName.Contains("spike"))
                return 0.30f;

            return 0.40f;
        }

        private void InstallRuntimeHitboxScanner(HealthManager attacker, HealthManager target,
            List<string> bridgeDiagnostics)
        {
            RemoveRuntimeHitboxScanner();
            if (attacker == null || target == null)
                return;

            runtimeHitboxScanner = attacker.gameObject.AddComponent<RuntimeHitboxScanner>();
            runtimeHitboxScanner.Configure(attacker, target, bridgeDiagnostics);
        }

        private void RemoveRuntimeHitboxScanner()
        {
            if (runtimeHitboxScanner != null)
            {
                runtimeHitboxScanner.RemoveEventProbes();
                runtimeHitboxScanner.enabled = false;
                UnityEngine.Object.Destroy(runtimeHitboxScanner);
                runtimeHitboxScanner = null;
            }
        }

        private void RemoveDamageBridges()
        {
            foreach (DamageBridgeRecord record in damageBridgeRecords)
            {
                if (record == null)
                    continue;

                if (record.probe != null)
                {
                    if (record.createdProbe)
                    {
                        record.probe.enabled = false;
                        UnityEngine.Object.Destroy(record.probe);
                    }
                    else
                    {
                        record.probe.enabled = record.originalProbeEnabled;
                    }
                }

                if (record.mirror != null)
                {
                    record.mirror.enabled = false;
                    if (record.createdMirror)
                        UnityEngine.Object.Destroy(record.mirror);
                }

                if (record.damageEnemies != null)
                {
                    if (record.createdDamageEnemies)
                    {
                        UnityEngine.Object.Destroy(record.damageEnemies);
                    }
                    else
                    {
                        record.damageEnemies.damageDealt = record.originalDamageAmount;
                        record.damageEnemies.attackType = record.originalAttackType;
                        record.damageEnemies.ignoreInvuln = record.originalIgnoreInvuln;
                        record.damageEnemies.magnitudeMult = record.originalMagnitudeMultiplier;
                        record.damageEnemies.enabled = record.originalDamageEnabled;
                    }
                }
            }

            damageBridgeRecords.Clear();
        }

        private sealed class TargetActionRule
        {
            public readonly string actionType;
            public readonly string fieldName;
            public TargetActionRule(string actionType, string fieldName)
            {
                this.actionType = actionType;
                this.fieldName = fieldName;
            }
        }

        private sealed class BossTargetAdapter
        {
            public readonly string bossName;
            public readonly string[] fsmNames;
            public readonly TargetActionRule[] rules;
            public BossTargetAdapter(string bossName, string[] fsmNames, TargetActionRule[] rules)
            {
                this.bossName = bossName;
                this.fsmNames = fsmNames;
                this.rules = rules;
            }
        }

        private sealed class TargetVariableBinding
        {
            public object variable;
            public GameObject originalTarget;
            public string description;
        }

        private sealed class FighterTargetBindingSet
        {
            public HealthManager fighter;
            public string adapterName;
            public readonly List<TargetVariableBinding> bindings = new List<TargetVariableBinding>();
        }

        private sealed class FightOpponentTargetRecord
        {
            public HealthManager enemy;
            public FighterTargetBindingSet targetBindings;
        }

        private sealed class DamageBridgeRecord
        {
            public DamageHero damageHero;
            public DamageEnemies damageEnemies;
            public DamageBridgeContactProbe probe;
            public DamageHeroEnemyMirror mirror;
            public bool createdMirror;
            public bool createdDamageEnemies;
            public bool createdProbe;
            public bool originalProbeEnabled;
            public bool originalDamageEnabled;
            public int originalDamageAmount;
            public AttackTypes originalAttackType;
            public bool originalIgnoreInvuln;
            public float originalMagnitudeMultiplier;
        }

                private bool ApplyFightTarget()
        {
            if (!fightTestActive || selectedTarget == null || selectedFighterBindings == null) return false;
            HealthManager nearest = GetNearestFightOpponent();
            if (nearest == null) return false;
            fightOpponent = nearest;
            GameObject targetObject = nearest.gameObject;
            HealthManager exposedHead = FindExposedFalseKnightHead(nearest);
            if (exposedHead != null)
                targetObject = GetFalseKnightHeadApproachTarget(selectedTarget, nearest, exposedHead);
            bool allSet = SetTargetBindingSet(selectedFighterBindings, targetObject);
            foreach (FightOpponentTargetRecord record in fightOpponentRecords)
                if (record != null && IsValidEnemy(record.enemy)
                    && !SetTargetBindingSet(record.targetBindings, selectedTarget.gameObject))
                    allSet = false;
            return allSet;
        }

        private GameObject GetFalseKnightHeadApproachTarget(
            HealthManager attacker, HealthManager falseKnight, HealthManager head)
        {
            if (attacker == null || falseKnight == null || head == null)
                return head != null ? head.gameObject : falseKnight.gameObject;

            if (falseKnightHeadApproachTarget == null
                || falseKnightHeadApproachOwner != falseKnight)
            {
                ClearFalseKnightHeadApproachTarget();
                falseKnightHeadApproachTarget =
                    new GameObject("EnemyFighting_FalseKnightHeadApproachTarget");
                falseKnightHeadApproachTarget.transform.SetParent(falseKnight.transform, true);
                falseKnightHeadApproachOwner = falseKnight;
            }

            Collider2D[] colliders = falseKnight.GetComponentsInChildren<Collider2D>(true);
            Bounds bodyBounds = new Bounds(falseKnight.transform.position, new Vector3(2f, 1f, 0.1f));
            bool foundBodyCollider = false;
            foreach (Collider2D collider in colliders)
            {
                if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy)
                    continue;

                HealthManager colliderOwner = collider.GetComponent<HealthManager>();
                if (colliderOwner == null)
                    colliderOwner = collider.GetComponentInParent<HealthManager>();
                if (colliderOwner != falseKnight)
                    continue;

                if (!foundBodyCollider)
                {
                    bodyBounds = collider.bounds;
                    foundBodyCollider = true;
                }
                else
                {
                    bodyBounds.Encapsulate(collider.bounds);
                }
            }

            float side = attacker.transform.position.x >= bodyBounds.center.x ? 1f : -1f;
            float sideOffset = Mathf.Max(0.3f, bodyBounds.size.x * 0.08f);
            float approachX = side > 0f
                ? bodyBounds.max.x + sideOffset
                : bodyBounds.min.x - sideOffset;
            Vector3 approachPosition = new Vector3(
                approachX, head.transform.position.y, falseKnight.transform.position.z);
            falseKnightHeadApproachTarget.transform.position = approachPosition;

            return falseKnightHeadApproachTarget;
        }

        private void ClearFalseKnightHeadApproachTarget()
        {
            if (falseKnightHeadApproachTarget != null)
                UnityEngine.Object.Destroy(falseKnightHeadApproachTarget);

            falseKnightHeadApproachTarget = null;
            falseKnightHeadApproachOwner = null;
        }

        private void CacheCombatEventLog()
        {
            if (runtimeHitboxScanner == null)
                return;

            try
            {
                lastCombatEventLog = runtimeHitboxScanner.GetEventLog();
            }
            catch (Exception ex)
            {
                // Keep the last successful snapshot if a fighter is being destroyed.
                Modding.Logger.Log("[EnemyFighting] Could not snapshot combat log: " + ex.GetType().Name);
            }
        }

        private void StopFightTest()
        {
            CacheCombatEventLog();
            ClearFalseKnightHeadApproachTarget();
            if (fightTestActive)
            {
                GameObject ignored;
                PlayMakerFSM ignoredFsm;
                if (mantisLordGroupMode)
                {
                    foreach (MantisLordTargetRecord member in mantisLordGroupMembers)
                    {
                        if (member == null || !IsValidEnemy(member.enemy)
                            || member.targetVariable == null)
                            continue;
                        SetEnemyTarget(member.enemy, member.originalTarget,
                            ref member.targetVariable, out ignored, out ignoredFsm);
                    }
                }
                else if (selectedTarget != null && fightTargetVariable != null)
                {
                    SetEnemyTarget(selectedTarget, originalFightTarget,
                        ref fightTargetVariable, out ignored, out ignoredFsm);
                }

                if (fightOpponent != null && IsValidEnemy(fightOpponent)
                    && opponentTargetVariable != null)
                    SetEnemyTarget(fightOpponent, originalOpponentFightTarget,
                        ref opponentTargetVariable, out ignored, out ignoredFsm);
            }

            fightTestActive = false;
            RemoveHornetLifesteal();
            RemoveDamageBridges();
            RemoveRuntimeHitboxScanner();
            inspectedSpawnedAttackColliders.Clear();
            bridgedSpawnedAttackColliders.Clear();
            nextSpawnedAttackScan = 0f;
            RestoreFightLayerCollisions();
            fightFsm = null;
            opponentFightFsm = null;
            fightTargetVariable = null;
            opponentTargetVariable = null;
            originalFightTarget = null;
            originalOpponentFightTarget = null;
            mantisLordGroupMode = false;
            mantisLordGroupMembers.Clear();
            noLivingMantisLordSince = 0f;
        }

        private string GetDamageContactStatus()
        {
            int triggerContacts = 0;
            int collisionContacts = 0;
            int boundsOverlaps = 0;
            int bridgeHits = 0;
            string lastContact = "none";
            int lastLayer = -1;

            foreach (DamageBridgeRecord record in damageBridgeRecords)
            {
                if (record == null || record.probe == null)
                    continue;

                triggerContacts += record.probe.targetTriggerContacts;
                collisionContacts += record.probe.targetCollisionContacts;
                boundsOverlaps += record.probe.boundsOverlapFrames;
                bridgeHits += record.probe.contactHits;
                if (!string.IsNullOrEmpty(record.probe.lastContact))
                {
                    lastContact = record.probe.lastContact;
                    lastLayer = record.probe.lastLayer;
                }
            }

            return (fightOpponent != null ? fightOpponent.gameObject.name : "Target") + " contacts — triggers: " + triggerContacts
                + ", collisions: " + collisionContacts
                + ", bounds overlaps: " + boundsOverlaps
                + ", bridge hits: " + bridgeHits
                + " | last: " + lastContact + " (layer " + lastLayer + ")";
        }

        private void DrawFightTestControls()
        {
            GUILayout.Label("Experimental AI target test (GetHero / Knight-variable targeting)");
            GUILayout.Label("Opponent: " +
                (fightOpponent != null && IsValidEnemy(fightOpponent)
                    ? fightOpponent.gameObject.name : "(none)"));
            if (mantisLordGroupMode)
                GUILayout.Label("Group: " + GetLivingMantisLordCount()
                    + " living Mantis Lord(s). All target the opponent; the opponent targets the nearest living Lord.");

            if (mantisLordGroupMode)
            {
                GUILayout.Label("Opponent selection is locked while the group fight is active.");
            }
            else
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("< Target", GUILayout.Width(100f)))
                {
                    if (enemies.Count > 0)
                    {
                        int index = enemies.IndexOf(fightOpponent);
                        for (int step = 1; step <= enemies.Count; step++)
                        {
                            int candidate = (index - step + enemies.Count * 2) % enemies.Count;
                            if (enemies[candidate] != selectedTarget)
                            {
                                fightOpponent = enemies[candidate];
                                break;
                            }
                        }
                    }
                }
                if (GUILayout.Button("Target >", GUILayout.Width(100f)))
                {
                    if (enemies.Count > 0)
                    {
                        int index = enemies.IndexOf(fightOpponent);
                        for (int step = 1; step <= enemies.Count; step++)
                        {
                            int candidate = (index + step + enemies.Count) % enemies.Count;
                            if (enemies[candidate] != selectedTarget)
                            {
                                fightOpponent = enemies[candidate];
                                break;
                            }
                        }
                    }
                }
                GUILayout.EndHorizontal();
            }

            GUILayout.BeginHorizontal();
            if (!fightTestActive)
            {
                if (GUILayout.Button("Start Enemy Target Test"))
                    StartFightTest();

                if (GetMantisLordRoot(selectedTarget) != null
                    || GetMantisLordRoot(fightOpponent) != null)
                {
                    if (GUILayout.Button("Start Mantis Lords Group Test"))
                        StartMantisLordGroupTest();
                    GUILayout.Label("Select one Mantis Lord and one other enemy in either order. Group mode makes all detected Mantis Lords target the opponent.");
                }
            }
            else if (GUILayout.Button("Stop Test"))
            {
                StopFightTest();
                fightStatus = "Test stopped; original target restored.";
            }
            GUILayout.EndHorizontal();

            GUILayout.Label(fightStatus);
            if (fightTestActive)
            {
                GUILayout.Label(GetDamageContactStatus());
                GUILayout.Label(runtimeHitboxScanner != null ? runtimeHitboxScanner.GetStatus() : "Runtime hitbox scanner unavailable.");
            }

            if (runtimeHitboxScanner != null || !string.IsNullOrEmpty(lastCombatEventLog))
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Copy Combat Event Log"))
                {
                    GUIUtility.systemCopyBuffer = runtimeHitboxScanner != null
                        ? runtimeHitboxScanner.GetEventLog() : lastCombatEventLog;
                    fightStatus = "Copied combat event log to clipboard.";
                }
                if (GUILayout.Button("Clear Event Log"))
                {
                    if (runtimeHitboxScanner != null)
                        runtimeHitboxScanner.ClearEventLog();
                    lastCombatEventLog = "";
                    fightStatus = "Combat event log cleared.";
                }
                GUILayout.EndHorizontal();
                GUILayout.Label(runtimeHitboxScanner != null
                    ? runtimeHitboxScanner.GetRecentEvent()
                    : "Previous fight log is saved and ready to copy.");
            }
            GUILayout.Label("Select an enemy first, then choose a different enemy as opponent. Some enemies use unsupported targeting systems.");
        }

        private void DrawInspector()
        {
            if (selectedTarget == null || !IsValidEnemy(selectedTarget))
            {
                GUILayout.Label("Select an enemy above to inspect its FSMs.");
                return;
            }

            PlayMakerFSM[] fsms = selectedTarget.GetComponentsInChildren<PlayMakerFSM>(true);
            if (fsms.Length == 0)
            {
                GUILayout.Label("(No PlayMaker FSMs attached)");
                return;
            }

            selectedFsmIndex = Mathf.Clamp(selectedFsmIndex, 0, fsms.Length - 1);
            PlayMakerFSM selectedFsm = fsms[selectedFsmIndex];

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("< FSM", GUILayout.Width(75f)))
            {
                selectedFsmIndex = (selectedFsmIndex - 1 + fsms.Length) % fsms.Length;
                selectedStateIndex = 0;
            }
            GUILayout.Label((selectedFsmIndex + 1) + "/" + fsms.Length + ": " + selectedFsm.FsmName);
            if (GUILayout.Button("FSM >", GUILayout.Width(75f)))
            {
                selectedFsmIndex = (selectedFsmIndex + 1) % fsms.Length;
                selectedStateIndex = 0;
            }
            GUILayout.EndHorizontal();

            object fsmData = ReadMember(selectedFsm, "Fsm", "fsm");
            if (fsmData == null)
            {
                GUILayout.Label("Could not read FSM data.");
                return;
            }

            string currentState = GetCurrentState(fsmData);
            GUILayout.Label("Current state: " + currentState);

            List<object> states = ToObjectList(ReadMember(fsmData, "States", "FsmStates", "states"));
            if (states.Count == 0)
            {
                GUILayout.Label("No states could be read.");
                return;
            }

            GUILayout.Label("Search state names and action types:");
            searchText = GUILayout.TextField(searchText ?? "", GUILayout.Height(25f));

            List<int> matchingStateIndexes = new List<int>();
            List<string> matchDescriptions = new List<string>();
            for (int i = 0; i < states.Count; i++)
            {
                string matchingActions;
                if (StateMatches(states[i], searchText.Trim(), out matchingActions))
                {
                    matchingStateIndexes.Add(i);
                    matchDescriptions.Add(ReadName(states[i]) + matchingActions);
                }
            }

            if (!string.IsNullOrEmpty(searchText.Trim()))
            {
                GUILayout.Label("Matches: " + matchingStateIndexes.Count);
                resultScrollPosition = GUILayout.BeginScrollView(resultScrollPosition, GUILayout.Height(125f));
                for (int i = 0; i < matchingStateIndexes.Count; i++)
                {
                    int stateIndex = matchingStateIndexes[i];
                    string label = matchDescriptions[i];
                    if (stateIndex == selectedStateIndex)
                        label = "> " + label;

                    if (GUILayout.Button(label))
                        selectedStateIndex = stateIndex;
                }
                GUILayout.EndScrollView();
            }

            selectedStateIndex = Mathf.Clamp(selectedStateIndex, 0, states.Count - 1);
            object selectedState = states[selectedStateIndex];
            string selectedStateName = ReadName(selectedState);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("< State", GUILayout.Width(75f)))
                selectedStateIndex = (selectedStateIndex - 1 + states.Count) % states.Count;
            GUILayout.Label((selectedStateIndex + 1) + "/" + states.Count + ": " + selectedStateName);
            if (GUILayout.Button("State >", GUILayout.Width(75f)))
                selectedStateIndex = (selectedStateIndex + 1) % states.Count;
            GUILayout.EndHorizontal();

            if (selectedStateName == currentState)
                GUILayout.Label("This is the CURRENT state.");

            GUILayout.Label("Actions in " + selectedStateName + ":");
            List<object> actions = ToObjectList(ReadMember(selectedState, "Actions", "actions"));
            actionScrollPosition = GUILayout.BeginScrollView(actionScrollPosition, GUILayout.Height(145f));
            if (actions.Count == 0)
                GUILayout.Label("(No actions found)");
            else
                foreach (object action in actions)
                    GUILayout.Label("- " + action.GetType().Name);
            GUILayout.EndScrollView();
        }

        private void OnGUI()
        {
            if (!visible)
            {
                if (GUI.Button(new Rect(12f, 12f, 120f, 28f), "Enemy Debug"))
                    visible = true;
                return;
            }

            GUILayout.BeginArea(new Rect(12f, 12f, 460f, 700f), GUI.skin.box);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Enemy Fighting - AI diagnostics");
            if (GUILayout.Button("Hide", GUILayout.Width(55f)))
                visible = false;
            GUILayout.EndHorizontal();

            GUILayout.Label("Detected live enemies: " + enemies.Count);
            GUILayout.Label("Selected: " +
                (selectedTarget != null ? selectedTarget.gameObject.name : "(none)"));

            enemyScrollPosition = GUILayout.BeginScrollView(enemyScrollPosition, GUILayout.Height(125f));
            foreach (HealthManager enemy in enemies)
            {
                if (!IsValidEnemy(enemy))
                    continue;

                string label = enemy.gameObject.name + " [" + DistanceFromKnight(enemy).ToString("0.0") + "]";
                if (enemy == selectedTarget)
                    label = "> " + label;

                if (GUILayout.Button(label))
                {
                    if (selectedTarget != enemy)
                    {
                        selectedTarget = enemy;
                        selectedFsmIndex = 0;
                        selectedStateIndex = 0;
                        searchText = "";
                    }
                }
            }
            GUILayout.EndScrollView();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Copy ALL FSMs"))
            {
                if (selectedTarget != null && IsValidEnemy(selectedTarget))
                {
                    PlayMakerFSM[] exportFsms = selectedTarget.GetComponentsInChildren<PlayMakerFSM>(true);
                    bool[] exportAll = new bool[exportFsms.Length];
                    for (int i = 0; i < exportAll.Length; i++)
                        exportAll[i] = true;
                    CopySelectedEnemyFsmData(exportAll);
                }
            }
            if (GUILayout.Button("Choose FSMs to Copy"))
            {
                showFsmExportPicker = true;
                exportSelectionTarget = selectedTarget;
                PlayMakerFSM[] exportFsms = selectedTarget != null
                    ? selectedTarget.GetComponentsInChildren<PlayMakerFSM>(true)
                    : new PlayMakerFSM[0];
                fsmExportSelection = new bool[exportFsms.Length];
            }
            GUILayout.EndHorizontal();

            DrawExportPicker();

            DrawFightTestControls();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(wallPlacementMode ? "Stop Placing Walls" : "Place Arena Wall"))
            {
                wallPlacementMode = !wallPlacementMode;
                wallDragging = false;
                if (!wallPlacementMode && wallPreview != null)
                {
                    UnityEngine.Object.Destroy(wallPreview);
                    wallPreview = null;
                }
            }
            if (GUILayout.Button("Clear Walls (" + arenaWalls.Count + ")"))
                ClearArenaWalls();
            GUILayout.EndHorizontal();
            if (wallPlacementMode)
                GUILayout.Label("Wall placement ON: click and drag in the game view to draw a solid wall. Repeat to build an arena.");
            else
                GUILayout.Label("Temporary arena walls: " + arenaWalls.Count);

            GUILayout.Label("FSM inspector:");
            DrawInspector();

            if (GUILayout.Button("Clear selected target"))
            {
                selectedTarget = null;
                selectedFsmIndex = 0;
                selectedStateIndex = 0;
                searchText = "";
            }

            GUILayout.EndArea();
        }
    }


    internal sealed class RuntimeHitboxScanner : MonoBehaviour
    {
        private HealthManager attacker;
        private HealthManager target;
        private int scans, activeColliderCount, totalColliderCount, activeDamageHeroCount;
        private int activeAttackColliderCount, overlappingPairs, overlapFrames, previousTargetHp;
        private int previousAttackerHp, targetHpAtStart, attackerHpAtStart;
        private string lastOverlap = "none", activeColliderSummary = "none", closestPair = "none";
        private float closestDistance = float.MaxValue;
        private readonly List<string> events = new List<string>();
        private readonly List<string> bridgeDiagnostics = new List<string>();
        private readonly Dictionary<int, bool> colliderStates = new Dictionary<int, bool>();
        private readonly Dictionary<int, int> damageValues = new Dictionary<int, int>();
        private readonly List<CombatEventProbe> eventProbes = new List<CombatEventProbe>();
        private readonly HashSet<string> physicsContactKeys = new HashSet<string>();
        private const int MaxEvents = 200;

        public void Configure(HealthManager source, HealthManager intendedTarget,
            List<string> installationDiagnostics)
        {
            attacker = source;
            target = intendedTarget;
            scans = activeColliderCount = totalColliderCount = activeDamageHeroCount = 0;
            activeAttackColliderCount = overlappingPairs = overlapFrames = 0;
            lastOverlap = "none";
            activeColliderSummary = "none";
            closestPair = "none";
            closestDistance = float.MaxValue;
            events.Clear();
            bridgeDiagnostics.Clear();
            colliderStates.Clear();
            damageValues.Clear();
            eventProbes.Clear();
            physicsContactKeys.Clear();
            if (installationDiagnostics != null)
                bridgeDiagnostics.AddRange(installationDiagnostics);
            previousTargetHp = target != null ? target.hp : 0;
            previousAttackerHp = attacker != null ? attacker.hp : 0;
            targetHpAtStart = previousTargetHp;
            attackerHpAtStart = previousAttackerHp;
            InstallEventProbes();
            BuildComponentInventory();
            RecordEvent("TEST STARTED. Attacker=" + NameOf(attacker)
                + " HP=" + attackerHpAtStart + ", target=" + NameOf(target)
                + " HP=" + targetHpAtStart);
            RecordEvent("PHYSICS LAYER MATRIX: " + DescribeLayerPair(22, 11)
                + " | " + DescribeLayerPair(22, 22));
            enabled = true;
        }

        private static string NameOf(HealthManager health)
        {
            return health != null ? health.gameObject.name : "(missing)";
        }

        private static HealthManager FindHealthManager(GameObject obj)
        {
            if (obj == null) return null;
            HealthManager health = obj.GetComponent<HealthManager>();
            return health != null ? health : obj.GetComponentInParent<HealthManager>();
        }

        private static bool IsAttackCollider(Collider2D collider)
        {
            if (collider == null) return false;
            if (collider.GetComponent<DamageHero>() != null
                || collider.GetComponent<DamageEnemies>() != null)
                return true;

            string colliderName = collider.gameObject.name;
            return colliderName.IndexOf("Hit", StringComparison.OrdinalIgnoreCase) >= 0
                || colliderName.IndexOf("Sphere Ball", StringComparison.OrdinalIgnoreCase) >= 0
                || colliderName.IndexOf("Needle", StringComparison.OrdinalIgnoreCase) >= 0
                || colliderName.IndexOf("Shockwave", StringComparison.OrdinalIgnoreCase) >= 0
                || colliderName.IndexOf("Spurt", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string DescribeLayerPair(int layerA, int layerB)
        {
            try
            {
                bool ignored = Physics2D.GetIgnoreLayerCollision(layerA, layerB);
                return "L" + layerA + "<->L" + layerB
                    + " ignored=" + ignored + ", collisionEnabled=" + !ignored;
            }
            catch (Exception ex)
            {
                return "L" + layerA + "<->L" + layerB
                    + " unavailable: " + ex.GetType().Name;
            }
        }

        private void BuildComponentInventory()
        {
            if (attacker == null) return;

            DamageHero[] heroSources = attacker.GetComponentsInChildren<DamageHero>(true);
            RecordEvent("COMPONENT INVENTORY: DamageHero count=" + heroSources.Length);
            foreach (DamageHero heroDamage in heroSources)
            {
                if (heroDamage == null) continue;
                Collider2D ownCollider = heroDamage.GetComponent<Collider2D>();
                Collider2D parentCollider = heroDamage.GetComponentInParent<Collider2D>();
                Collider2D[] childColliders = heroDamage.GetComponentsInChildren<Collider2D>(true);
                DamageEnemies sameObjectDamage = heroDamage.GetComponent<DamageEnemies>();
                RecordEvent("DAMAGEHERO INVENTORY: "
                    + EnemyDebugOverlay.GetHierarchyPath(heroDamage.transform)
                    + " | enabled=" + heroDamage.enabled
                    + " | active=" + heroDamage.gameObject.activeInHierarchy
                    + " | damageDealt=" + heroDamage.damageDealt
                    + " | ownCollider=" + (ownCollider != null
                        ? ownCollider.GetType().Name + "/L" + ownCollider.gameObject.layer
                        : "none")
                    + " | parentCollider=" + (parentCollider != null
                        ? EnemyDebugOverlay.GetHierarchyPath(parentCollider.transform) : "none")
                    + " | subtreeColliders=" + childColliders.Length
                    + " | sameObjectDamageEnemies=" + (sameObjectDamage != null
                        ? ("enabled=" + sameObjectDamage.enabled + ", damage=" + sameObjectDamage.damageDealt)
                        : "none"));
            }

            DamageEnemies[] enemyDamageSources = attacker.GetComponentsInChildren<DamageEnemies>(true);
            RecordEvent("COMPONENT INVENTORY: DamageEnemies count=" + enemyDamageSources.Length);
            foreach (DamageEnemies enemyDamage in enemyDamageSources)
            {
                if (enemyDamage == null) continue;
                RecordEvent("DAMAGEENEMIES INVENTORY: "
                    + EnemyDebugOverlay.GetHierarchyPath(enemyDamage.transform)
                    + " | enabled=" + enemyDamage.enabled
                    + " | active=" + enemyDamage.gameObject.activeInHierarchy
                    + " | damageDealt=" + enemyDamage.damageDealt
                    + " | attackType=" + enemyDamage.attackType
                    + " | ignoreInvuln=" + enemyDamage.ignoreInvuln
                    + " | colliderOnSameObject=" + (enemyDamage.GetComponent<Collider2D>() != null));
            }

            Collider2D[] colliders = attacker.GetComponentsInChildren<Collider2D>(true);
            int listed = 0;
            foreach (Collider2D collider in colliders)
            {
                if (collider == null || !IsAttackCollider(collider)) continue;
                RecordEvent("ATTACK COLLIDER INVENTORY: "
                    + EnemyDebugOverlay.GetHierarchyPath(collider.transform)
                    + " | " + DescribeCollider(collider)
                    + " | direct DamageHero=" + (collider.GetComponent<DamageHero>() != null)
                    + " | direct DamageEnemies=" + (collider.GetComponent<DamageEnemies>() != null));
                listed++;
            }
            RecordEvent("ATTACK COLLIDER INVENTORY END: listed=" + listed
                + ", all source colliders=" + colliders.Length);
        }

        private void InstallEventProbes()
        {
            if (attacker == null) return;
            foreach (Collider2D collider in attacker.GetComponentsInChildren<Collider2D>(true))
            {
                if (collider == null) continue;
                CombatEventProbe probe = collider.GetComponent<CombatEventProbe>();
                if (probe == null) probe = collider.gameObject.AddComponent<CombatEventProbe>();
                probe.Configure(this, collider);
                if (!eventProbes.Contains(probe)) eventProbes.Add(probe);
            }
        }

        public void WatchFighter(HealthManager fighter)
        {
            if (fighter == null)
                return;

            foreach (Collider2D collider in fighter.GetComponentsInChildren<Collider2D>(true))
                if (collider != null)
                    WatchExternalCollider(collider);
        }

        public void WatchExternalCollider(Collider2D collider)
        {
            if (collider == null)
                return;

            CombatEventProbe probe = collider.GetComponent<CombatEventProbe>();
            if (probe == null)
                probe = collider.gameObject.AddComponent<CombatEventProbe>();
            probe.Configure(this, collider);
            if (!eventProbes.Contains(probe))
                eventProbes.Add(probe);
        }

        public void RecordSpawnedAttackInspection(Collider2D collider, DamageHero damageHero,
            float distanceToNearestFighter, bool nearestIsSelected, HealthManager intendedTarget)
        {
            if (collider == null)
                return;

            Component[] components = collider.GetComponents<Component>();
            List<string> componentNames = new List<string>();
            foreach (Component component in components)
                if (component != null)
                    componentNames.Add(component.GetType().Name);

            DamageHero parentDamageHero = collider.GetComponentInParent<DamageHero>();
            DamageHero childDamageHero = collider.GetComponentInChildren<DamageHero>(true);
            RecordEvent("SPAWNED ATTACK INSPECTED: "
                + EnemyDebugOverlay.GetHierarchyPath(collider.transform)
                + " | " + DescribeCollider(collider)
                + " | components=" + string.Join(", ", componentNames.ToArray())
                + " | DamageHero direct=" + (collider.GetComponent<DamageHero>() != null)
                + " parent=" + (parentDamageHero != null
                    ? EnemyDebugOverlay.GetHierarchyPath(parentDamageHero.transform) : "none")
                + " child=" + (childDamageHero != null
                    ? EnemyDebugOverlay.GetHierarchyPath(childDamageHero.transform) : "none")
                + " | nearest fighter=" + (nearestIsSelected ? "selected attacker" : "opponent")
                + " | mapped target=" + NameOf(intendedTarget)
                + " | nearest distance=" + distanceToNearestFighter.ToString("0.00"));
            WatchExternalCollider(collider);
        }

        public void RecordDynamicBridge(string message)
        {
            if (string.IsNullOrEmpty(message))
                return;

            if (!bridgeDiagnostics.Contains(message))
                bridgeDiagnostics.Add(message);
            RecordEvent(message);
        }

        public void RecordDamageBridgeHit(string sourcePath, HealthManager hitTarget,
            int damageAmount, int hpBefore, int hpAfter, int contactHitNumber)
        {
            string message = "CONTACT HIT: " + sourcePath
                + " -> " + NameOf(hitTarget)
                + " | damage=" + damageAmount
                + " | HP=" + hpBefore + " -> " + hpAfter
                + " | collider contact hit count=" + contactHitNumber;
            if (!bridgeDiagnostics.Contains(message))
                bridgeDiagnostics.Add(message);
            RecordEvent(message);
        }

        public void RemoveEventProbes()
        {
            foreach (CombatEventProbe probe in eventProbes)
                if (probe != null) { probe.enabled = false; UnityEngine.Object.Destroy(probe); }
            eventProbes.Clear();
        }

        public string GetStateSummary()
        {
            return "attacker{" + GetFsmStateSummary(attacker)
                + "} target{" + GetFsmStateSummary(target) + "}";
        }

        private string GetFsmStateSummary(HealthManager enemy)
        {
            if (enemy == null) return "missing";
            List<string> states = new List<string>();
            foreach (PlayMakerFSM fsm in enemy.GetComponentsInChildren<PlayMakerFSM>(true))
            {
                if (fsm == null || !fsm.gameObject.activeInHierarchy) continue;
                object data = EnemyDebugOverlay.ReadMember(fsm, "Fsm", "fsm");
                string state = EnemyDebugOverlay.GetCurrentState(data);
                if (!string.IsNullOrEmpty(state) && state != "(not exposed)")
                    states.Add(fsm.FsmName + "=" + state);
                if (states.Count >= 8) break;
            }
            return states.Count > 0 ? string.Join(" | ", states.ToArray()) : "FSM state unavailable";
        }

        public void RecordPhysicsEvent(string eventName, Collider2D self, Collider2D other)
        {
            if (self == null || other == null) return;
            HealthManager otherHealth = FindHealthManager(other.gameObject);
            bool targetMatch = target != null && otherHealth == target;
            bool attackSource = IsAttackCollider(self);
            if (!targetMatch && !attackSource) return;

            string key = eventName + ":" + self.GetInstanceID() + ":" + other.GetInstanceID();
            if (!physicsContactKeys.Add(key)) return;

            RecordEvent("PHYSICS " + eventName + ": SELF="
                + EnemyDebugOverlay.GetHierarchyPath(self.transform) + " " + DescribeCollider(self)
                + " -> OTHER=" + EnemyDebugOverlay.GetHierarchyPath(other.transform) + " "
                + DescribeCollider(other) + " | targetHealthMatch=" + targetMatch);
        }

        private static string DescribeCollider(Collider2D collider)
        {
            if (collider == null) return "(missing collider)";
            Bounds bounds = collider.bounds;
            Rigidbody2D body = collider.attachedRigidbody;
            string bodyInfo = body == null ? "Rigidbody2D=none"
                : "Rigidbody2D=" + body.bodyType + ", simulated=" + body.simulated
                    + ", object=" + body.gameObject.name;
            return collider.gameObject.name + " [" + collider.GetType().Name
                + ", layer=" + collider.gameObject.layer
                + ", enabled=" + collider.enabled
                + ", active=" + collider.gameObject.activeInHierarchy
                + ", trigger=" + collider.isTrigger
                + ", pos=" + collider.transform.position.ToString("F2")
                + ", boundsCenter=" + bounds.center.ToString("F2")
                + ", boundsSize=" + bounds.size.ToString("F2")
                + ", " + bodyInfo + "]";
        }

        private void RecordAttackSnapshot(Collider2D source)
        {
            if (source == null) return;
            RecordEvent("ATTACK COLLIDER ACTIVATED: "
                + EnemyDebugOverlay.GetHierarchyPath(source.transform)
                + " | " + DescribeCollider(source));
            if (target == null) return;

            Collider2D[] targetParts = target.GetComponentsInChildren<Collider2D>(true);
            int shown = 0;
            foreach (Collider2D part in targetParts)
            {
                if (part == null || shown >= 12) continue;
                RecordEvent("TARGET COLLIDER AT ATTACK: "
                    + EnemyDebugOverlay.GetHierarchyPath(part.transform)
                    + " | " + DescribeCollider(part)
                    + " | " + DescribeLayerPair(source.gameObject.layer, part.gameObject.layer));
                shown++;
            }
            if (shown == 0)
                RecordEvent("TARGET COLLIDER SNAPSHOT: no Collider2D components found");
        }

        private void RecordEvent(string message)
        {
            events.Add("[" + Time.time.ToString("0.000") + "s] " + message + " | state: " + GetStateSummary());
            if (events.Count > MaxEvents) events.RemoveAt(0);
        }

        private void Update()
        {
            if (attacker == null || target == null) return;
            scans++;
            Collider2D[] sources = attacker.GetComponentsInChildren<Collider2D>(true);
            Collider2D[] targets = target.GetComponentsInChildren<Collider2D>(true);
            totalColliderCount = sources.Length;
            activeColliderCount = activeDamageHeroCount = activeAttackColliderCount = overlappingPairs = 0;
            closestDistance = float.MaxValue;
            lastOverlap = "none";
            List<string> activeNames = new List<string>();

            foreach (Collider2D source in sources)
            {
                if (source == null) continue;
                bool active = source.enabled && source.gameObject.activeInHierarchy;
                int id = source.GetInstanceID();
                bool oldActive;
                if (colliderStates.TryGetValue(id, out oldActive) && oldActive != active)
                {
                    RecordEvent("COLLIDER " + (active ? "ENABLED: " : "DISABLED: ")
                        + EnemyDebugOverlay.GetHierarchyPath(source.transform)
                        + " | " + DescribeCollider(source));
                    if (active && IsAttackCollider(source))
                        RecordAttackSnapshot(source);
                }
                colliderStates[id] = active;
                if (!active) continue;

                activeColliderCount++;
                bool isAttack = IsAttackCollider(source);
                if (isAttack) activeAttackColliderCount++;

                DamageHero dh = source.GetComponent<DamageHero>();
                if (dh != null)
                {
                    activeDamageHeroCount++;
                    int amount = dh.damageDealt, previous;
                    if (damageValues.TryGetValue(id, out previous) && previous != amount)
                        RecordEvent("DAMAGE VALUE CHANGED: "
                            + EnemyDebugOverlay.GetHierarchyPath(source.transform)
                            + " " + previous + " -> " + amount);
                    else if (!damageValues.ContainsKey(id))
                        RecordEvent("DAMAGE SOURCE FOUND: "
                            + EnemyDebugOverlay.GetHierarchyPath(source.transform)
                            + " damage=" + amount);
                    damageValues[id] = amount;
                }

                if (activeNames.Count < 10)
                    activeNames.Add(source.name + " [L" + source.gameObject.layer
                        + (source.isTrigger ? ", trigger]" : ", solid]")
                        + (isAttack ? " {ATTACK}" : ""));

                // Detection ranges are deliberately excluded from attack overlap calculations.
                if (!isAttack) continue;
                Bounds sourceBounds = source.bounds;
                foreach (Collider2D other in targets)
                {
                    if (other == null || !other.enabled || !other.gameObject.activeInHierarchy) continue;
                    Bounds targetBounds = other.bounds;
                    float dx = Mathf.Max(0f, Mathf.Abs(sourceBounds.center.x - targetBounds.center.x)
                        - sourceBounds.extents.x - targetBounds.extents.x);
                    float dy = Mathf.Max(0f, Mathf.Abs(sourceBounds.center.y - targetBounds.center.y)
                        - sourceBounds.extents.y - targetBounds.extents.y);
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestPair = source.name + " -> " + other.name
                            + " (AABB gap " + distance.ToString("0.00") + " units)";
                    }
                    if (sourceBounds.Intersects(targetBounds))
                    {
                        overlappingPairs++;
                        lastOverlap = source.name + " -> " + other.name;
                    }
                }
            }

            if (overlappingPairs > 0 && overlapFrames == 0)
                RecordEvent("ATTACK COLLIDER AABB OVERLAP: " + lastOverlap);
            if (overlappingPairs > 0) overlapFrames++;
            activeColliderSummary = activeNames.Count > 0
                ? string.Join(", ", activeNames.ToArray()) : "none";

            if (target.hp != previousTargetHp)
            {
                RecordEvent("TARGET HP CHANGED: " + previousTargetHp + " -> " + target.hp);
                previousTargetHp = target.hp;
            }

            if (attacker.hp != previousAttackerHp)
            {
                RecordEvent("ATTACKER HP CHANGED: " + previousAttackerHp + " -> " + attacker.hp);
                previousAttackerHp = attacker.hp;
            }
        }

        public string GetStatus()
        {
            string gap = closestDistance == float.MaxValue ? "n/a" : closestDistance.ToString("0.00");
            return "HITBOX SCAN — active colliders: " + activeColliderCount + "/" + totalColliderCount
                + " | active attack colliders: " + activeAttackColliderCount
                + " | direct DamageHero colliders: " + activeDamageHeroCount
                + " | attack AABB overlaps: " + overlappingPairs
                + " | overlap scans: " + overlapFrames
                + " | closest attack AABB gap: " + gap
                + " | closest attack pair: " + closestPair
                + " | active: " + activeColliderSummary;
        }

        public string GetRecentEvent()
        {
            return events.Count > 0 ? "Latest event: " + events[events.Count - 1] : "No events recorded.";
        }

        public string GetEventLog()
        {
            System.Text.StringBuilder output = new System.Text.StringBuilder();
            output.AppendLine("Enemy Fighting combat event log");
            output.AppendLine("Attacker: " + NameOf(attacker) + " | Target: " + NameOf(target));
            output.AppendLine("Scans: " + scans
                + " | Attacker HP: " + attackerHpAtStart + " -> " + (attacker != null ? attacker.hp.ToString() : "missing")
                + " | Target HP: " + targetHpAtStart + " -> " + (target != null ? target.hp.ToString() : "missing"));
            output.AppendLine("FINAL ATTACK COLLIDER SUMMARY: " + GetStatus());
            output.AppendLine("PHYSICS LAYER MATRIX:");
            output.AppendLine("  " + DescribeLayerPair(22, 11));
            output.AppendLine("  " + DescribeLayerPair(22, 22));
            output.AppendLine("DAMAGE BRIDGE INSTALLATION:");
            if (bridgeDiagnostics.Count == 0)
                output.AppendLine("  (no installation diagnostics)");
            foreach (string line in bridgeDiagnostics)
                output.AppendLine("  " + line);

            if (attacker != null)
            {
                output.AppendLine("ATTACK COLLIDERS AT COPY TIME:");
                Collider2D[] sourceParts = attacker.GetComponentsInChildren<Collider2D>(true);
                int shownSources = 0;
                foreach (Collider2D part in sourceParts)
                {
                    if (part == null || !IsAttackCollider(part)) continue;
                    output.AppendLine("  " + EnemyDebugOverlay.GetHierarchyPath(part.transform)
                        + " | " + DescribeCollider(part)
                        + " | direct DamageHero=" + (part.GetComponent<DamageHero>() != null)
                        + " | direct DamageEnemies=" + (part.GetComponent<DamageEnemies>() != null));
                    shownSources++;
                }
                output.AppendLine("  Attack collider count=" + shownSources
                    + " / all source colliders=" + sourceParts.Length);
            }

            if (target != null)
            {
                Collider2D[] targetParts = target.GetComponentsInChildren<Collider2D>(true);
                output.AppendLine("TARGET COLLIDERS AT COPY TIME:");
                foreach (Collider2D part in targetParts)
                    if (part != null)
                        output.AppendLine("  " + EnemyDebugOverlay.GetHierarchyPath(part.transform)
                            + " | " + DescribeCollider(part));
            }

            output.AppendLine("EVENTS: " + events.Count);
            foreach (string line in events) output.AppendLine(line);
            return output.ToString();
        }

        public void ClearEventLog()
        {
            events.Clear();
            physicsContactKeys.Clear();
            RecordEvent("EVENT LOG CLEARED");
        }
    }

    internal sealed class CombatEventProbe : MonoBehaviour
    {
        private RuntimeHitboxScanner scanner;
        private Collider2D ownCollider;

        public void Configure(RuntimeHitboxScanner owner, Collider2D attachedCollider)
        {
            scanner = owner;
            ownCollider = attachedCollider;
            enabled = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (scanner != null) scanner.RecordPhysicsEvent("TRIGGER ENTER", ownCollider, other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (scanner != null) scanner.RecordPhysicsEvent("TRIGGER STAY", ownCollider, other);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (scanner != null && collision != null)
                scanner.RecordPhysicsEvent("COLLISION ENTER", ownCollider, collision.collider);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (scanner != null && collision != null)
                scanner.RecordPhysicsEvent("COLLISION STAY", ownCollider, collision.collider);
        }
    }

    [DefaultExecutionOrder(-1000)]
    internal sealed class DamageHeroEnemyMirror : MonoBehaviour
    {
        private DamageEnemies damageBridge;
        private HealthManager damageTarget;
        private int balancedDamage = 1;
        private bool groundShockwaveOnly;

        public void Configure(DamageEnemies bridge, int damageAmount,
            HealthManager intendedTarget, HealthManager damageOwner)
        {
            damageBridge = bridge;
            damageTarget = intendedTarget;
            balancedDamage = Mathf.Max(1, damageAmount);

            string attackPath = EnemyDebugOverlay.GetHierarchyPath(transform).ToLowerInvariant();
            groundShockwaveOnly = EnemyDebugOverlay.IsFalseKnight(damageOwner)
                && EnemyDebugOverlay.IsHornet(intendedTarget)
                && attackPath.Contains("shockwave wave");

            enabled = true;
            SyncDamage();
        }

        private void Update()
        {
            SyncDamage();
        }

        private void FixedUpdate()
        {
            SyncDamage();
        }

        private void SyncDamage()
        {
            if (damageBridge == null)
                return;

            // False Knight's separate Head health manager is vulnerable while the
            // boss is down. Keep the boosted damage only for that window.
            bool headExposed = EnemyDebugOverlay.FindExposedFalseKnightHead(damageTarget) != null;
            int damage = headExposed ? Mathf.Max(balancedDamage, 24) : balancedDamage;

            // The shockwave's existing collider remains untouched. Its damage is
            // suppressed while Hornet is airborne, then restored on landing.
            if (groundShockwaveOnly && EnemyDebugOverlay.IsTargetAirborne(damageTarget))
                damage = 0;

            damageBridge.damageDealt = damage;
        }
    }

    internal sealed class HornetLifestealTracker : MonoBehaviour
    {
        private HealthManager attacker;
        private HealthManager targetRoot;
        private HealthManager targetHead;
        private int previousBodyHp;
        private int previousHeadHp;
        private int maximumAttackerHp;
        private float fractionalHealing;

        public void Configure(HealthManager hornet, HealthManager target)
        {
            attacker = hornet;
            targetRoot = target;
            maximumAttackerHp = hornet != null ? Mathf.Max(1, hornet.hp) : 1;
            targetHead = FindHeadHealthManager();
            previousBodyHp = targetRoot != null ? targetRoot.hp : 0;
            previousHeadHp = targetHead != null ? targetHead.hp : 0;
            fractionalHealing = 0f;
            enabled = true;
        }

        private HealthManager FindHeadHealthManager()
        {
            if (targetRoot == null || !EnemyDebugOverlay.IsFalseKnight(targetRoot))
                return null;

            HealthManager[] children = targetRoot.GetComponentsInChildren<HealthManager>(true);
            foreach (HealthManager child in children)
                if (child != null && child != targetRoot
                    && string.Equals(child.gameObject.name, "Head", StringComparison.OrdinalIgnoreCase))
                    return child;

            return null;
        }

        private void Update()
        {
            if (attacker == null || targetRoot == null || attacker.isDead)
                return;

            int bodyDamage = previousBodyHp - targetRoot.hp;
            previousBodyHp = targetRoot.hp;

            HealthManager currentHead = FindHeadHealthManager();
            if (currentHead != targetHead)
            {
                targetHead = currentHead;
                previousHeadHp = targetHead != null ? targetHead.hp : 0;
            }

            int headDamage = 0;
            if (targetHead != null)
            {
                headDamage = previousHeadHp - targetHead.hp;
                previousHeadHp = targetHead.hp;
            }

            int damageActuallyTaken = Mathf.Max(0, bodyDamage) + Mathf.Max(0, headDamage);
            if (damageActuallyTaken <= 0)
                return;

            if (attacker.hp >= maximumAttackerHp)
            {
                fractionalHealing = 0f;
                return;
            }

            fractionalHealing += damageActuallyTaken * 0.30f;
            int healingAvailable = Mathf.FloorToInt(fractionalHealing);
            if (healingAvailable <= 0)
                return;

            fractionalHealing -= healingAvailable;
            int healingApplied = Mathf.Min(healingAvailable, maximumAttackerHp - attacker.hp);
            attacker.hp = Mathf.Min(maximumAttackerHp, attacker.hp + healingApplied);
            if (healingApplied < healingAvailable)
                fractionalHealing = 0f;
        }
    }

    internal sealed class DamageBridgeContactProbe : MonoBehaviour
    {
        private HealthManager target;
        private DamageHero damageSource;
        private DamageEnemies damageSettings;
        private Collider2D sourceCollider;
        private Collider2D[] targetColliders = new Collider2D[0];
        private RuntimeHitboxScanner scanner;
        private List<string> diagnostics;
        private float repeatHitInterval = 0.4f;
        private float nextContactHitTime;
        private float nextTargetRefresh;
        private bool groundWaveOnly;
        private float lastGroundFootGap;
        private bool wasOverlappingTarget;
        private int balancedDamage = 1;

        public int targetTriggerContacts { get; private set; }
        public int targetCollisionContacts { get; private set; }
        public int boundsOverlapFrames { get; private set; }
        public int contactHits { get; private set; }
        public string lastContact { get; private set; }
        public int lastLayer { get; private set; }

        public void Configure(HealthManager intendedTarget, DamageHero source,
            DamageEnemies bridgeSettings, int damageAmount, List<string> diagnosticLog,
            float damageRepeatInterval)
        {
            target = intendedTarget;
            damageSource = source;
            damageSettings = bridgeSettings;
            sourceCollider = GetComponent<Collider2D>();
            repeatHitInterval = Mathf.Max(0.1f, damageRepeatInterval);
            balancedDamage = Mathf.Max(1, damageAmount);
            diagnostics = diagnosticLog;
            string attackPath = EnemyDebugOverlay.GetHierarchyPath(transform).ToLowerInvariant();
            groundWaveOnly = attackPath.Contains("shockwave wave");
            lastGroundFootGap = float.MaxValue;
            targetColliders = target != null
                ? target.GetComponentsInChildren<Collider2D>(true)
                : new Collider2D[0];
            targetTriggerContacts = 0;
            targetCollisionContacts = 0;
            boundsOverlapFrames = 0;
            contactHits = 0;
            lastContact = null;
            lastLayer = -1;
            nextTargetRefresh = 0f;
            nextContactHitTime = 0f;
            wasOverlappingTarget = false;
            enabled = true;
        }

        public void SetScanner(RuntimeHitboxScanner owner)
        {
            scanner = owner;
        }

        private HealthManager FindHealthManager(GameObject other)
        {
            if (other == null)
                return null;

            HealthManager health = other.GetComponent<HealthManager>();
            return health != null ? health : other.GetComponentInParent<HealthManager>();
        }

        private void RefreshTargetColliders()
        {
            if (target == null)
            {
                targetColliders = new Collider2D[0];
                return;
            }

            targetColliders = target.GetComponentsInChildren<Collider2D>(true);
            nextTargetRefresh = Time.unscaledTime + 0.25f;
        }

        private bool IsGroundWaveContact(Collider2D targetCollider)
        {
            if (sourceCollider == null || targetCollider == null)
                return false;

            Bounds attackBounds = sourceCollider.bounds;
            Bounds targetBounds = targetCollider.bounds;
            lastGroundFootGap = targetBounds.min.y - attackBounds.min.y;

            // Only the lowest part of the wave is allowed to hurt an enemy. The
            // feet must stay close to the wave's base; the tall upper collider
            // cannot hit an enemy that is clearly airborne.
            float footTolerance = Mathf.Clamp(attackBounds.size.y * 0.15f, 0.15f, 0.25f);
            if (Mathf.Abs(lastGroundFootGap) > footTolerance)
                return false;

            float bandHeight = Mathf.Clamp(attackBounds.size.y * 0.20f, 0.12f, 0.28f);
            float bandTop = attackBounds.min.y + bandHeight;
            bool horizontalOverlap = targetBounds.min.x <= attackBounds.max.x
                && targetBounds.max.x >= attackBounds.min.x;
            bool feetReachGroundBand = targetBounds.min.y <= bandTop
                && targetBounds.max.y >= attackBounds.min.y - 0.05f;

            return horizontalOverlap && feetReachGroundBand;
        }

        private void FixedUpdate()
        {
            if (target == null || sourceCollider == null
                || !sourceCollider.enabled || !sourceCollider.gameObject.activeInHierarchy)
            {
                wasOverlappingTarget = false;
                return;
            }

            if (Time.unscaledTime >= nextTargetRefresh)
                RefreshTargetColliders();

            bool overlappingTarget = false;
            Collider2D contactCollider = null;
            foreach (Collider2D targetCollider in targetColliders)
            {
                if (targetCollider == null || !targetCollider.enabled
                    || !targetCollider.gameObject.activeInHierarchy
                    || FindHealthManager(targetCollider.gameObject) != target)
                    continue;

                bool colliderOverlap = sourceCollider.Distance(targetCollider).isOverlapped;
                if (!colliderOverlap)
                    continue;

                if (groundWaveOnly && !IsGroundWaveContact(targetCollider))
                    continue;

                overlappingTarget = true;
                contactCollider = targetCollider;
                break;
            }

            if (overlappingTarget)
            {
                boundsOverlapFrames++;
                if (contactCollider != null)
                {
                    lastContact = contactCollider.gameObject.name;
                    lastLayer = contactCollider.gameObject.layer;
                }

                // Persistent hitboxes tick while contact is maintained. A gap fully
                // resets the timer, so re-entering the attack always hits immediately.
                if (!wasOverlappingTarget || Time.unscaledTime >= nextContactHitTime)
                {
                    ApplyContactHit();
                    nextContactHitTime = Time.unscaledTime + repeatHitInterval;
                }
            }
            else
            {
                nextContactHitTime = 0f;
            }

            wasOverlappingTarget = overlappingTarget;
        }

        private void ApplyContactHit()
        {
            if (target == null || damageSettings == null || damageSettings.damageDealt <= 0)
                return;

            int hpBefore = target.hp;
            FSMUtility.SendEventToGameObject(target.gameObject, "TAKE DAMAGE");
            HitTaker.Hit(target.gameObject, new HitInstance
            {
                Source = gameObject,
                AttackType = damageSettings.attackType,
                CircleDirection = damageSettings.circleDirection,
                DamageDealt = Mathf.Max(1, balancedDamage),
                Direction = damageSettings.direction,
                // The probe controls repeat timing independently per attack collider.
                // Do not let HealthManager's shared evasion timer suppress other attacks.
                IgnoreInvulnerable = true,
                MagnitudeMultiplier = damageSettings.magnitudeMult,
                MoveAngle = 0f,
                MoveDirection = damageSettings.moveDirection,
                Multiplier = 1f,
                SpecialType = damageSettings.specialType,
                IsExtraDamage = false
            }, 3);

            contactHits++;
            int hpAfter = target.hp;
            string sourcePath = EnemyDebugOverlay.GetHierarchyPath(transform);
            string message = "CONTACT HIT: " + sourcePath
                + " -> " + target.gameObject.name
                + " | damage=" + balancedDamage
                + " | HP=" + hpBefore + " -> " + hpAfter
                + " | collider contact hit count=" + contactHits
                + " | repeat interval=" + repeatHitInterval.ToString("0.00") + "s";

            if (diagnostics != null)
            {
                diagnostics.Add(message);
                if (diagnostics.Count > 250)
                    diagnostics.RemoveAt(0);
            }

            if (scanner != null)
                scanner.RecordDamageBridgeHit(sourcePath, target, balancedDamage,
                    hpBefore, hpAfter, contactHits);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            HealthManager health = FindHealthManager(other != null ? other.gameObject : null);
            if (target != null && health == target)
            {
                targetTriggerContacts++;
                lastContact = other.gameObject.name;
                lastLayer = other.gameObject.layer;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            GameObject other = collision != null ? collision.gameObject : null;
            HealthManager health = FindHealthManager(other);
            if (target != null && health == target)
            {
                targetCollisionContacts++;
                lastContact = other.name;
                lastLayer = other.layer;
            }
        }
    }
}
