// Decompiled with JetBrains decompiler
// Type: GameCameras
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;

#nullable disable
public class GameCameras : MonoBehaviour
{
  [Header("Cameras")]
  public Camera hudCamera;
  public Camera mainCamera;
  [Header("Controllers")]
  public CameraController cameraController;
  public CameraTarget cameraTarget;
  public ForceCameraAspect forceCameraAspect;
  [Header("FSMs")]
  public PlayMakerFSM cameraFadeFSM;
  public PlayMakerFSM cameraShakeFSM;
  public PlayMakerFSM soulOrbFSM;
  public PlayMakerFSM soulVesselFSM;
  public PlayMakerFSM openStagFSM;
  [Header("Camera Effects")]
  public ColorCorrectionCurves colorCorrectionCurves;
  public SceneColorManager sceneColorManager;
  public BrightnessEffect brightnessEffect;
  public SceneParticlesController sceneParticlesPrefab;
  [Header("Other")]
  public tk2dCamera tk2dCam;
  public GameObject hudCanvas;
  public Transform cameraParent;
  public GeoCounter geoCounter;
  private GameManager gm;
  private GameSettings gs;
  private CanvasScaler canvasScaler;
  private bool init;
  private static GameCameras _instance;

  public SceneParticlesController sceneParticles { get; private set; }

  public static GameCameras instance
  {
    get
    {
      if ((Object) GameCameras._instance == (Object) null)
      {
        GameCameras._instance = Object.FindObjectOfType<GameCameras>();
        if ((Object) GameCameras._instance == (Object) null)
          Debug.LogError((object) "Couldn't find GameCameras, make sure one exists in the scene.");
        else
          Object.DontDestroyOnLoad((Object) GameCameras._instance.gameObject);
      }
      return GameCameras._instance;
    }
  }

  private void Awake()
  {
    if ((Object) GameCameras._instance == (Object) null)
    {
      GameCameras._instance = this;
      Object.DontDestroyOnLoad((Object) this);
    }
    else
    {
      if (!((Object) this != (Object) GameCameras._instance))
        return;
      Object.DestroyImmediate((Object) this.gameObject);
    }
  }

  private void Start()
  {
    this.gs.LoadOverscanSettings();
    this.SetOverscan(this.gs.overScanAdjustment);
  }

  public void SceneInit()
  {
    if (!((Object) this == (Object) GameCameras._instance))
      return;
    this.StartScene();
  }

  private void OnDestroy() => Object.DestroyImmediate((Object) this.sceneParticles);

  private void SetupGameRefs()
  {
    this.gm = GameManager.instance;
    this.gs = this.gm.gameSettings;
    this.canvasScaler = UIManager.instance.canvasScaler;
    if ((Object) this.cameraController != (Object) null)
      this.cameraController.GameInit();
    else
      Debug.LogError((object) "CameraController not set in inspector.");
    if ((Object) this.cameraTarget != (Object) null)
      this.cameraTarget.GameInit();
    else
      Debug.LogError((object) "CameraTarget not set in inspector.");
    if ((Object) this.sceneParticlesPrefab != (Object) null)
    {
      this.sceneParticles = Object.Instantiate<SceneParticlesController>(this.sceneParticlesPrefab);
      this.sceneParticles.name = "SceneParticlesController";
      this.sceneParticles.transform.position = new Vector3(this.tk2dCam.transform.position.x, this.tk2dCam.transform.position.y, 0.0f);
      this.sceneParticles.transform.SetParent(this.tk2dCam.transform);
    }
    else
      Debug.LogError((object) "Scene Particles Prefab not set in inspector.");
    if ((Object) this.sceneColorManager != (Object) null)
      this.sceneColorManager.GameInit();
    else
      Debug.LogError((object) "SceneColorManager not set in inspector.");
    this.init = true;
  }

  private void StartScene()
  {
    if (!this.init)
      this.SetupGameRefs();
    if (this.gm.IsGameplayScene() || this.gm.ShouldKeepHUDCameraActive())
    {
      this.MoveMenuToHUDCamera();
      if (!this.hudCamera.gameObject.activeSelf)
        this.hudCamera.gameObject.SetActive(true);
    }
    else
      this.DisableHUDCamIfAllowed();
    if (this.gm.IsMenuScene())
      this.cameraController.transform.SetPosition2D(14.6f, 8.5f);
    else if (this.gm.IsCinematicScene())
      this.cameraController.transform.SetPosition2D(14.6f, 8.5f);
    else if (this.gm.IsNonGameplayScene())
    {
      if (this.gm.IsBossDoorScene())
        this.cameraController.transform.SetPosition2D(17.5f, 17.5f);
      else if (InGameCutsceneInfo.IsInCutscene)
        this.cameraController.transform.SetPosition2D(InGameCutsceneInfo.CameraPosition);
      else
        this.cameraController.transform.SetPosition2D(14.6f, 8.5f);
    }
    this.cameraController.SceneInit();
    this.cameraTarget.SceneInit();
    this.sceneColorManager.SceneInit();
    this.sceneParticles.SceneInit();
  }

  public void MoveMenuToHUDCamera()
  {
    int cullingMask1 = this.mainCamera.cullingMask;
    int cullingMask2 = this.hudCamera.cullingMask;
    UIManager.instance.UICanvas.worldCamera = this.hudCamera;
    UIManager.instance.UICanvas.renderMode = RenderMode.ScreenSpaceCamera;
    this.mainCamera.cullingMask = cullingMask1 ^ 134217728 /*0x08000000*/;
    this.hudCamera.cullingMask = cullingMask2 | 134217728 /*0x08000000*/;
  }

  public void DisableHUDCamIfAllowed()
  {
    if (!this.gm.IsNonGameplayScene() || this.gm.IsStagTravelScene() || this.gm.IsBossDoorScene() || this.gm.ShouldKeepHUDCameraActive())
      return;
    this.hudCamera.gameObject.SetActive(false);
  }

  public void StopCameraShake() => this.cameraShakeFSM.Fsm.Event("CANCEL SHAKE");

  public void ResumeCameraShake() => this.cameraShakeFSM.Fsm.Event("RESUME SHAKE");

  public void DisableImageEffects()
  {
    this.mainCamera.GetComponent<FastNoise>().enabled = false;
    this.mainCamera.GetComponent<BloomOptimized>().enabled = false;
    this.mainCamera.GetComponent<ColorCorrectionCurves>().enabled = false;
  }

  public void EnableImageEffects(bool isGameplayLevel, bool isBloomForced)
  {
    this.mainCamera.GetComponent<ColorCorrectionCurves>().enabled = true;
    this.cameraController.ApplyEffectConfiguration(isGameplayLevel, isBloomForced);
  }

  public void SetOverscan(float value)
  {
    if (!this.init)
      this.SetupGameRefs();
    this.Invoke("TestParentForPosition", 0.33f * Time.timeScale);
    float num = (float) Screen.width / (float) Screen.height;
    if ((Object) this.canvasScaler == (Object) null)
      this.canvasScaler = UIManager.instance.canvasScaler;
    this.canvasScaler.referenceResolution = new Vector2((float) (1920.0 * (1.0 - (double) value) + -220.0 * (double) value), (float) (1080.0 * (1.0 - (double) value) + 1.0 / (double) num * (-220.0 * (double) value)));
    this.forceCameraAspect.SetOverscanViewport(value);
    this.gs.overScanAdjustment = value;
  }

  public void TestParentForPosition()
  {
    if ((double) this.cameraParent.transform.localPosition.z == 0.0)
      return;
    this.cameraParent.transform.localPosition = new Vector3(this.cameraParent.transform.localPosition.x, this.cameraParent.transform.localPosition.y, 0.0f);
  }

  public static GameCameras orig_get_instance()
  {
    if ((Object) GameCameras._instance == (Object) null)
    {
      GameCameras._instance = Object.FindObjectOfType<GameCameras>();
      if ((Object) GameCameras._instance == (Object) null)
        Debug.LogError((object) "Couldn't find GameCameras, make sure one exists in the scene.");
      Object.DontDestroyOnLoad((Object) GameCameras._instance.gameObject);
    }
    return GameCameras._instance;
  }
}
