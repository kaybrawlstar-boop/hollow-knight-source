using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
            Log("Enemy Fighting debug overlay loaded.");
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
        private Vector2 scrollPosition;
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

            enemies.Sort((a, b) =>
            {
                float da = DistanceFromKnight(a);
                float db = DistanceFromKnight(b);
                return da.CompareTo(db);
            });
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

        private void OnGUI()
        {
            if (!visible)
                return;

            GUILayout.BeginArea(new Rect(12f, 12f, 360f, 460f), GUI.skin.box);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Enemy Fighting - target debug");
            if (GUILayout.Button("Hide", GUILayout.Width(55f)))
                visible = false;
            GUILayout.EndHorizontal();

            GUILayout.Label("Detected HealthManager objects: " + enemies.Count);
            GUILayout.Label("This build only detects/selects a test target.");
            GUILayout.Label("It does NOT redirect enemy AI yet.");

            string selectedName = selectedTarget != null
                ? selectedTarget.gameObject.name
                : "(none)";
            GUILayout.Label("Selected test target: " + selectedName);

            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(330f));
            foreach (HealthManager enemy in enemies)
            {
                if (!IsValidEnemy(enemy))
                    continue;

                float distance = DistanceFromKnight(enemy);
                string label = enemy.gameObject.name + "  [" + distance.ToString("0.0") + "]";
                if (enemy == selectedTarget)
                    label = "> " + label;

                if (GUILayout.Button(label))
                    selectedTarget = enemy;
            }
            GUILayout.EndScrollView();

            if (GUILayout.Button("Clear selected target"))
                selectedTarget = null;

            GUILayout.EndArea();
        }

        private void OnGUIShowButton()
        {
            if (!visible && GUI.Button(new Rect(12f, 12f, 120f, 28f), "Enemy Debug"))
                visible = true;
        }

        private void OnGUI()
        {
            if (visible)
            {
                DrawPanel();
            }
            else
            {
                OnGUIShowButton();
            }
        }

        private void DrawPanel()
        {
            GUILayout.BeginArea(new Rect(12f, 12f, 360f, 460f), GUI.skin.box);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Enemy Fighting - target debug");
            if (GUILayout.Button("Hide", GUILayout.Width(55f)))
                visible = false;
            GUILayout.EndHorizontal();

            GUILayout.Label("Detected HealthManager objects: " + enemies.Count);
            GUILayout.Label("Detection/selection test only; AI is not redirected yet.");
            GUILayout.Label("Selected test target: " +
                (selectedTarget != null ? selectedTarget.gameObject.name : "(none)"));

            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(330f));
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

            if (GUILayout.Button("Clear selected target"))
                selectedTarget = null;

            GUILayout.EndArea();
        }
    }
}
