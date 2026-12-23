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
        private GameObject originalFightTarget;
        private PlayMakerFSM fightFsm;
        private object fightTargetVariable;
        private bool fightTestActive;
        private readonly List<DamageBridgeRecord> damageBridgeRecords = new List<DamageBridgeRecord>();
        private RuntimeHitboxScanner runtimeHitboxScanner;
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

        private void Update()
        {
            if (Time.unscaledTime >= nextRefresh)
            {
                RefreshEnemies();
                nextRefresh = Time.unscaledTime + RefreshInterval;
            }

            if (selectedTarget == null || !IsValidEnemy(selectedTarget))
            {
                StopFightTest();
                selectedTarget = null;
                selectedFsmIndex = 0;
                selectedStateIndex = 0;
            }

            if (fightTestActive)
            {
                if (fightOpponent == null || !IsValidEnemy(fightOpponent)
                    || selectedTarget == null || fightOpponent == selectedTarget)
                {
                    StopFightTest();
                    fightStatus = "Test stopped: source or target is no longer valid.";
                }
                else if (!ApplyFightTarget())
                {
                    StopFightTest();
                    fightStatus = "Test stopped: couldn't update the Knight target variable.";
                }
            }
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

                        // Standard enemies often use GetHero to populate their target.
                        if (actionType == "GetHero")
                        {
                            object result = ReadMember(action, "storeResult", "StoreResult");
                            if (result != null)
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

        private bool StartFightTest()
        {
            if (!IsValidEnemy(selectedTarget) || !IsValidEnemy(fightOpponent)
                || selectedTarget == fightOpponent)
            {
                fightStatus = "Select two different live enemies first.";
                return false;
            }

            fightTargetVariable = null;
            if (!SetEnemyTarget(selectedTarget, fightOpponent.gameObject,
                ref fightTargetVariable, out originalFightTarget, out fightFsm))
            {
                fightStatus = "No supported Knight target variable found. This enemy may use a different targeting system.";
                fightFsm = null;
                return false;
            }

            fightTestActive = true;
            int bridges = InstallDamageBridges(selectedTarget.gameObject);
            InstallRuntimeHitboxScanner(selectedTarget, fightOpponent);
            fightStatus = "Active: targeting " + fightOpponent.gameObject.name
                + ". Enemy damage bridges: " + bridges;
            if (bridges == 0)
                fightStatus += " (no DamageHero objects with same-object colliders found)";
            return true;
        }

        private int InstallDamageBridges(GameObject enemyRoot)
        {
            RemoveDamageBridges();
            DamageHero[] damageSources = enemyRoot.GetComponentsInChildren<DamageHero>(true);

            foreach (DamageHero source in damageSources)
            {
                if (source == null || source.GetComponent<Collider2D>() == null)
                    continue;

                DamageEnemies damage = source.GetComponent<DamageEnemies>();
                bool created = damage == null;
                if (created)
                    damage = source.gameObject.AddComponent<DamageEnemies>();

                DamageHeroEnemyMirror mirror =
                    source.GetComponent<DamageHeroEnemyMirror>();
                bool createdMirror = mirror == null;
                if (createdMirror)
                    mirror = source.gameObject.AddComponent<DamageHeroEnemyMirror>();

                DamageBridgeContactProbe probe =
                    source.GetComponent<DamageBridgeContactProbe>();
                bool createdProbe = probe == null;
                if (createdProbe)
                    probe = source.gameObject.AddComponent<DamageBridgeContactProbe>();

                bool originalEnabled = created ? false : damage.enabled;
                int originalAmount = created ? 0 : damage.damageDealt;

                damage.attackType = AttackTypes.Generic;
                damage.ignoreInvuln = true;
                damage.magnitudeMult = 1f;
                damage.enabled = true;
                mirror.Configure(source, damage);
                probe.Configure(fightOpponent);

                damageBridgeRecords.Add(new DamageBridgeRecord
                {
                    damageHero = source,
                    damageEnemies = damage,
                    mirror = mirror,
                    probe = probe,
                    createdDamageEnemies = created,
                    createdMirror = createdMirror,
                    createdProbe = createdProbe,
                    originalDamageEnabled = originalEnabled,
                    originalDamageAmount = originalAmount
                });
            }

            return damageBridgeRecords.Count;
        }

        private void InstallRuntimeHitboxScanner(HealthManager attacker, HealthManager target)
        {
            RemoveRuntimeHitboxScanner();
            if (attacker == null || target == null)
                return;

            runtimeHitboxScanner = attacker.gameObject.AddComponent<RuntimeHitboxScanner>();
            runtimeHitboxScanner.Configure(attacker, target);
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

                if (record.mirror != null)
                {
                    record.mirror.enabled = false;
                    if (record.createdMirror)
                        UnityEngine.Object.Destroy(record.mirror);
                }

                if (record.probe != null)
                {
                    record.probe.enabled = false;
                    if (record.createdProbe)
                        UnityEngine.Object.Destroy(record.probe);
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
                        record.damageEnemies.enabled = record.originalDamageEnabled;
                    }
                }
            }

            damageBridgeRecords.Clear();
        }

        private sealed class DamageBridgeRecord
        {
            public DamageHero damageHero;
            public DamageEnemies damageEnemies;
            public DamageHeroEnemyMirror mirror;
            public DamageBridgeContactProbe probe;
            public bool createdDamageEnemies;
            public bool createdMirror;
            public bool createdProbe;
            public bool originalDamageEnabled;
            public int originalDamageAmount;
        }

        private bool ApplyFightTarget()
        {
            if (fightFsm == null || fightOpponent == null)
                return false;

            GameObject ignored;
            PlayMakerFSM ignoredFsm;
            return SetEnemyTarget(selectedTarget, fightOpponent.gameObject,
                ref fightTargetVariable, out ignored, out ignoredFsm);
        }

        private void StopFightTest()
        {
            if (fightTestActive && fightFsm != null)
            {
                GameObject ignored;
                PlayMakerFSM ignoredFsm;
                SetEnemyTarget(selectedTarget, originalFightTarget,
                    ref fightTargetVariable, out ignored, out ignoredFsm);
            }

            fightTestActive = false;
            RemoveDamageBridges();
            RemoveRuntimeHitboxScanner();
            fightFsm = null;
            fightTargetVariable = null;
            originalFightTarget = null;
        }

        private string GetDamageContactStatus()
        {
            int triggerContacts = 0;
            int collisionContacts = 0;
            int boundsOverlaps = 0;
            string lastContact = "none";
            int lastLayer = -1;

            foreach (DamageBridgeRecord record in damageBridgeRecords)
            {
                if (record == null || record.probe == null)
                    continue;

                triggerContacts += record.probe.targetTriggerContacts;
                collisionContacts += record.probe.targetCollisionContacts;
                boundsOverlaps += record.probe.boundsOverlapFrames;
                if (!string.IsNullOrEmpty(record.probe.lastContact))
                {
                    lastContact = record.probe.lastContact;
                    lastLayer = record.probe.lastLayer;
                }
            }

            return (fightOpponent != null ? fightOpponent.gameObject.name : "Target") + " contacts — triggers: " + triggerContacts
                + ", collisions: " + collisionContacts
                + ", bounds overlaps: " + boundsOverlaps
                + " | last: " + lastContact + " (layer " + lastLayer + ")";
        }

        private void DrawFightTestControls()
        {
            GUILayout.Label("Experimental AI target test (GetHero / Knight-variable targeting)");
            GUILayout.Label("Opponent: " +
                (fightOpponent != null && IsValidEnemy(fightOpponent)
                    ? fightOpponent.gameObject.name : "(none)"));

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

            GUILayout.BeginHorizontal();
            if (!fightTestActive)
            {
                if (GUILayout.Button("Start Enemy Target Test"))
                    StartFightTest();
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
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Copy Combat Event Log") && runtimeHitboxScanner != null)
                {
                    GUIUtility.systemCopyBuffer = runtimeHitboxScanner.GetEventLog();
                    fightStatus = "Copied combat event log to clipboard.";
                }
                if (GUILayout.Button("Clear Event Log") && runtimeHitboxScanner != null)
                    runtimeHitboxScanner.ClearEventLog();
                GUILayout.EndHorizontal();
                GUILayout.Label(runtimeHitboxScanner != null ? runtimeHitboxScanner.GetRecentEvent() : "");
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

            if (GUILayout.Button("Choose FSMs to Copy"))
            {
                showFsmExportPicker = true;
                exportSelectionTarget = selectedTarget;
                PlayMakerFSM[] exportFsms = selectedTarget != null
                    ? selectedTarget.GetComponentsInChildren<PlayMakerFSM>(true)
                    : new PlayMakerFSM[0];
                fsmExportSelection = new bool[exportFsms.Length];
            }

            DrawExportPicker();

            DrawFightTestControls();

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
        private int overlappingPairs, overlapFrames, previousTargetHp;
        private string lastOverlap = "none", activeColliderSummary = "none", closestPair = "none";
        private float closestDistance = float.MaxValue;
        private readonly List<string> events = new List<string>();
        private readonly Dictionary<int, bool> colliderStates = new Dictionary<int, bool>();
        private readonly Dictionary<int, int> damageValues = new Dictionary<int, int>();
        private readonly List<CombatEventProbe> eventProbes = new List<CombatEventProbe>();
        private const int MaxEvents = 150;

        public void Configure(HealthManager source, HealthManager intendedTarget)
        {
            attacker = source; target = intendedTarget;
            scans = activeColliderCount = totalColliderCount = activeDamageHeroCount = 0;
            overlappingPairs = overlapFrames = 0;
            lastOverlap = "none"; activeColliderSummary = "none"; closestPair = "none";
            closestDistance = float.MaxValue;
            events.Clear(); colliderStates.Clear(); damageValues.Clear(); eventProbes.Clear();
            previousTargetHp = target != null ? target.hp : 0;
            InstallEventProbes();
            RecordEvent("TEST STARTED. Attacker=" + NameOf(attacker) + ", target=" + NameOf(target)
                + ", target HP=" + previousTargetHp);
            enabled = true;
        }

        private static string NameOf(HealthManager health)
        {
            return health != null ? health.gameObject.name : "(missing)";
        }

        private void InstallEventProbes()
        {
            if (attacker == null) return;
            foreach (Collider2D collider in attacker.GetComponentsInChildren<Collider2D>(true))
            {
                if (collider == null) continue;
                CombatEventProbe probe = collider.GetComponent<CombatEventProbe>();
                if (probe == null) probe = collider.gameObject.AddComponent<CombatEventProbe>();
                probe.Configure(this);
                if (!eventProbes.Contains(probe)) eventProbes.Add(probe);
            }
        }

        public void RemoveEventProbes()
        {
            foreach (CombatEventProbe probe in eventProbes)
                if (probe != null) { probe.enabled = false; UnityEngine.Object.Destroy(probe); }
            eventProbes.Clear();
        }

        public string GetStateSummary()
        {
            if (attacker == null) return "attacker missing";
            List<string> states = new List<string>();
            foreach (PlayMakerFSM fsm in attacker.GetComponentsInChildren<PlayMakerFSM>(true))
            {
                if (fsm == null || !fsm.gameObject.activeInHierarchy) continue;
                object data = EnemyDebugOverlay.ReadMember(fsm, "Fsm", "fsm");
                string state = EnemyDebugOverlay.GetCurrentState(data);
                if (!string.IsNullOrEmpty(state) && state != "(not exposed)")
                    states.Add(fsm.FsmName + "=" + state);
                if (states.Count >= 5) break;
            }
            return states.Count > 0 ? string.Join(" | ", states.ToArray()) : "FSM state unavailable";
        }

        public void RecordPhysicsEvent(string eventName, GameObject other)
        {
            if (target == null || other == null) return;
            HealthManager hit = other.GetComponent<HealthManager>();
            if (hit == null) hit = other.GetComponentInParent<HealthManager>();
            if (hit == target) RecordEvent(eventName + ": " + other.name);
        }

        private static string DescribeCollider(Collider2D collider)
        {
            if (collider == null) return "(missing collider)";
            Bounds bounds = collider.bounds;
            Rigidbody2D body = collider.attachedRigidbody;
            string bodyInfo = body == null ? "Rigidbody2D=none"
                : "Rigidbody2D=" + body.bodyType + ", simulated=" + body.simulated;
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
            RecordEvent("ATTACK COLLIDER SNAPSHOT: " + DescribeCollider(source));

            if (target == null) return;
            Collider2D[] targetParts = target.GetComponentsInChildren<Collider2D>(true);
            int shown = 0;
            foreach (Collider2D part in targetParts)
            {
                if (part == null || shown >= 8) continue;
                RecordEvent("TARGET COLLIDER: " + DescribeCollider(part));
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
            activeColliderCount = activeDamageHeroCount = overlappingPairs = 0;
            closestDistance = float.MaxValue; lastOverlap = "none";
            List<string> activeNames = new List<string>();

            foreach (Collider2D source in sources)
            {
                if (source == null) continue;
                bool active = source.enabled && source.gameObject.activeInHierarchy;
                int id = source.GetInstanceID();
                bool oldActive;
                if (colliderStates.TryGetValue(id, out oldActive) && oldActive != active)
                {
                    RecordEvent("COLLIDER " + (active ? "ENABLED: " : "DISABLED: ") + source.name);
                    if (active && (source.name.IndexOf("Hit", StringComparison.OrdinalIgnoreCase) >= 0
                        || source.name.IndexOf("Sphere Ball", StringComparison.OrdinalIgnoreCase) >= 0))
                        RecordAttackSnapshot(source);
                }
                colliderStates[id] = active;
                if (!active) continue;

                activeColliderCount++;
                DamageHero dh = source.GetComponent<DamageHero>();
                if (dh != null)
                {
                    activeDamageHeroCount++;
                    int amount = dh.damageDealt, previous;
                    if (damageValues.TryGetValue(id, out previous) && previous != amount)
                        RecordEvent("DAMAGE VALUE CHANGED: " + source.name + " " + previous + " -> " + amount);
                    else if (!damageValues.ContainsKey(id))
                        RecordEvent("DAMAGE SOURCE FOUND: " + source.name + " damage=" + amount);
                    damageValues[id] = amount;
                }
                if (activeNames.Count < 8)
                    activeNames.Add(source.name + " [L" + source.gameObject.layer
                        + (source.isTrigger ? ", trigger]" : ", solid]"));

                Bounds ab = source.bounds;
                foreach (Collider2D other in targets)
                {
                    if (other == null || !other.enabled || !other.gameObject.activeInHierarchy) continue;
                    Bounds bb = other.bounds;
                    float dx = Mathf.Max(0f, Mathf.Abs(ab.center.x - bb.center.x) - ab.extents.x - bb.extents.x);
                    float dy = Mathf.Max(0f, Mathf.Abs(ab.center.y - bb.center.y) - ab.extents.y - bb.extents.y);
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestPair = source.name + " -> " + other.name + " (" + distance.ToString("0.00") + " units)";
                    }
                    if (ab.Intersects(bb)) { overlappingPairs++; lastOverlap = source.name + " -> " + other.name; }
                }
            }

            if (overlappingPairs > 0 && overlapFrames == 0)
                RecordEvent("COLLIDER BOUNDS OVERLAP: " + lastOverlap);
            if (overlappingPairs > 0) overlapFrames++;
            activeColliderSummary = activeNames.Count > 0 ? string.Join(", ", activeNames.ToArray()) : "none";

            if (target.hp != previousTargetHp)
            {
                RecordEvent("TARGET HP CHANGED: " + previousTargetHp + " -> " + target.hp);
                previousTargetHp = target.hp;
            }
        }

        public string GetStatus()
        {
            string gap = closestDistance == float.MaxValue ? "n/a" : closestDistance.ToString("0.00");
            return "HITBOX SCAN — active: " + activeColliderCount + "/" + totalColliderCount
                + " | DamageHero active: " + activeDamageHeroCount + " | overlaps: " + overlappingPairs
                + " | overlap scans: " + overlapFrames + " | closest gap: " + gap
                + " | closest: " + closestPair + " | active: " + activeColliderSummary;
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
            output.AppendLine("Scans: " + scans + " | Target HP: " + (target != null ? target.hp.ToString() : "missing"));
            output.AppendLine("FINAL COLLIDER SUMMARY: " + GetStatus());
            if (target != null)
            {
                Collider2D[] targetParts = target.GetComponentsInChildren<Collider2D>(true);
                output.AppendLine("TARGET COLLIDERS AT COPY TIME:");
                int shown = 0;
                foreach (Collider2D part in targetParts)
                {
                    if (part == null || shown >= 12) continue;
                    output.AppendLine("  " + DescribeCollider(part));
                    shown++;
                }
                if (shown == 0) output.AppendLine("  (none found)");
            }
            output.AppendLine("Events: " + events.Count);
            foreach (string line in events) output.AppendLine(line);
            return output.ToString();
        }

        public void ClearEventLog()
        {
            events.Clear();
            RecordEvent("EVENT LOG CLEARED");
        }
    }

    internal sealed class CombatEventProbe : MonoBehaviour
    {
        private RuntimeHitboxScanner scanner;
        public void Configure(RuntimeHitboxScanner owner) { scanner = owner; enabled = true; }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (scanner != null) scanner.RecordPhysicsEvent("TRIGGER ENTER", other != null ? other.gameObject : null);
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (scanner != null) scanner.RecordPhysicsEvent("COLLISION ENTER", collision != null ? collision.gameObject : null);
        }
    }

    internal sealed class DamageBridgeContactProbe : MonoBehaviour
    {
        private HealthManager target;
        private Collider2D sourceCollider;
        private Collider2D[] targetColliders = new Collider2D[0];
        private float nextBoundsCheck;

        public int targetTriggerContacts { get; private set; }
        public int targetCollisionContacts { get; private set; }
        public int boundsOverlapFrames { get; private set; }
        public string lastContact { get; private set; }
        public int lastLayer { get; private set; }

        public void Configure(HealthManager intendedTarget)
        {
            target = intendedTarget;
            sourceCollider = GetComponent<Collider2D>();
            targetColliders = target != null
                ? target.GetComponentsInChildren<Collider2D>(true)
                : new Collider2D[0];
            targetTriggerContacts = 0;
            targetCollisionContacts = 0;
            boundsOverlapFrames = 0;
            lastContact = null;
            lastLayer = -1;
            nextBoundsCheck = 0f;
            enabled = true;
        }

        private HealthManager FindHealthManager(GameObject other)
        {
            if (other == null)
                return null;

            HealthManager health = other.GetComponent<HealthManager>();
            return health != null ? health : other.GetComponentInParent<HealthManager>();
        }

        private void Update()
        {
            if (target == null || sourceCollider == null || !sourceCollider.enabled
                || !sourceCollider.gameObject.activeInHierarchy)
                return;

            // This is deliberately a bounds-only diagnostic. It detects spatial
            // overlap even when Unity's physics callbacks are not being delivered.
            if (Time.unscaledTime < nextBoundsCheck)
                return;

            nextBoundsCheck = Time.unscaledTime + 0.05f;
            Bounds sourceBounds = sourceCollider.bounds;
            foreach (Collider2D targetCollider in targetColliders)
            {
                if (targetCollider == null || !targetCollider.enabled
                    || !targetCollider.gameObject.activeInHierarchy)
                    continue;

                if (sourceBounds.Intersects(targetCollider.bounds))
                {
                    boundsOverlapFrames++;
                    lastContact = targetCollider.gameObject.name;
                    lastLayer = targetCollider.gameObject.layer;
                    break;
                }
            }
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

    internal sealed class DamageHeroEnemyMirror : MonoBehaviour
    {
        private DamageHero source;
        private DamageEnemies damageBridge;

        public void Configure(DamageHero damageSource, DamageEnemies bridge)
        {
            source = damageSource;
            damageBridge = bridge;
            SyncDamage();
        }

        private void Update()
        {
            SyncDamage();
        }

        private void SyncDamage()
        {
            if (source != null && damageBridge != null)
                damageBridge.damageDealt = source.damageDealt;
        }
    }
}