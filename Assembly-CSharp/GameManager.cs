// Decompiled with JetBrains decompiler
// Type: GameManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using Modding;
using Modding.Patches;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
public class GameManager : MonoBehaviour, Platform.IDisengageHandler
{
  private bool verboseMode;
  public GameState gameState;
  public bool isPaused;
  private int timeSlowedCount;
  public string sceneName;
  public string nextSceneName;
  public string entryGateName;
  private TransitionPoint callingGate;
  private Vector3 entrySpawnPoint;
  private float entryDelay;
  public float sceneWidth;
  public float sceneHeight;
  public GameConfig gameConfig;
  private GameCameras gameCams;
  [SerializeField]
  private AudioManager audioManager;
  [SerializeField]
  private InControlManager inControlManagerPrefab;
  private static InControlManager _spawnedInControlManager;
  [SerializeField]
  public GameSettings gameSettings;
  public TimeScaleIndependentUpdate timeTool;
  public GameObject gameMap;
  public PlayMakerFSM inventoryFSM;
  [SerializeField]
  public PlayerData playerData;
  [SerializeField]
  public SceneData sceneData;
  public const int NoSaveSlotID = -1;
  public int profileID;
  private bool needsFlush;
  private bool isEmergencyReturningToMenu;
  private float sessionPlayTimer;
  private float sessionStartTime;
  public bool startedOnThisScene = true;
  private bool hazardRespawningHero;
  private string targetScene;
  private bool tilemapDirty;
  private bool needFirstFadeIn;
  private bool waitForManualLevelStart;
  private bool startedSteamEnabled;
  private bool startedGOGEnabled;
  private bool startedLanguageDisabled;
  public AudioMixerSnapshot actorSnapshotUnpaused;
  public AudioMixerSnapshot actorSnapshotPaused;
  public AudioMixerSnapshot silentSnapshot;
  public AudioMixerSnapshot noMusicSnapshot;
  public MusicCue noMusicCue;
  public AudioMixerSnapshot noAtmosSnapshot;
  private bool hasFinishedEnteringScene;
  [SerializeField]
  private WorldInfo worldInfo;
  private bool isLoading;
  private GameManager.SceneLoadVisualizations loadVisualization;
  private float currentLoadDuration;
  private int sceneLoadsWithoutGarbageCollect;
  private bool isUsingCustomLoadAnimation;
  [SerializeField]
  private StandaloneLoadingSpinner standaloneLoadingSpinnerPrefab;
  public static GameManager _instance;
  private SceneLoad sceneLoad;
  private static readonly string[] SubSceneNameSuffixes = new string[3]
  {
    "_boss_defeated",
    "_boss",
    "_preload"
  };
  private int saveIconShowCounter;
  private ModSavegameData moddedData;
  private UIManager _uiInstance;

  public bool TimeSlowed => this.timeSlowedCount > 0;

  public InputHandler inputHandler { get; private set; }

  public AchievementHandler achievementHandler { get; private set; }

  public AudioManager AudioManager => this.audioManager;

  public CameraController cameraCtrl { get; private set; }

  public HeroController hero_ctrl { get; private set; }

  public SpriteRenderer heroLight { get; private set; }

  public SceneManager sm { get; private set; }

  public UIManager ui
  {
    get
    {
      if ((UnityEngine.Object) this._uiInstance == (UnityEngine.Object) null)
        this._uiInstance = UIManager.instance;
      return this._uiInstance;
    }
    private set => this._uiInstance = value;
  }

  public tk2dTileMap tilemap { get; private set; }

  public PlayMakerFSM soulOrb_fsm { get; private set; }

  public PlayMakerFSM soulVessel_fsm { get; private set; }

  public float PlayTime => this.sessionStartTime + this.sessionPlayTimer;

  public bool RespawningHero { get; set; }

  public event GameManager.SavePersistentState SavePersistentObjects;

  public event GameManager.ResetSemiPersistentState ResetSemiPersistentObjects;

  public event GameManager.DestroyPooledObjects DestroyPersonalPools;

  public event GameManager.UnloadLevel UnloadingLevel;

  public event GameManager.RefreshLanguage RefreshLanguageText;

  public event GameManager.RefreshParticles RefreshParticleLevel;

  public event GameManager.BossLoad OnLoadedBoss;

  public event GameManager.EnterSceneEvent OnFinishedEnteringScene;

  public event GameManager.SceneTransitionFinishEvent OnFinishedSceneTransition;

  public bool IsInSceneTransition { get; private set; }

  public bool HasFinishedEnteringScene => this.hasFinishedEnteringScene;

  public WorldInfo WorldInfo => this.worldInfo;

  public bool IsLoadingSceneTransition => this.isLoading;

  public GameManager.SceneLoadVisualizations LoadVisualization => this.loadVisualization;

  public float CurrentLoadDuration => !this.isLoading ? 0.0f : this.currentLoadDuration;

  public bool IsUsingCustomLoadAnimation => this.isUsingCustomLoadAnimation;

  public static GameManager instance
  {
    get
    {
      if ((UnityEngine.Object) GameManager._instance == (UnityEngine.Object) null)
      {
        GameManager._instance = UnityEngine.Object.FindObjectOfType<GameManager>();
        if ((UnityEngine.Object) GameManager._instance == (UnityEngine.Object) null)
          Debug.LogError((object) "Couldn't find a Game Manager, make sure one exists in the scene.");
        else if (Application.isPlaying)
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) GameManager._instance.gameObject);
      }
      return GameManager._instance;
    }
  }

  public static GameManager UnsafeInstance => GameManager._instance;

  private void Awake()
  {
    if ((UnityEngine.Object) GameManager._instance == (UnityEngine.Object) null)
    {
      GameManager._instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
      this.SetupGameRefs();
    }
    else if ((UnityEngine.Object) this != (UnityEngine.Object) GameManager._instance)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    else
      this.SetupGameRefs();
  }

  private void Start()
  {
    if (!((UnityEngine.Object) this == (UnityEngine.Object) GameManager._instance))
      return;
    this.SetupStatusModifiers();
  }

  protected void Update()
  {
    if (this.isLoading)
      this.currentLoadDuration += Time.unscaledDeltaTime;
    else
      this.currentLoadDuration = 0.0f;
    this.IncreaseGameTimer(ref this.sessionPlayTimer);
    this.UpdateEngagement();
  }

  private void UpdateEngagement()
  {
    if (this.gameState == GameState.MAIN_MENU)
    {
      if (!this.ui.didLeaveEngageMenu)
      {
        if (this.ui.menuState != MainMenuState.ENGAGE_MENU)
          return;
        if (Platform.Current.EngagementState != Platform.EngagementStates.Engaged)
        {
          Platform.Current.UpdateWaitingForEngagement();
        }
        else
        {
          if (!Platform.Current.IsPlayerPrefsLoaded)
            return;
          if (Platform.Current.RequiresPreferencesSyncOnEngage)
          {
            Debug.LogFormat("Syncing preferences...");
            UIManager.instance.LoadStoredSettings();
            Language.Language.LoadLanguage();
            InputHandler.Instance.SetActiveGamepadType(InputManager.ActiveDevice);
            MenuStyles.Instance.LoadStyle(false, true);
          }
          this.ui.didLeaveEngageMenu = true;
          if (Platform.Current.IsSavingAllowedByEngagement)
            this.ui.UIGoToMainMenu();
          else
            this.ui.UIGoToNoSaveMenu();
        }
      }
      else
      {
        if (Platform.Current.EngagementState == Platform.EngagementStates.Engaged || !this.inputHandler.acceptingInput || this.ui.IsAnimatingMenus || this.ui.menuState == MainMenuState.ENGAGE_MENU)
          return;
        this.ui.UIGoToEngageMenu();
        this.ui.slotOne.ClearCache();
        this.ui.slotTwo.ClearCache();
        this.ui.slotThree.ClearCache();
        this.ui.slotFour.ClearCache();
      }
    }
    else
    {
      if (this.gameState != GameState.PLAYING && this.gameState != GameState.PAUSED || Platform.Current.EngagementState == Platform.EngagementStates.Engaged || this.isEmergencyReturningToMenu)
        return;
      Debug.LogFormat("Engagement is not set up right, returning to menu...");
      this.EmergencyReturnToMenu((Action) (() => { }));
    }
  }

  private void LevelActivated(Scene sceneFrom, Scene sceneTo)
  {
    if (!((UnityEngine.Object) this == (UnityEngine.Object) GameManager._instance))
      return;
    if (!this.waitForManualLevelStart)
    {
      Debug.LogFormat((UnityEngine.Object) this, "Performing automatic level start.");
      if (this.startedOnThisScene && this.IsGameplayScene())
        this.tilemapDirty = true;
      this.SetupSceneRefs(true);
      this.BeginScene();
      this.OnNextLevelReady();
    }
    else
      Debug.LogFormat((UnityEngine.Object) this, "Deferring level start (marked as manual).");
  }

  private void OnDisable()
  {
    UnityEngine.SceneManagement.SceneManager.activeSceneChanged -= new UnityAction<Scene, Scene>(this.LevelActivated);
  }

  private void OnApplicationQuit()
  {
    this.orig_OnApplicationQuit();
    ModHooks.OnApplicationQuit();
  }

  public void BeginSceneTransition(GameManager.SceneLoadInfo info)
  {
    info.SceneName = ModHooks.BeforeSceneLoad(info.SceneName);
    this.orig_BeginSceneTransition(info);
  }

  public static event GameManager.SceneTransitionBeganDelegate SceneTransitionBegan;

  private IEnumerator BeginSceneTransitionRoutine(GameManager.SceneLoadInfo info)
  {
    if (this.sceneLoad != null)
    {
      Debug.LogErrorFormat((UnityEngine.Object) this, "Cannot scene transition to {0}, while a scene transition is in progress", (object) info.SceneName);
    }
    else
    {
      this.IsInSceneTransition = true;
      this.sceneLoad = new SceneLoad((MonoBehaviour) this, info.SceneName);
      this.isLoading = true;
      this.loadVisualization = info.Visualization;
      if ((UnityEngine.Object) this.hero_ctrl != (UnityEngine.Object) null)
      {
        if (this.hero_ctrl.cState.superDashing)
          this.hero_ctrl.exitedSuperDashing = true;
        if (this.hero_ctrl.cState.spellQuake)
          this.hero_ctrl.exitedQuake = true;
        this.hero_ctrl.proxyFSM.SendEvent("HeroCtrl-LeavingScene");
        this.hero_ctrl.SetHeroParent((Transform) null);
      }
      if (!info.IsFirstLevelForPlayer)
        this.NoLongerFirstGame();
      this.SaveLevelState();
      this.SetState(GameState.EXITING_LEVEL);
      this.entryGateName = info.EntryGateName ?? "";
      this.targetScene = info.SceneName;
      if ((UnityEngine.Object) this.hero_ctrl != (UnityEngine.Object) null)
        this.hero_ctrl.LeaveScene(info.HeroLeaveDirection);
      if (!info.PreventCameraFadeOut)
      {
        this.cameraCtrl.FreezeInPlace(true);
        this.cameraCtrl.FadeOut(CameraFadeType.LEVEL_TRANSITION);
      }
      this.tilemapDirty = true;
      this.startedOnThisScene = false;
      this.nextSceneName = info.SceneName;
      this.waitForManualLevelStart = true;
      if (this.UnloadingLevel != null)
        this.UnloadingLevel();
      string lastSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
      this.sceneLoad.FetchComplete += (SceneLoad.FetchCompleteDelegate) (() => info.NotifyFetchComplete());
      this.sceneLoad.WillActivate += (SceneLoad.WillActivateDelegate) (() =>
      {
        if (this.DestroyPersonalPools != null)
          this.DestroyPersonalPools();
        this.entryDelay = info.EntryDelay;
      });
      this.sceneLoad.ActivationComplete += (SceneLoad.ActivationCompleteDelegate) (() =>
      {
        UnityEngine.SceneManagement.SceneManager.UnloadScene(lastSceneName);
        this.RefreshTilemapInfo(info.SceneName);
        this.sceneLoad.IsUnloadAssetsRequired = info.AlwaysUnloadUnusedAssets || this.IsUnloadAssetsRequired(lastSceneName, info.SceneName);
        bool flag = true;
        if (!this.sceneLoad.IsUnloadAssetsRequired)
        {
          float? beginTime = this.sceneLoad.BeginTime;
          if (beginTime.HasValue && (double) Time.realtimeSinceStartup - (double) beginTime.Value > (double) Platform.Current.MaximumLoadDurationForNonCriticalGarbageCollection && this.sceneLoadsWithoutGarbageCollect < Platform.Current.MaximumSceneTransitionsWithoutNonCriticalGarbageCollection)
            flag = false;
        }
        if (flag)
          this.sceneLoadsWithoutGarbageCollect = 0;
        else
          ++this.sceneLoadsWithoutGarbageCollect;
        this.sceneLoad.IsGarbageCollectRequired = flag;
        Platform.Current.FlushSocialEvents();
      });
      this.sceneLoad.Complete += (SceneLoad.CompleteDelegate) (() =>
      {
        this.SetupSceneRefs(false);
        this.BeginScene();
        if (!((UnityEngine.Object) this.gameMap != (UnityEngine.Object) null))
          return;
        this.gameMap.GetComponent<GameMap>().LevelReady();
      });
      this.sceneLoad.Finish += (SceneLoad.FinishDelegate) (() =>
      {
        this.sceneLoad = (SceneLoad) null;
        this.isLoading = false;
        this.waitForManualLevelStart = false;
        info.NotifyFinished();
        this.OnNextLevelReady();
        this.IsInSceneTransition = false;
        if (this.OnFinishedSceneTransition == null)
          return;
        this.OnFinishedSceneTransition();
      });
      if (GameManager.SceneTransitionBegan != null)
      {
        try
        {
          GameManager.SceneTransitionBegan(this.sceneLoad);
        }
        catch (Exception ex)
        {
          Debug.LogError((object) "Exception in responders to GameManager.SceneTransitionBegan. Attempting to continue load regardless.");
          Debug.LogException((Exception) ex);
        }
      }
      this.sceneLoad.IsFetchAllowed = !info.forceWaitFetch && (Platform.Current.FetchScenesBeforeFade || info.PreventCameraFadeOut);
      this.sceneLoad.IsActivationAllowed = false;
      this.sceneLoad.Begin();
      float cameraFadeTimer = 0.5f;
      while (true)
      {
        bool flag = false;
        cameraFadeTimer -= Time.unscaledDeltaTime;
        if (info.WaitForSceneTransitionCameraFade && (double) cameraFadeTimer > 0.0)
          flag = true;
        if (!info.IsReadyToActivate())
          flag = true;
        if (flag)
          yield return (object) null;
        else
          break;
      }
      this.sceneLoad.IsFetchAllowed = true;
      this.sceneLoad.IsActivationAllowed = true;
    }
  }

  public IEnumerator TransitionScene(TransitionPoint gate)
  {
    Debug.LogError((object) "TransitionScene(TransitionPoint) is no longer supported");
    this.callingGate = gate;
    if (this.hero_ctrl.cState.superDashing)
      this.hero_ctrl.exitedSuperDashing = true;
    if (this.hero_ctrl.cState.spellQuake)
      this.hero_ctrl.exitedQuake = true;
    this.hero_ctrl.GetComponent<PlayMakerFSM>().SendEvent("HeroCtrl-LeavingScene");
    this.NoLongerFirstGame();
    this.SaveLevelState();
    this.SetState(GameState.EXITING_LEVEL);
    this.entryGateName = gate.entryPoint;
    this.targetScene = gate.targetScene;
    this.hero_ctrl.LeaveScene(new GatePosition?(gate.GetGatePosition()));
    this.cameraCtrl.FreezeInPlace(true);
    this.cameraCtrl.FadeOut(CameraFadeType.LEVEL_TRANSITION);
    this.hasFinishedEnteringScene = false;
    yield return (object) new WaitForSeconds(0.5f);
    this.LeftScene(true);
  }

  public void ChangeToScene(string targetScene, string entryGateName, float pauseBeforeEnter)
  {
    if ((UnityEngine.Object) this.hero_ctrl != (UnityEngine.Object) null)
    {
      this.hero_ctrl.proxyFSM.SendEvent("HeroCtrl-LeavingScene");
      this.hero_ctrl.transform.SetParent((Transform) null);
    }
    this.NoLongerFirstGame();
    this.SaveLevelState();
    this.SetState(GameState.EXITING_LEVEL);
    this.entryGateName = entryGateName;
    this.targetScene = targetScene;
    this.entryDelay = pauseBeforeEnter;
    this.cameraCtrl.FreezeInPlace();
    if ((UnityEngine.Object) this.hero_ctrl != (UnityEngine.Object) null)
      this.hero_ctrl.ResetState();
    this.LeftScene();
  }

  public void WarpToDreamGate()
  {
    this.entryGateName = "dreamGate";
    this.targetScene = this.playerData.GetString("dreamGateScene");
    this.entryDelay = 0.0f;
    this.cameraCtrl.FreezeInPlace();
    this.BeginSceneTransition(new GameManager.SceneLoadInfo()
    {
      AlwaysUnloadUnusedAssets = true,
      EntryGateName = "dreamGate",
      PreventCameraFadeOut = true,
      SceneName = this.playerData.GetString("dreamGateScene"),
      Visualization = GameManager.SceneLoadVisualizations.Dream
    });
  }

  public void LeftScene(bool doAdditiveLoad = false)
  {
    UnityEngine.SceneManagement.SceneManager.GetSceneByName(this.targetScene);
    if (doAdditiveLoad)
      this.StartCoroutine((IEnumerator) this.LoadSceneAdditive(this.targetScene));
    else
      this.LoadScene(this.targetScene);
  }

  public IEnumerator PlayerDead(float waitTime)
  {
    ModHooks.OnBeforePlayerDead();
    yield return (object) this.orig_PlayerDead(waitTime);
    ModHooks.OnAfterPlayerDead();
  }

  public IEnumerator PlayerDeadFromHazard(float waitTime)
  {
    this.cameraCtrl.FreezeInPlace(true);
    this.NoLongerFirstGame();
    this.SaveLevelState();
    yield return (object) new WaitForSeconds(waitTime);
    this.cameraCtrl.FadeOut(CameraFadeType.HERO_HAZARD_DEATH);
    yield return (object) new WaitForSeconds(0.8f);
    PlayMakerFSM.BroadcastEvent("HAZARD RELOAD");
    this.HazardRespawn();
  }

  public void ReadyForRespawn(bool isFirstLevelForPlayer)
  {
    this.RespawningHero = true;
    this.BeginSceneTransition(new GameManager.SceneLoadInfo()
    {
      PreventCameraFadeOut = true,
      WaitForSceneTransitionCameraFade = false,
      EntryGateName = "",
      SceneName = this.playerData.GetString("respawnScene"),
      Visualization = isFirstLevelForPlayer ? GameManager.SceneLoadVisualizations.ContinueFromSave : GameManager.SceneLoadVisualizations.Default,
      AlwaysUnloadUnusedAssets = true,
      IsFirstLevelForPlayer = isFirstLevelForPlayer
    });
  }

  public void HazardRespawn()
  {
    this.hazardRespawningHero = true;
    this.entryGateName = "";
    this.cameraCtrl.ResetStartTimer();
    this.cameraCtrl.camTarget.mode = CameraTarget.TargetMode.FOLLOW_HERO;
    this.EnterHero();
  }

  public void TimePasses()
  {
    this.playerData.SetBool("bankerTheftCheck", true);
    if (this.playerData.GetBool("defeatedDungDefender") && !this.playerData.GetBool("dungDefenderEncounterReady"))
      this.playerData.SetBoolSwappedArgs(true, "dungDefenderEncounterReady");
    if (this.playerData.GetBool("nailsmithCliff") && !this.playerData.GetBool("nailsmithKilled"))
      this.playerData.SetBoolSwappedArgs(true, "nailsmithSpared");
    if (this.playerData.GetBool("hasDashSlash") && this.playerData.GetBool("nailsmithSpared"))
      this.playerData.SetBoolSwappedArgs(true, "nailsmithSheo");
    if (this.playerData.GetBool("brettaRescued") && this.sm.mapZone.ToString() != "TOWN")
    {
      if ((double) UnityEngine.Random.Range(0.0f, 1f) >= 0.5)
        this.playerData.SetIntSwappedArgs(0, "brettaPosition");
      else
        this.playerData.SetIntSwappedArgs(1, "brettaPosition");
      if (this.playerData.GetBool("brettaSeenBench") && !this.playerData.GetBool("brettaSeenBenchDiary"))
        this.playerData.SetBoolSwappedArgs(true, "brettaSeenBenchDiary");
      if (this.playerData.GetBool("brettaSeenBed") && !this.playerData.GetBool("brettaSeenBedDiary"))
        this.playerData.SetBoolSwappedArgs(true, "brettaSeenBedDiary");
    }
    if (this.playerData.GetBool("legEaterLeft") && this.playerData.GetBool("defeatedNightmareGrimm") && this.sm.mapZone.ToString() != "TOWN" && this.playerData.GetBool("divineFinalConvo"))
      this.playerData.SetBoolSwappedArgs(false, "divineInTown");
    if (this.playerData.GetBool("zoteSpokenCity"))
      this.playerData.SetBoolSwappedArgs(true, "zoteLeftCity");
    if (this.playerData.GetBool("finalGrubRewardCollected"))
      this.playerData.SetBoolSwappedArgs(true, "fatGrubKing");
    if (this.playerData.GetBool("dungDefenderAwoken"))
      this.playerData.SetBoolSwappedArgs(true, "dungDefenderLeft");
    if (this.playerData.GetBool("scaredFlukeHermitEncountered"))
      this.playerData.SetBoolSwappedArgs(true, "scaredFlukeHermitReturned");
    if (this.playerData.GetBool("xunFlowerGiven"))
      this.playerData.SetBoolSwappedArgs(true, "extraFlowerAppear");
    if (!this.playerData.GetBool("nailsmithKilled") || !this.playerData.GetBool("godseekerSpokenAwake"))
      return;
    this.playerData.SetBoolSwappedArgs(true, "nailsmithCorpseAppeared");
  }

  public void FadeSceneIn() => this.cameraCtrl.FadeSceneIn();

  public IEnumerator FadeSceneInWithDelay(float delay)
  {
    if ((double) delay >= 0.0)
      yield return (object) new WaitForSeconds(delay);
    else
      yield return (object) null;
    this.FadeSceneIn();
  }

  public bool IsGamePaused() => this.gameState == GameState.PAUSED;

  public void SetGameMap(GameObject go_gameMap) => this.gameMap = go_gameMap;

  public void CalculateNotchesUsed() => this.playerData.CalculateNotchesUsed();

  public string GetLanguageAsString() => this.gameSettings.gameLanguage.ToString();

  public string GetEntryGateName() => this.entryGateName;

  public void SetPlayerDataBool(string boolName, bool value)
  {
    this.playerData.SetBool(boolName, value);
  }

  public void SetPlayerDataInt(string intName, int value) => this.playerData.SetInt(intName, value);

  public void SetPlayerDataFloat(string floatName, float value)
  {
    this.playerData.SetFloat(floatName, value);
  }

  public void SetPlayerDataString(string stringName, string value)
  {
    this.playerData.SetString(stringName, value);
  }

  public void IncrementPlayerDataInt(string intName) => this.playerData.IncrementInt(intName);

  public void DecrementPlayerDataInt(string intName) => this.playerData.DecrementInt(intName);

  public void IntAdd(string intName, int amount) => this.playerData.IntAdd(intName, amount);

  public bool GetPlayerDataBool(string boolName) => this.playerData.GetBool(boolName);

  public int GetPlayerDataInt(string intName) => this.playerData.GetInt(intName);

  public float GetPlayerDataFloat(string floatName) => this.playerData.GetFloat(floatName);

  public string GetPlayerDataString(string stringName) => this.playerData.GetString(stringName);

  public void SetPlayerDataVector3(string vectorName, Vector3 value)
  {
    this.playerData.SetVector3(vectorName, value);
  }

  public Vector3 GetPlayerDataVector3(string vectorName) => this.playerData.GetVector3(vectorName);

  public T GetPlayerDataVariable<T>(string fieldName) => this.playerData.GetVariable<T>(fieldName);

  public void SetPlayerDataVariable<T>(string fieldName, T value)
  {
    this.playerData.SetVariable<T>(fieldName, value);
  }

  public void EquipCharm(int charmNum) => this.playerData.EquipCharm(charmNum);

  public void UnequipCharm(int charmNum) => this.playerData.UnequipCharm(charmNum);

  public void RefreshOvercharm()
  {
    if (this.playerData.GetInt("charmSlotsFilled") > this.playerData.GetInt("charmSlots"))
      this.playerData.SetBoolSwappedArgs(true, "overcharmed");
    else
      this.playerData.SetBoolSwappedArgs(false, "overcharmed");
  }

  public void UpdateBlueHealth() => this.playerData.UpdateBlueHealth();

  public void SetCurrentMapZoneAsRespawn()
  {
    this.playerData.SetVariableSwappedArgs<MapZone>(this.sm.mapZone, "mapZone");
  }

  public void SetMapZoneToSpecific(string mapZone)
  {
    object obj = Enum.Parse(typeof (MapZone), mapZone);
    if (obj != null)
      this.playerData.SetVariableSwappedArgs<MapZone>((MapZone) obj, nameof (mapZone));
    else
      Debug.LogError((object) $"Couldn't convert {mapZone} to a MapZone");
  }

  public void StartSoulLimiter() => this.playerData.StartSoulLimiter();

  public void EndSoulLimiter() => this.playerData.EndSoulLimiter();

  public bool UpdateGameMap() => this.playerData.UpdateGameMap();

  public void CheckAllMaps() => this.playerData.CheckAllMaps();

  public void AddToScenesVisited(string scene)
  {
    if (this.playerData.GetVariable<List<string>>("scenesVisited").Contains(scene))
      return;
    this.playerData.GetVariable<List<string>>("scenesVisited").Add(scene);
  }

  public bool GetIsSceneVisited(string scene)
  {
    return this.playerData.GetVariable<List<string>>("scenesVisited").Contains(scene);
  }

  public void AddToBenchList()
  {
    if (this.playerData.GetVariable<List<string>>("scenesEncounteredBench").Contains(this.GetSceneNameString()))
      return;
    this.playerData.GetVariable<List<string>>("scenesEncounteredBench").Add(this.GetSceneNameString());
  }

  public void AddToGrubList()
  {
    if (this.playerData.GetVariable<List<string>>("scenesGrubRescued").Contains(this.GetSceneNameString()))
      return;
    this.playerData.GetVariable<List<string>>("scenesGrubRescued").Add(this.GetSceneNameString());
    if (!((UnityEngine.Object) this.gameMap != (UnityEngine.Object) null))
      return;
    this.gameMap.GetComponent<GameMap>().SetupMap(true);
  }

  public void AddToFlameList()
  {
    if (this.playerData.GetVariable<List<string>>("scenesFlameCollected").Contains(this.GetSceneNameString()))
      return;
    this.playerData.GetVariable<List<string>>("scenesFlameCollected").Add(this.GetSceneNameString());
  }

  public void AddToCocoonList()
  {
    if (this.playerData.GetVariable<List<string>>("scenesEncounteredCocoon").Contains(this.GetSceneNameString()))
      return;
    this.playerData.GetVariable<List<string>>("scenesEncounteredCocoon").Add(this.GetSceneNameString());
  }

  public void AddToDreamPlantList()
  {
    if (this.playerData.GetVariable<List<string>>("scenesEncounteredDreamPlant").Contains(this.GetSceneNameString()))
      return;
    this.playerData.GetVariable<List<string>>("scenesEncounteredDreamPlant").Add(this.GetSceneNameString());
  }

  public void AddToDreamPlantCList()
  {
    if (this.playerData.GetVariable<List<string>>("scenesEncounteredDreamPlantC").Contains(this.GetSceneNameString()))
      return;
    this.playerData.GetVariable<List<string>>("scenesEncounteredDreamPlantC").Add(this.GetSceneNameString());
  }

  public void CountGameCompletion() => this.playerData.CountGameCompletion();

  public void CountCharms() => this.playerData.CountCharms();

  public void CountJournalEntries() => this.playerData.CountJournalEntries();

  public void ActivateTestingCheats() => this.playerData.ActivateTestingCheats();

  public void GetAllPowerups() => this.playerData.GetAllPowerups();

  public void StoryRecord_death()
  {
  }

  public void StoryRecord_rescueGrub()
  {
  }

  public void StoryRecord_defeatedShade()
  {
  }

  public void StoryRecord_discoveredArea(string areaName)
  {
  }

  public void StoryRecord_travelledToArea(string areaName)
  {
  }

  public void StoryRecord_bankDeposit(int amount)
  {
  }

  public void StoryRecord_bankWithdraw(int amount)
  {
  }

  public void StoryRecord_boughtCorniferMap(string map)
  {
  }

  public void StoryRecord_visited(string visited)
  {
  }

  public void StoryRecord_defeated(string defeated)
  {
  }

  public void StoryRecord_jiji()
  {
  }

  public void StoryRecord_rodeStag(string dest)
  {
  }

  public void StoryRecord_acquired(string item)
  {
  }

  public void StoryRecord_bought(string item)
  {
  }

  public void StoryRecord_quit()
  {
  }

  public void StoryRecord_rest()
  {
  }

  public void StoryRecord_upgradeNail()
  {
  }

  public void StoryRecord_heartPiece()
  {
  }

  public void StoryRecord_maxHealthUp()
  {
  }

  public void StoryRecord_soulPiece()
  {
  }

  public void StoryRecord_maxSoulUp()
  {
  }

  public void StoryRecord_charmsChanged()
  {
  }

  public void StoryRecord_charmEquipped(string charmName)
  {
  }

  public void StoryRecord_start()
  {
  }

  public void AwardAchievement(string key) => this.achievementHandler.AwardAchievementToPlayer(key);

  public void QueueAchievement(string key) => this.achievementHandler.QueueAchievement(key);

  public void AwardQueuedAchievements() => this.achievementHandler.AwardQueuedAchievements();

  public bool IsAchievementAwarded(string key)
  {
    return this.achievementHandler.AchievementWasAwarded(key);
  }

  public void ClearAllAchievements() => this.achievementHandler.ResetAllAchievements();

  public void CheckCharmAchievements()
  {
    this.CountCharms();
    if (this.playerData.GetBool("hasCharm"))
      this.AwardAchievement("CHARMED");
    if (this.playerData.GetInt("charmsOwned") >= 20)
      this.AwardAchievement("ENCHANTED");
    if (!this.playerData.GetBool("salubraBlessing"))
      return;
    this.AwardAchievement("BLESSED");
  }

  public void CheckGrubAchievements()
  {
    if (this.playerData.GetInt("grubsCollected") >= 23)
      this.AwardAchievement("GRUBFRIEND");
    if (this.playerData.GetInt("grubsCollected") < 46)
      return;
    this.AwardAchievement("METAMORPHOSIS");
  }

  public void CheckStagStationAchievements()
  {
    if (this.playerData.GetInt("stationsOpened") < 4)
      return;
    this.AwardAchievement("STAG_STATION_HALF");
  }

  public void CheckMapAchievement()
  {
    if (!this.playerData.GetBool("mapCrossroads") || !this.playerData.GetBool("mapGreenpath") || !this.playerData.GetBool("mapFogCanyon") || !this.playerData.GetBool("mapRoyalGardens") || !this.playerData.GetBool("mapFungalWastes") || !this.playerData.GetBool("mapCity") || !this.playerData.GetBool("mapWaterways") || !this.playerData.GetBool("mapMines") || !this.playerData.GetBool("mapDeepnest") || !this.playerData.GetBool("mapCliffs") || !this.playerData.GetBool("mapOutskirts") || !this.playerData.GetBool("mapRestingGrounds") || !this.playerData.GetBool("mapAbyss"))
      return;
    this.AwardAchievement("MAP");
  }

  public void CheckJournalAchievements()
  {
    this.playerData.CountJournalEntries();
    if (this.playerData.GetInt("journalEntriesCompleted") >= this.playerData.GetInt("journalEntriesTotal"))
      this.AwardAchievement("HUNTER_1");
    if (!this.playerData.GetBool("killedHunterMark"))
      return;
    this.AwardAchievement("HUNTER_2");
  }

  public void CheckAllAchievements()
  {
    if (!Platform.Current.IsFiringAchievementsFromSavesAllowed)
      return;
    this.CheckMapAchievement();
    this.CheckStagStationAchievements();
    this.CheckGrubAchievements();
    this.CheckCharmAchievements();
    this.CheckJournalAchievements();
    if (this.playerData.GetInt("MPReserveMax") > 0)
      this.AwardAchievement("SOULFUL");
    if (this.playerData.GetInt("MPReserveMax") == this.playerData.GetInt("MPReserveCap"))
      this.AwardAchievement("WORLDSOUL");
    if (this.playerData.GetInt("maxHealthBase") > 5)
      this.AwardAchievement("PROTECTED");
    if (this.playerData.GetInt("maxHealthBase") == this.playerData.GetInt("maxHealthCap"))
      this.AwardAchievement("MASKED");
    if (this.playerData.GetInt("dreamOrbs") >= 600)
      this.AwardAchievement("ATTUNEMENT");
    if (this.playerData.GetBool("dreamNailUpgraded"))
      this.AwardAchievement("AWAKENING");
    if (this.playerData.GetBool("mothDeparted"))
      this.AwardAchievement("ASCENSION");
    if (this.playerData.GetBool("hornet1Defeated"))
      this.AwardAchievement("HORNET_1");
    if (this.playerData.GetBool("hornetOutskirtsDefeated"))
      this.AwardAchievement("HORNET_2");
    if (this.playerData.GetBool("mageLordDefeated"))
      this.AwardAchievement("SOUL_MASTER_DEFEAT");
    if (this.playerData.GetBool("mageLordDreamDefeated"))
      this.AwardAchievement("DREAM_SOUL_MASTER_DEFEAT");
    if (this.playerData.GetBool("killedInfectedKnight"))
      this.AwardAchievement("BROKEN_VESSEL");
    if (this.playerData.GetBool("infectedKnightDreamDefeated"))
      this.AwardAchievement("DREAM_BROKEN_VESSEL");
    if (this.playerData.GetBool("killedDungDefender"))
      this.AwardAchievement("DUNG_DEFENDER");
    if (this.playerData.GetBool("falseKnightDreamDefeated"))
      this.AwardAchievement("DREAM_FK");
    if (this.playerData.GetBool("killedMantisLord"))
      this.AwardAchievement("MANTIS_LORDS");
    if (this.playerData.GetBool("killedJarCollector"))
      this.AwardAchievement("COLLECTOR");
    if (this.playerData.GetBool("killedTraitorLord"))
      this.AwardAchievement("TRAITOR_LORD");
    if (this.playerData.GetBool("killedWhiteDefender"))
      this.AwardAchievement("WHITE_DEFENDER");
    if (this.playerData.GetBool("killedGreyPrince"))
      this.AwardAchievement("GREY_PRINCE");
    if (this.playerData.GetBool("hegemolDefeated"))
      this.AwardAchievement("BEAST");
    if (this.playerData.GetBool("lurienDefeated"))
      this.AwardAchievement("WATCHER");
    if (this.playerData.GetBool("monomonDefeated"))
      this.AwardAchievement("TEACHER");
    if (this.playerData.GetBool("colosseumBronzeCompleted"))
      this.AwardAchievement("COLOSSEUM_1");
    if (this.playerData.GetBool("colosseumSilverCompleted"))
      this.AwardAchievement("COLOSSEUM_2");
    if (this.playerData.GetBool("colosseumGoldCompleted"))
      this.AwardAchievement("COLOSSEUM_3");
    if (this.playerData.GetBool("killedGrimm"))
      this.AwardAchievement("GRIMM");
    if (this.playerData.GetBool("defeatedNightmareGrimm"))
      this.AwardAchievement("NIGHTMARE_GRIMM");
    this.CheckBanishmentAchievement();
    if (this.playerData.GetBool("nailsmithKilled"))
      this.AwardAchievement("NAILSMITH_KILL");
    if (this.playerData.GetBool("nailsmithConvoArt"))
      this.AwardAchievement("NAILSMITH_SPARE");
    if (this.playerData.GetBool("mothDeparted"))
      this.playerData.SetBoolSwappedArgs(true, "hasDreamGate");
    if (this.playerData.GetBool("hasTramPass"))
      this.AddToScenesVisited("Deepnest_26_b");
    if (this.playerData.GetBool("slyRescued"))
      this.AddToScenesVisited("Crossroads_04_b");
    if (this.playerData.GetBool("gotCharm_32"))
      this.AddToScenesVisited("Deepnest_East_14a");
    if (!this.playerData.GetBool("awardAllAchievements"))
      return;
    this.achievementHandler.AwardAllAchievements();
  }

  public void CheckBanishmentAchievement()
  {
    if (!this.playerData.GetBool("destroyedNightmareLantern"))
      return;
    this.AwardAchievement("BANISHMENT");
  }

  public void SetStatusRecordInt(string key, int value)
  {
    Platform.Current.EncryptedSharedData.SetInt(key, value);
  }

  public int GetStatusRecordInt(string key) => Platform.Current.EncryptedSharedData.GetInt(key, 0);

  public void ResetStatusRecords()
  {
    Platform.Current.EncryptedSharedData.DeleteKey("RecPermadeathMode");
  }

  public void SaveStatusRecords() => Platform.Current.EncryptedSharedData.Save();

  public void SetState(GameState newState) => this.gameState = newState;

  public void LoadScene(string destScene)
  {
    destScene = ModHooks.BeforeSceneLoad(destScene);
    this.orig_LoadScene(destScene);
    ModHooks.OnSceneChanged(destScene);
  }

  public IEnumerator LoadSceneAdditive(string destScene)
  {
    Debug.Log((object) ("Loading " + destScene));
    destScene = ModHooks.BeforeSceneLoad(destScene);
    this.tilemapDirty = true;
    this.startedOnThisScene = false;
    this.nextSceneName = destScene;
    this.waitForManualLevelStart = true;
    if (this.DestroyPersonalPools != null)
      this.DestroyPersonalPools();
    if (this.UnloadingLevel != null)
      this.UnloadingLevel();
    string exitingScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
    AsyncOperation asyncOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(destScene, LoadSceneMode.Additive);
    asyncOperation.allowSceneActivation = true;
    yield return (object) asyncOperation;
    yield return (object) UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(exitingScene);
    ModHooks.OnSceneChanged(destScene);
    this.RefreshTilemapInfo(destScene);
    if (this.IsUnloadAssetsRequired(exitingScene, destScene))
    {
      Debug.LogFormat((UnityEngine.Object) this, "Unloading assets due to zone transition");
      yield return (object) Resources.UnloadUnusedAssets();
    }
    GCManager.Collect();
    this.SetupSceneRefs(true);
    this.BeginScene();
    this.OnNextLevelReady();
    this.waitForManualLevelStart = false;
    Debug.Log((object) ("Done Loading " + destScene));
  }

  public void OnNextLevelReady()
  {
    if (!this.IsGameplayScene())
      return;
    this.SetState(GameState.ENTERING_LEVEL);
    this.playerData.SetBoolSwappedArgs(false, "disablePause");
    this.inputHandler.AllowPause();
    this.inputHandler.StartAcceptingInput();
    this.EnterHero(true);
    this.UpdateUIStateFromGameState();
  }

  public void OnWillActivateFirstLevel()
  {
    this.orig_OnWillActivateFirstLevel();
    ModHooks.OnNewGame();
  }

  public IEnumerator LoadFirstScene()
  {
    yield return (object) new WaitForEndOfFrame();
    this.OnWillActivateFirstLevel();
    this.LoadScene("Tutorial_01");
    ModHooks.OnNewGame();
  }

  public void LoadPermadeathUnlockScene()
  {
    if (this.GetStatusRecordInt("RecPermadeathMode") == 0)
      this.LoadScene("PermaDeath_Unlock");
    else
      this.StartCoroutine((IEnumerator) this.ReturnToMainMenu(GameManager.ReturnToMainMenuSaveModes.SaveAndContinueOnFail));
  }

  public void LoadMrMushromScene()
  {
    if (this.playerData.GetInt("mrMushroomState") >= 8)
      this.LoadScene("Cinematic_MrMushroom");
    else
      this.LoadScene("End_Game_Completion");
  }

  public void LoadOpeningCinematic()
  {
    this.SetState(GameState.CUTSCENE);
    this.LoadScene("Intro_Cutscene");
  }

  private void PositionHeroAtSceneEntrance()
  {
    Vector2 position = this.FindEntryPoint(this.entryGateName, new Scene()) ?? new Vector2(-20000f, 20000f);
    if (!((UnityEngine.Object) this.hero_ctrl != (UnityEngine.Object) null))
      return;
    this.hero_ctrl.transform.SetPosition2D(position);
  }

  private Vector2? FindEntryPoint(string entryPointName, Scene filterScene)
  {
    if (this.RespawningHero)
    {
      Transform transform = this.hero_ctrl.LocateSpawnPoint();
      return (UnityEngine.Object) transform != (UnityEngine.Object) null ? new Vector2?((Vector2) transform.transform.position) : new Vector2?();
    }
    if (this.hazardRespawningHero)
      return new Vector2?((Vector2) this.playerData.GetVector3("hazardRespawnLocation"));
    if (this.entryGateName == "dreamGate")
      return new Vector2?(new Vector2(this.playerData.GetFloat("dreamGateX"), this.playerData.GetFloat("dreamGateY")));
    TransitionPoint transitionPoint = this.FindTransitionPoint(entryPointName, filterScene, true);
    return (UnityEngine.Object) transitionPoint != (UnityEngine.Object) null ? new Vector2?((Vector2) transitionPoint.transform.position + transitionPoint.entryOffset) : new Vector2?();
  }

  private TransitionPoint FindTransitionPoint(
    string entryPointName,
    Scene filterScene,
    bool fallbackToAnyAvailable)
  {
    List<TransitionPoint> transitionPoints = TransitionPoint.TransitionPoints;
    for (int index = 0; index < transitionPoints.Count; ++index)
    {
      TransitionPoint transitionPoint = transitionPoints[index];
      if (transitionPoint.name == entryPointName && (!filterScene.IsValid() || transitionPoint.gameObject.scene == filterScene))
        return transitionPoint;
    }
    return fallbackToAnyAvailable && transitionPoints.Count > 0 ? transitionPoints[0] : (TransitionPoint) null;
  }

  private void EnterHero(bool additiveGateSearch = false)
  {
    if (this.entryGateName == "door_dreamReturn" && !string.IsNullOrEmpty(this.playerData.GetString("bossReturnEntryGate")))
    {
      if (this.GetCurrentMapZone() == MapZone.GODS_GLORY.ToString())
        this.entryGateName = this.playerData.GetString("bossReturnEntryGate");
      this.playerData.SetStringSwappedArgs(string.Empty, "bossReturnEntryGate");
    }
    if (this.RespawningHero)
    {
      if (this.needFirstFadeIn)
      {
        this.StartCoroutine((IEnumerator) this.FadeSceneInWithDelay(0.3f));
        this.needFirstFadeIn = false;
      }
      this.StartCoroutine((IEnumerator) this.hero_ctrl.Respawn());
      this.FinishedEnteringScene();
      this.RespawningHero = false;
    }
    else if (this.hazardRespawningHero)
    {
      this.StartCoroutine((IEnumerator) this.hero_ctrl.HazardRespawn());
      this.FinishedEnteringScene();
      this.hazardRespawningHero = false;
    }
    else if (this.entryGateName == "dreamGate")
      this.hero_ctrl.EnterSceneDreamGate();
    else if (!this.startedOnThisScene)
    {
      this.SetState(GameState.ENTERING_LEVEL);
      if (!string.IsNullOrEmpty(this.entryGateName))
      {
        if (additiveGateSearch)
        {
          if (this.verboseMode)
            Debug.Log((object) $"Searching for entry gate {this.entryGateName} in the next scene: {this.nextSceneName}");
          foreach (GameObject rootGameObject in UnityEngine.SceneManagement.SceneManager.GetSceneByName(this.nextSceneName).GetRootGameObjects())
          {
            TransitionPoint component = rootGameObject.GetComponent<TransitionPoint>();
            if ((UnityEngine.Object) component != (UnityEngine.Object) null && component.name == this.entryGateName)
            {
              if (this.verboseMode)
                Debug.Log((object) "SUCCESS - Found as root object");
              this.StartCoroutine((IEnumerator) this.hero_ctrl.EnterScene(component, this.entryDelay));
              return;
            }
            if (rootGameObject.name == "_Transition Gates")
            {
              TransitionPoint[] componentsInChildren = rootGameObject.GetComponentsInChildren<TransitionPoint>();
              for (int index = 0; index < componentsInChildren.Length; ++index)
              {
                if (componentsInChildren[index].name == this.entryGateName)
                {
                  if (this.verboseMode)
                    Debug.Log((object) "SUCCESS - Found in _Transition Gates folder");
                  this.StartCoroutine((IEnumerator) this.hero_ctrl.EnterScene(componentsInChildren[index], this.entryDelay));
                  return;
                }
              }
            }
            TransitionPoint[] componentsInChildren1 = rootGameObject.GetComponentsInChildren<TransitionPoint>();
            for (int index = 0; index < componentsInChildren1.Length; ++index)
            {
              if (componentsInChildren1[index].name == this.entryGateName)
              {
                if (this.verboseMode)
                  Debug.Log((object) "SUCCESS - Found as a child of a random scene object, can't win em all");
                this.StartCoroutine((IEnumerator) this.hero_ctrl.EnterScene(componentsInChildren1[index], this.entryDelay));
                return;
              }
            }
          }
          Debug.LogError((object) "Searching in next scene for TransitionGate failed.");
        }
        else
        {
          GameObject gameObject = GameObject.Find(this.entryGateName);
          if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
          {
            this.StartCoroutine((IEnumerator) this.hero_ctrl.EnterScene(gameObject.GetComponent<TransitionPoint>(), this.entryDelay));
          }
          else
          {
            Debug.LogError((object) $"No entry point found with the name \"{this.entryGateName}\" in this scene ({this.sceneName}). Unable to move hero into position, trying alternative gates...");
            TransitionPoint[] objectsOfType = UnityEngine.Object.FindObjectsOfType<TransitionPoint>();
            if (objectsOfType != null)
            {
              this.StartCoroutine((IEnumerator) this.hero_ctrl.EnterScene(objectsOfType[0], this.entryDelay));
            }
            else
            {
              Debug.LogError((object) "Could not find any gates in this scene. Trying last ditch spawn...");
              this.hero_ctrl.transform.SetPosition2D((float) this.tilemap.width / 2f, (float) this.tilemap.height / 2f);
              this.hero_ctrl.EnterSceneDreamGate();
            }
          }
        }
      }
      else
      {
        Debug.LogError((object) "No entry gate has been defined in the Game Manager, unable to move hero into position.");
        this.FinishedEnteringScene();
      }
    }
    else
    {
      if (!this.IsGameplayScene())
        return;
      this.FinishedEnteringScene();
      this.FadeSceneIn();
    }
  }

  public void FinishedEnteringScene()
  {
    this.SetState(GameState.PLAYING);
    this.entryDelay = 0.0f;
    this.hasFinishedEnteringScene = true;
    if (this.OnFinishedEnteringScene == null)
      return;
    this.OnFinishedEnteringScene();
  }

  private void SetupGameRefs()
  {
    this.playerData = PlayerData.instance;
    this.sceneData = SceneData.instance;
    this.gameCams = GameCameras.instance;
    this.cameraCtrl = this.gameCams.cameraController;
    this.gameSettings = new GameSettings();
    this.inputHandler = this.GetComponent<InputHandler>();
    this.achievementHandler = this.GetComponent<AchievementHandler>();
    if ((UnityEngine.Object) GameManager._spawnedInControlManager == (UnityEngine.Object) null)
    {
      GameManager._spawnedInControlManager = UnityEngine.Object.Instantiate<InControlManager>(this.inControlManagerPrefab);
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) GameManager._spawnedInControlManager);
    }
    this.inventoryFSM = this.gameCams.gameObject.transform.Find("HudCamera").gameObject.transform.Find("Inventory").gameObject.GetComponent<PlayMakerFSM>();
    if ((bool) (UnityEngine.Object) AchievementPopupHandler.Instance)
      AchievementPopupHandler.Instance.Setup(this.achievementHandler);
    Platform.Current.AdjustGraphicsSettings(this.gameSettings);
    if ((UnityEngine.Object) this.inputHandler == (UnityEngine.Object) null)
      Debug.LogError((object) "Couldn't find InputHandler component.");
    if ((UnityEngine.Object) this.achievementHandler == (UnityEngine.Object) null)
      Debug.LogError((object) "Couldn't find AchievementHandler component.");
    UnityEngine.SceneManagement.SceneManager.activeSceneChanged += new UnityAction<Scene, Scene>(this.LevelActivated);
    Platform.Current.SetDisengageHandler((Platform.IDisengageHandler) this);
  }

  public void SetupSceneRefs(bool refreshTilemapInfo)
  {
    this.orig_SetupSceneRefs(refreshTilemapInfo);
    if (!this.IsGameplayScene())
      return;
    tk2dSpriteAnimator component = GameCameras.instance.soulOrbFSM.gameObject.transform.Find("SoulOrb_fill").gameObject.transform.Find("Liquid").gameObject.GetComponent<tk2dSpriteAnimator>();
    component.GetClipByName("Fill").fps = 15.749999f;
    component.GetClipByName("Idle").fps = 10.5f;
    component.GetClipByName("Shrink").fps = 15.749999f;
    component.GetClipByName("Drain").fps = 31.4999981f;
  }

  public void SetupHeroRefs()
  {
    this.hero_ctrl = HeroController.instance;
    this.heroLight = GameObject.FindGameObjectWithTag("HeroLightMain").GetComponent<SpriteRenderer>();
  }

  public void BeginScene()
  {
    this.inputHandler.SceneInit();
    this.ui.SceneInit();
    if ((bool) (UnityEngine.Object) this.hero_ctrl)
      this.hero_ctrl.SceneInit();
    this.gameCams.SceneInit();
    if (this.IsMenuScene())
    {
      this.SetState(GameState.MAIN_MENU);
      this.UpdateUIStateFromGameState();
      Platform.Current.SetSocialPresence("IN_MENU", true);
    }
    else if (this.IsGameplayScene())
    {
      if ((Application.isEditor || Debug.isDebugBuild ? (Time.renderedFrameCount <= 3 ? 1 : 0) : 0) == 0)
        this.PositionHeroAtSceneEntrance();
      if (!((UnityEngine.Object) this.sm != (UnityEngine.Object) null))
        return;
      Platform.Current.SetSocialPresence("EXPLORING_" + this.sm.mapZone.ToString(), true);
    }
    else if (this.IsNonGameplayScene())
    {
      this.SetState(GameState.CUTSCENE);
      this.UpdateUIStateFromGameState();
    }
    else
    {
      Debug.LogError((object) "GM - Scene type is not set to a standard scene type.");
      this.UpdateUIStateFromGameState();
    }
  }

  private void UpdateUIStateFromGameState()
  {
    if ((UnityEngine.Object) this.ui != (UnityEngine.Object) null)
    {
      this.ui.SetUIStartState(this.gameState);
    }
    else
    {
      this.ui = UnityEngine.Object.FindObjectOfType<UIManager>();
      if ((UnityEngine.Object) this.ui != (UnityEngine.Object) null)
        this.ui.SetUIStartState(this.gameState);
      else
        Debug.LogError((object) "GM: Could not find the UI manager in this scene.");
    }
  }

  public void SkipCutscene() => this.StartCoroutine((IEnumerator) this.SkipCutsceneNoMash());

  private IEnumerator SkipCutsceneNoMash()
  {
    if (this.gameState == GameState.CUTSCENE)
    {
      this.ui.HideCutscenePrompt();
      CinematicPlayer objectOfType1 = UnityEngine.Object.FindObjectOfType<CinematicPlayer>();
      if ((UnityEngine.Object) objectOfType1 != (UnityEngine.Object) null)
      {
        yield return (object) this.StartCoroutine((IEnumerator) objectOfType1.SkipVideo());
        this.inputHandler.skippingCutscene = false;
      }
      else
      {
        CutsceneHelper objectOfType2 = UnityEngine.Object.FindObjectOfType<CutsceneHelper>();
        if ((UnityEngine.Object) objectOfType2 != (UnityEngine.Object) null)
        {
          yield return (object) this.StartCoroutine((IEnumerator) objectOfType2.SkipCutscene());
          this.inputHandler.skippingCutscene = false;
        }
        else
        {
          OpeningSequence objectOfType3 = UnityEngine.Object.FindObjectOfType<OpeningSequence>();
          if ((UnityEngine.Object) objectOfType3 != (UnityEngine.Object) null)
          {
            yield return (object) this.StartCoroutine((IEnumerator) objectOfType3.Skip());
            this.inputHandler.skippingCutscene = false;
          }
          else
          {
            StagTravel objectOfType4 = UnityEngine.Object.FindObjectOfType<StagTravel>();
            if ((UnityEngine.Object) objectOfType4 != (UnityEngine.Object) null)
            {
              yield return (object) this.StartCoroutine((IEnumerator) objectOfType4.Skip());
              this.inputHandler.skippingCutscene = false;
            }
            else
              Debug.LogError((object) "Unable to skip, please ensure there is a CinematicPlayer or CutsceneHelper in this scene.");
          }
        }
      }
    }
  }

  public void NoLongerFirstGame()
  {
    if (!this.playerData.GetBool("isFirstGame"))
      return;
    this.playerData.SetBoolSwappedArgs(false, "isFirstGame");
  }

  private void SetupStatusModifiers()
  {
    if (this.gameConfig.clearRecordsOnStart)
      this.ResetStatusRecords();
    if (this.gameConfig.unlockPermadeathMode)
      this.SetStatusRecordInt("RecPermadeathMode", 1);
    if (this.gameConfig.unlockBossRushMode)
      this.SetStatusRecordInt("RecBossRushMode", 1);
    if (this.gameConfig.clearPreferredLanguageSetting)
      Platform.Current.SharedData.DeleteKey("GameLangSet");
    if (!this.gameSettings.CommandArgumentUsed("-forcelang"))
      return;
    Debug.Log((object) "== Language option forced on by command argument.");
    this.gameConfig.hideLanguageOption = true;
  }

  public void MatchBackerCreditsSetting()
  {
    if (this.gameSettings.backerCredits > 0)
      this.playerData.SetBoolSwappedArgs(true, "backerCredits");
    else
      this.playerData.SetBoolSwappedArgs(false, "backerCredits");
  }

  public void RefreshLocalization()
  {
    if (this.RefreshLanguageText == null)
      return;
    this.RefreshLanguageText();
  }

  public void RefreshParticleSystems()
  {
    if (this.RefreshParticleLevel == null)
      return;
    this.RefreshParticleLevel();
  }

  public void ApplyNativeInput()
  {
  }

  public void EnablePermadeathMode() => this.SetStatusRecordInt("RecPermadeathMode", 1);

  public string GetCurrentMapZone() => this.sm.mapZone.ToString();

  public float GetSceneWidth() => this.IsGameplayScene() ? this.sceneWidth : 0.0f;

  public float GetSceneHeight() => this.IsGameplayScene() ? this.sceneHeight : 0.0f;

  public GameObject GetSceneManager() => this.sm.gameObject;

  public string GetFormattedMapZoneString(MapZone mapZone)
  {
    return Language.Language.Get(mapZone.ToString(), "Map Zones");
  }

  public void UpdateSceneName()
  {
    this.sceneName = GameManager.GetBaseSceneName(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
  }

  public static string GetBaseSceneName(string fullSceneName)
  {
    for (int index = 0; index < GameManager.SubSceneNameSuffixes.Length; ++index)
    {
      string subSceneNameSuffix = GameManager.SubSceneNameSuffixes[index];
      if (fullSceneName.EndsWith(subSceneNameSuffix, StringComparison.InvariantCultureIgnoreCase))
        return fullSceneName.Substring(0, fullSceneName.Length - subSceneNameSuffix.Length);
    }
    return fullSceneName;
  }

  public string GetSceneNameString()
  {
    this.UpdateSceneName();
    return this.sceneName;
  }

  private static tk2dTileMap GetTileMap(GameObject gameObject)
  {
    return gameObject.CompareTag("TileMap") ? gameObject.GetComponent<tk2dTileMap>() : (tk2dTileMap) null;
  }

  public void RefreshTilemapInfo(string targetScene)
  {
    tk2dTileMap tk2dTileMap = (tk2dTileMap) null;
    for (int index1 = 0; (UnityEngine.Object) tk2dTileMap == (UnityEngine.Object) null && index1 < UnityEngine.SceneManagement.SceneManager.sceneCount; ++index1)
    {
      Scene sceneAt = UnityEngine.SceneManagement.SceneManager.GetSceneAt(index1);
      if (string.IsNullOrEmpty(targetScene) || !(sceneAt.name != targetScene))
      {
        GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
        for (int index2 = 0; (UnityEngine.Object) tk2dTileMap == (UnityEngine.Object) null && index2 < rootGameObjects.Length; ++index2)
          tk2dTileMap = GameManager.GetTileMap(rootGameObjects[index2]);
      }
    }
    if ((UnityEngine.Object) tk2dTileMap == (UnityEngine.Object) null)
    {
      Debug.LogErrorFormat("Using fallback 1 to find tilemap. Scene {0} requires manual fixing.", (object) targetScene);
      GameObject[] gameObjectsWithTag = GameObject.FindGameObjectsWithTag("TileMap");
      for (int index = 0; (UnityEngine.Object) tk2dTileMap == (UnityEngine.Object) null && index < gameObjectsWithTag.Length; ++index)
        tk2dTileMap = gameObjectsWithTag[index].GetComponent<tk2dTileMap>();
    }
    if ((UnityEngine.Object) tk2dTileMap == (UnityEngine.Object) null)
    {
      Debug.LogErrorFormat("Using fallback 2 to find tilemap. Scene {0} requires manual fixing.", (object) targetScene);
      GameObject gameObject = GameObject.Find("TileMap");
      if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
        tk2dTileMap = GameManager.GetTileMap(gameObject);
    }
    if ((UnityEngine.Object) tk2dTileMap == (UnityEngine.Object) null)
    {
      Debug.LogErrorFormat("Failed to find tilemap in {0} entirely.", (object) targetScene);
    }
    else
    {
      this.tilemap = tk2dTileMap;
      this.sceneWidth = (float) this.tilemap.width;
      this.sceneHeight = (float) this.tilemap.height;
    }
  }

  public void SaveLevelState()
  {
    if (this.SavePersistentObjects == null)
      return;
    this.SavePersistentObjects();
  }

  public void ResetSemiPersistentItems()
  {
    if (this.ResetSemiPersistentObjects != null)
      this.ResetSemiPersistentObjects();
    this.sceneData.ResetSemiPersistentItems();
  }

  public bool IsMenuScene()
  {
    this.UpdateSceneName();
    return this.sceneName == "Menu_Title";
  }

  public bool IsTitleScreenScene()
  {
    this.UpdateSceneName();
    return string.Compare(this.sceneName, "Title_Screens", true) == 0;
  }

  public bool IsGameplayScene()
  {
    this.UpdateSceneName();
    return !this.IsNonGameplayScene();
  }

  public bool IsNonGameplayScene()
  {
    this.UpdateSceneName();
    return this.IsCinematicScene() || this.sceneName == "Knight Pickup" || this.sceneName == "Pre_Menu_Intro" || this.sceneName == "Menu_Title" || this.sceneName == "End_Credits" || this.sceneName == "Menu_Credits" || this.sceneName == "Cutscene_Boss_Door" || this.sceneName == "PermaDeath_Unlock" || this.sceneName == "GG_Unlock" || this.sceneName == "GG_End_Sequence" || this.sceneName == "End_Game_Completion" || this.sceneName == "BetaEnd" || this.sceneName == "PermaDeath" || this.sceneName == "GG_Entrance_Cutscene" || this.sceneName == "GG_Boss_Door_Entrance" || InGameCutsceneInfo.IsInCutscene;
  }

  public bool IsCinematicScene()
  {
    this.UpdateSceneName();
    return this.sceneName == "Intro_Cutscene_Prologue" || this.sceneName == "Opening_Sequence" || this.sceneName == "Prologue_Excerpt" || this.sceneName == "Intro_Cutscene" || this.sceneName == "Cinematic_Stag_travel" || this.sceneName == "PermaDeath" || this.sceneName == "Cinematic_Ending_A" || this.sceneName == "Cinematic_Ending_B" || this.sceneName == "Cinematic_Ending_C" || this.sceneName == "Cinematic_Ending_D" || this.sceneName == "Cinematic_Ending_E" || this.sceneName == "Cinematic_MrMushroom" || this.sceneName == "BetaEnd";
  }

  public bool IsStagTravelScene()
  {
    this.UpdateSceneName();
    return this.sceneName == "Cinematic_Stag_travel";
  }

  public bool IsBetaEndScene()
  {
    this.UpdateSceneName();
    return this.sceneName == "BetaEnd";
  }

  public bool IsTutorialScene()
  {
    this.UpdateSceneName();
    return this.sceneName == "Tutorial_01";
  }

  public bool IsTestScene()
  {
    this.UpdateSceneName();
    return this.sceneName.Contains("test");
  }

  public bool IsBossDoorScene()
  {
    this.UpdateSceneName();
    return this.sceneName == "Cutscene_Boss_Door";
  }

  public bool ShouldKeepHUDCameraActive()
  {
    this.UpdateSceneName();
    return this.sceneName == "GG_Entrance_Cutscene" || this.sceneName == "GG_Boss_Door_Entrance" || this.sceneName == "GG_End_Sequence" || this.sceneName == "Cinematic_Ending_D" || InGameCutsceneInfo.IsInCutscene;
  }

  private static string GetSceneZoneName(string str)
  {
    int num = str.IndexOf('_');
    if (num <= 0)
      return str;
    int index = num - 1;
    while (index > 0 && char.IsDigit(str[index]))
      --index;
    return str.Substring(0, index + 1);
  }

  private static int CountBits(int val)
  {
    int num = 0;
    for (; val != 0; val >>= 1)
    {
      if ((val & 1) != 0)
        ++num;
    }
    return num;
  }

  public bool IsUnloadAssetsRequired(string sourceSceneName, string destinationSceneName)
  {
    WorldInfo.SceneInfo sceneInfo1 = this.worldInfo.GetSceneInfo(sourceSceneName);
    WorldInfo.SceneInfo sceneInfo2 = this.worldInfo.GetSceneInfo(destinationSceneName);
    bool flag1 = false;
    if (sceneInfo1 != null && sceneInfo2 != null)
    {
      bool flag2 = (sceneInfo1.ZoneTags & 1) == 0;
      bool flag3 = (sceneInfo2.ZoneTags & 1) == 0;
      if (GameManager.CountBits(sceneInfo2.ZoneTags) == 1 && sceneInfo2.ZoneTags != sceneInfo1.ZoneTags && !flag2 && !flag3)
        flag1 = true;
    }
    if (Application.isEditor)
    {
      if (flag1)
        Debug.LogFormat((UnityEngine.Object) this, "This transition is a zone transition, which would have a lower memory threshold.");
      return false;
    }
    long memoryUsage = GCManager.GetMemoryUsage();
    if (memoryUsage > 2621440000L /*0x9C400000*/)
    {
      Debug.LogFormat((UnityEngine.Object) this, "Memory exceeds high memory limit ({0}/{1}).", (object) memoryUsage, (object) 2621440000L /*0x9C400000*/);
      return true;
    }
    if (!flag1 || memoryUsage <= 2202009600L /*0x83400000*/)
      return false;
    Debug.LogFormat((UnityEngine.Object) this, "Memory exceeds low memory limit ({0}/{1}), and this is a zone transition.", (object) memoryUsage, (object) 2202009600L /*0x83400000*/);
    return true;
  }

  public void HasSaveFile(int saveSlot, Action<bool> callback)
  {
    Platform.Current.IsSaveSlotInUse(saveSlot, callback);
  }

  public void SaveGame() => this.SaveGame((Action<bool>) (didSave => { }));

  private void ShowSaveIcon()
  {
    UIManager instance = UIManager.instance;
    if ((UnityEngine.Object) instance != (UnityEngine.Object) null && this.saveIconShowCounter == 0)
    {
      CheckpointSprite checkpointSprite = instance.checkpointSprite;
      if ((UnityEngine.Object) checkpointSprite != (UnityEngine.Object) null)
        checkpointSprite.Show();
    }
    ++this.saveIconShowCounter;
  }

  private void HideSaveIcon()
  {
    --this.saveIconShowCounter;
    UIManager instance = UIManager.instance;
    if (!((UnityEngine.Object) instance != (UnityEngine.Object) null) || this.saveIconShowCounter != 0)
      return;
    CheckpointSprite checkpointSprite = instance.checkpointSprite;
    if (!((UnityEngine.Object) checkpointSprite != (UnityEngine.Object) null))
      return;
    checkpointSprite.Hide();
  }

  public void SaveGame(Action<bool> callback) => this.SaveGame(this.profileID, callback);

  private void ResetGameTimer()
  {
    this.sessionPlayTimer = 0.0f;
    this.sessionStartTime = this.playerData.GetFloat("playTime");
  }

  public void IncreaseGameTimer(ref float timer)
  {
    if (this.gameState != GameState.PLAYING && this.gameState != GameState.ENTERING_LEVEL && this.gameState != GameState.EXITING_LEVEL || (double) Time.unscaledDeltaTime >= 1.0)
      return;
    timer += Time.unscaledDeltaTime;
  }

  public void SaveGame(int saveSlot, Action<bool> callback)
  {
    if (saveSlot >= 0)
    {
      this.SaveLevelState();
      if (!this.gameConfig.disableSaveGame)
      {
        this.ShowSaveIcon();
        if ((UnityEngine.Object) this.achievementHandler != (UnityEngine.Object) null)
          this.achievementHandler.FlushRecordsToDisk();
        else
          Debug.LogError((object) "Error saving achievements (PlayerAchievements is null)");
        if (this.playerData != null)
        {
          this.playerData.SetFloat("playTime", this.playerData.GetFloat("playTime") + this.sessionPlayTimer);
          this.ResetGameTimer();
          this.playerData.SetString("version", "1.5.78.11833");
          this.playerData.SetInt("profileID", saveSlot);
          this.playerData.CountGameCompletion();
        }
        else
          Debug.LogError((object) "Error updating PlayerData before save (PlayerData is null)");
        try
        {
          SaveGameData data = new SaveGameData(this.playerData, this.sceneData);
          ModHooks.OnBeforeSaveGameSave(data);
          if (this.moddedData == null)
            this.moddedData = new ModSavegameData();
          ModHooks.OnSaveLocalSettings(this.moddedData);
          try
          {
            string str1 = GameManager.ModdedSavePath(saveSlot);
            string str2 = JsonConvert.SerializeObject((object) this.moddedData, Formatting.Indented, new JsonSerializerSettings()
            {
              ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
              TypeNameHandling = TypeNameHandling.Auto,
              Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
            });
            if (File.Exists(str1 + ".bak"))
              File.Delete(str1 + ".bak");
            if (File.Exists(str1))
              File.Move(str1, str1 + ".bak");
            using (FileStream fileStream = File.Create(str1))
            {
              using (StreamWriter streamWriter = new StreamWriter((Stream) fileStream))
                streamWriter.Write(str2);
            }
          }
          catch (Exception ex)
          {
            Modding.Logger.APILogger.LogError((object) ex);
          }
          string str3;
          try
          {
            str3 = JsonConvert.SerializeObject((object) data, Formatting.Indented, new JsonSerializerSettings()
            {
              ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
              TypeNameHandling = TypeNameHandling.Auto,
              Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
            });
          }
          catch (Exception ex)
          {
            Modding.Logger.LogError("Failed to serialize save using Json.NET, trying fallback.");
            Modding.Logger.APILogger.LogError((object) ex);
            str3 = JsonUtility.ToJson((object) data);
          }
          if ((!this.gameConfig.useSaveEncryption ? 0 : (!Platform.Current.IsFileSystemProtected ? 1 : 0)) != 0)
          {
            string str4 = Encryption.Encrypt(str3);
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            MemoryStream memoryStream = new MemoryStream();
            MemoryStream serializationStream = memoryStream;
            string graph = str4;
            binaryFormatter.Serialize((Stream) serializationStream, (object) graph);
            byte[] array = memoryStream.ToArray();
            memoryStream.Close();
            Platform.Current.WriteSaveSlot(saveSlot, array, (Action<bool>) (didSave =>
            {
              this.HideSaveIcon();
              callback(didSave);
            }));
          }
          else
            Platform.Current.WriteSaveSlot(saveSlot, Encoding.UTF8.GetBytes(str3), (Action<bool>) (didSave =>
            {
              this.HideSaveIcon();
              if (callback == null)
                return;
              callback(didSave);
            }));
        }
        catch (Exception ex)
        {
          Debug.LogError((object) ("GM Save - There was an error saving the game: " + ex?.ToString()));
          this.HideSaveIcon();
          if (callback != null)
            CoreLoop.InvokeNext((Action) (() => callback(false)));
        }
        ModHooks.OnSavegameSave(saveSlot);
      }
      else
      {
        Debug.Log((object) "Saving game disabled. No save file written.");
        if (callback == null)
          return;
        CoreLoop.InvokeNext((Action) (() => callback(false)));
      }
    }
    else
    {
      Debug.LogError((object) ("Save game slot not valid: " + saveSlot.ToString()));
      if (callback == null)
        return;
      CoreLoop.InvokeNext((Action) (() => callback(false)));
    }
  }

  public void LoadGameFromUI(int saveSlot)
  {
    this.StartCoroutine((IEnumerator) this.LoadGameFromUIRoutine(saveSlot));
  }

  private IEnumerator LoadGameFromUIRoutine(int saveSlot)
  {
    this.ui.ContinueGame();
    bool finishedLoading = false;
    bool successfullyLoaded = false;
    this.LoadGame(saveSlot, (Action<bool>) (didLoad =>
    {
      finishedLoading = true;
      successfullyLoaded = didLoad;
    }));
    while (!finishedLoading)
      yield return (object) null;
    if (successfullyLoaded)
      this.ContinueGame();
    else
      this.ui.UIGoToMainMenu();
  }

  public void LoadGame(int saveSlot, Action<bool> callback)
  {
    if (!Platform.IsSaveSlotIndexValid(saveSlot))
    {
      Debug.LogErrorFormat("Cannot load from invalid save slot index {0}", (object) saveSlot);
      if (callback == null)
        return;
      CoreLoop.InvokeNext((Action) (() => callback(false)));
    }
    else
    {
      try
      {
        string path = GameManager.ModdedSavePath(saveSlot);
        if (File.Exists(path))
        {
          using (FileStream fileStream = File.OpenRead(path))
          {
            using (StreamReader streamReader = new StreamReader((Stream) fileStream))
            {
              string end = streamReader.ReadToEnd();
              this.moddedData = JsonConvert.DeserializeObject<ModSavegameData>(end, new JsonSerializerSettings()
              {
                ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
                TypeNameHandling = TypeNameHandling.Auto,
                ObjectCreationHandling = ObjectCreationHandling.Replace,
                Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
              });
              if (this.moddedData == null)
              {
                Modding.Logger.APILogger.LogError("Loaded mod savegame data deserialized to null: " + end);
                this.moddedData = new ModSavegameData();
              }
            }
          }
        }
        else
          this.moddedData = new ModSavegameData();
      }
      catch (Exception ex)
      {
        Modding.Logger.APILogger.LogError((object) ex);
        this.moddedData = new ModSavegameData();
      }
      ModHooks.OnLoadLocalSettings(this.moddedData);
      Platform.Current.ReadSaveSlot(saveSlot, (Action<byte[]>) (fileBytes =>
      {
        bool flag;
        try
        {
          string json = (!this.gameConfig.useSaveEncryption ? 0 : (!Platform.Current.IsFileSystemProtected ? 1 : 0)) == 0 ? Encoding.UTF8.GetString(fileBytes) : Encryption.Decrypt((string) new BinaryFormatter().Deserialize((Stream) new MemoryStream(fileBytes)));
          SaveGameData data;
          try
          {
            data = JsonConvert.DeserializeObject<SaveGameData>(json, new JsonSerializerSettings()
            {
              ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
              TypeNameHandling = TypeNameHandling.Auto,
              ObjectCreationHandling = ObjectCreationHandling.Replace,
              Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
            });
          }
          catch (Exception ex)
          {
            Modding.Logger.APILogger.LogError("Failed to read save using Json.NET (GameManager::LoadGame), falling back.");
            Modding.Logger.APILogger.LogError((object) ex);
            data = JsonUtility.FromJson<SaveGameData>(json);
          }
          PlayerData playerData = data.playerData;
          SceneData sceneData = data.sceneData;
          PlayerData.instance = playerData;
          this.playerData = playerData;
          SceneData.instance = sceneData;
          ModHooks.OnAfterSaveGameLoad(data);
          this.sceneData = sceneData;
          this.profileID = saveSlot;
          this.inputHandler.RefreshPlayerData();
          ModHooks.OnSavegameLoad(saveSlot);
          flag = true;
        }
        catch (Exception ex)
        {
          Debug.LogFormat("Error loading save file for slot {0}: {1}", (object) saveSlot, (object) ex);
          flag = false;
        }
        if (callback == null)
          return;
        callback(flag);
      }));
    }
  }

  public void ClearSaveFile(int saveSlot, Action<bool> callback)
  {
    ModHooks.OnSavegameClear(saveSlot);
    this.orig_ClearSaveFile(saveSlot, callback);
    ModHooks.OnAfterSaveGameClear(saveSlot);
  }

  public void GetSaveStatsForSlot(int saveSlot, Action<SaveStats> callback)
  {
    if (!Platform.IsSaveSlotIndexValid(saveSlot))
    {
      Debug.LogErrorFormat("Cannot get save stats for invalid slot {0}", (object) saveSlot);
      if (callback == null)
        return;
      CoreLoop.InvokeNext((Action) (() => callback((SaveStats) null)));
    }
    else
      Platform.Current.ReadSaveSlot(saveSlot, (Action<byte[]>) (fileBytes =>
      {
        if (fileBytes == null)
        {
          if (callback == null)
            return;
          CoreLoop.InvokeNext((Action) (() => callback((SaveStats) null)));
        }
        else
        {
          try
          {
            string json = (!this.gameConfig.useSaveEncryption ? 0 : (!Platform.Current.IsFileSystemProtected ? 1 : 0)) == 0 ? Encoding.UTF8.GetString(fileBytes) : Encryption.Decrypt((string) new BinaryFormatter().Deserialize((Stream) new MemoryStream(fileBytes)));
            SaveGameData saveGameData;
            try
            {
              saveGameData = JsonConvert.DeserializeObject<SaveGameData>(json, new JsonSerializerSettings()
              {
                ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
                TypeNameHandling = TypeNameHandling.Auto,
                ObjectCreationHandling = ObjectCreationHandling.Replace,
                Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
              });
            }
            catch (Exception ex)
            {
              Modding.Logger.APILogger.LogWarn($"Failed to get save stats for slot {saveSlot} using Json.NET, falling back");
              saveGameData = JsonUtility.FromJson<SaveGameData>(json);
            }
            PlayerData playerData = saveGameData.playerData;
            SaveStats saveStats = new SaveStats(playerData.GetInt("maxHealthBase"), playerData.GetInt("geo"), playerData.GetVariable<MapZone>("mapZone"), playerData.GetFloat("playTime"), playerData.GetInt("MPReserveMax"), playerData.GetInt("permadeathMode"), playerData.GetBool("bossRushMode"), playerData.GetFloat("completionPercentage"), playerData.GetBool("unlockedCompletionRate"));
            if (callback == null)
              return;
            CoreLoop.InvokeNext((Action) (() => callback(saveStats)));
          }
          catch (Exception ex)
          {
            Debug.LogError((object) $"Error while loading save file for slot {(object) saveSlot} Exception: {(object) ex}");
            if (callback == null)
              return;
            CoreLoop.InvokeNext((Action) (() => callback((SaveStats) null)));
          }
        }
      }));
  }

  public IEnumerator PauseGameToggleByMenu()
  {
    yield return (object) null;
    IEnumerator iterator = this.PauseGameToggle();
    while (iterator.MoveNext())
      yield return iterator.Current;
  }

  public IEnumerator PauseGameToggle()
  {
    if (!this.TimeSlowed)
    {
      if (!this.playerData.GetBool("disablePause") && this.gameState == GameState.PLAYING)
      {
        this.gameCams.StopCameraShake();
        this.inputHandler.PreventPause();
        this.inputHandler.StopUIInput();
        this.actorSnapshotPaused.TransitionTo(0.0f);
        this.isPaused = true;
        this.SetState(GameState.PAUSED);
        this.ui.AudioGoToPauseMenu(0.2f);
        this.ui.SetState(UIState.PAUSED);
        if ((UnityEngine.Object) HeroController.instance != (UnityEngine.Object) null)
          HeroController.instance.Pause();
        this.gameCams.MoveMenuToHUDCamera();
        this.SetTimeScale(0.0f);
        yield return (object) new WaitForSecondsRealtime(0.8f);
        this.inputHandler.AllowPause();
      }
      else if (this.gameState == GameState.PAUSED)
      {
        this.gameCams.ResumeCameraShake();
        this.inputHandler.PreventPause();
        this.actorSnapshotUnpaused.TransitionTo(0.0f);
        this.isPaused = false;
        this.ui.AudioGoToGameplay(0.2f);
        this.ui.SetState(UIState.PLAYING);
        this.SetState(GameState.PLAYING);
        if ((UnityEngine.Object) HeroController.instance != (UnityEngine.Object) null)
          HeroController.instance.UnPause();
        MenuButtonList.ClearAllLastSelected();
        this.SetTimeScale(1f);
        yield return (object) new WaitForSecondsRealtime(0.8f);
        this.inputHandler.AllowPause();
      }
    }
  }

  private IEnumerator SetTimeScale(float newTimeScale, float duration)
  {
    float lastTimeScale = TimeController.GenericTimeScale;
    for (float timer = 0.0f; (double) timer < (double) duration; timer += Time.unscaledDeltaTime)
    {
      float t = Mathf.Clamp01(timer / duration);
      this.SetTimeScale(Mathf.Lerp(lastTimeScale, newTimeScale, t));
      yield return (object) null;
    }
    this.SetTimeScale(newTimeScale);
  }

  private void SetTimeScale(float newTimeScale)
  {
    if (this.timeSlowedCount > 1)
      newTimeScale = Mathf.Min(newTimeScale, TimeController.GenericTimeScale);
    TimeController.GenericTimeScale = (double) newTimeScale > 0.0099999997764825821 ? newTimeScale : 0.0f;
  }

  public void FreezeMoment(int type)
  {
    if (type == 0)
      this.StartCoroutine((IEnumerator) this.FreezeMoment(0.01f, 0.35f, 0.1f, 0.0f));
    else if (type == 1)
      this.StartCoroutine((IEnumerator) this.FreezeMoment(0.04f, 0.03f, 0.04f, 0.0f));
    else if (type == 2)
      this.StartCoroutine((IEnumerator) this.FreezeMoment(0.25f, 2f, 0.25f, 0.15f));
    else if (type == 3)
      this.StartCoroutine((IEnumerator) this.FreezeMoment(0.01f, 0.25f, 0.1f, 0.0f));
    if (type == 4)
      this.StartCoroutine((IEnumerator) this.FreezeMoment(0.01f, 0.25f, 0.1f, 0.0f));
    if (type != 5)
      return;
    this.StartCoroutine((IEnumerator) this.FreezeMoment(0.01f, 0.25f, 0.1f, 0.0f));
  }

  public IEnumerator FreezeMoment(
    float rampDownTime,
    float waitTime,
    float rampUpTime,
    float targetSpeed)
  {
    ++this.timeSlowedCount;
    yield return (object) this.StartCoroutine((IEnumerator) this.SetTimeScale(targetSpeed, rampDownTime));
    for (float timer = 0.0f; (double) timer < (double) waitTime; timer += Time.unscaledDeltaTime)
      yield return (object) null;
    yield return (object) this.StartCoroutine((IEnumerator) this.SetTimeScale(1f, rampUpTime));
    --this.timeSlowedCount;
  }

  public IEnumerator FreezeMomentGC(
    float rampDownTime,
    float waitTime,
    float rampUpTime,
    float targetSpeed)
  {
    ++this.timeSlowedCount;
    yield return (object) this.StartCoroutine((IEnumerator) this.SetTimeScale(targetSpeed, rampDownTime));
    for (float timer = 0.0f; (double) timer < (double) waitTime; timer += Time.unscaledDeltaTime)
      yield return (object) null;
    GCManager.Collect();
    yield return (object) this.StartCoroutine((IEnumerator) this.SetTimeScale(1f, rampUpTime));
    --this.timeSlowedCount;
  }

  public IEnumerator FreezeMoment(
    float rampDownTime,
    float waitTime,
    float rampUpTime,
    bool runGc = false)
  {
    ++this.timeSlowedCount;
    yield return (object) this.StartCoroutine((IEnumerator) this.SetTimeScale(0.0f, rampDownTime));
    for (float timer = 0.0f; (double) timer < (double) waitTime; timer += Time.unscaledDeltaTime)
      yield return (object) null;
    yield return (object) this.StartCoroutine((IEnumerator) this.SetTimeScale(1f, rampUpTime));
    --this.timeSlowedCount;
  }

  public void EnsureSaveSlotSpace(Action<bool> callback)
  {
    Platform.Current.EnsureSaveSlotSpace(this.profileID, callback);
  }

  public void StartNewGame(bool permadeathMode = false, bool bossRushMode = false)
  {
    if (permadeathMode)
      this.playerData.SetIntSwappedArgs(1, nameof (permadeathMode));
    else
      this.playerData.SetIntSwappedArgs(0, nameof (permadeathMode));
    this.MatchBackerCreditsSetting();
    if (bossRushMode)
    {
      this.playerData.AddGGPlayerDataOverrides();
      this.StartCoroutine((IEnumerator) this.RunContinueGame());
    }
    else
      this.StartCoroutine((IEnumerator) this.RunStartNewGame());
  }

  public IEnumerator RunStartNewGame()
  {
    this.cameraCtrl.FadeOut(CameraFadeType.START_FADE);
    this.noMusicSnapshot.TransitionTo(2f);
    this.noAtmosSnapshot.TransitionTo(2f);
    yield return (object) new WaitForSeconds(2.6f);
    this.ui.MakeMenuLean();
    this.BeginSceneTransition(new GameManager.SceneLoadInfo()
    {
      AlwaysUnloadUnusedAssets = true,
      IsFirstLevelForPlayer = true,
      PreventCameraFadeOut = true,
      WaitForSceneTransitionCameraFade = false,
      SceneName = "Opening_Sequence",
      Visualization = GameManager.SceneLoadVisualizations.Custom
    });
  }

  public void ContinueGame()
  {
    this.MatchBackerCreditsSetting();
    this.StartCoroutine((IEnumerator) this.RunContinueGame());
  }

  public IEnumerator RunContinueGame()
  {
    this.cameraCtrl.FadeOut(CameraFadeType.START_FADE);
    this.noMusicSnapshot.TransitionTo(2f);
    this.noAtmosSnapshot.TransitionTo(2f);
    yield return (object) new WaitForSeconds(2.6f);
    this.audioManager.ApplyMusicCue(this.noMusicCue, 0.0f, 0.0f, false);
    this.ui.MakeMenuLean();
    this.isLoading = true;
    this.SetState(GameState.LOADING);
    this.loadVisualization = GameManager.SceneLoadVisualizations.Default;
    SaveDataUpgradeHandler.UpgradeSaveData(ref this.playerData);
    yield return (object) UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Knight_Pickup", LoadSceneMode.Additive);
    this.SetupSceneRefs(false);
    yield return (object) null;
    UnityEngine.SceneManagement.SceneManager.UnloadScene("Knight_Pickup");
    this.needFirstFadeIn = true;
    this.isLoading = false;
    this.ReadyForRespawn(true);
  }

  public IEnumerator ReturnToMainMenu(
    GameManager.ReturnToMainMenuSaveModes saveMode,
    Action<bool> callback = null)
  {
    if (BossSequenceController.IsInSequence)
      BossSequenceController.RestoreBindings();
    this.StoryRecord_quit();
    this.TimePasses();
    if (saveMode != GameManager.ReturnToMainMenuSaveModes.DontSave)
    {
      bool? saveComplete = new bool?();
      this.SaveGame(this.profileID, (Action<bool>) (didSave => saveComplete = new bool?(didSave)));
      while (!saveComplete.HasValue)
        yield return (object) null;
      if (callback != null)
        callback(saveComplete.Value);
      if (saveMode == GameManager.ReturnToMainMenuSaveModes.SaveAndCancelOnFail && !saveComplete.Value)
        yield break;
    }
    else if (callback != null)
      callback(false);
    this.cameraCtrl.FreezeInPlace(true);
    this.cameraCtrl.FadeOut(CameraFadeType.JUST_FADE);
    this.noMusicSnapshot.TransitionTo(1.5f);
    this.noAtmosSnapshot.TransitionTo(1.5f);
    for (float timer = 0.0f; (double) timer < 2.0; timer += Time.unscaledDeltaTime)
      yield return (object) null;
    StandaloneLoadingSpinner standaloneLoadingSpinner = UnityEngine.Object.Instantiate<StandaloneLoadingSpinner>(this.standaloneLoadingSpinnerPrefab);
    standaloneLoadingSpinner.Setup(this);
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) standaloneLoadingSpinner.gameObject);
    if (this.UnloadingLevel != null)
    {
      try
      {
        this.UnloadingLevel();
      }
      catch (Exception ex)
      {
        Debug.LogErrorFormat("Error while UnloadingLevel in QuitToMenu, attempting to continue regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    if (this.DestroyPersonalPools != null)
    {
      try
      {
        this.DestroyPersonalPools();
      }
      catch (Exception ex)
      {
        Debug.LogErrorFormat("Error while DestroyingPersonalPools in QuitToMenu, attempting to continue regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    PlayMakerFSM.BroadcastEvent("QUIT TO MENU");
    this.waitForManualLevelStart = true;
    StaticVariableList.Clear();
    yield return (object) UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Quit_To_Menu", LoadSceneMode.Single);
  }

  public void WillTerminateInBackground()
  {
    if (this.gameState != GameState.PLAYING && this.gameState != GameState.PAUSED)
      return;
    Debug.LogFormat("Saving in background, because we're about to terminate.");
    this.SaveGame();
  }

  void Platform.IDisengageHandler.OnDisengage(Action next)
  {
    if (this.gameState == GameState.PLAYING || this.gameState == GameState.PAUSED)
      this.EmergencyReturnToMenu((Action) (() => next()));
    else
      next();
  }

  public GameManager.ControllerConnectionStates GetControllerConnectionState()
  {
    if ((UnityEngine.Object) this.inputHandler == (UnityEngine.Object) null)
      return GameManager.ControllerConnectionStates.PossiblyConnected;
    InputDevice activeDevice = InputManager.ActiveDevice;
    if (activeDevice == null)
      return GameManager.ControllerConnectionStates.NullDevice;
    if (activeDevice == InputDevice.Null)
      return GameManager.ControllerConnectionStates.DummyDevice;
    return !activeDevice.IsAttached ? GameManager.ControllerConnectionStates.DetachedDevice : GameManager.ControllerConnectionStates.ConnectedAndReady;
  }

  private void EmergencyReturnToMenu(Action callback)
  {
    this.isEmergencyReturningToMenu = true;
    Debug.LogFormat("Performing emergency return to menu...");
    if (BossSequenceController.IsInSequence)
      BossSequenceController.RestoreBindings();
    if (callback != null)
      CoreLoop.InvokeNext(callback);
    this.inputHandler.StopUIInput();
    this.cameraCtrl.FreezeInPlace(true);
    this.noMusicSnapshot.TransitionTo(0.0f);
    this.noAtmosSnapshot.TransitionTo(0.0f);
    StandaloneLoadingSpinner standaloneLoadingSpinner = UnityEngine.Object.Instantiate<StandaloneLoadingSpinner>(this.standaloneLoadingSpinnerPrefab);
    standaloneLoadingSpinner.Setup(this);
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) standaloneLoadingSpinner.gameObject);
    if (this.UnloadingLevel != null)
    {
      try
      {
        this.UnloadingLevel();
      }
      catch (Exception ex)
      {
        Debug.LogErrorFormat("Error while UnloadingLevel in QuitToMenu, attempting to continue regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    if (this.DestroyPersonalPools != null)
    {
      try
      {
        this.DestroyPersonalPools();
      }
      catch (Exception ex)
      {
        Debug.LogErrorFormat("Error while DestroyingPersonalPools in QuitToMenu, attempting to continue regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    PlayMakerFSM.BroadcastEvent("QUIT TO MENU");
    this.waitForManualLevelStart = true;
    UnityEngine.SceneManagement.SceneManager.LoadScene("Quit_To_Menu", LoadSceneMode.Single);
  }

  public IEnumerator QuitGame()
  {
    this.StoryRecord_quit();
    FSMUtility.SendEventToGameObject(GameObject.Find("Quit Blanker"), "START FADE");
    yield return (object) new WaitForSeconds(0.5f);
    Application.Quit();
  }

  public void LoadedBoss()
  {
    if (this.OnLoadedBoss == null)
      return;
    this.OnLoadedBoss();
  }

  public void DoDestroyPersonalPools()
  {
    if (this.DestroyPersonalPools == null)
      return;
    this.DestroyPersonalPools();
  }

  public float GetImplicitCinematicVolume()
  {
    return Mathf.Clamp01(this.gameSettings.masterVolume / 10f) * Mathf.Clamp01(this.gameSettings.soundVolume / 10f);
  }

  [CompilerGenerated]
  public UIManager orig_get_ui() => this.\u003Cui\u003Ek__BackingField;

  private void orig_OnApplicationQuit()
  {
    if (!this.startedLanguageDisabled)
      return;
    this.gameConfig.hideLanguageOption = true;
  }

  public void orig_LoadScene(string destScene)
  {
    this.tilemapDirty = true;
    this.startedOnThisScene = false;
    this.nextSceneName = destScene;
    if (this.DestroyPersonalPools != null)
      this.DestroyPersonalPools();
    if (this.UnloadingLevel != null)
      this.UnloadingLevel();
    UnityEngine.SceneManagement.SceneManager.LoadScene(destScene);
  }

  public void orig_BeginSceneTransition(GameManager.SceneLoadInfo info)
  {
    this.inventoryFSM.SendEvent("INVENTORY CANCEL");
    if (info.IsFirstLevelForPlayer)
      this.ResetGameTimer();
    if (BossSequenceController.IsInSequence)
    {
      if (BossSequenceController.ForceAssetUnload)
      {
        info.AlwaysUnloadUnusedAssets = true;
        Debug.Log((object) "Asset unload forced by next boss scene.");
      }
      else if (HeroController.instance.IsDreamReturning)
      {
        info.AlwaysUnloadUnusedAssets = true;
        Debug.Log((object) "Asset unload force by death in boss sequence.");
      }
    }
    else if (BossStatueLoadManager.ShouldUnload)
    {
      info.AlwaysUnloadUnusedAssets = true;
      Debug.Log((object) "Asset unload forced by challenging new boss statue");
    }
    this.StartCoroutine((IEnumerator) this.BeginSceneTransitionRoutine(info));
  }

  public void orig_ClearSaveFile(int saveSlot, Action<bool> callback)
  {
    if (!Platform.IsSaveSlotIndexValid(saveSlot))
    {
      Debug.LogErrorFormat("Cannot clear invalid save slot index {0}", (object) saveSlot);
      if (callback == null)
        return;
      CoreLoop.InvokeNext((Action) (() => callback(false)));
    }
    else
    {
      Debug.LogFormat("Save file {0} {1}", (object) saveSlot, (object) "clearing...");
      Platform.Current.ClearSaveSlot(saveSlot, (Action<bool>) (didClear =>
      {
        Debug.LogFormat("Save file {0} {1}", (object) saveSlot, didClear ? (object) "cleared" : (object) "failed to clear");
        if (didClear)
        {
          this.playerData.Reset();
          this.sceneData.Reset();
        }
        if (callback == null)
          return;
        callback(didClear);
      }));
    }
  }

  public IEnumerator orig_PlayerDead(float waitTime)
  {
    this.cameraCtrl.FreezeInPlace(true);
    this.NoLongerFirstGame();
    this.ResetSemiPersistentItems();
    bool finishedSaving = false;
    this.SaveGame(this.profileID, (Action<bool>) (didSave => finishedSaving = true));
    yield return (object) new WaitForSeconds(waitTime);
    this.cameraCtrl.FadeOut(CameraFadeType.HERO_DEATH);
    yield return (object) new WaitForSeconds(0.8f);
    while (!finishedSaving)
      yield return (object) null;
    if (this.playerData.GetInt("permadeathMode") == 0)
      this.ReadyForRespawn(false);
    else if (this.playerData.GetInt("permadeathMode") == 2)
      this.LoadScene("PermaDeath");
  }

  private static string ModdedSavePath(int slot)
  {
    return Path.Combine(Application.persistentDataPath, $"user{slot}.modded.json");
  }

  public void orig_SetupSceneRefs(bool refreshTilemapInfo)
  {
    this.UpdateSceneName();
    if ((UnityEngine.Object) this.ui == (UnityEngine.Object) null)
      this.ui = UIManager.instance;
    GameObject gameObjectWithTag = GameObject.FindGameObjectWithTag("SceneManager");
    if ((UnityEngine.Object) gameObjectWithTag != (UnityEngine.Object) null)
      this.sm = gameObjectWithTag.GetComponent<SceneManager>();
    else
      Debug.Log((object) ("Scene Manager missing from scene " + this.sceneName));
    if (!this.IsGameplayScene())
      return;
    if ((UnityEngine.Object) this.hero_ctrl == (UnityEngine.Object) null)
      this.SetupHeroRefs();
    this.inputHandler.AttachHeroController(this.hero_ctrl);
    if (refreshTilemapInfo)
      this.RefreshTilemapInfo(this.sceneName);
    this.soulOrb_fsm = this.gameCams.soulOrbFSM;
    this.soulVessel_fsm = this.gameCams.soulVesselFSM;
  }

  public void orig_OnWillActivateFirstLevel()
  {
    HeroController.instance.isEnteringFirstLevel = true;
    this.entryGateName = "top1";
    this.SetState(GameState.PLAYING);
    this.ui.ConfigureMenu();
  }

  public IEnumerator PauseToggleDynamicMenu(MenuScreen screen, bool allowUnpause = false)
  {
    if (!this.TimeSlowed)
    {
      if (!this.playerData.GetBool("disablePause") && this.gameState == GameState.PLAYING)
      {
        this.gameCams.StopCameraShake();
        this.inputHandler.PreventPause();
        this.inputHandler.StopUIInput();
        this.actorSnapshotPaused.TransitionTo(0.0f);
        this.isPaused = true;
        this.SetState(GameState.PAUSED);
        this.ui.AudioGoToPauseMenu(0.2f);
        this.ui.UIPauseToDynamicMenu(screen);
        if ((UnityEngine.Object) HeroController.instance != (UnityEngine.Object) null)
          HeroController.instance.Pause();
        this.gameCams.MoveMenuToHUDCamera();
        this.SetTimeScale(0.0f);
        yield return (object) new WaitForSecondsRealtime(0.8f);
        this.inputHandler.AllowPause();
      }
      else if (allowUnpause && this.gameState == GameState.PAUSED)
      {
        this.gameCams.ResumeCameraShake();
        this.inputHandler.PreventPause();
        this.actorSnapshotUnpaused.TransitionTo(0.0f);
        this.isPaused = false;
        this.ui.AudioGoToGameplay(0.2f);
        this.ui.SetState(UIState.PLAYING);
        this.SetState(GameState.PLAYING);
        if ((UnityEngine.Object) HeroController.instance != (UnityEngine.Object) null)
          HeroController.instance.UnPause();
        MenuButtonList.ClearAllLastSelected();
        this.SetTimeScale(1f);
        yield return (object) new WaitForSecondsRealtime(0.8f);
        this.inputHandler.AllowPause();
      }
    }
  }

  public delegate void SavePersistentState();

  public delegate void ResetSemiPersistentState();

  public delegate void DestroyPooledObjects();

  public delegate void UnloadLevel();

  public delegate void RefreshLanguage();

  public delegate void RefreshParticles();

  public delegate void BossLoad();

  public delegate void EnterSceneEvent();

  public delegate void SceneTransitionFinishEvent();

  public enum SceneLoadVisualizations
  {
    Custom = -1, // 0xFFFFFFFF
    Default = 0,
    Dream = 1,
    Colosseum = 2,
    GrimmDream = 3,
    ContinueFromSave = 4,
    GodsAndGlory = 5,
  }

  public class SceneLoadInfo
  {
    public bool IsFirstLevelForPlayer;
    public string SceneName;
    public GatePosition? HeroLeaveDirection;
    public string EntryGateName;
    public float EntryDelay;
    public bool PreventCameraFadeOut;
    public bool WaitForSceneTransitionCameraFade;
    public GameManager.SceneLoadVisualizations Visualization;
    public bool AlwaysUnloadUnusedAssets;
    public bool forceWaitFetch;

    public virtual void NotifyFetchComplete()
    {
    }

    public virtual bool IsReadyToActivate() => true;

    public virtual void NotifyFinished()
    {
    }
  }

  public delegate void SceneTransitionBeganDelegate(SceneLoad sceneLoad);

  public enum ReturnToMainMenuSaveModes
  {
    SaveAndCancelOnFail,
    SaveAndContinueOnFail,
    DontSave,
  }

  public enum ControllerConnectionStates
  {
    DetachedDevice,
    DummyDevice,
    NullDevice,
    PossiblyConnected,
    ConnectedAndReady,
  }
}
