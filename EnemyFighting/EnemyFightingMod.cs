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

        private void OnGUI()
        {
            if (!visible)
            {
                if (GUI.Button(new Rect(12f, 12f, 120f, 28f), "Enemy Debug"))
                    visible = true;
                return;
            }

            GUILayout.BeginArea(new Rect(12f, 12f, 390f, 560f), GUI.skin.box);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Enemy Fighting - AI diagnostics");
            if (GUILayout.Button("Hide", GUILayout.Width(55f)))
                visible = false;
            GUILayout.EndHorizontal();

            GUILayout.Label("Detected live enemies: " + enemies.Count);
            GUILayout.Label("Selected: " +
                (selectedTarget != null ? selectedTarget.gameObject.name : "(none)"));

            enemyScrollPosition = GUILayout.BeginScrollView(enemyScrollPosition, GUILayout.Height(220f));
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

            GUILayout.Label("PlayMaker FSMs on selected enemy:");
            if (selectedTarget != null && IsValidEnemy(selectedTarget))
            {
                PlayMakerFSM[] fsms = selectedTarget.GetComponents<PlayMakerFSM>();
                fsmScrollPosition = GUILayout.BeginScrollView(fsmScrollPosition, GUILayout.Height(180f));

                if (fsms.Length == 0)
                    GUILayout.Label("(No PlayMaker FSMs attached)");

                foreach (PlayMakerFSM fsm in fsms)
                {
                    if (fsm != null)
                        GUILayout.Label("- " + fsm.FsmName);
                }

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