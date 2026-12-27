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

        // One menu entry can use several prefabs (Mato/Oro and the three Mantis Lords).
        // Column 0 is the menu label; column 1 is the Architect fixer to run after cloning.
        internal static readonly string[,] BossDefinitions = new string[,]
        {
            { "Nailmaster Mato & Oro", "FixBrother" },
            { "Broken Vessel", "FixNormalBrokenVessel" },
            { "Crystal Guardian", "FixCrystalGuardian" },
            { "False Knight", "FixFk" },
            { "Gruz Mother", "FixGruzMother" },
            { "Hive Knight", "FixHiveKnight" },
            { "Hornet Sentinel", "FixHornetSentinel" },
            { "Mantis Lords", "" },
            { "Nosk", "FixNosk" },
            { "Traitor Lord", "FixTraitorLord" },
            { "Watcher Knights", "FixWatcherKnight" },
            { "Brooding Mawlek", "FixBroodingMawlek" },
            { "The Collector", "" },
            { "Dung Defender", "FixDungDefender" },
            { "Soul Master", "" },
            { "Soul Warrior", "FixSoulWarrior" }
        };

        // Columns: menu label, scene name, exact object path, small preload adjustment.
        // These paths are taken from Architect's vanilla object definitions and scene data.
        internal static readonly string[,] BossPrefabRequests = new string[,]
        {
            { "Nailmaster Mato & Oro", "GG_Nailmasters", "Brothers/Oro", "" },
            { "Nailmaster Mato & Oro", "GG_Nailmasters", "Brothers/Mato", "Mato" },
            { "Broken Vessel", "GG_Broken_Vessel", "Infected Knight", "" },
            { "Crystal Guardian", "GG_Crystal_Guardian", "Mega Zombie Beam Miner (1)", "" },
            { "False Knight", "GG_False_Knight", "Battle Scene/False Knight New", "FalseKnight" },
            { "Gruz Mother", "Crossroads_04", "_Enemies/Giant Fly", "" },
            { "Hive Knight", "GG_Hive_Knight", "Battle Scene/Hive Knight", "" },
            { "Hornet Sentinel", "GG_Hornet_2", "Boss Holder/Hornet Boss 2", "HornetSentinel" },
            { "Mantis Lords", "GG_Mantis_Lords", "Mantis Battle", "" },
            { "Nosk", "GG_Nosk", "Mimic Spider", "Nosk" },
            { "Traitor Lord", "Fungus3_23_boss", "Battle Scene/Wave 3/Mantis Traitor Lord", "VisibleMesh" },
            { "Watcher Knights", "GG_Watcher_Knights", "Battle Control/Black Knight 1", "" },
            { "Brooding Mawlek", "GG_Brooding_Mawlek", "Battle Scene/Mawlek Body", "" },
            { "The Collector", "GG_Collector", "Battle Scene/Jar Collector", "" },
            { "Dung Defender", "GG_Dung_Defender", "Dung Defender", "VisibleMesh" },
            { "Soul Master", "GG_Soul_Master", "Mage Lord", "SoulMaster" },
            { "Soul Warrior", "GG_Mage_Knight", "Mage Knight", "" }
        };

        internal static readonly Dictionary<string, List<GameObject>> BossPrefabs =
            new Dictionary<string, List<GameObject>>();

        internal static int GetRequiredPrefabCount(string bossName)
        {
            int count = 0;
            for (int i = 0; i < BossPrefabRequests.GetLength(0); i++)
                if (BossPrefabRequests[i, 0] == bossName)
                    count++;
            return count;
        }

        internal static int GetLoadedPrefabCount(string bossName)
        {
            List<GameObject> prefabs;
            if (!BossPrefabs.TryGetValue(bossName, out prefabs) || prefabs == null)
                return 0;

            int count = 0;
            for (int i = 0; i < prefabs.Count; i++)
                if (prefabs[i] != null)
                    count++;
            return count;
        }

        internal static int GetFullyLoadedBossCount()
        {
            int loaded = 0;
            for (int i = 0; i < BossDefinitions.GetLength(0); i++)
            {
                string name = BossDefinitions[i, 0];
                int required = GetRequiredPrefabCount(name);
                if (required > 0 && GetLoadedPrefabCount(name) == required)
                    loaded++;
            }
            return loaded;
        }

        public override string GetVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        public override List<(string, string)> GetPreloadNames()
        {
            List<(string, string)> preloads = new List<(string, string)>();
            for (int i = 0; i < BossPrefabRequests.GetLength(0); i++)
                preloads.Add((BossPrefabRequests[i, 1], BossPrefabRequests[i, 2]));

            return preloads;
        }

        public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
        {
            BossPrefabs.Clear();

            for (int i = 0; i < BossPrefabRequests.GetLength(0); i++)
            {
                string bossName = BossPrefabRequests[i, 0];
                string sceneName = BossPrefabRequests[i, 1];
                string objectPath = BossPrefabRequests[i, 2];
                string preloadAction = BossPrefabRequests[i, 3];

                Dictionary<string, GameObject> sceneObjects;
                GameObject prefab;
                if (preloadedObjects != null
                    && preloadedObjects.TryGetValue(sceneName, out sceneObjects)
                    && sceneObjects != null
                    && sceneObjects.TryGetValue(objectPath, out prefab)
                    && prefab != null)
                {
                    // Keep the loaded object as an inactive template, like Architect's
                    // PreloadObject / ObjectPlacement pipeline.
                    UnityEngine.Object.DontDestroyOnLoad(prefab);
                    prefab.SetActive(false);
                    ApplyPreloadAction(prefab, preloadAction);

                    List<GameObject> group;
                    if (!BossPrefabs.TryGetValue(bossName, out group) || group == null)
                    {
                        group = new List<GameObject>();
                        BossPrefabs[bossName] = group;
                    }

                    if (!group.Contains(prefab))
                        group.Add(prefab);
                }
                else
                {
                    Log("Boss spawner preload missing: " + bossName
                        + " [" + sceneName + " / " + objectPath + "]");
                }
            }

            int loadedPrefabCount = 0;
            foreach (List<GameObject> group in BossPrefabs.Values)
                if (group != null)
                    loadedPrefabCount += group.Count;

            Log("Boss spawner loaded " + GetFullyLoadedBossCount() + "/"
                + BossDefinitions.GetLength(0) + " contestants; "
                + loadedPrefabCount + "/" + BossPrefabRequests.GetLength(0)
                + " prefab requests.");
            InitializeOverlay();
        }

        private static void ApplyPreloadAction(GameObject prefab, string action)
        {
            if (prefab == null || String.IsNullOrEmpty(action))
                return;

            if (action == "VisibleMesh" || action == "FalseKnight"
                || action == "HornetSentinel" || action == "Nosk")
            {
                MeshRenderer renderer = prefab.GetComponent<MeshRenderer>();
                if (renderer != null)
                    renderer.enabled = true;
            }

            if (action == "FalseKnight")
            {
                TrySetDefaultClipId(prefab, 0);
            }
            else if (action == "Mato")
            {
                TrySetDefaultClipId(prefab, 43);
            }
            else if (action == "Nosk" && prefab.transform.childCount > 1)
            {
                prefab.transform.GetChild(1).gameObject.SetActive(false);
            }
            else if (action == "SoulMaster")
            {
                DisableSoulMasterCameraTriggers(prefab);
            }
        }

        private static void DisableSoulMasterCameraTriggers(GameObject prefab)
        {
            if (prefab == null)
                return;

            // The Soul Master intro detaches and activates its CameraLockArea B.
            // In a standalone tournament arena that lock is positioned for the
            // original boss-room intro and can pull the camera far above the fight.
            Component[] components = prefab.GetComponentsInChildren<Component>(true);
            foreach (Component component in components)
            {
                if (component == null
                    || !string.Equals(component.GetType().Name, "CameraLockArea", StringComparison.Ordinal))
                    continue;

                Behaviour cameraLock = component as Behaviour;
                if (cameraLock != null)
                    cameraLock.enabled = false;

                Collider2D[] lockColliders = component.GetComponents<Collider2D>();
                foreach (Collider2D collider in lockColliders)
                    if (collider != null)
                        collider.enabled = false;
            }

            Transform startRange = prefab.transform.Find("Start Range");
            if (startRange != null)
            {
                Collider2D[] rangeColliders = startRange.GetComponents<Collider2D>();
                foreach (Collider2D collider in rangeColliders)
                    if (collider != null)
                        collider.enabled = false;
            }
        }

        // Some Hollow Knight / tk2d reference sets expose defaultClipId differently.
        // Resolve it reflectively so EnemyFighting compiles against both API variants.
        private static void TrySetDefaultClipId(GameObject prefab, int clipId)
        {
            if (prefab == null)
                return;

            tk2dSpriteAnimator animator = prefab.GetComponent<tk2dSpriteAnimator>();
            if (animator == null)
                return;

            const BindingFlags flags = BindingFlags.Instance
                | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            Type type = animator.GetType();
            while (type != null)
            {
                FieldInfo field = type.GetField("defaultClipId", flags);
                if (field != null && field.FieldType == typeof(int))
                {
                    field.SetValue(animator, clipId);
                    return;
                }

                PropertyInfo property = type.GetProperty("defaultClipId", flags)
                    ?? type.GetProperty("DefaultClipId", flags);
                if (property != null && property.PropertyType == typeof(int)
                    && property.GetSetMethod(true) != null)
                {
                    property.GetSetMethod(true).Invoke(animator, new object[] { clipId });
                    return;
                }

                type = type.BaseType;
            }
        }

        internal static bool ApplyArchitectFixer(string fixerName, GameObject target, out string error)
        {
            error = null;
            if (String.IsNullOrEmpty(fixerName))
                return true;

            try
            {
                Type fixerType = null;
                Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < assemblies.Length; i++)
                {
                    fixerType = assemblies[i].GetType(
                        "Architect.Behaviour.Fixers.EnemyFixers", false);
                    if (fixerType != null)
                        break;
                }

                if (fixerType == null)
                {
                    error = "Architect's EnemyFixers class was not found. Make sure Architect is enabled.";
                    return false;
                }

                MethodInfo fixer = fixerType.GetMethod(
                    fixerName,
                    BindingFlags.Public | BindingFlags.Static,
                    null,
                    new Type[] { typeof(GameObject) },
                    null);

                if (fixer == null)
                {
                    error = "Architect fixer '" + fixerName + "' was not found.";
                    return false;
                }

                fixer.Invoke(null, new object[] { target });
                return true;
            }
            catch (Exception ex)
            {
                Exception cause = ex is TargetInvocationException && ex.InnerException != null
                    ? ex.InnerException : ex;
                error = cause.GetType().Name + ": " + cause.Message;
                return false;
            }
        }

        public override void Initialize()
        {
            InitializeOverlay();
        }

        private void InitializeOverlay()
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

    [DefaultExecutionOrder(10000)]
    internal class EnemyDebugOverlay : MonoBehaviour
    {
        private const float RefreshInterval = 0.5f;
        private float nextRefresh;
        private readonly List<HealthManager> enemies = new List<HealthManager>();
        private HealthManager selectedTarget;
        private HealthManager fightOpponent;
        private GameObject activeFalseKnightAttackTarget;
        private HealthManager activeFalseKnightStaggerOwner;
        private FighterTargetBindingSet selectedFighterBindings;
        private readonly List<HealthManager> selectedOpponents = new List<HealthManager>();
        private readonly HashSet<HealthManager> copySelectedEnemies = new HashSet<HealthManager>();
        private readonly List<FightOpponentTargetRecord> fightOpponentRecords = new List<FightOpponentTargetRecord>();
        private bool fightTestActive;
        private bool fightLayerCollisionOverridesActive;
        private bool originalLayer22To11Ignored;
        private bool originalLayer22To22Ignored;
        private readonly List<DamageBridgeRecord> damageBridgeRecords = new List<DamageBridgeRecord>();
        private readonly List<string> damageBridgeDiagnostics = new List<string>();
        private RuntimeHitboxScanner runtimeHitboxScanner;
        private string lastCombatEventLog = "";
        private float nextCombatLogSnapshot;
        private float nextSpawnedAttackScan;
        private readonly HashSet<int> inspectedSpawnedAttackColliders = new HashSet<int>();
        private readonly HashSet<int> bridgedSpawnedAttackColliders = new HashSet<int>();
        private readonly Dictionary<Collider2D, HealthManager> spawnedAttackOwners =
            new Dictionary<Collider2D, HealthManager>();
        private readonly List<OwnerCollisionIgnoreRecord> ownerCollisionIgnoreRecords =
            new List<OwnerCollisionIgnoreRecord>();
        private readonly List<ColliderEnabledRecord> disabledRunAwaySensorColliders =
            new List<ColliderEnabledRecord>();
        private readonly List<FsmEnabledRecord> disabledRunAwaySensorFsms =
            new List<FsmEnabledRecord>();
        private readonly List<FsmBoolOverrideRecord> fsmBoolOverrides =
            new List<FsmBoolOverrideRecord>();
        private string fightStatus = "Test mode stopped.";
        private readonly List<GameObject> spawnedBossObjects = new List<GameObject>();
        private bool showBossDropdown;
        private int selectedBossIndex;
        private string bossSpawnStatus = "Select a boss to spawn.";
        private string bossRoomStatus = "Choose a boss room to teleport to.";
        private Vector2 mainScrollPosition;
        private Rect uiWindowRect = new Rect(12f, 12f, 460f, 700f);
        private bool visible = true;
        private bool spectateActive;
        private HealthManager spectateTarget;
        private Camera spectateCamera;
        private Vector3 spectateOriginalPosition;
        private float spectateOriginalZoom;
        private float spectateZoom;
        private int spectateOriginalCullingMask;
        private bool spectateCullingMaskCaptured;
        private readonly Dictionary<Renderer, bool> spectateForegroundRendererStates =
            new Dictionary<Renderer, bool>();
        private HeroController spectateHero;
        private Vector3 spectateOriginalHeroPosition;
        private Rigidbody2D spectateHeroBody;
        private Vector2 spectateOriginalHeroVelocity;
        private float spectateOriginalHeroAngularVelocity;
        private readonly Dictionary<Renderer, bool> spectateHeroRendererStates =
            new Dictionary<Renderer, bool>();
        private FieldInfo spectateHeroDamageModeField;
        private object spectateOriginalHeroDamageMode;
        private MethodInfo spectateHeroSetDamageModeMethod;
        private bool spectateHeroDamageModeCaptured;
        private bool spectateHeroInputWasEnabled = true;
        private bool spectateHeroInputStateCaptured;

                private void Update()
        {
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

            // Suppress Hornet's runaway sensor only while the False Knight exposed
            // target lock is active. Restore its original settings immediately after.
            UpdateHeadTargetRunAwaySuppression();
            ScanSpawnedAttackObjects();
        }

        private void OnDestroy()
        {
            // Restore fight and camera state when the mod unloads.
            StopFightTest();
            StopSpectating();
        }

        private void CaptureHeroForSpectating()
        {
            HeroController hero = HeroController.instance;
            if (hero == null)
                return;

            spectateHero = hero;
            spectateOriginalHeroPosition = hero.transform.position;
            spectateHeroBody = hero.GetComponent<Rigidbody2D>();
            if (spectateHeroBody != null)
            {
                spectateOriginalHeroVelocity = spectateHeroBody.velocity;
                spectateOriginalHeroAngularVelocity = spectateHeroBody.angularVelocity;
            }

            spectateHeroRendererStates.Clear();
            Renderer[] renderers = hero.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer renderer in renderers)
            {
                if (renderer == null)
                    continue;

                spectateHeroRendererStates[renderer] = renderer.enabled;
                renderer.enabled = false;
            }

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public
                | BindingFlags.NonPublic;
            Type heroType = hero.GetType();

            spectateHeroDamageModeField = heroType.GetField("damageMode", flags);
            spectateOriginalHeroDamageMode = spectateHeroDamageModeField != null
                ? spectateHeroDamageModeField.GetValue(hero) : null;
            spectateHeroDamageModeCaptured = false;
            spectateHeroSetDamageModeMethod = null;

            // SetDamageMode(NO_DAMAGE) also updates the game's invincibility flag.
            if (spectateHeroDamageModeField != null
                && spectateHeroDamageModeField.FieldType.IsEnum)
            {
                Type damageModeType = spectateHeroDamageModeField.FieldType;
                object noDamageMode = Enum.Parse(damageModeType, "NO_DAMAGE", true);
                foreach (MethodInfo method in heroType.GetMethods(flags))
                {
                    ParameterInfo[] parameters = method.GetParameters();
                    if (method.Name == "SetDamageMode" && parameters.Length == 1
                        && parameters[0].ParameterType == damageModeType)
                    {
                        spectateHeroSetDamageModeMethod = method;
                        break;
                    }
                }

                if (spectateHeroSetDamageModeMethod != null)
                    spectateHeroSetDamageModeMethod.Invoke(hero, new object[] { noDamageMode });
                else
                    spectateHeroDamageModeField.SetValue(hero, noDamageMode);

                spectateHeroDamageModeCaptured = true;
            }

            FieldInfo acceptingInputField = heroType.GetField("acceptingInput", flags);
            if (acceptingInputField != null && acceptingInputField.FieldType == typeof(bool))
            {
                spectateHeroInputWasEnabled = (bool)acceptingInputField.GetValue(hero);
                spectateHeroInputStateCaptured = true;
            }
            else
            {
                spectateHeroInputWasEnabled = true;
                spectateHeroInputStateCaptured = false;
            }

            hero.IgnoreInput();
        }

        private void RestoreHeroAfterSpectating()
        {
            if (spectateHero != null)
            {
                foreach (KeyValuePair<Renderer, bool> entry in spectateHeroRendererStates)
                    if (entry.Key != null)
                        entry.Key.enabled = entry.Value;

                if (spectateHeroDamageModeCaptured
                    && spectateOriginalHeroDamageMode != null)
                {
                    try
                    {
                        if (spectateHeroSetDamageModeMethod != null)
                            spectateHeroSetDamageModeMethod.Invoke(spectateHero,
                                new object[] { spectateOriginalHeroDamageMode });
                        else if (spectateHeroDamageModeField != null)
                            spectateHeroDamageModeField.SetValue(spectateHero,
                                spectateOriginalHeroDamageMode);
                    }
                    catch (Exception exception)
                    {
                        Modding.Logger.Log("[EnemyFighting] Could not restore the Knight's damage mode: " + exception.Message);
                    }
                }

                if (spectateHeroInputStateCaptured)
                {
                    if (spectateHeroInputWasEnabled)
                        spectateHero.AcceptInput();
                    else
                        spectateHero.IgnoreInput();
                }
                else
                {
                    spectateHero.AcceptInput();
                }

                spectateHero.transform.position = spectateOriginalHeroPosition;
                if (spectateHeroBody != null)
                {
                    spectateHeroBody.position = new Vector2(
                        spectateOriginalHeroPosition.x, spectateOriginalHeroPosition.y);
                    spectateHeroBody.velocity = spectateOriginalHeroVelocity;
                    spectateHeroBody.angularVelocity = spectateOriginalHeroAngularVelocity;
                }
            }

            spectateHeroRendererStates.Clear();
            spectateHero = null;
            spectateHeroBody = null;
            spectateHeroDamageModeField = null;
            spectateOriginalHeroDamageMode = null;
            spectateHeroSetDamageModeMethod = null;
            spectateHeroDamageModeCaptured = false;
            spectateHeroInputStateCaptured = false;
        }

        private void ApplySpectateCameraCullingMask()
        {
            if (spectateCamera == null || spectateCullingMaskCaptured)
                return;

            spectateOriginalCullingMask = spectateCamera.cullingMask;
            spectateCullingMaskCaptured = true;

            int spectatorMask = spectateOriginalCullingMask;
            for (int layer = 0; layer < 32; layer++)
            {
                string layerName = LayerMask.LayerToName(layer);
                if (!string.IsNullOrEmpty(layerName)
                    && layerName.IndexOf("foreground", StringComparison.OrdinalIgnoreCase) >= 0)
                    spectatorMask &= ~(1 << layer);
            }

            spectateCamera.cullingMask = spectatorMask;
        }

        private void RestoreSpectateCameraCullingMask()
        {
            if (spectateCamera != null && spectateCullingMaskCaptured)
                spectateCamera.cullingMask = spectateOriginalCullingMask;

            spectateCullingMaskCaptured = false;
        }

        private void HideSpectateForegroundRenderers()
        {
            Renderer[] renderers = UnityEngine.Object.FindObjectsOfType<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                if (renderer == null)
                    continue;

                string sortingLayerName = renderer.sortingLayerName;
                if (string.IsNullOrEmpty(sortingLayerName)
                    || sortingLayerName.IndexOf("foreground",
                        StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                if (!spectateForegroundRendererStates.ContainsKey(renderer))
                    spectateForegroundRendererStates.Add(renderer, renderer.enabled);

                renderer.enabled = false;
            }
        }

        private void RestoreSpectateForegroundRenderers()
        {
            foreach (KeyValuePair<Renderer, bool> entry in spectateForegroundRendererStates)
                if (entry.Key != null)
                    entry.Key.enabled = entry.Value;

            spectateForegroundRendererStates.Clear();
        }

        private void StartSpectating(HealthManager target)
        {
            if (!IsValidEnemy(target) || Camera.main == null || HeroController.instance == null)
                return;

            if (!spectateActive)
            {
                spectateCamera = Camera.main;
                spectateOriginalPosition = spectateCamera.transform.position;
                spectateOriginalZoom = spectateCamera.orthographic
                    ? spectateCamera.orthographicSize : 0f;
                spectateZoom = spectateCamera.orthographic
                    ? Mathf.Clamp(Mathf.Max(spectateOriginalZoom, 10f), 4f, 24f) : 0f;
                ApplySpectateCameraCullingMask();
                HideSpectateForegroundRenderers();
                CaptureHeroForSpectating();
                spectateActive = true;
            }
            else if (Camera.main != spectateCamera)
            {
                RestoreSpectateCameraCullingMask();
                spectateCamera = Camera.main;
                spectateOriginalPosition = spectateCamera.transform.position;
                spectateOriginalZoom = spectateCamera.orthographic
                    ? spectateCamera.orthographicSize : 0f;
                spectateZoom = spectateCamera.orthographic
                    ? Mathf.Clamp(Mathf.Max(spectateOriginalZoom, 10f), 4f, 24f) : 0f;
                ApplySpectateCameraCullingMask();
            }

            spectateTarget = target;
        }

        private void CycleSpectate(int direction)
        {
            RefreshEnemies();

            List<HealthManager> candidates = new List<HealthManager>();
            foreach (HealthManager enemy in enemies)
                if (IsValidEnemy(enemy))
                    candidates.Add(enemy);

            candidates.Sort((a, b) =>
            {
                int nameOrder = string.Compare(a.gameObject.name, b.gameObject.name,
                    StringComparison.OrdinalIgnoreCase);
                return nameOrder != 0
                    ? nameOrder : a.GetInstanceID().CompareTo(b.GetInstanceID());
            });

            if (candidates.Count == 0)
            {
                StopSpectating();
                return;
            }

            int currentIndex = candidates.IndexOf(spectateTarget);
            int nextIndex = currentIndex < 0
                ? (direction >= 0 ? 0 : candidates.Count - 1)
                : (currentIndex + direction + candidates.Count) % candidates.Count;
            StartSpectating(candidates[nextIndex]);
        }

        private void MoveHeroToSpectatedEnemy(Vector3 targetPosition)
        {
            if (spectateHero == null)
                return;

            Vector3 heroPosition = new Vector3(targetPosition.x, targetPosition.y,
                spectateOriginalHeroPosition.z);
            spectateHero.transform.position = heroPosition;

            if (spectateHeroBody != null)
            {
                spectateHeroBody.position = new Vector2(heroPosition.x, heroPosition.y);
                spectateHeroBody.velocity = Vector2.zero;
                spectateHeroBody.angularVelocity = 0f;
            }
        }

        private void StopSpectating()
        {
            RestoreSpectateCameraCullingMask();
            RestoreSpectateForegroundRenderers();
            if (spectateCamera != null)
            {
                spectateCamera.transform.position = spectateOriginalPosition;
                if (spectateCamera.orthographic && spectateOriginalZoom > 0f)
                    spectateCamera.orthographicSize = spectateOriginalZoom;
            }

            RestoreHeroAfterSpectating();
            spectateActive = false;
            spectateTarget = null;
            spectateCamera = null;
        }

        private void LateUpdate()
        {
            if (!spectateActive)
                return;

            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                StopSpectating();
                return;
            }

            if (!IsValidEnemy(spectateTarget))
            {
                CycleSpectate(1);
                if (!spectateActive || !IsValidEnemy(spectateTarget))
                    return;
            }

            if (spectateCamera == null)
                spectateCamera = Camera.main;
            if (spectateCamera == null)
            {
                StopSpectating();
                return;
            }

            Vector3 targetPosition = spectateTarget.transform.position;
            MoveHeroToSpectatedEnemy(targetPosition);

            Vector3 cameraPosition = spectateCamera.transform.position;
            spectateCamera.transform.position = new Vector3(
                targetPosition.x, targetPosition.y, cameraPosition.z);

            if (spectateCamera.orthographic)
            {
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                if (Mathf.Abs(scroll) > 0.001f)
                    spectateZoom = Mathf.Clamp(spectateZoom - scroll * 6f, 4f, 24f);

                spectateCamera.orthographicSize = Mathf.MoveTowards(
                    spectateCamera.orthographicSize, spectateZoom,
                    Time.unscaledDeltaTime * 12f);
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

        private void CopySelectedEnemyFsmData()
        {
            List<HealthManager> selectedEnemiesToCopy = new List<HealthManager>();
            foreach (HealthManager enemy in enemies)
            {
                if (IsValidEnemy(enemy) && copySelectedEnemies.Contains(enemy))
                    selectedEnemiesToCopy.Add(enemy);
            }

            if (selectedEnemiesToCopy.Count == 0)
            {
                fightStatus = "Select one or more bosses using the left checkboxes before copying FSMs.";
                return;
            }

            System.Text.StringBuilder output = new System.Text.StringBuilder();
            output.AppendLine("Enemy Fighting FSM dump");
            output.AppendLine("Selected enemies: " + selectedEnemiesToCopy.Count);
            output.AppendLine();

            int copiedCount = 0;
            foreach (HealthManager selectedEnemy in selectedEnemiesToCopy)
            {
                output.AppendLine("Enemy: " + selectedEnemy.gameObject.name);
                output.AppendLine("Health: " + selectedEnemy.hp);
                output.AppendLine();

                PlayMakerFSM[] fsms = selectedEnemy.GetComponentsInChildren<PlayMakerFSM>(true);
                for (int f = 0; f < fsms.Length; f++)
                {
                    PlayMakerFSM fsm = fsms[f];
                    if (fsm == null)
                        continue;

                    copiedCount++;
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
            }

            if (copiedCount == 0)
            {
                fightStatus = "The selected bosses did not contain any readable FSMs.";
                return;
            }

            // Do not truncate the dump: a single FSM can exceed 60,000 characters.
            string dump = output.ToString();
            GUIUtility.systemCopyBuffer = dump;
            fightStatus = "Copied " + copiedCount + " FSM(s) from "
                + selectedEnemiesToCopy.Count + " selected boss(es) to clipboard.";
        }

        private static BossTargetAdapter GetBossTargetAdapter(HealthManager enemy)
        {
            if (enemy == null) return null;
            string name = GetHierarchyPath(enemy.transform).ToLowerInvariant();
            if (name.Contains("broken vessel"))
                return new BossTargetAdapter("Broken Vessel", new string[] { "IK Control" },
                    new TargetActionRule[] { new TargetActionRule("FaceObject", "objectB") });
            if (name.Contains("crystal guardian"))
                return new BossTargetAdapter("Crystal Guardian", new string[] { "Beam Miner", "hero_detect" },
                    new TargetActionRule[] {
                        new TargetActionRule("GetAngleToTarget2D", "target"),
                        new TargetActionRule("FaceObject", "objectB"),
                        new TargetActionRule("GetHero", "storeResult")
                    });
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
            if (name.Contains("the collector") || name.Contains("jar collector"))
                return new BossTargetAdapter("The Collector", new string[] { "Control" },
                    new TargetActionRule[] { new TargetActionRule("FaceObject", "objectB") });
            if (name.Contains("dung defender"))
                return new BossTargetAdapter("Dung Defender", new string[] { "Dung Defender" },
                    new TargetActionRule[] { new TargetActionRule("FaceObject", "objectB") });
            if (name.Contains("soul master") || name.Contains("mage lord"))
                return new BossTargetAdapter("Soul Master", new string[] { "Mage Lord" },
                    new TargetActionRule[] {
                        new TargetActionRule("FaceObject", "objectB"),
                        new TargetActionRule("GetAngleToTarget2D", "target"),
                        new TargetActionRule("SetFsmGameObject", "setValue")
                    });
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

            // Keep False Knight selected through the exposed window. During the
            // actual Opened pose its separate Head child is moved down into the
            // arena; in other stagger states the root remains the safe target.
            if (activeFalseKnightStaggerOwner != null)
            {
                bool ownerStillSelected = false;
                foreach (FightOpponentTargetRecord record in fightOpponentRecords)
                    if (record != null && record.enemy == activeFalseKnightStaggerOwner)
                    {
                        ownerStillSelected = true;
                        break;
                    }

                GameObject refreshedAttackTarget = ownerStillSelected
                    && IsValidEnemy(activeFalseKnightStaggerOwner)
                    ? FindExposedFalseKnightAttackTargetObject(activeFalseKnightStaggerOwner)
                    : null;

                if (refreshedAttackTarget != null)
                {
                    if (activeFalseKnightAttackTarget != refreshedAttackTarget)
                        damageBridgeDiagnostics.Add("FALSE KNIGHT TARGET SWITCHED: "
                            + GetHierarchyPath(refreshedAttackTarget.transform)
                            + " | state=" + GetFalseKnightControlState(activeFalseKnightStaggerOwner)
                            + " | position=" + refreshedAttackTarget.transform.position);

                    activeFalseKnightAttackTarget = refreshedAttackTarget;
                    return activeFalseKnightStaggerOwner;
                }

                ReleaseFalseKnightHeadLock();
            }

            // An exposed False Knight always outranks distance-based target selection,
            // including when another opponent is closer.
            foreach (FightOpponentTargetRecord record in fightOpponentRecords)
            {
                if (record == null || !IsValidEnemy(record.enemy))
                    continue;

                GameObject exposedAttackTarget =
                    FindExposedFalseKnightAttackTargetObject(record.enemy);
                if (exposedAttackTarget == null)
                    continue;

                activeFalseKnightStaggerOwner = record.enemy;
                activeFalseKnightAttackTarget = exposedAttackTarget;
                damageBridgeDiagnostics.Add("FALSE KNIGHT EXPOSED TARGET LOCKED: "
                    + record.enemy.gameObject.name
                    + " | target=" + GetHierarchyPath(exposedAttackTarget.transform)
                    + " | state=" + GetFalseKnightControlState(record.enemy)
                    + " | target position=" + exposedAttackTarget.transform.position);
                return record.enemy;
            }

            HealthManager nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (FightOpponentTargetRecord record in fightOpponentRecords)
            {
                if (record == null || !IsValidEnemy(record.enemy))
                    continue;

                float distance = Vector2.Distance(selectedTarget.transform.position,
                    record.enemy.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = record.enemy;
                }
            }

            return nearest;
        }

        private void ReleaseFalseKnightHeadLock()
        {
            if (activeFalseKnightStaggerOwner != null)
                damageBridgeDiagnostics.Add("FALSE KNIGHT EXPOSED TARGET RELEASED: "
                    + activeFalseKnightStaggerOwner.gameObject.name
                    + " | last target=" + (activeFalseKnightAttackTarget != null
                        ? GetHierarchyPath(activeFalseKnightAttackTarget.transform) : "none")
                    + " | boss left its exposed/knockdown states and began recovery.");

            activeFalseKnightStaggerOwner = null;
            activeFalseKnightAttackTarget = null;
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
            spawnedAttackOwners.Clear();
            RemoveDamageBridges();
            damageBridgeDiagnostics.Clear();
            damageBridgeDiagnostics.Add("TARGET ADAPTER: attacker=" + selectedTarget.gameObject.name
                + " | profile=" + attackerBindings.adapterName
                + " | references=" + attackerBindings.bindings.Count);
            foreach (FightOpponentTargetRecord targetRecord in configuredTargets)
                damageBridgeDiagnostics.Add("TARGET ADAPTER: opponent=" + targetRecord.enemy.gameObject.name
                    + " | profile=" + targetRecord.targetBindings.adapterName
                    + " | references=" + targetRecord.targetBindings.bindings.Count);

            int bridges = InstallDamageBridges(selectedTarget.gameObject,
                configuredTargets.Count == 1 ? nearest : null);
            foreach (FightOpponentTargetRecord record in configuredTargets)
                bridges += InstallDamageBridges(record.enemy.gameObject, selectedTarget);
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
                + nearest.gameObject.name + ". Adapter: " + attackerBindings.adapterName
                + " (" + attackerBindings.bindings.Count + " target refs). Damage bridges: " + bridges;
            if (bridges == 0) fightStatus += " (no compatible DamageHero/collider pairs found)";
            return true;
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

                string sourcePath = GetHierarchyPath(source.transform);
                Collider2D sameObjectCollider = source.GetComponent<Collider2D>();
                if (!IsDamageBridgeAttackCollider(sameObjectCollider))
                {
                    damageBridgeDiagnostics.Add("BRIDGE SKIPPED: " + sourcePath
                        + " | reason=body/state/sensor collider; not a dedicated attack hitbox");
                    continue;
                }
                Collider2D parentCollider = source.GetComponentInParent<Collider2D>();
                Collider2D[] childColliders = source.GetComponentsInChildren<Collider2D>(true);
                DamageEnemies existingDamage = source.GetComponent<DamageEnemies>();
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
                IgnoreOwnerCollisionPairs(sameObjectCollider, damageOwner);
                int balancedDamage = GetBalancedAttackDamage(
                    source, source.gameObject, damageOwner, damageTarget);
                damage.attackType = AttackTypes.Generic;
                damage.damageDealt = balancedDamage;
                damage.ignoreInvuln = false;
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
                    + " | IgnoreInvulnerable=false"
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
            bool bossAttackTagged = false;
            try
            {
                bossAttackTagged = attackCollider.gameObject.CompareTag("Boss Attack");
            }
            catch
            {
                // The custom tag may not exist in every scene.
            }

            return bossAttackTagged
                || attackName.Contains("shockwave wave")
                || attackName.Contains("thread")
                || attackName.Contains("silk")
                || attackName.Contains("spike")
                || attackName.Contains("barb")
                || attackName.Contains("needle")
                || attackName.Contains("trap");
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

                private HealthManager ResolveSpawnedAttackOwner(Collider2D sourceCollider, out float ownerDistance)
        {
            ownerDistance = float.MaxValue;
            if (sourceCollider == null || selectedTarget == null) return null;
            Transform t = sourceCollider.transform;
            if (t == selectedTarget.transform || t.IsChildOf(selectedTarget.transform))
            {
                ownerDistance = Vector2.Distance(t.position, selectedTarget.transform.position);
                return selectedTarget;
            }
            HealthManager parented = FindOpponentForTransform(t);
            if (parented != null)
            {
                ownerDistance = Vector2.Distance(t.position, parented.transform.position);
                return parented;
            }

            string path = GetHierarchyPath(t).ToLowerInvariant();
            bool bossAttackTagged = false;
            try
            {
                bossAttackTagged = sourceCollider.CompareTag("Boss Attack");
            }
            catch
            {
                // A missing custom tag should not break attack-owner resolution.
            }

            bool looksLikeBarbTrap = bossAttackTagged || path.Contains("barb")
                || path.Contains("needle") || path.Contains("trap");
            if (path.Contains("hornet sentinel barb"))
            {
                if (IsSentinelHornet(selectedTarget))
                {
                    ownerDistance = Vector2.Distance(t.position, selectedTarget.transform.position);
                    return selectedTarget;
                }
                foreach (FightOpponentTargetRecord record in fightOpponentRecords)
                    if (record != null && IsValidEnemy(record.enemy)
                        && IsSentinelHornet(record.enemy))
                    {
                        ownerDistance = Vector2.Distance(t.position, record.enemy.transform.position);
                        return record.enemy;
                    }
            }

            if (looksLikeBarbTrap)
            {
                // Sentinel creates its barbs during this exact FSM state. Prefer
                // that source over proximity, which can incorrectly assign a trap
                // to the opponent when they walk near a stationary barb.
                if (IsSentinelHornet(selectedTarget)
                    && FighterHasFsmState(selectedTarget, "Control", "Barb Throw"))
                {
                    ownerDistance = Vector2.Distance(t.position, selectedTarget.transform.position);
                    return selectedTarget;
                }

                foreach (FightOpponentTargetRecord record in fightOpponentRecords)
                {
                    if (record != null && IsValidEnemy(record.enemy)
                        && IsSentinelHornet(record.enemy)
                        && FighterHasFsmState(record.enemy, "Control", "Barb Throw"))
                    {
                        ownerDistance = Vector2.Distance(t.position, record.enemy.transform.position);
                        return record.enemy;
                    }
                }
            }

            if (path.Contains("shockwave spurt"))
            {
                // False Knight creates detached Shockwave Spurt objects. They have
                // no parent link, and proximity can misidentify Hornet as their
                // owner while she is standing beside the spawned wave.
                if (IsFalseKnight(selectedTarget))
                {
                    ownerDistance = Vector2.Distance(t.position, selectedTarget.transform.position);
                    return selectedTarget;
                }
                foreach (FightOpponentTargetRecord r in fightOpponentRecords)
                    if (r != null && IsValidEnemy(r.enemy) && IsFalseKnight(r.enemy))
                    {
                        ownerDistance = Vector2.Distance(t.position, r.enemy.transform.position);
                        return r.enemy;
                    }
            }

            if (path.Contains("shockwave wave"))
            {
                if (FighterHasFsmState(selectedTarget, "FalseyControl", "S Attack Recover")
                    || IsFalseKnight(selectedTarget))
                {
                    ownerDistance = Vector2.Distance(t.position, selectedTarget.transform.position);
                    return selectedTarget;
                }
                foreach (FightOpponentTargetRecord r in fightOpponentRecords)
                    if (r != null && IsValidEnemy(r.enemy) && IsFalseKnight(r.enemy)
                        && (FighterHasFsmState(r.enemy, "FalseyControl", "S Attack Recover")
                            || IsFalseKnight(r.enemy)))
                    {
                        ownerDistance = Vector2.Distance(t.position, r.enemy.transform.position);
                        return r.enemy;
                    }
            }

            Vector2 p = sourceCollider.bounds.center;
            Rigidbody2D body = sourceCollider.attachedRigidbody;
            if (body == null) body = sourceCollider.GetComponentInParent<Rigidbody2D>();
            HealthManager projected = null;
            float bestProjection = float.NegativeInfinity;
            if (body != null && body.velocity.sqrMagnitude >= 25f)
            {
                Vector2 dir = body.velocity.normalized;
                float dot = Vector2.Dot((Vector2)selectedTarget.transform.position - p, dir);
                if (dot <= 0f) { projected = selectedTarget; bestProjection = dot; }
                foreach (FightOpponentTargetRecord r in fightOpponentRecords)
                {
                    if (r == null || !IsValidEnemy(r.enemy)) continue;
                    dot = Vector2.Dot((Vector2)r.enemy.transform.position - p, dir);
                    if (dot <= 0f && dot > bestProjection) { projected = r.enemy; bestProjection = dot; }
                }
            }
            if (projected != null)
            {
                ownerDistance = Vector2.Distance(p, projected.transform.position);
                return ownerDistance <= 20f ? projected : null;
            }

            HealthManager nearest = selectedTarget;
            float nearestDistance = Vector2.Distance(p, selectedTarget.transform.position);
            foreach (FightOpponentTargetRecord r in fightOpponentRecords)
            {
                if (r == null || !IsValidEnemy(r.enemy)) continue;
                float d = Vector2.Distance(p, r.enemy.transform.position);
                if (d < nearestDistance) { nearestDistance = d; nearest = r.enemy; }
            }
            if (nearestDistance > 20f) return null;
            ownerDistance = nearestDistance;
            return nearest;
        }

                private void ScanSpawnedAttackObjects()
        {
            if (!fightTestActive || selectedTarget == null || fightOpponent == null || Time.unscaledTime < nextSpawnedAttackScan) return;
            nextSpawnedAttackScan = Time.unscaledTime + 0.05f;
            Collider2D[] colliders = UnityEngine.Object.FindObjectsOfType<Collider2D>();
            foreach (Collider2D c in colliders)
            {
                if (c == null || !c.enabled || !c.gameObject.activeInHierarchy) continue;
                Transform t = c.transform;
                if (IsCombatSensorCollider(c))
                    continue;

                HealthManager parentedOpponent = FindOpponentForTransform(t);
                bool fighterRoot = t == selectedTarget.transform
                    || (parentedOpponent != null && t == parentedOpponent.transform);
                if (fighterRoot) continue;

                DamageHero dh = c.GetComponent<DamageHero>();
                if (dh == null) dh = c.GetComponentInParent<DamageHero>();
                if (dh == null) dh = c.GetComponentInChildren<DamageHero>(true);
                bool fallback = IsSupportedDamageFallbackAttack(c);
                bool belongsToSelected = t == selectedTarget.transform || t.IsChildOf(selectedTarget.transform);
                bool belongsToOpponent = parentedOpponent != null;
                if ((belongsToSelected || belongsToOpponent) && c.GetComponent<DamageBridgeContactProbe>() != null) continue;

                string objectName = c.gameObject.name;
                bool looksLikeAttack = (IsDamageBridgeAttackCollider(c) || fallback)
                    && (objectName.IndexOf("(Clone)", StringComparison.OrdinalIgnoreCase) >= 0
                        || objectName.IndexOf("Shockwave", StringComparison.OrdinalIgnoreCase) >= 0
                        || fallback || dh != null || c.gameObject.layer == 17
                        || c.gameObject.layer == 22);
                if (!looksLikeAttack) continue;

                float ownerDistance;
                HealthManager owner;
                if (!spawnedAttackOwners.TryGetValue(c, out owner) || owner == null)
                {
                    owner = ResolveSpawnedAttackOwner(c, out ownerDistance);
                    if (owner != null)
                        spawnedAttackOwners[c] = owner;
                }
                else
                {
                    // Detached traps/projectiles keep the identity of the fighter
                    // that spawned them. Never reassign ownership just because an
                    // opponent walks closer to a stationary attack.
                    ownerDistance = Vector2.Distance(c.bounds.center, owner.transform.position);
                }
                if (owner == null) continue;
                HealthManager target = owner == selectedTarget ? GetNearestFightOpponent() : selectedTarget;
                if (target == null) continue;
                int id = c.GetInstanceID();
                bool firstInspection = inspectedSpawnedAttackColliders.Add(id);
                if (firstInspection && runtimeHitboxScanner != null)
                    runtimeHitboxScanner.RecordSpawnedAttackInspection(c, dh, ownerDistance, owner == selectedTarget, target);
                if (dh == null && !fallback)
                {
                    if (firstInspection)
                    {
                        string msg = "SPAWNED BRIDGE SKIPPED: " + GetHierarchyPath(c.transform)
                            + " | reason=no DamageHero and no recognized fallback | owner=" + owner.gameObject.name
                            + " | mapped target=" + target.gameObject.name;
                        damageBridgeDiagnostics.Add(msg);
                        if (runtimeHitboxScanner != null) runtimeHitboxScanner.RecordDynamicBridge(msg);
                    }
                    continue;
                }
                if (bridgedSpawnedAttackColliders.Contains(id)) continue;
                InstallSpawnedDamageBridge(dh, c, owner, target);
                if (c.GetComponent<DamageEnemies>() != null) bridgedSpawnedAttackColliders.Add(id);
            }
        }

        private void InstallSpawnedDamageBridge(DamageHero source, Collider2D sourceCollider,
            HealthManager damageOwner, HealthManager damageTarget)
        {
            if (sourceCollider == null || damageOwner == null || damageTarget == null
                || (!IsDamageBridgeAttackCollider(sourceCollider)
                    && !IsSupportedDamageFallbackAttack(sourceCollider)))
                return;

            IgnoreOwnerCollisionPairs(sourceCollider, damageOwner);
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
            damage.attackType = AttackTypes.Generic;
            damage.damageDealt = balancedDamage;
            // Keep HealthManager's normal post-hit cooldown for every attack.
            // DamageEnemies otherwise re-hits every overlapping collider every
            // physics tick when IgnoreInvulnerable is true.
            damage.ignoreInvuln = false;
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
                + " | IgnoreInvulnerable=" + damage.ignoreInvuln;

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

        internal static bool IsDamageBridgeAttackCollider(Collider2D collider)
        {
            if (collider == null || IsCombatSensorCollider(collider))
                return false;

            int layer = collider.gameObject.layer;
            if (layer == 17 || layer == 22)
                return true;

            string path = GetHierarchyPath(collider.transform).ToLowerInvariant();
            return collider.isTrigger && path.Contains("dstab damage");
        }

        internal static bool IsCombatSensorCollider(Collider2D collider)
        {
            if (collider == null)
                return false;

            string name = GetHierarchyPath(collider.transform).ToLowerInvariant();
            return name.Contains("range") || name.Contains("check")
                || name.Contains("refight");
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

        private static bool TryWriteFsmValue(object variable, object newValue)
        {
            if (variable == null || newValue == null)
                return false;

            Type type = variable.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            try
            {
                PropertyInfo property = type.GetProperty("Value", flags);
                if (property != null && property.CanWrite)
                {
                    property.SetValue(variable, newValue, null);
                    object check = ReadMember(variable, "Value", "value");
                    return check != null && check.Equals(newValue);
                }

                for (Type current = type; current != null && current != typeof(object);
                    current = current.BaseType)
                {
                    FieldInfo field = current.GetField("value", flags | BindingFlags.DeclaredOnly)
                        ?? current.GetField("Value", flags | BindingFlags.DeclaredOnly);
                    if (field != null)
                    {
                        field.SetValue(variable, newValue);
                        object check = ReadMember(variable, "Value", "value");
                        return check != null && check.Equals(newValue);
                    }
                }
            }
            catch (Exception ex)
            {
                Modding.Logger.Log("[EnemyFighting] Could not write FSM variable: " + ex.GetType().Name);
            }

            return false;
        }

        private static bool IsSentinelHornet(HealthManager fighter)
        {
            if (fighter == null)
                return false;

            string path = GetHierarchyPath(fighter.transform);
            return path.IndexOf("Hornet", StringComparison.OrdinalIgnoreCase) >= 0
                && path.IndexOf("Sentinel", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void SuppressSentinelRunAway(HealthManager fighter)
        {
            if (!IsHornet(fighter))
                return;

            // Hornet variants can have a child trigger named "Run Away Check".
            // Disable only that sensor while the False Knight exposed-target lock
            // is active; keep evade sensors and normal combat movement intact.
            Transform[] transforms = fighter.GetComponentsInChildren<Transform>(true);
            foreach (Transform child in transforms)
            {
                if (child == null || child == fighter.transform
                    || child.name.IndexOf("Run Away Check", StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                // Disable the trigger collider so it cannot generate a new ENTER event.
                Collider2D[] colliders = child.GetComponentsInChildren<Collider2D>(true);
                foreach (Collider2D collider in colliders)
                {
                    if (collider == null)
                        continue;

                    bool alreadyTracked = false;
                    foreach (ColliderEnabledRecord record in disabledRunAwaySensorColliders)
                        if (record != null && record.collider == collider)
                        {
                            alreadyTracked = true;
                            break;
                        }

                    if (!alreadyTracked)
                    {
                        disabledRunAwaySensorColliders.Add(new ColliderEnabledRecord
                        {
                            collider = collider,
                            originalEnabled = collider.enabled
                        });
                    }

                    if (collider.enabled)
                        collider.enabled = false;
                }

                // Disabling only the collider is insufficient if the child FSM has
                // already received ENTER or retained a pending state. Pause that FSM
                // too while Hornet is explicitly attacking the exposed head.
                PlayMakerFSM[] runAwayFsms = child.GetComponentsInChildren<PlayMakerFSM>(true);
                foreach (PlayMakerFSM runAwayFsm in runAwayFsms)
                {
                    if (runAwayFsm == null)
                        continue;

                    bool alreadyTracked = false;
                    foreach (FsmEnabledRecord record in disabledRunAwaySensorFsms)
                        if (record != null && record.fsm == runAwayFsm)
                        {
                            alreadyTracked = true;
                            break;
                        }

                    if (!alreadyTracked)
                    {
                        disabledRunAwaySensorFsms.Add(new FsmEnabledRecord
                        {
                            fsm = runAwayFsm,
                            originalEnabled = runAwayFsm.enabled
                        });
                    }

                    if (runAwayFsm.enabled)
                        runAwayFsm.enabled = false;
                }
            }

            // Clear a stale true value every frame while the head target is active.
            // Restore the original value when Hornet stops targeting the head.
            PlayMakerFSM[] fsms = fighter.GetComponentsInChildren<PlayMakerFSM>(true);
            foreach (PlayMakerFSM fsm in fsms)
            {
                if (fsm == null || !string.Equals(fsm.FsmName, "Control",
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                object fsmData = ReadMember(fsm, "Fsm", "fsm");
                object variables = ReadMember(fsmData, "Variables", "FsmVariables", "variables");
                object boolVariables = ReadMember(variables, "BoolVariables", "boolVariables");
                foreach (object variable in ToObjectList(boolVariables))
                {
                    object variableNameValue = ReadMember(variable, "Name", "name");
                    string variableName = variableNameValue != null
                        ? variableNameValue.ToString() : null;
                    if (!string.Equals(variableName, "Run Away Check",
                        StringComparison.OrdinalIgnoreCase))
                        continue;

                    object current = ReadMember(variable, "Value", "value");
                    if (!(current is bool))
                        continue;

                    bool tracked = false;
                    foreach (FsmBoolOverrideRecord record in fsmBoolOverrides)
                        if (record != null && ReferenceEquals(record.variable, variable))
                        {
                            tracked = true;
                            break;
                        }

                    if (!tracked)
                    {
                        fsmBoolOverrides.Add(new FsmBoolOverrideRecord
                        {
                            variable = variable,
                            originalValue = (bool)current
                        });
                    }

                    if ((bool)current)
                        TryWriteFsmValue(variable, false);
                }
            }
        }

        private void UpdateHeadTargetRunAwaySuppression()
        {
            bool targetingExposedHead = fightTestActive
                && selectedTarget != null
                && activeFalseKnightStaggerOwner != null
                && activeFalseKnightAttackTarget != null
                && IsValidEnemy(activeFalseKnightStaggerOwner)
                && activeFalseKnightAttackTarget.name.Equals("Head",
                    StringComparison.OrdinalIgnoreCase)
                && activeFalseKnightAttackTarget.transform.IsChildOf(
                    activeFalseKnightStaggerOwner.transform);

            if (targetingExposedHead)
                SuppressSentinelRunAway(selectedTarget);
            else
                RestoreSentinelRunAwayOverrides();
        }

        private void RestoreSentinelRunAwayOverrides()
        {
            foreach (ColliderEnabledRecord record in disabledRunAwaySensorColliders)
                if (record != null && record.collider != null)
                    record.collider.enabled = record.originalEnabled;
            disabledRunAwaySensorColliders.Clear();

            foreach (FsmEnabledRecord record in disabledRunAwaySensorFsms)
                if (record != null && record.fsm != null)
                    record.fsm.enabled = record.originalEnabled;
            disabledRunAwaySensorFsms.Clear();

            foreach (FsmBoolOverrideRecord record in fsmBoolOverrides)
                if (record != null && record.variable != null)
                    TryWriteFsmValue(record.variable, record.originalValue);
            fsmBoolOverrides.Clear();
        }

        private void IgnoreOwnerCollisionPairs(Collider2D attackCollider, HealthManager owner)
        {
            if (attackCollider == null || owner == null)
                return;

            Collider2D[] ownerColliders = owner.GetComponentsInChildren<Collider2D>(true);
            foreach (Collider2D ownerCollider in ownerColliders)
            {
                if (ownerCollider == null || ownerCollider == attackCollider)
                    continue;

                bool alreadyTracked = false;
                foreach (OwnerCollisionIgnoreRecord record in ownerCollisionIgnoreRecords)
                    if (record != null && record.attackCollider == attackCollider
                        && record.ownerCollider == ownerCollider)
                    {
                        alreadyTracked = true;
                        break;
                    }

                if (alreadyTracked)
                    continue;

                try
                {
                    bool wasIgnored = Physics2D.GetIgnoreCollision(attackCollider, ownerCollider);
                    ownerCollisionIgnoreRecords.Add(new OwnerCollisionIgnoreRecord
                    {
                        attackCollider = attackCollider,
                        ownerCollider = ownerCollider,
                        originalIgnored = wasIgnored
                    });

                    if (!wasIgnored)
                        Physics2D.IgnoreCollision(attackCollider, ownerCollider, true);
                }
                catch (Exception ex)
                {
                    Modding.Logger.Log("[EnemyFighting] Could not filter an owner's attack collider: "
                        + ex.GetType().Name);
                }
            }
        }

        private void RestoreOwnerCollisionPairs()
        {
            foreach (OwnerCollisionIgnoreRecord record in ownerCollisionIgnoreRecords)
            {
                if (record == null || record.attackCollider == null || record.ownerCollider == null)
                    continue;

                try
                {
                    Physics2D.IgnoreCollision(record.attackCollider, record.ownerCollider,
                        record.originalIgnored);
                }
                catch
                {
                    // Colliders can be destroyed with pooled attacks before the fight stops.
                }
            }

            ownerCollisionIgnoreRecords.Clear();
        }

        internal static string GetFalseKnightControlState(HealthManager fighter)
        {
            if (fighter == null || !IsFalseKnight(fighter))
                return "(not False Knight)";

            PlayMakerFSM[] fsms = fighter.GetComponentsInChildren<PlayMakerFSM>(true);
            foreach (PlayMakerFSM fsm in fsms)
            {
                if (fsm == null || !string.Equals(fsm.FsmName, "FalseyControl",
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                return GetCurrentState(ReadMember(fsm, "Fsm", "fsm"));
            }

            return "(FalseyControl missing)";
        }

        internal static bool IsFalseKnightStaggered(HealthManager fighter)
        {
            string state = GetFalseKnightControlState(fighter);
            return string.Equals(state, "Stun Start", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Stun Turn L", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Stun Turn R", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Stun In Air", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Stun Land", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Roll End", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Open Uuup", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Opened", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Opened 2", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Hit", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Hit 2", StringComparison.OrdinalIgnoreCase);
        }

        internal static HealthManager FindExposedFalseKnightTarget(HealthManager fighter)
        {
            return IsFalseKnightStaggered(fighter) ? fighter : null;
        }

        internal static GameObject FindExposedFalseKnightAttackTargetObject(HealthManager fighter)
        {
            if (!IsFalseKnightStaggered(fighter))
                return null;

            string state = GetFalseKnightControlState(fighter);
            if (string.Equals(state, "Opened", StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, "Opened 2", StringComparison.OrdinalIgnoreCase))
            {
                Transform head = null;
                Transform[] descendants = fighter.GetComponentsInChildren<Transform>(true);
                foreach (Transform child in descendants)
                {
                    if (child != null && child != fighter.transform
                        && string.Equals(child.name, "Head", StringComparison.OrdinalIgnoreCase))
                    {
                        head = child;
                        break;
                    }
                }

                if (head != null && head.gameObject.activeInHierarchy)
                {
                    Collider2D headCollider = head.GetComponent<Collider2D>();
                    if (headCollider == null)
                        headCollider = head.GetComponentInChildren<Collider2D>(true);

                    float horizontalOffset = Mathf.Abs(head.position.x - fighter.transform.position.x);
                    float verticalOffset = Mathf.Abs(head.position.y - fighter.transform.position.y);
                    if (headCollider != null && headCollider.enabled
                        && headCollider.gameObject.activeInHierarchy
                        && horizontalOffset <= 12f && verticalOffset <= 20f)
                    {
                        // The Head FSM initializes its own health_manager HP to 40.
                        // Keep it at one during the exposed window so the next hit
                        // on the actual head ends the phase immediately.
                        HealthManager headHealth = head.GetComponent<HealthManager>();
                        if (headHealth != null && headHealth.hp > 1)
                            headHealth.hp = 1;

                        return head.gameObject;
                    }
                }
            }

            // Before the Head child is lowered into the arena, keep the root as the
            // navigation target. Never chase its parked off-screen transform.
            return fighter.gameObject;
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
            string name = GetAttackName(source, attackObject);
            bool falseKnight = IsFalseKnight(damageOwner);
            int damage;
            if (falseKnight && name.Contains("/hitter")) damage = 7;
            else if (falseKnight && name.Contains("shockwave")) damage = UnityEngine.Random.Range(4, 6);
            else if (falseKnight && name.Contains("spike")) damage = 5;
            else if (falseKnight && (name.Contains("armour smash") || name.Contains("armor smash") || name.Contains("overhead slam"))) damage = 7;
            else if (name.Contains("shockwave") || name.Contains("spike")) damage = 5;
            else if (name.Contains("armour smash") || name.Contains("armor smash") || name.Contains("overhead slam")) damage = 6;
            else if (name.Contains("sphere") || name.Contains("thread") || name.Contains("silk")
                || name.Contains("projectile") || name.Contains("orb") || name.Contains("beam")) damage = 4;
            else damage = 3;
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
            runtimeHitboxScanner.Configure(attacker, target, selectedOpponents, bridgeDiagnostics);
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

        private sealed class OwnerCollisionIgnoreRecord
        {
            public Collider2D attackCollider;
            public Collider2D ownerCollider;
            public bool originalIgnored;
        }

        private sealed class ColliderEnabledRecord
        {
            public Collider2D collider;
            public bool originalEnabled;
        }

        private sealed class FsmEnabledRecord
        {
            public PlayMakerFSM fsm;
            public bool originalEnabled;
        }

        private sealed class FsmBoolOverrideRecord
        {
            public object variable;
            public bool originalValue;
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
            if (!fightTestActive || selectedTarget == null || selectedFighterBindings == null)
                return false;

            HealthManager nearest = GetNearestFightOpponent();
            if (nearest == null)
                return false;

            fightOpponent = nearest;
            GameObject targetObject = nearest.gameObject;
            if (activeFalseKnightStaggerOwner == nearest
                && activeFalseKnightAttackTarget != null)
            {
                // During Opened, this is the separate Head child at its lowered,
                // attackable position. In earlier stagger states it remains the root.
                targetObject = activeFalseKnightAttackTarget;
            }

            bool allSet = SetTargetBindingSet(selectedFighterBindings, targetObject);
            foreach (FightOpponentTargetRecord record in fightOpponentRecords)
            {
                if (record != null && IsValidEnemy(record.enemy)
                    && !SetTargetBindingSet(record.targetBindings, selectedTarget.gameObject))
                    allSet = false;
            }

            return allSet;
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

                private static readonly string[,] BossRoomDestinations = new string[,]
        {
            { "Nailmaster Mato & Oro", "GG_Nailmasters" },
            { "Broken Vessel", "GG_Broken_Vessel" },
            { "Crystal Guardian", "GG_Crystal_Guardian" },
            { "False Knight", "GG_False_Knight" },
            { "Gruz Mother", "Crossroads_04" },
            { "Hive Knight", "GG_Hive_Knight" },
            { "Hornet Sentinel", "GG_Hornet_2" },
            { "Mantis Lords", "GG_Mantis_Lords" },
            { "Nosk", "GG_Nosk" },
            { "Traitor Lord", "Fungus3_23_boss" },
            { "Watcher Knights", "GG_Watcher_Knights" },
            { "Brooding Mawlek", "GG_Brooding_Mawlek" },
            { "The Collector", "GG_Collector" },
            { "Dung Defender", "GG_Dung_Defender" },
            { "Soul Master", "GG_Soul_Master" },
            { "Soul Warrior", "GG_Mage_Knight" }
        };

        private void DrawBossRoomControls()
        {
            GUILayout.BeginVertical("box");
            GUILayout.Label("Boss Rooms — click a room to teleport");

            int roomCount = BossRoomDestinations.GetLength(0);
            for (int i = 0; i < roomCount; i += 2)
            {
                GUILayout.BeginHorizontal();

                if (GUILayout.Button(BossRoomDestinations[i, 0], GUILayout.ExpandWidth(true)))
                    TeleportToBossRoom(i);

                if (i + 1 < roomCount)
                {
                    if (GUILayout.Button(BossRoomDestinations[i + 1, 0], GUILayout.ExpandWidth(true)))
                        TeleportToBossRoom(i + 1);
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.Label(bossRoomStatus);
            GUILayout.EndVertical();
        }

        private void TeleportToBossRoom(int index)
        {
            if (index < 0 || index >= BossRoomDestinations.GetLength(0))
                return;

            GameManager gameManager = GameManager.UnsafeInstance;
            if (gameManager == null)
                gameManager = GameManager.instance;

            if (gameManager == null)
            {
                bossRoomStatus = "Teleport failed: GameManager was not found.";
                return;
            }

            if (gameManager.IsInSceneTransition || gameManager.IsLoadingSceneTransition)
            {
                bossRoomStatus = "A scene transition is already in progress.";
                return;
            }

            string roomName = BossRoomDestinations[index, 0];
            string sceneName = BossRoomDestinations[index, 1];
            string activeSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

            if (string.Equals(activeSceneName, sceneName, StringComparison.OrdinalIgnoreCase))
            {
                bossRoomStatus = "Already in " + roomName + ".";
                return;
            }

            try
            {
                gameManager.BeginSceneTransition(new GameManager.SceneLoadInfo
                {
                    SceneName = sceneName,
                    EntryGateName = "left1",
                    EntryDelay = 0f,
                    Visualization = GameManager.SceneLoadVisualizations.Default,
                    PreventCameraFadeOut = false,
                    WaitForSceneTransitionCameraFade = false,
                    AlwaysUnloadUnusedAssets = false
                });

                bossRoomStatus = "Teleporting to " + roomName + " (" + sceneName + ")...";
                Modding.Logger.Log("[EnemyFighting] Teleporting to boss room: "
                    + roomName + " / " + sceneName + ".");
            }
            catch (Exception ex)
            {
                bossRoomStatus = "Teleport failed: " + ex.GetType().Name + ": " + ex.Message;
                Modding.Logger.Log("[EnemyFighting] Boss room teleport failed: "
                    + ex.GetType().Name + ": " + ex.Message);
            }
        }

        private void DrawBossSpawnerControls()
        {
            int bossCount = EnemyFightingMod.BossDefinitions.GetLength(0);
            string selectedName = selectedBossIndex >= 0 && selectedBossIndex < bossCount
                ? EnemyFightingMod.BossDefinitions[selectedBossIndex, 0]
                : "Select a boss";

            GUILayout.Space(6f);
            GUILayout.Label("Boss Spawner");

            if (GUILayout.Button((showBossDropdown ? "Hide Boss List: " : "Choose Boss: ")
                + selectedName))
                showBossDropdown = !showBossDropdown;

            if (showBossDropdown)
            {
                for (int i = 0; i < bossCount; i++)
                {
                    string bossName = EnemyFightingMod.BossDefinitions[i, 0];
                    int required = EnemyFightingMod.GetRequiredPrefabCount(bossName);
                    int loaded = EnemyFightingMod.GetLoadedPrefabCount(bossName);
                    bool ready = required > 0 && loaded == required;
                    string label = (i == selectedBossIndex ? "Selected: " : "")
                        + bossName + (ready ? "" : " [" + loaded + "/" + required + " loaded]");

                    if (GUILayout.Button(label))
                    {
                        selectedBossIndex = i;
                        showBossDropdown = false;
                    }
                }
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Spawn Selected"))
                SpawnSelectedBoss();
            if (GUILayout.Button("Clear All Spawned"))
                ClearAllSpawnedBosses();
            GUILayout.EndHorizontal();

            int totalLoaded = 0;
            foreach (List<GameObject> group in EnemyFightingMod.BossPrefabs.Values)
                if (group != null)
                    totalLoaded += group.Count;

            GUILayout.Label("Ready: " + EnemyFightingMod.GetFullyLoadedBossCount()
                + "/" + bossCount + " contestants    Prefabs: " + totalLoaded
                + "/" + EnemyFightingMod.BossPrefabRequests.GetLength(0)
                + "    Spawned: " + CountSpawnedBosses());
            GUILayout.Label(bossSpawnStatus);
        }

        private IEnumerator KeepDungDefenderGravityUntilGrounded(GameObject spawned)
        {
            if (spawned == null)
                yield break;

            Rigidbody2D body = spawned.GetComponent<Rigidbody2D>();
            if (body == null)
                body = spawned.GetComponentInChildren<Rigidbody2D>(true);

            if (body == null)
            {
                bossSpawnStatus = "Dung Defender spawned, but no Rigidbody2D was found to apply gravity.";
                yield break;
            }

            while (spawned != null && body != null && spawned.activeInHierarchy)
            {
                HealthManager health = spawned.GetComponent<HealthManager>();
                if (health != null && health.hp <= 0)
                    yield break;

                // Keep the body falling normally while its startup FSM is still
                // transitioning. Once it reaches the floor, its own FSM regains control.
                body.simulated = true;
                body.isKinematic = false;
                body.gravityScale = 1f;

                yield return new WaitForFixedUpdate();

                if (spawned == null || body == null || !spawned.activeInHierarchy)
                    yield break;

                if (IsDungDefenderGrounded(spawned, body))
                {
                    bossSpawnStatus = "Dung Defender reached the floor; his FSM now controls gravity.";
                    yield break;
                }
            }
        }

        private static bool IsDungDefenderGrounded(GameObject spawned, Rigidbody2D body)
        {
            Collider2D[] colliders = spawned.GetComponentsInChildren<Collider2D>(true);
            Bounds bounds = new Bounds();
            bool hasBodyCollider = false;

            foreach (Collider2D collider in colliders)
            {
                if (collider == null || !collider.enabled || collider.isTrigger
                    || collider.attachedRigidbody != body)
                    continue;

                if (!hasBodyCollider)
                {
                    bounds = collider.bounds;
                    hasBodyCollider = true;
                }
                else
                {
                    bounds.Encapsulate(collider.bounds);
                }
            }

            if (!hasBodyCollider)
                return body.IsTouchingLayers();

            float[] samplePoints = new float[] { 0.2f, 0.5f, 0.8f };
            foreach (float sample in samplePoints)
            {
                Vector2 origin = new Vector2(
                    bounds.min.x + bounds.size.x * sample,
                    bounds.min.y + 0.025f);
                RaycastHit2D[] hits = Physics2D.RaycastAll(
                    origin, Vector2.down, 0.16f);

                foreach (RaycastHit2D hit in hits)
                {
                    if (hit.collider == null || hit.collider.isTrigger)
                        continue;

                    Transform hitTransform = hit.collider.transform;
                    if (hitTransform == spawned.transform
                        || hitTransform.IsChildOf(spawned.transform))
                        continue;

                    return true;
                }
            }

            return false;
        }

        private int CountSpawnedBosses()
        {
            int count = 0;
            for (int i = spawnedBossObjects.Count - 1; i >= 0; i--)
            {
                if (spawnedBossObjects[i] == null)
                    spawnedBossObjects.RemoveAt(i);
                else
                    count++;
            }

            return count;
        }

        private void SpawnSelectedBoss()
        {
            if (fightTestActive)
            {
                bossSpawnStatus = "Stop the current fight before spawning another boss.";
                return;
            }

            int bossCount = EnemyFightingMod.BossDefinitions.GetLength(0);
            if (selectedBossIndex < 0 || selectedBossIndex >= bossCount)
            {
                bossSpawnStatus = "Choose a boss first.";
                return;
            }

            string bossName = EnemyFightingMod.BossDefinitions[selectedBossIndex, 0];
            string fixerName = EnemyFightingMod.BossDefinitions[selectedBossIndex, 1];

            List<GameObject> prefabs;
            if (!EnemyFightingMod.BossPrefabs.TryGetValue(bossName, out prefabs)
                || prefabs == null
                || prefabs.Count != EnemyFightingMod.GetRequiredPrefabCount(bossName))
            {
                bossSpawnStatus = bossName + " is missing one or more prefabs. Check ModLog.txt.";
                return;
            }

            HeroController hero = HeroController.instance;
            Vector3 origin = hero != null ? hero.transform.position : Vector3.zero;
            float spacing = 3.2f;
            float firstOffset = -((prefabs.Count - 1) * spacing) / 2f;
            List<GameObject> created = new List<GameObject>();
            for (int i = 0; i < prefabs.Count; i++)
            {
                GameObject prefab = prefabs[i];
                if (prefab == null)
                {
                    for (int j = 0; j < created.Count; j++)
                        if (created[j] != null)
                            UnityEngine.Object.Destroy(created[j]);

                    bossSpawnStatus = bossName + " has a missing prefab at group position " + (i + 1) + ".";
                    return;
                }

                // Architect disables the template, clones it at the target position,
                // runs the post-spawn fixer, then activates the finished instance.
                prefab.SetActive(false);
                Vector3 spawnPosition = origin
                    + new Vector3(firstOffset + (i * spacing), 0.15f, 0f);
                GameObject spawned = UnityEngine.Object.Instantiate(
                    prefab, spawnPosition, prefab.transform.rotation);
                if (spawned == null)
                {
                    for (int j = 0; j < created.Count; j++)
                        if (created[j] != null)
                            UnityEngine.Object.Destroy(created[j]);

                    bossSpawnStatus = "Unity failed to instantiate " + bossName + ".";
                    return;
                }

                spawned.name = bossName + (prefabs.Count > 1 ? " Member " + (i + 1) : "")
                    + " [EnemyFighting Spawn]";

                string fixerError;
                bool prepared = EnemyFightingMod.ApplyArchitectFixer(fixerName, spawned, out fixerError);
                if (prepared && bossName == "Mantis Lords")
                    prepared = ApplyMantisLordGroupFixers(spawned, out fixerError);

                if (!prepared)
                {
                    UnityEngine.Object.Destroy(spawned);
                    for (int j = 0; j < created.Count; j++)
                        if (created[j] != null)
                            UnityEngine.Object.Destroy(created[j]);

                    bossSpawnStatus = "Could not prepare " + bossName + ": " + fixerError;
                    return;
                }

                if (bossName == "The Collector")
                {
                    CollectorJumpCeilingController collectorController =
                        spawned.GetComponent<CollectorJumpCeilingController>();
                    if (collectorController == null)
                        collectorController = spawned.AddComponent<CollectorJumpCeilingController>();
                    collectorController.Initialize();
                }

                if (bossName == "Soul Master")
                {
                    SoulMasterTeleportController teleportController =
                        spawned.GetComponent<SoulMasterTeleportController>();
                    if (teleportController == null)
                        teleportController = spawned.AddComponent<SoulMasterTeleportController>();
                    teleportController.Initialize();
                }

                spawned.SetActive(true);
                created.Add(spawned);

                if (bossName == "Dung Defender")
                    StartCoroutine(KeepDungDefenderGravityUntilGrounded(spawned));

                if (bossName == "The Collector" || bossName == "Dung Defender"
                    || bossName == "Soul Master" || bossName == "Mantis Lords")
                    StartCoroutine(SendSpecialBossWakeEvent(bossName, spawned));
            }

            spawnedBossObjects.AddRange(created);
            RefreshEnemies();
            bossSpawnStatus = "Spawned " + created.Count + " object(s) for " + bossName
                + ". Select them from the enemy list below.";
            if (bossName == "Soul Master")
                bossSpawnStatus += " Teleports will be picked around his current combat target and checked against walls.";
            else if (bossName == "Dung Defender")
                bossSpawnStatus += " Normal gravity is being enforced until he reaches the floor.";
        }

        private bool ApplyMantisLordGroupFixers(GameObject spawned, out string error)
        {
            error = null;
            if (spawned == null)
            {
                error = "Mantis Battle container is missing.";
                return false;
            }

            string[] lordPaths = new string[]
            {
                "Battle Main/Mantis Lord",
                "Battle Sub/Mantis Lord S1",
                "Battle Sub/Mantis Lord S2"
            };

            foreach (string lordPath in lordPaths)
            {
                Transform lord = spawned.transform.Find(lordPath);
                if (lord == null)
                {
                    error = "Mantis Battle is missing '" + lordPath + "'.";
                    return false;
                }

                if (!EnemyFightingMod.ApplyArchitectFixer("FixMantisLord", lord.gameObject, out error))
                    return false;
            }

            return true;
        }

        private IEnumerator SendSpecialBossWakeEvent(string bossName, GameObject spawned)
        {
            if (spawned == null)
                yield break;

            if (bossName == "Soul Master")
            {
                // Wait until the normal initialization has populated its FSM variables,
                // then skip the original arena intro (which activates a room camera lock).
                PlayMakerFSM soulMaster = spawned.LocateMyFSM("Mage Lord");
                if (soulMaster == null)
                {
                    bossSpawnStatus = "Soul Master spawned, but its Mage Lord FSM was not found.";
                    yield break;
                }

                for (int i = 0; i < 30 && soulMaster.ActiveStateName != "Sleep"; i++)
                    yield return null;

                if (spawned == null)
                    yield break;

                soulMaster.SetState("Idle");
                bossSpawnStatus = "Spawned Soul Master without the original camera-lock intro.";
                yield break;
            }

            // Let the cloned PlayMaker FSMs finish their initial Pause -> Init -> Sleep
            // sequence before sending the scene's regular wake event.
            yield return null;
            yield return null;
            yield return null;

            if (spawned == null)
                yield break;

            if (bossName == "Mantis Lords")
            {
                Transform mainGroup = spawned.transform.Find("Battle Main");
                Transform subGroup = spawned.transform.Find("Battle Sub");
                if (mainGroup == null || subGroup == null)
                {
                    bossSpawnStatus = "Mantis Battle spawned, but its main/sub groups were not found.";
                    yield break;
                }

                PlayMakerFSM mainStart = mainGroup.gameObject.LocateMyFSM("Start");
                PlayMakerFSM subStart = subGroup.gameObject.LocateMyFSM("Start");
                if (mainStart == null || subStart == null)
                {
                    bossSpawnStatus = "Mantis Battle spawned, but a group startup controller was not found.";
                    yield break;
                }

                // Match the original Godhome scene: start both controllers so they
                // activate their children, then wake each individual Lord FSM.
                mainStart.SendEvent("MLORD START MAIN");
                subStart.SendEvent("MLORD START SUB");
                yield return null;

                string[] lordPaths = new string[]
                {
                    "Battle Main/Mantis Lord",
                    "Battle Sub/Mantis Lord S1",
                    "Battle Sub/Mantis Lord S2"
                };
                foreach (string lordPath in lordPaths)
                {
                    Transform lord = spawned.transform.Find(lordPath);
                    if (lord == null)
                        continue;

                    PlayMakerFSM lordFsm = lord.gameObject.LocateMyFSM("Mantis Lord");
                    if (lordFsm != null)
                        lordFsm.SendEvent("MLORD START MAIN");
                }

                bossSpawnStatus = "Spawned the complete Mantis Lords group (3 fighters).";
                yield break;
            }

            string fsmName = null;
            string eventName = null;
            if (bossName == "The Collector")
            {
                fsmName = "Control";
                eventName = "WAKE";
            }
            else if (bossName == "Dung Defender")
            {
                fsmName = "Dung Defender";
                eventName = "DUNG START";
            }

            if (fsmName == null)
                yield break;

            PlayMakerFSM fsm = spawned.LocateMyFSM(fsmName);
            if (fsm == null)
            {
                bossSpawnStatus = bossName + " spawned, but its " + fsmName + " FSM was not found.";
                yield break;
            }

            fsm.SendEvent(eventName);
            bossSpawnStatus = "Spawned " + bossName + " and sent " + eventName + ".";
        }

        private bool IsFromSpawnedBoss(GameObject candidate)
        {
            if (candidate == null)
                return false;

            for (int i = 0; i < spawnedBossObjects.Count; i++)
            {
                GameObject spawned = spawnedBossObjects[i];
                if (spawned != null
                    && (candidate == spawned || candidate.transform.IsChildOf(spawned.transform)))
                    return true;
            }

            return false;
        }

        private void ClearAllSpawnedBosses()
        {
            if (fightTestActive)
                StopFightTest();

            if (spectateActive && spectateTarget != null
                && IsFromSpawnedBoss(spectateTarget.gameObject))
                StopSpectating();

            if (selectedTarget != null && IsFromSpawnedBoss(selectedTarget.gameObject))
                selectedTarget = null;

            for (int i = selectedOpponents.Count - 1; i >= 0; i--)
            {
                HealthManager opponent = selectedOpponents[i];
                if (opponent == null || IsFromSpawnedBoss(opponent.gameObject))
                    selectedOpponents.RemoveAt(i);
            }

            int cleared = 0;
            for (int i = spawnedBossObjects.Count - 1; i >= 0; i--)
            {
                GameObject spawned = spawnedBossObjects[i];
                if (spawned != null)
                {
                    UnityEngine.Object.Destroy(spawned);
                    cleared++;
                }
            }

            spawnedBossObjects.Clear();
            RefreshEnemies();
            bossSpawnStatus = "Cleared " + cleared + " spawned boss object(s).";
        }

        private void StopFightTest()
        {
            CacheCombatEventLog();
            if (fightTestActive)
            {
                RestoreTargetBindings(selectedFighterBindings);
                foreach (FightOpponentTargetRecord r in fightOpponentRecords)
                    if (r != null) RestoreTargetBindings(r.targetBindings);
            }
            fightTestActive = false;
            ReleaseFalseKnightHeadLock();
            RemoveDamageBridges();
            RemoveRuntimeHitboxScanner();
            RestoreOwnerCollisionPairs();
            RestoreSentinelRunAwayOverrides();
            spawnedAttackOwners.Clear();
            inspectedSpawnedAttackColliders.Clear();
            bridgedSpawnedAttackColliders.Clear();
            nextSpawnedAttackScan = 0f;
            RestoreFightLayerCollisions();
            selectedFighterBindings = null;
            fightOpponentRecords.Clear();
            fightOpponent = null;
        }

        private void DrawFightTestControls()
        {
            GUILayout.Label("Fight");
            GUILayout.Label("Opponents selected: " + selectedOpponents.Count);

            GUILayout.BeginHorizontal();
            if (!fightTestActive)
            {
                if (GUILayout.Button("Start Fight"))
                    StartFightTest();
                if (GUILayout.Button("Clear Opponents"))
                    selectedOpponents.Clear();
            }
            else
            {
                if (GUILayout.Button("Stop Fight"))
                {
                    StopFightTest();
                    fightStatus = "Test stopped; original targets restored.";
                }
            }
            GUILayout.EndHorizontal();
            GUILayout.Label(fightStatus);
        }

        private void OnGUI()
        {
            if (!visible)
            {
                if (GUI.Button(new Rect(12f, 12f, 120f, 28f), "Enemy Fighting"))
                    visible = true;
                return;
            }

            float panelWidth = Mathf.Min(460f, Mathf.Max(280f, Screen.width - 24f));
            float panelHeight = Mathf.Min(700f, Mathf.Max(180f, Screen.height - 24f));
            uiWindowRect.width = panelWidth;
            uiWindowRect.height = panelHeight;
            uiWindowRect.x = Mathf.Clamp(uiWindowRect.x, 0f,
                Mathf.Max(0f, Screen.width - uiWindowRect.width));
            uiWindowRect.y = Mathf.Clamp(uiWindowRect.y, 0f,
                Mathf.Max(0f, Screen.height - uiWindowRect.height));
            uiWindowRect = GUI.Window(GetInstanceID(), uiWindowRect,
                DrawEnemyFightingWindow, "Enemy Fighting");
        }

        private void DrawEnemyFightingWindow(int windowId)
        {
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Hide", GUILayout.Width(55f)))
                visible = false;
            GUILayout.EndHorizontal();

            mainScrollPosition = GUILayout.BeginScrollView(mainScrollPosition, false, true,
                GUILayout.Width(uiWindowRect.width - 12f), GUILayout.Height(uiWindowRect.height - 42f));

            DrawBossRoomControls();
            GUILayout.Space(8f);
            DrawBossSpawnerControls();
            GUILayout.Space(8f);
            GUILayout.Label("Enemies — choose one attacker and tick opponents.");

            foreach (HealthManager enemy in enemies)
            {
                if (!IsValidEnemy(enemy))
                    continue;

                GUILayout.BeginHorizontal();

                bool wasCopySelected = copySelectedEnemies.Contains(enemy);
                bool isCopySelected = GUILayout.Toggle(wasCopySelected, "",
                    GUILayout.Width(18f));
                if (isCopySelected && !wasCopySelected)
                    copySelectedEnemies.Add(enemy);
                else if (!isCopySelected && wasCopySelected)
                    copySelectedEnemies.Remove(enemy);

                bool isAttacker = enemy == selectedTarget;
                if (!fightTestActive)
                {
                    if (GUILayout.Button(isAttacker ? "Attacker" : "Set attacker",
                        GUILayout.Width(92f)) && !isAttacker)
                    {
                        selectedTarget = enemy;
                        selectedOpponents.Remove(enemy);
                    }

                    GUILayout.Label(" " + enemy.gameObject.name,
                        GUILayout.ExpandWidth(true));

                    if (!isAttacker)
                    {
                        bool wasOpponent = selectedOpponents.Contains(enemy);
                        bool isOpponent = GUILayout.Toggle(wasOpponent, "Opponent",
                            GUILayout.Width(82f));
                        if (isOpponent && !wasOpponent)
                            selectedOpponents.Add(enemy);
                        else if (!isOpponent && wasOpponent)
                            selectedOpponents.Remove(enemy);
                    }
                }
                else
                {
                    GUILayout.Label(isAttacker ? "Attacker" :
                        (selectedOpponents.Contains(enemy) ? "Opponent" : ""),
                        GUILayout.Width(92f));
                    GUILayout.Label(" " + enemy.gameObject.name,
                        GUILayout.ExpandWidth(true));
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.Space(6f);
            GUILayout.Label("Watch enemy");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("←", GUILayout.Width(38f)))
                CycleSpectate(-1);
            GUILayout.Label(spectateActive && IsValidEnemy(spectateTarget)
                ? spectateTarget.gameObject.name : "Not watching",
                GUILayout.ExpandWidth(true));
            if (GUILayout.Button("→", GUILayout.Width(38f)))
                CycleSpectate(1);
            GUILayout.EndHorizontal();

            DrawFightTestControls();

            GUILayout.Label("Copy");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Copy FSMs"))
                CopySelectedEnemyFsmData();

            if (GUILayout.Button("Copy Combat Log"))
            {
                string combatLog = runtimeHitboxScanner != null
                    ? runtimeHitboxScanner.GetEventLog() : lastCombatEventLog;
                GUIUtility.systemCopyBuffer = combatLog ?? "";
                fightStatus = string.IsNullOrEmpty(combatLog)
                    ? "No combat log is available yet."
                    : "Copied combat log to clipboard.";
            }
            GUILayout.EndHorizontal();

            GUILayout.EndScrollView();
            GUI.DragWindow(new Rect(0f, 0f, 10000f, 22f));
        }
    }


    internal sealed class RuntimeHitboxScanner : MonoBehaviour
    {
        private HealthManager attacker;
        private HealthManager target;
        private readonly List<HealthManager> trackedTargets = new List<HealthManager>();
        private readonly Dictionary<HealthManager, int> previousTrackedTargetHp = new Dictionary<HealthManager, int>();
        private readonly Dictionary<HealthManager, int> trackedTargetHpAtStart = new Dictionary<HealthManager, int>();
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
            List<HealthManager> allTargets, List<string> installationDiagnostics)
        {
            attacker = source;
            target = intendedTarget;
            trackedTargets.Clear();
            previousTrackedTargetHp.Clear();
            trackedTargetHpAtStart.Clear();
            if (allTargets != null)
            {
                foreach (HealthManager tracked in allTargets)
                {
                    if (tracked == null || tracked == attacker || trackedTargets.Contains(tracked)) continue;
                    trackedTargets.Add(tracked);
                    previousTrackedTargetHp[tracked] = tracked.hp;
                    trackedTargetHpAtStart[tracked] = tracked.hp;
                }
            }
            if (target != null && !trackedTargets.Contains(target))
            {
                trackedTargets.Add(target);
                previousTrackedTargetHp[target] = target.hp;
                trackedTargetHpAtStart[target] = target.hp;
            }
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
                + " HP=" + attackerHpAtStart + ", tracked opponents=" + trackedTargets.Count);
            foreach (HealthManager tracked in trackedTargets)
                RecordEvent("OPPONENT TRACKING STARTED: " + NameOf(tracked)
                    + " HP=" + trackedTargetHpAtStart[tracked]);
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
            if (collider == null)
                return false;
            if (EnemyDebugOverlay.IsDamageBridgeAttackCollider(collider))
                return true;
            if (collider.GetComponent<DamageEnemies>() != null
                && (collider.gameObject.layer == 17 || collider.gameObject.layer == 22))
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

            foreach (HealthManager tracked in trackedTargets)
            {
                if (tracked == null) continue;
                int previousHp;
                if (!previousTrackedTargetHp.TryGetValue(tracked, out previousHp))
                    previousHp = tracked.hp;
                if (tracked.hp != previousHp)
                {
                    RecordEvent("OPPONENT HP CHANGED: " + NameOf(tracked)
                        + " | " + previousHp + " -> " + tracked.hp);
                    previousTrackedTargetHp[tracked] = tracked.hp;
                }
            }

            if (target != null && target.hp != previousTargetHp)
            {
                RecordEvent("NEAREST TARGET HP CHANGED: " + NameOf(target)
                    + " | " + previousTargetHp + " -> " + target.hp);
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
                + " | Initial nearest target HP: " + targetHpAtStart + " -> " + (target != null ? target.hp.ToString() : "missing"));
            output.AppendLine("PER-OPPONENT HP SUMMARY:");
            foreach (HealthManager tracked in trackedTargets)
            {
                int startHp;
                trackedTargetHpAtStart.TryGetValue(tracked, out startHp);
                output.AppendLine("  " + NameOf(tracked) + ": " + startHp + " -> "
                    + (tracked != null ? tracked.hp.ToString() : "defeated/destroyed"));
            }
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
                && (attackPath.Contains("shockwave wave")
                    || attackPath.Contains("shockwave spurt"));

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

            // The False Knight root is the real attack target during Opened/Hit.
            // Keep boosted damage active for the full exposed-window FSM sequence.
            GameObject exposedAttackTarget =
                EnemyDebugOverlay.FindExposedFalseKnightAttackTargetObject(damageTarget);
            bool exposedHead = exposedAttackTarget != null
                && exposedAttackTarget.name.Equals("Head", StringComparison.OrdinalIgnoreCase);
            int damage = exposedHead ? 9999 : balancedDamage;

            // The shockwave's existing collider remains untouched. Its damage is
            // suppressed while Hornet is airborne, then restored on landing.
            if (groundShockwaveOnly && EnemyDebugOverlay.IsTargetAirborne(damageTarget))
                damage = 0;

            damageBridge.damageDealt = damage;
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
        private int hitsThisContactSequence;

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
            hitsThisContactSequence = 0;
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
            if (target == null || damageSource == null || !damageSource.enabled
                || !damageSource.gameObject.activeInHierarchy
                || sourceCollider == null || !sourceCollider.enabled
                || !sourceCollider.gameObject.activeInHierarchy)
            {
                // The collider can remain enabled while the game's DamageHero
                // attack component is disabled. Do not treat that as an active hit.
                wasOverlappingTarget = false;
                hitsThisContactSequence = 0;
                nextContactHitTime = 0f;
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
                if (!wasOverlappingTarget)
                    hitsThisContactSequence = 0;

                if (!wasOverlappingTarget || Time.unscaledTime >= nextContactHitTime)
                {
                    ApplyContactHit();
                    nextContactHitTime = Time.unscaledTime + repeatHitInterval;
                }
            }
            else
            {
                nextContactHitTime = 0f;
                hitsThisContactSequence = 0;
            }

            wasOverlappingTarget = overlappingTarget;
        }

        private void ApplyContactHit()
        {
            if (target == null || damageSettings == null || damageSettings.damageDealt <= 0)
                return;

            // Each continuous overlap is one attack sequence. Each repeat removes
            // 15 percentage points from the original damage: 100%, 85%, 70%,
            // 55%, 40%, 25%, then 15% for every later hit. Never deal zero.
            // hitsThisContactSequence resets whenever this collider stops overlapping.
            int baseDamage = Mathf.Max(1, damageSettings.damageDealt);
            int damagePercent = Mathf.Max(15, 100 - (15 * hitsThisContactSequence));
            int hitDamage = Mathf.Max(1,
                Mathf.RoundToInt(baseDamage * (damagePercent / 100f)));

            int hpBefore = target.hp;
            FSMUtility.SendEventToGameObject(target.gameObject, "TAKE DAMAGE");
            HitTaker.Hit(target.gameObject, new HitInstance
            {
                Source = gameObject,
                AttackType = damageSettings.attackType,
                CircleDirection = damageSettings.circleDirection,
                DamageDealt = hitDamage,
                Direction = damageSettings.direction,
                // Keep the game's shared invulnerability window. This prevents
                // separate colliders from the same move from stacking damage.
                IgnoreInvulnerable = false,
                MagnitudeMultiplier = damageSettings.magnitudeMult,
                MoveAngle = 0f,
                MoveDirection = damageSettings.moveDirection,
                Multiplier = 1f,
                SpecialType = damageSettings.specialType,
                IsExtraDamage = false
            }, 3);

            int hpAfter = target.hp;
            string sourcePath = EnemyDebugOverlay.GetHierarchyPath(transform);
            if (hpAfter >= hpBefore)
            {
                string blockedMessage = "CONTACT HIT IGNORED: " + sourcePath
                    + " -> " + target.gameObject.name
                    + " | requested damage=" + hitDamage
                    + " | HP unchanged=" + hpBefore
                    + " | likely blocked by normal invulnerability";
                if (diagnostics != null)
                {
                    diagnostics.Add(blockedMessage);
                    if (diagnostics.Count > 250)
                        diagnostics.RemoveAt(0);
                }
                return;
            }

            contactHits++;
            hitsThisContactSequence++;
            string message = "CONTACT HIT: " + sourcePath
                + " -> " + target.gameObject.name
                + " | damage=" + hitDamage + " (" + damagePercent + "% of base)"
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
                scanner.RecordDamageBridgeHit(sourcePath, target, hitDamage,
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

    [DefaultExecutionOrder(32000)]
    internal sealed class CollectorJumpCeilingController : MonoBehaviour
    {
        private const float MaximumCeilingSearchDistance = 40f;
        private const float NoCeilingRiseLimit = 8f;
        private const float MinimumStopMargin = 1f;

        private PlayMakerFSM controlFsm;
        private bool subscribed;
        private bool jumpThresholdConfigured;

        public void Initialize()
        {
            TryAttachToFsm();
        }

        private void Update()
        {
            if (!subscribed)
                TryAttachToFsm();

            if (subscribed && controlFsm != null)
            {
                if (controlFsm.ActiveStateName == "Jump" && !jumpThresholdConfigured)
                    ConfigureJumpCeilingThreshold();
                else if (controlFsm.ActiveStateName != "Jump")
                    jumpThresholdConfigured = false;
            }
        }

        private void TryAttachToFsm()
        {
            if (subscribed)
                return;

            PlayMakerFSM[] fsms = GetComponentsInChildren<PlayMakerFSM>(true);
            foreach (PlayMakerFSM fsm in fsms)
            {
                if (fsm != null && string.Equals(fsm.FsmName, "Control",
                    StringComparison.OrdinalIgnoreCase))
                {
                    controlFsm = fsm;
                    break;
                }
            }

            if (controlFsm == null || controlFsm.Fsm == null)
                return;

            controlFsm.Fsm.StateChanged += HandleStateChanged;
            subscribed = true;

            if (controlFsm.ActiveStateName == "Jump")
                ConfigureJumpCeilingThreshold();
        }

        private void OnDestroy()
        {
            if (subscribed && controlFsm != null && controlFsm.Fsm != null)
                controlFsm.Fsm.StateChanged -= HandleStateChanged;

            subscribed = false;
        }

        private void HandleStateChanged(FsmState state)
        {
            if (state == null)
                return;

            if (state.Name == "Jump")
                ConfigureJumpCeilingThreshold();
            else
                jumpThresholdConfigured = false;
        }

        private void ConfigureJumpCeilingThreshold()
        {
            if (controlFsm == null || controlFsm.Fsm == null)
                return;

            float threshold;
            bool foundCeiling;
            float ceilingY;
            threshold = FindJumpThreshold(out foundCeiling, out ceilingY);

            FsmState[] states = controlFsm.Fsm.States;
            if (states == null)
                return;

            foreach (FsmState state in states)
            {
                if (state == null || state.Name != "Jump" || state.Actions == null)
                    continue;

                foreach (FsmStateAction action in state.Actions)
                {
                    if (action == null || action.GetType().Name != "FloatCompare")
                        continue;

                    FsmFloat heightLimit = GetActionField(action, "float2") as FsmFloat;
                    if (heightLimit == null)
                        continue;

                    // The original FSM compares its world-space Y position to 109,
                    // which only matches the original Godhome arena. Replace that
                    // fixed coordinate with the ceiling found in this room.
                    heightLimit.Value = threshold;
                    jumpThresholdConfigured = true;

                    if (foundCeiling)
                    {
                        Modding.Logger.Log("[EnemyFighting] Collector jump threshold set to y="
                            + threshold.ToString("0.00") + " for ceiling y="
                            + ceilingY.ToString("0.00") + ".");
                    }
                    else
                    {
                        Modding.Logger.Log("[EnemyFighting] No ceiling found above Collector; "
                            + "using a " + NoCeilingRiseLimit.ToString("0.0")
                            + " unit jump limit.");
                    }
                    return;
                }
            }

            Modding.Logger.Log("[EnemyFighting] Could not find the FloatCompare height limit "
                + "in the Collector Jump state.");
        }

        private float FindJumpThreshold(out bool foundCeiling, out float ceilingY)
        {
            foundCeiling = false;
            ceilingY = 0f;

            Collider2D bodyCollider = null;
            Collider2D[] colliders = GetComponentsInChildren<Collider2D>(true);
            Rigidbody2D body = GetComponent<Rigidbody2D>();
            if (body == null)
                body = GetComponentInChildren<Rigidbody2D>(true);

            foreach (Collider2D collider in colliders)
            {
                if (collider == null || collider.isTrigger)
                    continue;
                if (body != null && collider.attachedRigidbody != body)
                    continue;

                bodyCollider = collider;
                if (collider.enabled && collider.gameObject.activeInHierarchy)
                    break;
            }

            float topOffset = 1f;
            float centerX = transform.position.x;
            float halfWidth = 0.35f;

            if (bodyCollider != null && bodyCollider.enabled
                && bodyCollider.gameObject.activeInHierarchy)
            {
                Bounds bounds = bodyCollider.bounds;
                topOffset = Mathf.Max(0.1f, bounds.max.y - transform.position.y);
                centerX = bounds.center.x;
                halfWidth = Mathf.Max(0.1f, bounds.extents.x);
            }

            Vector2[] sampleOrigins = new Vector2[]
            {
                new Vector2(centerX, transform.position.y + topOffset + 0.05f),
                new Vector2(centerX - halfWidth * 0.65f, transform.position.y + topOffset + 0.05f),
                new Vector2(centerX + halfWidth * 0.65f, transform.position.y + topOffset + 0.05f)
            };

            float nearestCeilingY = float.MaxValue;
            foreach (Vector2 origin in sampleOrigins)
            {
                RaycastHit2D[] hits = Physics2D.RaycastAll(
                    origin, Vector2.up, MaximumCeilingSearchDistance);

                foreach (RaycastHit2D hit in hits)
                {
                    Collider2D hitCollider = hit.collider;
                    if (hitCollider == null || hitCollider.isTrigger)
                        continue;

                    Transform hitTransform = hitCollider.transform;
                    if (hitTransform == transform || hitTransform.IsChildOf(transform))
                        continue;

                    Rigidbody2D hitBody = hitCollider.attachedRigidbody;
                    if (hitBody != null && hitBody.bodyType != RigidbodyType2D.Static)
                        continue;

                    if (hit.distance > 0.05f && hit.point.y < nearestCeilingY)
                        nearestCeilingY = hit.point.y;
                }
            }

            if (nearestCeilingY < float.MaxValue)
            {
                foundCeiling = true;
                ceilingY = nearestCeilingY;

                // The Collector launches at 40 units/second while kinematic.
                // Stop one physics step before the collider reaches the ceiling,
                // then let the native Roof -> Return sequence run unchanged.
                float margin = Mathf.Max(MinimumStopMargin,
                    40f * Time.fixedDeltaTime + 0.15f);
                float colliderTopOffset = topOffset;
                float safeRootY = nearestCeilingY - colliderTopOffset - margin;
                return Mathf.Max(transform.position.y + 0.1f, safeRootY);
            }

            // No roof exists in this room. Bound the jump so the original FSM
            // still reaches Roof and Return instead of climbing out of the scene.
            return transform.position.y + NoCeilingRiseLimit;
        }

        private static object GetActionField(object action, string fieldName)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public
                | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            Type type = action.GetType();
            while (type != null)
            {
                FieldInfo field = type.GetField(fieldName, flags);
                if (field != null)
                    return field.GetValue(action);

                type = type.BaseType;
            }

            return null;
        }
    }

    [DefaultExecutionOrder(32000)]
    internal sealed class SoulMasterTeleportController : MonoBehaviour
    {
        // These are deliberately close to the opponent. The controller picks one
        // on the same side as Soul Master's initial approach whenever possible.
        private static readonly Vector2[] CandidateOffsets = new Vector2[]
        {
            new Vector2(4.2f,  0.7f),
            new Vector2(4.0f,  1.8f),
            new Vector2(3.5f,  2.5f),
            new Vector2(4.8f,  0.0f),
            new Vector2(4.0f, -0.8f),
            new Vector2(3.5f, -1.5f),
            new Vector2(3.2f,  0.2f)
        };

        private PlayMakerFSM mageLordFsm;
        private Rigidbody2D soulMasterBody;
        private bool subscribed;
        private bool hasPreferredSide;
        private float preferredSide = 1f;
        private bool hasPendingCorrection;
        private bool hasTeleportDestination;
        private Vector2 teleportDestination;
        private Vector2 preTeleportPosition;
        private float clearanceRadius = 0.65f;

        public void Initialize()
        {
            TryAttachToFsm();
        }

        private void Update()
        {
            // The cloned PlayMaker FSM may initialize only after activation.
            if (!subscribed)
                TryAttachToFsm();
        }

        private void TryAttachToFsm()
        {
            if (subscribed)
                return;

            if (mageLordFsm == null)
            {
                PlayMakerFSM[] fsms = GetComponentsInChildren<PlayMakerFSM>(true);
                foreach (PlayMakerFSM fsm in fsms)
                {
                    if (fsm != null && string.Equals(fsm.FsmName, "Mage Lord",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        mageLordFsm = fsm;
                        break;
                    }
                }
            }

            if (mageLordFsm == null || mageLordFsm.Fsm == null)
                return;

            soulMasterBody = GetComponent<Rigidbody2D>();
            if (soulMasterBody == null)
                soulMasterBody = GetComponentInChildren<Rigidbody2D>(true);

            Collider2D[] colliders = GetComponentsInChildren<Collider2D>(true);
            float largestExtent = 0f;
            foreach (Collider2D collider in colliders)
            {
                if (collider == null || collider.isTrigger)
                    continue;
                if (soulMasterBody != null && collider.attachedRigidbody != soulMasterBody)
                    continue;

                largestExtent = Mathf.Max(largestExtent,
                    collider.bounds.extents.x, collider.bounds.extents.y);
            }

            clearanceRadius = Mathf.Clamp(largestExtent * 0.45f, 0.5f, 0.8f);

            // Do not modify any FSM action or shared FSM variable. We only observe
            // teleport state changes and correct the final world position in LateUpdate.
            mageLordFsm.Fsm.StateChanged += HandleStateChanged;
            subscribed = true;
        }

        private void OnDestroy()
        {
            if (subscribed && mageLordFsm != null && mageLordFsm.Fsm != null)
                mageLordFsm.Fsm.StateChanged -= HandleStateChanged;

            subscribed = false;
        }

        private void HandleStateChanged(FsmState state)
        {
            if (state == null)
                return;

            string stateName = state.Name ?? "";
            if (stateName != "Teleport" && stateName != "TeleportQ"
                && stateName != "Teleport In")
                return;

            preTeleportPosition = transform.position;

            if (stateName == "Teleport" || stateName == "TeleportQ"
                || !hasTeleportDestination)
            {
                Vector2 candidate;
                if (TryChooseSafeDestination(out candidate))
                {
                    teleportDestination = candidate;
                    hasTeleportDestination = true;
                }
                else
                {
                    // If there is no clear spot near the target, return to the
                    // position Soul Master occupied before the native teleport.
                    teleportDestination = preTeleportPosition;
                    hasTeleportDestination = true;
                }
            }

            stateWasTeleportIn = stateName == "Teleport In";
            hasPendingCorrection = true;
        }

        private void LateUpdate()
        {
            if (!hasPendingCorrection || !gameObject.activeInHierarchy)
                return;

            hasPendingCorrection = false;

            // PlayMaker has already run the state's original actions by LateUpdate.
            // Move only the transform; the FSM's renderer, collider, animation,
            // parenting, and teleport variables remain under native control.
            Vector3 correctedPosition = transform.position;
            correctedPosition.x = teleportDestination.x;
            correctedPosition.y = teleportDestination.y;
            transform.position = correctedPosition;

            if (soulMasterBody != null)
            {
                soulMasterBody.position = soulMasterBody.transform.position;
            }

            if (Mathf.Abs(teleportDestination.x - preTeleportPosition.x) > 0.05f
                || Mathf.Abs(teleportDestination.y - preTeleportPosition.y) > 0.05f)
            {
                Modding.Logger.Log("[Enemy Fighting] Soul Master final teleport position corrected to "
                    + teleportDestination + ".");
            }

            if (stateWasTeleportIn)
            {
                hasTeleportDestination = false;
                stateWasTeleportIn = false;
            }
        }

        private bool stateWasTeleportIn;

        private bool TryChooseSafeDestination(out Vector2 chosen)
        {
            chosen = transform.position;
            GameObject target = FindCombatTarget();
            if (target == null)
                return false;

            Vector2 targetPosition = target.transform.position;
            Vector2 currentPosition = transform.position;

            if (!hasPreferredSide)
            {
                float difference = currentPosition.x - targetPosition.x;
                preferredSide = Mathf.Abs(difference) > 0.1f
                    ? Mathf.Sign(difference) : 1f;
                hasPreferredSide = true;
            }

            bool found = false;
            float bestScore = float.MaxValue;

            // Try the preferred side first, then the opposite side only if walls
            // or other solid objects leave no usable position on the preferred side.
            for (int sidePass = 0; sidePass < 2; sidePass++)
            {
                float side = sidePass == 0 ? preferredSide : -preferredSide;

                for (int i = 0; i < CandidateOffsets.Length; i++)
                {
                    Vector2 offset = CandidateOffsets[i];
                    Vector2 candidate = targetPosition
                        + new Vector2(offset.x * side, offset.y);

                    if (!IsTeleportLocationClear(candidate, target))
                        continue;

                    if (IsVerticalWallBetween(currentPosition, candidate, target))
                        continue;

                    float score = (candidate - currentPosition).sqrMagnitude;
                    if (sidePass > 0)
                        score += 1.5f;

                    if (score < bestScore)
                    {
                        bestScore = score;
                        chosen = candidate;
                        found = true;
                    }
                }

                if (found)
                {
                    if (sidePass > 0)
                        preferredSide = -preferredSide;
                    return true;
                }
            }

            return false;
        }

        private GameObject FindCombatTarget()
        {
            if (mageLordFsm != null && mageLordFsm.Fsm != null)
            {
                FsmState[] states = mageLordFsm.Fsm.States;
                if (states != null)
                {
                    // Enemy Fighting rewrites these FaceObject references to the
                    // selected opponent, so this follows the actual tournament target.
                    foreach (FsmState state in states)
                    {
                        if (state == null || state.Actions == null)
                            continue;

                        foreach (FsmStateAction action in state.Actions)
                        {
                            if (action == null || action.GetType().Name != "FaceObject")
                                continue;

                            FsmGameObject targetVariable =
                                GetActionField(action, "objectB") as FsmGameObject;
                            GameObject value = targetVariable != null
                                ? targetVariable.Value : null;

                            if (IsUsableTarget(value))
                                return value;
                        }
                    }

                    // Fallback to the target variables used by the aim and Control FSM.
                    foreach (FsmState state in states)
                    {
                        if (state == null || state.Actions == null)
                            continue;

                        foreach (FsmStateAction action in state.Actions)
                        {
                            if (action == null)
                                continue;

                            string actionName = action.GetType().Name;
                            string fieldName = actionName == "GetAngleToTarget2D"
                                ? "target"
                                : actionName == "SetFsmGameObject" ? "setValue" : null;

                            if (fieldName == null)
                                continue;

                            FsmGameObject targetVariable =
                                GetActionField(action, fieldName) as FsmGameObject;
                            GameObject value = targetVariable != null
                                ? targetVariable.Value : null;

                            if (IsUsableTarget(value))
                                return value;
                        }
                    }
                }
            }

            HeroController hero = HeroController.instance;
            return hero != null && hero.gameObject != gameObject
                ? hero.gameObject : null;
        }

        private bool IsUsableTarget(GameObject candidate)
        {
            return candidate != null && candidate != gameObject
                && !candidate.transform.IsChildOf(transform)
                && candidate.activeInHierarchy;
        }

        private bool IsTeleportLocationClear(Vector2 point, GameObject target)
        {
            Collider2D[] overlaps = Physics2D.OverlapCircleAll(point, clearanceRadius);
            foreach (Collider2D collider in overlaps)
            {
                if (IsBlockingCollider(collider, target))
                    return false;
            }

            return true;
        }

        private bool IsVerticalWallBetween(Vector2 from, Vector2 to, GameObject target)
        {
            RaycastHit2D[] hits = Physics2D.LinecastAll(from, to);
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider == null || !IsBlockingCollider(hit.collider, target))
                    continue;

                // Ignore floors and ceilings. Reject only surfaces whose normal
                // indicates a side wall between the source and destination.
                if (Mathf.Abs(hit.normal.x) > 0.55f)
                    return true;
            }

            return false;
        }

        private bool IsBlockingCollider(Collider2D collider, GameObject target)
        {
            if (collider == null || !collider.enabled || collider.isTrigger)
                return false;

            Transform hitTransform = collider.transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform))
                return false;

            if (target != null && (hitTransform == target.transform
                || hitTransform.IsChildOf(target.transform)))
                return false;

            if (soulMasterBody != null && collider.attachedRigidbody == soulMasterBody)
                return false;

            return true;
        }

        private static object GetActionField(object action, string fieldName)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public
                | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            Type type = action.GetType();
            while (type != null)
            {
                FieldInfo field = type.GetField(fieldName, flags);
                if (field != null)
                    return field.GetValue(action);

                type = type.BaseType;
            }

            return null;
        }
    }
}
