// Decompiled with JetBrains decompiler
// Type: TransitionPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
public class TransitionPoint : MonoBehaviour
{
  private GameManager gm;
  private PlayerData playerData;
  private bool activated;
  [Header("Door Type Gate Settings")]
  [Space(5f)]
  public bool isADoor;
  public bool dontWalkOutOfDoor;
  [Header("Gate Entry")]
  [Tooltip("The wait time before entering from this gate (not the target gate).")]
  public float entryDelay;
  public bool alwaysEnterRight;
  public bool alwaysEnterLeft;
  [Header("Force Hard Land (Top Gates Only)")]
  [Space(5f)]
  public bool hardLandOnExit;
  [Header("Destination Scene")]
  [Space(5f)]
  public string targetScene;
  public string entryPoint;
  public Vector2 entryOffset;
  [SerializeField]
  private bool alwaysUnloadUnusedAssets;
  public PlayMakerFSM customFadeFSM;
  [Header("Hazard Respawn")]
  [Space(5f)]
  public bool nonHazardGate;
  public HazardRespawnMarker respawnMarker;
  [Header("Set Audio Snapshots")]
  [Space(5f)]
  public AudioMixerSnapshot atmosSnapshot;
  public AudioMixerSnapshot enviroSnapshot;
  public AudioMixerSnapshot actorSnapshot;
  public AudioMixerSnapshot musicSnapshot;
  private Color myGreen = new Color(0.0f, 0.8f, 0.0f, 0.5f);
  [Header("Cosmetics")]
  public GameManager.SceneLoadVisualizations sceneLoadVisualization;
  public bool customFade;
  public bool forceWaitFetch;
  private static List<TransitionPoint> transitionPoints;
  public static string lastEntered = "";

  public event TransitionPoint.BeforeTransitionEvent OnBeforeTransition;

  public static List<TransitionPoint> TransitionPoints => TransitionPoint.transitionPoints;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  private static void Init() => TransitionPoint.transitionPoints = new List<TransitionPoint>();

  protected void Awake() => TransitionPoint.transitionPoints.Add(this);

  protected void OnDestroy() => TransitionPoint.transitionPoints.Remove(this);

  private void Start()
  {
    this.gm = GameManager.instance;
    this.playerData = PlayerData.instance;
    if (this.nonHazardGate || !((Object) this.respawnMarker == (Object) null))
      return;
    Debug.LogError((object) $"Transition Gate {this.name} in {this.gm.sceneName} does not have its respawn marker set in inspector.");
  }

  private void OnTriggerEnter2D(Collider2D movingObj)
  {
    if (this.isADoor || movingObj.gameObject.layer != 9 || this.gm.gameState != GameState.PLAYING)
      return;
    if (!string.IsNullOrEmpty(this.targetScene) && !string.IsNullOrEmpty(this.entryPoint))
    {
      if ((bool) (Object) this.customFadeFSM)
        this.customFadeFSM.SendEvent("FADE");
      if ((Object) this.atmosSnapshot != (Object) null)
        this.atmosSnapshot.TransitionTo(1.5f);
      if ((Object) this.enviroSnapshot != (Object) null)
        this.enviroSnapshot.TransitionTo(1.5f);
      if ((Object) this.actorSnapshot != (Object) null)
        this.actorSnapshot.TransitionTo(1.5f);
      if ((Object) this.musicSnapshot != (Object) null)
        this.musicSnapshot.TransitionTo(1.5f);
      this.activated = true;
      TransitionPoint.lastEntered = this.gameObject.name;
      if (this.OnBeforeTransition != null)
        this.OnBeforeTransition();
      this.gm.BeginSceneTransition(new GameManager.SceneLoadInfo()
      {
        SceneName = this.targetScene,
        EntryGateName = this.entryPoint,
        HeroLeaveDirection = new GatePosition?(this.GetGatePosition()),
        EntryDelay = this.entryDelay,
        WaitForSceneTransitionCameraFade = true,
        PreventCameraFadeOut = (Object) this.customFadeFSM != (Object) null,
        Visualization = this.sceneLoadVisualization,
        AlwaysUnloadUnusedAssets = this.alwaysUnloadUnusedAssets,
        forceWaitFetch = this.forceWaitFetch
      });
    }
    else
      Debug.LogError((object) $"{this.gm.sceneName} {this.name} no target scene has been set on this gate.");
  }

  private void OnTriggerStay2D(Collider2D movingObj)
  {
    if (this.activated)
      return;
    this.OnTriggerEnter2D(movingObj);
  }

  private void OnDrawGizmos()
  {
    if (!((Object) this.transform != (Object) null))
      return;
    GizmoUtility.DrawText(GUI.skin, this.targetScene, (Vector3) (Vector2) this.transform.position + new Vector3(0.0f, this.GetComponent<BoxCollider2D>().bounds.extents.y + 1.5f, 0.0f), new Color?(this.myGreen), 10);
  }

  public GatePosition GetGatePosition()
  {
    string name = this.name;
    if (name.Contains("top"))
      return GatePosition.top;
    if (name.Contains("right"))
      return GatePosition.right;
    if (name.Contains("left"))
      return GatePosition.left;
    if (name.Contains("bot"))
      return GatePosition.bottom;
    if (name.Contains("door") || this.isADoor)
      return GatePosition.door;
    Debug.LogError((object) $"Gate name {name}does not conform to a valid gate position type. Make sure gate name has the form 'left1'");
    return GatePosition.unknown;
  }

  public void SetTargetScene(string newScene) => this.targetScene = newScene;

  public delegate void BeforeTransitionEvent();
}
