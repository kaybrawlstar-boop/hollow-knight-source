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
        private Vector2 actionScrollPosition;
        private int selectedFsmIndex;
        private int selectedStateIndex;
        private bool visible = true;

        private void Update()
        {
            if (Time.unscaledTime >= nextRefresh)
            {
                RefreshEnemies();
                nextRefresh = Time.unscaledTime + RefreshInterval;
            }

            if (selectedTarget == null || !IsValidEnemy(selectedTarget))
            {
                selectedTarget = null;
                selectedFsmIndex = 0;
                selectedStateIndex = 0;
            }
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
                    // Continue trying alternate member names.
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

        private static string GetCurrentState(object fsmData)
        {
            object active = ReadMember(fsmData, "ActiveStateName", "activeStateName");
            if (active != null)
                return active.ToString();

            object activeState = ReadMember(fsmData, "ActiveState", "activeState");
            return activeState != null ? ReadName(activeState) : "(not exposed)";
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
                selectedFsmIndex = (selectedFsmIndex - 1 + fsms.Length) % fsms.Length;
            GUILayout.Label((selectedFsmIndex + 1) + "/" + fsms.Length + ": " + selectedFsm.FsmName);
            if (GUILayout.Button("FSM >", GUILayout.Width(75f)))
                selectedFsmIndex = (selectedFsmIndex + 1) % fsms.Length;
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
            actionScrollPosition = GUILayout.BeginScrollView(actionScrollPosition, GUILayout.Height(190f));
            if (actions.Count == 0)
                GUILayout.Label("(No actions found)");
            else
            {
                foreach (object action in actions)
                    GUILayout.Label("- " + action.GetType().Name);
            }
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

            GUILayout.BeginArea(new Rect(12f, 12f, 460f, 650f), GUI.skin.box);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Enemy Fighting - AI diagnostics");
            if (GUILayout.Button("Hide", GUILayout.Width(55f)))
                visible = false;
            GUILayout.EndHorizontal();

            GUILayout.Label("Detected live enemies: " + enemies.Count);
            GUILayout.Label("Selected: " +
                (selectedTarget != null ? selectedTarget.gameObject.name : "(none)"));

            enemyScrollPosition = GUILayout.BeginScrollView(enemyScrollPosition, GUILayout.Height(150f));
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
                    }
                }
            }
            GUILayout.EndScrollView();

            GUILayout.Label("FSM inspector (one FSM and state at a time):");
            DrawInspector();

            if (GUILayout.Button("Clear selected target"))
            {
                selectedTarget = null;
                selectedFsmIndex = 0;
                selectedStateIndex = 0;
            }

            GUILayout.EndArea();
        }
    }
}