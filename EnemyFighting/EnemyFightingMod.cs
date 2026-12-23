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
        private Vector2 enemyScrollPosition;
        private Vector2 fsmScrollPosition;
        private bool visible = true;

        private void Update()
        {
            if (Time.unscaledTime >= nextRefresh)
            {
                RefreshEnemies();
                nextRefresh = Time.unscaledTime + RefreshInterval;
            }

            if (selectedTarget == null || !IsValidEnemy(selectedTarget))
                selectedTarget = null;
        }

        private void RefreshEnemies()
        {
            enemies.Clear();

            HealthManager[] found = UnityEngine.Object.FindObjectsOfType<HealthManager>();
            foreach (HealthManager health in found)
            {
                if (IsValidEnemy(health) && !enemies.Contains(health))
                    enemies.Add(health);
            }

            enemies.Sort((a, b) => DistanceFromKnight(a).CompareTo(DistanceFromKnight(b)));
        }

        private bool IsValidEnemy(HealthManager health)
        {
            return health != null
                && health.gameObject != null
                && health.gameObject.activeInHierarchy
                && !health.isDead
                && health.hp > 0;
        }

        private float DistanceFromKnight(HealthManager health)
        {
            if (health == null || HeroController.instance == null)
                return float.MaxValue;

            return Vector2.Distance(
                (Vector2)HeroController.instance.transform.position,
                (Vector2)health.transform.position);
        }

        private static object ReadMember(object target, params string[] names)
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
                    // Some PlayMaker members may not be readable in every game/API version.
                }
            }

            return null;
        }

        private static string ReadName(object target)
        {
            object value = ReadMember(target, "Name", "name");
            return value != null ? value.ToString() : target.GetType().Name;
        }

        private static IEnumerable AsEnumerable(object value)
        {
            return value as IEnumerable;
        }

        private void DrawFsmDetails(PlayMakerFSM fsm)
        {
            if (fsm == null)
                return;

            GUILayout.Label("FSM: " + fsm.FsmName);

            object fsmData = ReadMember(fsm, "Fsm", "fsm");
            if (fsmData == null)
            {
                GUILayout.Label("  Could not read FSM data.");
                return;
            }

            object active = ReadMember(fsmData, "ActiveStateName", "activeStateName");
            if (active == null)
            {
                object activeState = ReadMember(fsmData, "ActiveState", "activeState");
                if (activeState != null)
                    active = ReadName(activeState);
            }

            GUILayout.Label("  Current state: " + (active != null ? active.ToString() : "(not exposed)"));

            object statesObject = ReadMember(fsmData, "States", "FsmStates", "states");
            IEnumerable states = AsEnumerable(statesObject);
            if (states == null)
            {
                GUILayout.Label("  States could not be read.");
                return;
            }

            foreach (object state in states)
            {
                if (state == null)
                    continue;

                string stateName = ReadName(state);
                GUILayout.Label("  State: " + stateName);

                object actionsObject = ReadMember(state, "Actions", "actions");
                IEnumerable actions = AsEnumerable(actionsObject);
                if (actions == null)
                {
                    GUILayout.Label("    (Actions unavailable)");
                    continue;
                }

                int actionCount = 0;
                foreach (object action in actions)
                {
                    if (action == null)
                        continue;

                    actionCount++;
                    GUILayout.Label("    - " + action.GetType().Name);
                }

                if (actionCount == 0)
                    GUILayout.Label("    (No actions)");
            }
        }

        private void OnGUI()
        {
            if (!visible)
            {
                if (GUI.Button(new Rect(12f, 12f, 120f, 28f), "Enemy Debug"))
                    visible = true;
                return;
            }

            GUILayout.BeginArea(new Rect(12f, 12f, 460f, 760f), GUI.skin.box);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Enemy Fighting - AI diagnostics");
            if (GUILayout.Button("Hide", GUILayout.Width(55f)))
                visible = false;
            GUILayout.EndHorizontal();

            GUILayout.Label("Detected live enemies: " + enemies.Count);
            GUILayout.Label("Selected: " +
                (selectedTarget != null ? selectedTarget.gameObject.name : "(none)"));

            enemyScrollPosition = GUILayout.BeginScrollView(enemyScrollPosition, GUILayout.Height(180f));
            foreach (HealthManager enemy in enemies)
            {
                if (!IsValidEnemy(enemy))
                    continue;

                string label = enemy.gameObject.name + "  [" +
                    DistanceFromKnight(enemy).ToString("0.0") + "]";
                if (enemy == selectedTarget)
                    label = "> " + label;

                if (GUILayout.Button(label))
                    selectedTarget = enemy;
            }
            GUILayout.EndScrollView();

            GUILayout.Label("FSM states and actions on selected enemy:");
            if (selectedTarget != null && IsValidEnemy(selectedTarget))
            {
                PlayMakerFSM[] fsms = selectedTarget.GetComponentsInChildren<PlayMakerFSM>(true);
                fsmScrollPosition = GUILayout.BeginScrollView(fsmScrollPosition, GUILayout.Height(330f));

                if (fsms.Length == 0)
                    GUILayout.Label("(No PlayMaker FSMs attached)");

                foreach (PlayMakerFSM fsm in fsms)
                    DrawFsmDetails(fsm);

                GUILayout.EndScrollView();
            }
            else
            {
                GUILayout.Label("Select an enemy above to inspect its FSMs.");
            }

            if (GUILayout.Button("Clear selected target"))
                selectedTarget = null;

            GUILayout.EndArea();
        }
    }
}