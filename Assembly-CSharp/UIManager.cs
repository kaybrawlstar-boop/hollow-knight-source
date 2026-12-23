// Decompiled with JetBrains decompiler
// Type: UIManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using Modding.Utils;
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class UIManager : MonoBehaviour
{
  private GameManager gm;
  private GameSettings gs;
  private HeroController hero_ctrl;
  private PlayerData playerData;
  private InputHandler ih;
  public MenuAudioController uiAudioPlayer;
  public HollowKnightInputModule inputModule;
  [Space]
  public float MENU_FADE_SPEED = 3.2f;
  private const float MENU_FADE_DELAY = 0.1f;
  private const float MENU_MODAL_DIMMER_ALPHA = 0.8f;
  private const float MENU_FADE_ALPHA_TOLERANCE = 0.05f;
  private const float MENU_FADE_FAILSAFE = 2f;
  [Header("State")]
  [Space(6f)]
  public UIState uiState;
  public MainMenuState menuState;
  [Header("Event System")]
  [Space(6f)]
  public EventSystem eventSystem;
  [Header("Main Elements")]
  [Space(6f)]
  public Canvas UICanvas;
  public CanvasGroup modalDimmer;
  public CanvasScaler canvasScaler;
  [Header("Menu Audio")]
  [Space(6f)]
  public AudioMixerSnapshot gameplaySnapshot;
  public AudioMixerSnapshot menuSilenceSnapshot;
  public AudioMixerSnapshot menuPauseSnapshot;
  [Header("Main Menu")]
  [Space(6f)]
  public CanvasGroup mainMenuScreen;
  public MainMenuOptions mainMenuButtons;
  public SpriteRenderer gameTitle;
  public PlayMakerFSM subtitleFSM;
  [Header("Save Profile Menu")]
  [Space(6f)]
  public CanvasGroup saveProfileScreen;
  public CanvasGroup saveProfileTitle;
  public CanvasGroup saveProfileControls;
  public Animator saveProfileTopFleur;
  public PreselectOption saveSlots;
  public SaveSlotButton slotOne;
  public SaveSlotButton slotTwo;
  public SaveSlotButton slotThree;
  public SaveSlotButton slotFour;
  public CheckpointSprite checkpointSprite;
  [Header("Options Menu")]
  [Space(6f)]
  public MenuScreen optionsMenuScreen;
  [Header("Game Options Menu")]
  [Space(6f)]
  public MenuScreen gameOptionsMenuScreen;
  public GameMenuOptions gameMenuOptions;
  public MenuLanguageSetting languageSetting;
  public MenuSetting backerCreditsSetting;
  public MenuSetting nativeAchievementsSetting;
  public MenuSetting controllerRumbleSetting;
  public MenuSetting nativeInputSetting;
  [Header("Audio Menu")]
  [Space(6f)]
  public MenuScreen audioMenuScreen;
  public MenuAudioSlider masterSlider;
  public MenuAudioSlider musicSlider;
  public MenuAudioSlider soundSlider;
  [Header("Video Menu")]
  [Space(6f)]
  public MenuScreen videoMenuScreen;
  public VideoMenuOptions videoMenuOptions;
  public MenuResolutionSetting resolutionOption;
  public ResolutionCountdownTimer countdownTimer;
  public MenuSetting fullscreenOption;
  public MenuSetting vsyncOption;
  public MenuSetting particlesOption;
  public MenuSetting shadersOption;
  public MenuDisplaySetting displayOption;
  public MenuSetting frameCapOption;
  [Header("Controller Options Menu")]
  [Space(6f)]
  public MenuScreen gamepadMenuScreen;
  public ControllerDetect controllerDetect;
  [Header("Controller Remap Menu")]
  [Space(6f)]
  public MenuScreen remapGamepadMenuScreen;
  [Header("Keyboard Options Menu")]
  [Space(6f)]
  public MenuScreen keyboardMenuScreen;
  [Header("Overscan Setting Menu")]
  [Space(6f)]
  public MenuScreen overscanMenuScreen;
  public OverscanSetting overscanSetting;
  [Header("Brightness Setting Menu")]
  [Space(6f)]
  public MenuScreen brightnessMenuScreen;
  public BrightnessSetting brightnessSetting;
  [Header("Achievements Menu")]
  [Space(6f)]
  public MenuScreen achievementsMenuScreen;
  public RectTransform achievementListRect;
  public MenuAchievementsList menuAchievementsList;
  public Sprite hiddenIcon;
  public GameObject achievementsPopupPanel;
  [Header("Extras Menu")]
  [Space(6f)]
  public MenuScreen extrasMenuScreen;
  public MenuScreen extrasContentMenuScreen;
  [Header("Play Mode Menu")]
  [Space(6f)]
  public MenuScreen playModeMenuScreen;
  [Header("Pause Menu")]
  [Space(6f)]
  public Animator pauseMenuAnimator;
  public MenuScreen pauseMenuScreen;
  [Header("Engage Menu")]
  [Space(6f)]
  public MenuScreen engageMenuScreen;
  public bool didLeaveEngageMenu;
  public MenuScreen noSaveMenuScreen;
  [Header("Prompts")]
  [Space(6f)]
  public MenuScreen quitGamePrompt;
  public MenuScreen returnMainMenuPrompt;
  public MenuScreen resolutionPrompt;
  [Header("Cinematics")]
  [SerializeField]
  private CinematicSkipPopup cinematicSkipPopup;
  [Header("Button Skins")]
  [Space(6f)]
  public UIButtonSkins uiButtonSkins;
  private bool clearSaveFile;
  private Selectable lastSelected;
  private bool lastSubmitWasMouse;
  private MenuScreen activePrompt;
  private bool ignoreUnpause;
  private bool isFadingMenu;
  private float startMenuTime;
  private const float startMenuDelay = 0.5f;
  private Coroutine togglePauseCo;
  private Coroutine goToPauseMenuCo;
  private Coroutine leavePauseMenuCo;
  private GraphicRaycaster graphicRaycaster;
  private int menuAnimationCounter;
  private static UIManager _instance;
  private bool permaDeath;
  private bool bossRush;
  private static Action _editMenus;
  private bool hasCalledEditMenus;

  public bool IsFadingMenu => this.isFadingMenu || (double) Time.time < (double) this.startMenuTime;

  public bool IsAnimatingMenus => this.menuAnimationCounter > 0;

  public static UIManager instance
  {
    get
    {
      if ((UnityEngine.Object) UIManager._instance == (UnityEngine.Object) null)
      {
        UIManager._instance = UnityEngine.Object.FindObjectOfType<UIManager>();
        if ((UnityEngine.Object) UIManager._instance == (UnityEngine.Object) null)
          return (UIManager) null;
        if (Application.isPlaying)
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) UIManager._instance.gameObject);
      }
      return UIManager._instance;
    }
  }

  private void Awake()
  {
    this.orig_Awake();
    if ((UnityEngine.Object) UIManager._instance != (UnityEngine.Object) this)
      return;
    Action editMenus = UIManager._editMenus;
    if (editMenus != null)
      editMenus();
    this.hasCalledEditMenus = true;
  }

  public void SceneInit()
  {
    if (!((UnityEngine.Object) this == (UnityEngine.Object) UIManager._instance))
      return;
    this.SetupRefs();
  }

  private void Start()
  {
    this.orig_Start();
    if ((UnityEngine.Object) UIManager._instance != (UnityEngine.Object) this)
      return;
    GameObject gameObject1 = this.transform.Find("UICanvas/MainMenuScreen/TeamCherryLogo/Hidden_Dreams_Logo").gameObject;
    GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, gameObject1.transform.parent);
    gameObject2.SetActive(true);
    Vector3 position = gameObject2.transform.position;
    gameObject2.transform.position = position - new Vector3(0.4f, 0.1f, 0.0f);
    gameObject1.transform.position = position + new Vector3(0.6f, 0.0f, 0.0f);
    gameObject2.transform.localScale *= 0.1f;
    gameObject2.GetComponent<SpriteRenderer>().sprite = this.LoadImage();
  }

  public void SetState(UIState newState)
  {
    if ((UnityEngine.Object) this.gm == (UnityEngine.Object) null)
      this.gm = GameManager.instance;
    if (newState != this.uiState)
    {
      if (this.uiState == UIState.PAUSED && newState == UIState.PLAYING)
        this.UIClosePauseMenu();
      else if (this.uiState == UIState.PLAYING && newState == UIState.PAUSED)
      {
        this.UIGoToPauseMenu();
      }
      else
      {
        switch (newState)
        {
          case UIState.INACTIVE:
            this.DisableScreens();
            break;
          case UIState.MAIN_MENU_HOME:
            if (Platform.Current.EngagementState == Platform.EngagementStates.Engaged)
            {
              this.didLeaveEngageMenu = true;
              this.UIGoToMainMenu();
              break;
            }
            this.UIGoToEngageMenu();
            break;
          case UIState.LOADING:
            this.DisableScreens();
            break;
          case UIState.CUTSCENE:
            this.DisableScreens();
            break;
          case UIState.PLAYING:
            this.DisableScreens();
            break;
        }
      }
      this.uiState = newState;
    }
    else
    {
      if (newState != UIState.MAIN_MENU_HOME)
        return;
      this.UIGoToMainMenu();
    }
  }

  private void SetMenuState(MainMenuState newState) => this.menuState = newState;

  private void SetupRefs()
  {
    this.gm = GameManager.instance;
    this.gs = this.gm.gameSettings;
    this.playerData = PlayerData.instance;
    this.ih = this.gm.inputHandler;
    if (this.gm.IsGameplayScene())
      this.hero_ctrl = HeroController.instance;
    if (this.gm.IsMenuScene() && (UnityEngine.Object) this.gameTitle == (UnityEngine.Object) null)
      this.gameTitle = GameObject.Find("LogoTitle").GetComponent<SpriteRenderer>();
    if (!((UnityEngine.Object) this.UICanvas.worldCamera == (UnityEngine.Object) null))
      return;
    this.UICanvas.worldCamera = GameCameras.instance.mainCamera;
  }

  public void SetUIStartState(GameState gameState)
  {
    switch (gameState)
    {
      case GameState.MAIN_MENU:
        this.SetState(UIState.MAIN_MENU_HOME);
        break;
      case GameState.LOADING:
        this.SetState(UIState.LOADING);
        break;
      case GameState.ENTERING_LEVEL:
        this.SetState(UIState.PLAYING);
        break;
      case GameState.PLAYING:
        this.SetState(UIState.PLAYING);
        break;
      case GameState.CUTSCENE:
        this.SetState(UIState.CUTSCENE);
        break;
    }
  }

  public IEnumerator ShowMainMenuHome()
  {
    this.ih.StopUIInput();
    this.SetMenuState(MainMenuState.MAIN_MENU);
    this.mainMenuScreen.alpha = 0.0f;
    this.ShowCanvas(this.UICanvas);
    this.mainMenuScreen.gameObject.SetActive(true);
    while ((double) this.mainMenuScreen.alpha < 1.0)
    {
      this.mainMenuScreen.alpha += Time.unscaledDeltaTime * this.MENU_FADE_SPEED;
      yield return (object) null;
    }
    this.mainMenuScreen.alpha = 1f;
    this.mainMenuScreen.interactable = true;
    this.ih.StartUIInput();
    yield return (object) null;
    this.mainMenuButtons.HighlightDefault();
  }

  private Coroutine StartMenuAnimationCoroutine(IEnumerator routine)
  {
    return this.StartCoroutine((IEnumerator) this.StartMenuAnimationCoroutineWorker(routine));
  }

  private IEnumerator StartMenuAnimationCoroutineWorker(IEnumerator routine)
  {
    ++this.menuAnimationCounter;
    yield return (object) this.StartCoroutine((IEnumerator) routine);
    --this.menuAnimationCounter;
  }

  public void UIGoToOptionsMenu() => this.StartMenuAnimationCoroutine(this.GoToOptionsMenu());

  public void UILeaveOptionsMenu() => this.StartMenuAnimationCoroutine(this.LeaveOptionsMenu());

  public void UIExplicitSwitchUser()
  {
    this.slotOne.ClearCache();
    this.slotTwo.ClearCache();
    this.slotThree.ClearCache();
    this.slotFour.ClearCache();
    this.UIGoToEngageMenu();
  }

  public void UIGoToEngageMenu() => this.StartMenuAnimationCoroutine(this.GoToEngageMenu());

  public void UIGoToNoSaveMenu() => this.StartMenuAnimationCoroutine(this.GoToNoSaveMenu());

  public void UIGoToMainMenu() => this.StartMenuAnimationCoroutine(this.GoToMainMenu());

  public void UIGoToProfileMenu() => this.StartMenuAnimationCoroutine(this.GoToProfileMenu());

  public void UIReturnToProfileMenu()
  {
    if (Platform.Current.IsSavingAllowedByEngagement)
      this.UIGoToProfileMenu();
    else
      this.UIGoToMainMenu();
  }

  public void UIMainStartGame()
  {
    if (Platform.Current.IsSavingAllowedByEngagement)
    {
      this.UIGoToProfileMenu();
    }
    else
    {
      this.gm.profileID = -1;
      if (this.gm.GetStatusRecordInt("RecPermadeathMode") == 1 || this.gm.GetStatusRecordInt("RecBossRushMode") == 1)
        this.UIGoToPlayModeMenu();
      else
        this.StartNewGame();
    }
  }

  public void UIGoToControllerMenu() => this.StartMenuAnimationCoroutine(this.GoToControllerMenu());

  public void UIGoToRemapControllerMenu()
  {
    this.StartMenuAnimationCoroutine(this.GoToRemapControllerMenu());
  }

  public void UIGoToKeyboardMenu() => this.StartMenuAnimationCoroutine(this.GoToKeyboardMenu());

  public void UIGoToAudioMenu() => this.StartMenuAnimationCoroutine(this.GoToAudioMenu());

  public void UIGoToVideoMenu(bool rollbackRes = false)
  {
    this.StartMenuAnimationCoroutine(this.GoToVideoMenu(rollbackRes));
  }

  public void UIGoToPauseMenu()
  {
    this.goToPauseMenuCo = this.StartMenuAnimationCoroutine(this.GoToPauseMenu());
  }

  public void UIClosePauseMenu()
  {
    this.ih.StopUIInput();
    this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    this.StartMenuAnimationCoroutine(this.FadeOutCanvasGroup(this.modalDimmer));
  }

  public void UIClearPauseMenu() => this.pauseMenuAnimator.SetBool("clear", true);

  public void UnClearPauseMenu() => this.pauseMenuAnimator.SetBool("clear", false);

  public void UIGoToOverscanMenu() => this.StartMenuAnimationCoroutine(this.GoToOverscanMenu());

  public void UIGoToBrightnessMenu() => this.StartMenuAnimationCoroutine(this.GoToBrightnessMenu());

  public void UIGoToGameOptionsMenu()
  {
    this.StartMenuAnimationCoroutine(this.GoToGameOptionsMenu());
  }

  public void UIGoToAchievementsMenu()
  {
    this.StartMenuAnimationCoroutine(this.GoToAchievementsMenu());
  }

  public void UIGoToExtrasMenu() => this.StartMenuAnimationCoroutine(this.GoToExtrasMenu());

  public void UIGoToExtrasContentMenu()
  {
    this.StartMenuAnimationCoroutine(this.GoToExtrasContentMenu());
  }

  public void UIShowQuitGamePrompt() => this.StartMenuAnimationCoroutine(this.GoToQuitGamePrompt());

  public void UIShowReturnMenuPrompt()
  {
    this.StartMenuAnimationCoroutine(this.GoToReturnMenuPrompt());
  }

  public void UIShowResolutionPrompt(bool startTimer = false)
  {
    this.StartMenuAnimationCoroutine(this.GoToResolutionPrompt(startTimer));
  }

  public void UILeaveExitToMenuPrompt()
  {
    this.StartMenuAnimationCoroutine(this.LeaveExitToMenuPrompt());
  }

  public void UIGoToPlayModeMenu() => this.StartMenuAnimationCoroutine(this.GoToPlayModeMenu());

  public void UIReturnToMainMenu() => this.StartMenuAnimationCoroutine(this.ReturnToMainMenu());

  public void UIGoToMenuCredits() => this.StartMenuAnimationCoroutine(this.GoToMenuCredits());

  public void UIStartNewGame() => this.StartNewGame();

  public void UIStartNewGameContinue() => this.StartNewGame(this.permaDeath, this.bossRush);

  public void StartNewGame(bool permaDeath = false, bool bossRush = false)
  {
    this.permaDeath = permaDeath;
    this.bossRush = bossRush;
    this.ih.StopUIInput();
    if (this.gs.overscanAdjusted == 1 && this.gs.brightnessAdjusted == 1)
    {
      this.uiAudioPlayer.PlayStartGame();
      this.gm.EnsureSaveSlotSpace((Action<bool>) (hasSpace =>
      {
        if (hasSpace)
        {
          if (this.menuState == MainMenuState.SAVE_PROFILES)
            this.StartCoroutine((IEnumerator) this.HideSaveProfileMenu());
          else
            this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
          this.uiAudioPlayer.PlayStartGame();
          this.gm.StartNewGame(permaDeath, bossRush);
        }
        else
        {
          this.ih.StartUIInput();
          SaveSlotButton saveSlotButton;
          switch (this.gm.profileID)
          {
            case 2:
              saveSlotButton = this.slotTwo;
              break;
            case 3:
              saveSlotButton = this.slotThree;
              break;
            case 4:
              saveSlotButton = this.slotFour;
              break;
            default:
              saveSlotButton = this.slotOne;
              break;
          }
          saveSlotButton.Select();
        }
      }));
    }
    else if (this.gs.overscanAdjusted == 0)
    {
      this.UIGoToOverscanMenu();
    }
    else
    {
      if (this.gs.overscanAdjusted != 1 || this.gs.brightnessAdjusted != 0)
        return;
      this.UIGoToBrightnessMenu();
    }
  }

  public void ContinueGame()
  {
    this.ih.StopUIInput();
    this.uiAudioPlayer.PlayStartGame();
    if ((bool) (UnityEngine.Object) MenuStyles.Instance)
      MenuStyles.Instance.StopAudio();
    if (this.menuState != MainMenuState.SAVE_PROFILES)
      return;
    this.StartCoroutine((IEnumerator) this.HideSaveProfileMenu());
  }

  public IEnumerator GoToEngageMenu()
  {
    if ((UnityEngine.Object) this.ih == (UnityEngine.Object) null)
      this.ih = this.gm.inputHandler;
    this.ih.StopUIInput();
    this.didLeaveEngageMenu = false;
    Platform.Current.ClearEngagement();
    if (this.menuState == MainMenuState.MAIN_MENU)
    {
      this.mainMenuScreen.interactable = false;
      yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.mainMenuScreen));
    }
    else if (this.menuState == MainMenuState.SAVE_PROFILES)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideSaveProfileMenu());
    else
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    this.ih.StopUIInput();
    this.gameTitle.gameObject.SetActive(true);
    if ((bool) (UnityEngine.Object) MenuStyles.Instance)
      MenuStyles.Instance.UpdateTitle();
    this.engageMenuScreen.gameObject.SetActive(true);
    this.StartCoroutine((IEnumerator) this.FadeInSprite(this.gameTitle));
    this.subtitleFSM.SendEvent("FADE IN");
    this.engageMenuScreen.topFleur.ResetTrigger("hide");
    this.engageMenuScreen.topFleur.SetTrigger("show");
    this.engageMenuScreen.bottomFleur.ResetTrigger("hide");
    this.engageMenuScreen.bottomFleur.SetTrigger("show");
    this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(this.engageMenuScreen.title));
    yield return (object) this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(this.engageMenuScreen.GetComponent<CanvasGroup>()));
    yield return (object) null;
    this.SetMenuState(MainMenuState.ENGAGE_MENU);
  }

  public IEnumerator GoToNoSaveMenu()
  {
    if ((UnityEngine.Object) this.ih == (UnityEngine.Object) null)
      this.ih = this.gm.inputHandler;
    this.ih.StopUIInput();
    yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    this.ih.StopUIInput();
    this.noSaveMenuScreen.gameObject.SetActive(true);
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.noSaveMenuScreen));
    this.SetMenuState(MainMenuState.NO_SAVE_MENU);
    this.ih.StartUIInput();
  }

  public IEnumerator GoToMainMenu()
  {
    if ((UnityEngine.Object) this.ih == (UnityEngine.Object) null)
      this.ih = this.gm.inputHandler;
    this.ih.StopUIInput();
    if (this.menuState == MainMenuState.OPTIONS_MENU || this.menuState == MainMenuState.ACHIEVEMENTS_MENU || this.menuState == MainMenuState.QUIT_GAME_PROMPT || this.menuState == MainMenuState.EXTRAS_MENU || this.menuState == MainMenuState.ENGAGE_MENU || this.menuState == MainMenuState.NO_SAVE_MENU || this.menuState == MainMenuState.PLAY_MODE_MENU)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    else if (this.menuState == MainMenuState.SAVE_PROFILES)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideSaveProfileMenu());
    this.ih.StopUIInput();
    this.gameTitle.gameObject.SetActive(true);
    this.mainMenuScreen.gameObject.SetActive(true);
    if ((bool) (UnityEngine.Object) MenuStyles.Instance)
      MenuStyles.Instance.UpdateTitle();
    this.StartCoroutine((IEnumerator) this.FadeInSprite(this.gameTitle));
    this.subtitleFSM.SendEvent("FADE IN");
    yield return (object) this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(this.mainMenuScreen));
    this.mainMenuScreen.interactable = true;
    this.ih.StartUIInput();
    yield return (object) null;
    this.mainMenuButtons.HighlightDefault();
    this.SetMenuState(MainMenuState.MAIN_MENU);
  }

  public IEnumerator GoToProfileMenu()
  {
    this.ih.StopUIInput();
    if (this.menuState == MainMenuState.MAIN_MENU)
    {
      this.StartCoroutine((IEnumerator) this.FadeOutSprite(this.gameTitle));
      this.subtitleFSM.SendEvent("FADE OUT");
      yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.mainMenuScreen));
    }
    else if (this.menuState == MainMenuState.PLAY_MODE_MENU)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
      this.ih.StopUIInput();
    }
    this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(this.saveProfileScreen));
    this.saveProfileTopFleur.ResetTrigger("hide");
    this.saveProfileTopFleur.SetTrigger("show");
    this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(this.saveProfileTitle));
    this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(this.saveProfileScreen));
    this.StartCoroutine((IEnumerator) this.PrepareSaveFilesInOrder());
    yield return (object) new WaitForSeconds(0.165f);
    SaveSlotButton[] saveSlotButtonArray = new SaveSlotButton[4]
    {
      this.slotOne,
      this.slotTwo,
      this.slotThree,
      this.slotFour
    };
    foreach (SaveSlotButton saveSlotButton in saveSlotButtonArray)
    {
      saveSlotButton.ShowRelevantModeForSaveFileState();
      yield return (object) new WaitForSeconds(0.165f);
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.695f));
    this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(this.saveProfileControls));
    this.ih.StartUIInput();
    yield return (object) null;
    this.saveSlots.HighlightDefault();
    this.SetMenuState(MainMenuState.SAVE_PROFILES);
  }

  protected IEnumerator PrepareSaveFilesInOrder()
  {
    SaveSlotButton[] saveSlotButtonArray = new SaveSlotButton[4]
    {
      this.slotOne,
      this.slotTwo,
      this.slotThree,
      this.slotFour
    };
    foreach (SaveSlotButton saveSlotButton in saveSlotButtonArray)
    {
      if (saveSlotButton.saveFileState == SaveSlotButton.SaveFileStates.NotStarted)
      {
        saveSlotButton.Prepare(this.gm);
        while (saveSlotButton.saveFileState == SaveSlotButton.SaveFileStates.OperationInProgress)
          yield return (object) null;
      }
      saveSlotButton = (SaveSlotButton) null;
    }
  }

  public IEnumerator GoToOptionsMenu()
  {
    this.ih.StopUIInput();
    if (this.menuState == MainMenuState.MAIN_MENU)
    {
      this.StartCoroutine((IEnumerator) this.FadeOutSprite(this.gameTitle));
      this.subtitleFSM.SendEvent("FADE OUT");
      yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.mainMenuScreen));
    }
    else if (this.menuState == MainMenuState.AUDIO_MENU || this.menuState == MainMenuState.VIDEO_MENU || this.menuState == MainMenuState.GAMEPAD_MENU || this.menuState == MainMenuState.GAME_OPTIONS_MENU || this.menuState == MainMenuState.PAUSE_MENU)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    else if (this.menuState == MainMenuState.KEYBOARD_MENU)
    {
      if ((UnityEngine.Object) this.uiButtonSkins.listeningKey != (UnityEngine.Object) null)
      {
        this.uiButtonSkins.listeningKey.StopActionListening();
        this.uiButtonSkins.listeningKey.AbortRebind();
      }
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.optionsMenuScreen));
    this.SetMenuState(MainMenuState.OPTIONS_MENU);
    this.ih.StartUIInput();
  }

  public IEnumerator GoToControllerMenu()
  {
    if (this.menuState == MainMenuState.OPTIONS_MENU)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    else if (this.menuState == MainMenuState.REMAP_GAMEPAD_MENU)
    {
      if ((UnityEngine.Object) this.uiButtonSkins.listeningButton != (UnityEngine.Object) null)
      {
        this.uiButtonSkins.listeningButton.StopActionListening();
        this.uiButtonSkins.listeningButton.AbortRebind();
      }
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.gamepadMenuScreen));
    this.SetMenuState(MainMenuState.GAMEPAD_MENU);
  }

  public IEnumerator GoToRemapControllerMenu()
  {
    yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    this.StartCoroutine((IEnumerator) this.ShowMenu(this.remapGamepadMenuScreen));
    yield return (object) this.StartCoroutine((IEnumerator) this.uiButtonSkins.ShowCurrentButtonMappings());
    this.SetMenuState(MainMenuState.REMAP_GAMEPAD_MENU);
  }

  public IEnumerator GoToKeyboardMenu()
  {
    yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    this.StartCoroutine((IEnumerator) this.ShowMenu(this.keyboardMenuScreen));
    yield return (object) this.StartCoroutine((IEnumerator) this.uiButtonSkins.ShowCurrentKeyboardMappings());
    this.SetMenuState(MainMenuState.KEYBOARD_MENU);
  }

  public IEnumerator GoToAudioMenu()
  {
    yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.audioMenuScreen));
    this.SetMenuState(MainMenuState.AUDIO_MENU);
  }

  public IEnumerator GoToVideoMenu(bool rollbackRes = false)
  {
    if (this.menuState == MainMenuState.OPTIONS_MENU || this.menuState == MainMenuState.OVERSCAN_MENU || this.menuState == MainMenuState.BRIGHTNESS_MENU)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    else if (this.menuState == MainMenuState.RESOLUTION_PROMPT)
    {
      if (rollbackRes)
      {
        this.HideMenuInstant(this.resolutionPrompt);
        this.videoMenuScreen.gameObject.SetActive(true);
        this.videoMenuScreen.content.gameObject.SetActive(true);
        this.eventSystem.SetSelectedGameObject((GameObject) null);
        this.resolutionOption.RollbackResolution();
      }
      else
        yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.videoMenuScreen));
    this.SetMenuState(MainMenuState.VIDEO_MENU);
  }

  public IEnumerator GoToOverscanMenu()
  {
    if (this.menuState == MainMenuState.VIDEO_MENU)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
      this.overscanSetting.NormalMode();
    }
    else if (this.menuState == MainMenuState.SAVE_PROFILES)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.HideSaveProfileMenu());
      this.overscanSetting.DoneMode();
    }
    else if (this.menuState == MainMenuState.PLAY_MODE_MENU)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
      this.overscanSetting.DoneMode();
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.overscanMenuScreen));
    this.SetMenuState(MainMenuState.OVERSCAN_MENU);
  }

  public IEnumerator GoToBrightnessMenu()
  {
    if (this.menuState == MainMenuState.VIDEO_MENU)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
      this.brightnessSetting.NormalMode();
    }
    else if (this.menuState == MainMenuState.OVERSCAN_MENU)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
      this.brightnessSetting.DoneMode();
    }
    else if (this.menuState == MainMenuState.SAVE_PROFILES)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.HideSaveProfileMenu());
      this.brightnessSetting.DoneMode();
    }
    else if (this.menuState == MainMenuState.PLAY_MODE_MENU)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
      this.brightnessSetting.DoneMode();
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.brightnessMenuScreen));
    this.SetMenuState(MainMenuState.BRIGHTNESS_MENU);
  }

  public IEnumerator GoToGameOptionsMenu()
  {
    yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.gameOptionsMenuScreen));
    this.SetMenuState(MainMenuState.GAME_OPTIONS_MENU);
  }

  public IEnumerator GoToAchievementsMenu()
  {
    if (Platform.Current.HasNativeAchievementsDialog)
    {
      Platform.Current.ShowNativeAchievementsDialog();
      yield return (object) null;
      this.mainMenuButtons.achievementsButton.Select();
    }
    else
    {
      this.ih.StopUIInput();
      if (this.menuState == MainMenuState.MAIN_MENU)
      {
        this.StartCoroutine((IEnumerator) this.FadeOutSprite(this.gameTitle));
        this.subtitleFSM.SendEvent("FADE OUT");
        yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.mainMenuScreen));
      }
      else
        Debug.LogError((object) "Entering from this menu not implemented.");
      this.achievementListRect.anchoredPosition = new Vector2(this.achievementListRect.anchoredPosition.x, 0.0f);
      yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.achievementsMenuScreen));
      this.SetMenuState(MainMenuState.ACHIEVEMENTS_MENU);
      this.ih.StartUIInput();
    }
  }

  public IEnumerator GoToExtrasMenu()
  {
    this.ih.StopUIInput();
    if (this.menuState == MainMenuState.MAIN_MENU)
    {
      this.StartCoroutine((IEnumerator) this.FadeOutSprite(this.gameTitle));
      this.subtitleFSM.SendEvent("FADE OUT");
      yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.mainMenuScreen));
    }
    else if (this.menuState == MainMenuState.EXTRAS_CONTENT_MENU)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideMenu(this.extrasContentMenuScreen));
    else
      Debug.LogError((object) "Entering from this menu not implemented.");
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.extrasMenuScreen));
    this.SetMenuState(MainMenuState.EXTRAS_MENU);
    this.ih.StartUIInput();
  }

  public IEnumerator GoToExtrasContentMenu()
  {
    this.ih.StopUIInput();
    if (this.menuState == MainMenuState.EXTRAS_MENU)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideMenu(this.extrasMenuScreen));
    else
      Debug.LogError((object) "Entering from this menu not implemented.");
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.extrasContentMenuScreen));
    this.SetMenuState(MainMenuState.EXTRAS_CONTENT_MENU);
    this.ih.StartUIInput();
  }

  public IEnumerator GoToQuitGamePrompt()
  {
    this.ih.StopUIInput();
    if (this.menuState == MainMenuState.MAIN_MENU)
    {
      this.StartCoroutine((IEnumerator) this.FadeOutSprite(this.gameTitle));
      this.subtitleFSM.SendEvent("FADE OUT");
      yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.mainMenuScreen));
    }
    else
      Debug.LogError((object) "Switching between these menus is not implemented.");
    this.activePrompt = this.quitGamePrompt;
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.quitGamePrompt));
    this.SetMenuState(MainMenuState.QUIT_GAME_PROMPT);
    this.ih.StartUIInput();
  }

  public IEnumerator GoToReturnMenuPrompt()
  {
    this.ih.StopUIInput();
    if (this.menuState == MainMenuState.PAUSE_MENU)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    else
      Debug.LogError((object) "Switching between these menus is not implemented.");
    this.activePrompt = this.quitGamePrompt;
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.returnMainMenuPrompt));
    this.SetMenuState(MainMenuState.EXIT_PROMPT);
    this.ih.StartUIInput();
  }

  public IEnumerator GoToResolutionPrompt(bool startTimer = false)
  {
    this.ih.StopUIInput();
    if (this.menuState == MainMenuState.VIDEO_MENU)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideMenu(this.videoMenuScreen));
    else
      Debug.LogError((object) "Switching between these menus is not implemented.");
    this.activePrompt = this.resolutionPrompt;
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.resolutionPrompt));
    this.SetMenuState(MainMenuState.RESOLUTION_PROMPT);
    if (startTimer)
      this.countdownTimer.StartTimer();
    this.ih.StartUIInput();
  }

  public IEnumerator LeaveOptionsMenu()
  {
    yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    if (this.uiState == UIState.PAUSED)
      this.UIGoToPauseMenu();
    else
      this.UIGoToMainMenu();
  }

  public IEnumerator LeaveExitToMenuPrompt()
  {
    yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    if (this.uiState == UIState.PAUSED)
      this.UnClearPauseMenu();
  }

  public IEnumerator GoToPlayModeMenu()
  {
    this.ih.StopUIInput();
    if (this.menuState == MainMenuState.MAIN_MENU)
    {
      this.StartCoroutine((IEnumerator) this.FadeOutSprite(this.gameTitle));
      this.subtitleFSM.SendEvent("FADE OUT");
      yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.mainMenuScreen));
    }
    else if (this.menuState == MainMenuState.SAVE_PROFILES)
      yield return (object) this.StartCoroutine((IEnumerator) this.HideSaveProfileMenu());
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.playModeMenuScreen));
    this.SetMenuState(MainMenuState.PLAY_MODE_MENU);
    this.ih.StartUIInput();
  }

  public IEnumerator ReturnToMainMenu()
  {
    this.ih.StopUIInput();
    bool calledBack = false;
    bool willSave = Platform.Current.IsSavingAllowedByEngagement;
    GameManager.ReturnToMainMenuSaveModes saveMode = GameManager.ReturnToMainMenuSaveModes.SaveAndCancelOnFail;
    if (!willSave)
      saveMode = GameManager.ReturnToMainMenuSaveModes.SaveAndContinueOnFail;
    this.StartCoroutine((IEnumerator) this.gm.ReturnToMainMenu(saveMode, (Action<bool>) (willComplete =>
    {
      calledBack = true;
      if (!willComplete && willSave)
      {
        this.ih.StartUIInput();
        this.returnMainMenuPrompt.HighlightDefault();
      }
      else
        this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    })));
    while (!calledBack)
      yield return (object) null;
  }

  public IEnumerator GoToPauseMenu()
  {
    this.ih.StopUIInput();
    this.ignoreUnpause = true;
    if (this.uiState == UIState.PAUSED)
    {
      if (this.menuState == MainMenuState.OPTIONS_MENU || this.menuState == MainMenuState.EXIT_PROMPT)
        yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    }
    else
      this.StartCoroutine((IEnumerator) this.FadeInCanvasGroupAlpha(this.modalDimmer, 0.8f));
    yield return (object) this.StartCoroutine((IEnumerator) this.ShowMenu(this.pauseMenuScreen));
    this.SetMenuState(MainMenuState.PAUSE_MENU);
    this.ih.StartUIInput();
    this.ignoreUnpause = false;
  }

  public IEnumerator GoToMenuCredits()
  {
    this.ih.StopUIInput();
    yield return (object) this.StartCoroutine((IEnumerator) this.HideCurrentMenu());
    GameCameras.instance.cameraController.FadeOut(CameraFadeType.START_FADE);
    yield return (object) new WaitForSeconds(2.5f);
    this.gm.LoadScene("Menu_Credits");
  }

  public void ShowCutscenePrompt(CinematicSkipPopup.Texts text)
  {
    this.cinematicSkipPopup.Show(text);
  }

  public void HideCutscenePrompt() => this.cinematicSkipPopup.Hide();

  public void ApplyAudioMenuSettings() => this.StartMenuAnimationCoroutine(this.GoToOptionsMenu());

  public void ApplyVideoMenuSettings() => this.StartMenuAnimationCoroutine(this.GoToOptionsMenu());

  public void ApplyControllerMenuSettings()
  {
    this.StartMenuAnimationCoroutine(this.GoToOptionsMenu());
  }

  public void ApplyRemapGamepadMenuSettings()
  {
    this.StartMenuAnimationCoroutine(this.GoToControllerMenu());
  }

  public void ApplyKeyboardMenuSettings()
  {
    this.StartMenuAnimationCoroutine(this.GoToOptionsMenu());
  }

  public void ApplyOverscanSettings(bool goToBrightness = false)
  {
    Debug.LogError((object) "This function is now deprecated");
  }

  public void ApplyBrightnessSettings() => this.StartMenuAnimationCoroutine(this.GoToVideoMenu());

  public void ApplyGameMenuSettings() => this.StartMenuAnimationCoroutine(this.GoToOptionsMenu());

  public void SaveOverscanSettings() => this.gs.SaveOverscanSettings();

  public void SaveBrightnessSettings() => this.gs.SaveBrightnessSettings();

  public void DefaultAudioMenuSettings()
  {
    this.gs.ResetAudioSettings();
    this.RefreshAudioControls();
  }

  public void DefaultVideoMenuSettings()
  {
    this.gs.ResetVideoSettings();
    Platform.Current.AdjustGraphicsSettings(this.gs);
    this.resolutionOption.ResetToDefaultResolution();
    this.fullscreenOption.UpdateSetting(this.gs.fullScreen);
    this.vsyncOption.UpdateSetting(this.gs.vSync);
    this.shadersOption.UpdateSetting((int) this.gs.shaderQuality);
    this.RefreshVideoControls();
  }

  public void DefaultGamepadMenuSettings()
  {
    this.ih.ResetDefaultControllerButtonBindings();
    this.uiButtonSkins.RefreshButtonMappings();
  }

  public void DefaultKeyboardMenuSettings()
  {
    this.ih.ResetDefaultKeyBindings();
    this.uiButtonSkins.RefreshKeyMappings();
  }

  public void DefaultGameMenuSettings()
  {
    this.gs.ResetGameOptionsSettings();
    Platform.Current.AdjustGameSettings(this.gs);
    this.RefreshGameOptionsControls();
  }

  public void LoadStoredSettings()
  {
    this.gs.LoadOverscanConfigured();
    this.gs.LoadBrightnessConfigured();
    this.LoadAudioSettings();
    this.LoadVideoSettings();
    this.LoadGameOptionsSettings();
  }

  private void LoadAudioSettings()
  {
    this.gs.LoadAudioSettings();
    this.RefreshAudioControls();
  }

  private void LoadVideoSettings()
  {
    this.gs.LoadVideoSettings();
    this.gs.LoadOverscanSettings();
    this.gs.LoadBrightnessSettings();
    Platform.Current.AdjustGraphicsSettings(this.gs);
    this.RefreshVideoControls();
  }

  private void LoadGameOptionsSettings()
  {
    this.gs.LoadGameOptionsSettings();
    Platform.Current.AdjustGameSettings(this.gs);
    this.RefreshGameOptionsControls();
  }

  private void LoadControllerSettings() => Debug.LogError((object) "Not yet implemented.");

  private void RefreshAudioControls()
  {
    this.masterSlider.RefreshValueFromSettings();
    this.musicSlider.RefreshValueFromSettings();
    this.soundSlider.RefreshValueFromSettings();
  }

  private void RefreshVideoControls()
  {
    this.resolutionOption.RefreshControls();
    this.fullscreenOption.RefreshValueFromGameSettings();
    this.vsyncOption.RefreshValueFromGameSettings(true);
    this.overscanSetting.RefreshValueFromSettings();
    this.brightnessSetting.RefreshValueFromSettings();
    this.displayOption.RefreshControls();
    this.frameCapOption.RefreshValueFromGameSettings(true);
    this.particlesOption.RefreshValueFromGameSettings();
    this.shadersOption.RefreshValueFromGameSettings();
  }

  public void DisableFrameCapSetting()
  {
    if (!(bool) (UnityEngine.Object) this.frameCapOption)
      return;
    this.frameCapOption.UpdateSetting(0);
    this.frameCapOption.RefreshValueFromGameSettings();
  }

  public void DisableVsyncSetting()
  {
    if (!(bool) (UnityEngine.Object) this.vsyncOption)
      return;
    this.vsyncOption.UpdateSetting(0);
    this.vsyncOption.RefreshValueFromGameSettings();
  }

  private void RefreshKeyboardControls() => this.uiButtonSkins.RefreshKeyMappings();

  private void RefreshGameOptionsControls()
  {
    this.languageSetting.RefreshControls();
    this.backerCreditsSetting.RefreshValueFromGameSettings();
    this.nativeAchievementsSetting.RefreshValueFromGameSettings();
    this.controllerRumbleSetting.RefreshValueFromGameSettings(true);
    this.nativeInputSetting.RefreshValueFromGameSettings(true);
  }

  public void RefreshAchievementsList()
  {
    AchievementsList achievementsList = this.gm.achievementHandler.achievementsList;
    int count = achievementsList.achievements.Count;
    if (this.menuAchievementsList.init)
    {
      for (int index = 0; index < count; ++index)
      {
        Achievement achievement1 = achievementsList.achievements[index];
        MenuAchievement achievement2 = this.menuAchievementsList.FindAchievement(achievement1.key);
        if ((UnityEngine.Object) achievement2 != (UnityEngine.Object) null)
          this.UpdateMenuAchievementStatus(achievement1, achievement2);
        else
          Debug.LogError((object) ("UI - Could not locate MenuAchievement " + achievement1.key));
      }
    }
    else
    {
      for (int index = 0; index < count; ++index)
      {
        Achievement achievement = achievementsList.achievements[index];
        MenuAchievement menuAchievement = UnityEngine.Object.Instantiate<MenuAchievement>(this.menuAchievementsList.menuAchievementPrefab);
        menuAchievement.transform.SetParent(this.achievementListRect.transform, false);
        menuAchievement.name = achievement.key;
        this.menuAchievementsList.AddMenuAchievement(menuAchievement);
        this.UpdateMenuAchievementStatus(achievement, menuAchievement);
      }
      this.menuAchievementsList.MarkInit();
    }
  }

  private void UpdateMenuAchievementStatus(Achievement ach, MenuAchievement menuAch)
  {
    try
    {
      if (this.gm.IsAchievementAwarded(ach.key))
      {
        menuAch.icon.sprite = ach.earnedIcon;
        menuAch.icon.color = Color.white;
        menuAch.title.text = Language.Language.Get(ach.localizedTitle, "Achievements");
        menuAch.text.text = Language.Language.Get(ach.localizedText, "Achievements");
      }
      else if (ach.type == AchievementType.Normal)
      {
        menuAch.icon.sprite = ach.earnedIcon;
        menuAch.icon.color = new Color(0.57f, 0.57f, 0.57f, 0.57f);
        menuAch.title.text = Language.Language.Get(ach.localizedTitle, "Achievements");
        menuAch.text.text = Language.Language.Get(ach.localizedText, "Achievements");
      }
      else
      {
        menuAch.icon.sprite = this.hiddenIcon;
        menuAch.icon.color = new Color(0.57f, 0.57f, 0.57f, 0.57f);
        menuAch.title.text = Language.Language.Get("HIDDEN_ACHIEVEMENT_TITLE", "Achievements");
        menuAch.text.text = Language.Language.Get("HIDDEN_ACHIEVEMENT", "Achievements");
      }
    }
    catch (Exception ex)
    {
      if (ach.type == AchievementType.Normal)
      {
        menuAch.icon.sprite = ach.earnedIcon;
        menuAch.icon.color = new Color(0.57f, 0.57f, 0.57f, 0.57f);
        menuAch.title.text = Language.Language.Get(ach.localizedTitle, "Achievements");
        menuAch.text.text = Language.Language.Get(ach.localizedText, "Achievements");
      }
      else
      {
        menuAch.icon.sprite = this.hiddenIcon;
        menuAch.title.text = Language.Language.Get("HIDDEN_ACHIEVEMENT_TITLE", "Achievements");
        menuAch.text.text = Language.Language.Get("HIDDEN_ACHIEVEMENT", "Achievements");
      }
    }
  }

  public void TogglePauseGame()
  {
    if (this.ignoreUnpause)
      return;
    this.togglePauseCo = this.StartCoroutine((IEnumerator) this.gm.PauseGameToggleByMenu());
  }

  public void QuitGame()
  {
    this.ih.StopUIInput();
    this.StartMenuAnimationCoroutine(this.gm.QuitGame());
  }

  public void FadeOutMenuAudio(float duration) => this.menuSilenceSnapshot.TransitionTo(duration);

  public void AudioGoToPauseMenu(float duration) => this.menuPauseSnapshot.TransitionTo(duration);

  public void AudioGoToGameplay(float duration) => this.gameplaySnapshot.TransitionTo(duration);

  public void ConfigureMenu()
  {
    if ((UnityEngine.Object) this.mainMenuButtons != (UnityEngine.Object) null)
      this.mainMenuButtons.ConfigureNavigation();
    if ((UnityEngine.Object) this.gameMenuOptions != (UnityEngine.Object) null)
      this.gameMenuOptions.ConfigureNavigation();
    if ((UnityEngine.Object) this.videoMenuOptions != (UnityEngine.Object) null)
      this.videoMenuOptions.ConfigureNavigation();
    if (this.uiState != UIState.MAIN_MENU_HOME)
      return;
    if ((UnityEngine.Object) this.slotOne != (UnityEngine.Object) null)
      this.slotOne.healthSlots.Awake();
    if ((UnityEngine.Object) this.slotTwo != (UnityEngine.Object) null)
      this.slotTwo.healthSlots.Awake();
    if ((UnityEngine.Object) this.slotThree != (UnityEngine.Object) null)
      this.slotThree.healthSlots.Awake();
    if (!((UnityEngine.Object) this.slotFour != (UnityEngine.Object) null))
      return;
    this.slotFour.healthSlots.Awake();
  }

  public IEnumerator HideCurrentMenu()
  {
    if (this.menuState != MainMenuState.DYNAMIC_MENU)
      return this.orig_HideCurrentMenu();
    Action beforeHideDynamicMenu = UIManager.BeforeHideDynamicMenu;
    if (beforeHideDynamicMenu != null)
      beforeHideDynamicMenu();
    return this.HideMenu(this.currentDynamicMenu);
  }

  public IEnumerator ShowMenu(MenuScreen menu)
  {
    this.isFadingMenu = true;
    this.ih.StopUIInput();
    if ((UnityEngine.Object) menu.screenCanvasGroup != (UnityEngine.Object) null)
      this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(menu.screenCanvasGroup));
    if ((UnityEngine.Object) menu.title != (UnityEngine.Object) null)
      this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(menu.title));
    if ((UnityEngine.Object) menu.topFleur != (UnityEngine.Object) null)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.1f));
      menu.topFleur.ResetTrigger("hide");
      menu.topFleur.SetTrigger("show");
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.1f));
    if ((UnityEngine.Object) menu.content != (UnityEngine.Object) null)
      this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(menu.content));
    if ((UnityEngine.Object) menu.controls != (UnityEngine.Object) null)
      this.StartCoroutine((IEnumerator) this.FadeInCanvasGroup(menu.controls));
    if ((UnityEngine.Object) menu.bottomFleur != (UnityEngine.Object) null)
    {
      menu.bottomFleur.ResetTrigger("hide");
      menu.bottomFleur.SetTrigger("show");
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.1f));
    this.ih.StartUIInput();
    yield return (object) null;
    menu.HighlightDefault();
    this.isFadingMenu = false;
  }

  public IEnumerator HideMenu(MenuScreen menu)
  {
    this.isFadingMenu = true;
    this.ih.StopUIInput();
    if ((UnityEngine.Object) menu.title != (UnityEngine.Object) null)
      this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(menu.title));
    if ((UnityEngine.Object) menu.topFleur != (UnityEngine.Object) null)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.1f));
      menu.topFleur.ResetTrigger("show");
      menu.topFleur.SetTrigger("hide");
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.1f));
    if ((UnityEngine.Object) menu.content != (UnityEngine.Object) null)
      this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(menu.content));
    if ((UnityEngine.Object) menu.controls != (UnityEngine.Object) null)
      this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(menu.controls));
    if ((UnityEngine.Object) menu.bottomFleur != (UnityEngine.Object) null)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.1f));
      menu.bottomFleur.ResetTrigger("show");
      menu.bottomFleur.SetTrigger("hide");
    }
    yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(menu.screenCanvasGroup));
    this.ih.StartUIInput();
    this.isFadingMenu = false;
  }

  public void HideMenuInstant(MenuScreen menu)
  {
    this.ih.StopUIInput();
    if ((UnityEngine.Object) menu.title != (UnityEngine.Object) null)
      this.HideCanvasGroup(menu.title);
    if ((UnityEngine.Object) menu.topFleur != (UnityEngine.Object) null)
    {
      menu.topFleur.ResetTrigger("show");
      menu.topFleur.SetTrigger("hide");
    }
    if ((UnityEngine.Object) menu.content != (UnityEngine.Object) null)
      this.HideCanvasGroup(menu.content);
    if ((UnityEngine.Object) menu.controls != (UnityEngine.Object) null)
      this.HideCanvasGroup(menu.controls);
    this.HideCanvasGroup(menu.screenCanvasGroup);
    this.ih.StartUIInput();
  }

  public IEnumerator HideSaveProfileMenu()
  {
    this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.saveProfileTitle));
    this.saveProfileTopFleur.ResetTrigger("show");
    this.saveProfileTopFleur.SetTrigger("hide");
    yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.165f));
    this.slotOne.HideSaveSlot();
    yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.165f));
    this.slotTwo.HideSaveSlot();
    yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.165f));
    this.slotThree.HideSaveSlot();
    yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.165f));
    this.slotFour.HideSaveSlot();
    yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.33f));
    yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.saveProfileControls));
    yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(this.saveProfileScreen));
  }

  private void DisableScreens()
  {
    for (int index = 0; index < this.UICanvas.transform.childCount; ++index)
    {
      if (!(this.UICanvas.transform.GetChild(index).name == "PauseMenuScreen"))
        this.UICanvas.transform.GetChild(index).gameObject.SetActive(false);
    }
    if (!(bool) (UnityEngine.Object) this.achievementsPopupPanel)
      return;
    this.achievementsPopupPanel.SetActive(true);
  }

  private void ShowCanvas(Canvas canvas) => canvas.gameObject.SetActive(true);

  private void HideCanvas(Canvas canvas) => canvas.gameObject.SetActive(false);

  public void ShowCanvasGroup(CanvasGroup cg)
  {
    cg.gameObject.SetActive(true);
    cg.interactable = true;
    cg.alpha = 1f;
  }

  public void HideCanvasGroup(CanvasGroup cg)
  {
    cg.interactable = false;
    cg.alpha = 0.0f;
    cg.gameObject.SetActive(false);
  }

  public IEnumerator FadeInCanvasGroup(CanvasGroup cg)
  {
    float loopFailsafe = 0.0f;
    cg.alpha = 0.0f;
    cg.gameObject.SetActive(true);
    while ((double) cg.alpha < 1.0)
    {
      cg.alpha += Time.unscaledDeltaTime * this.MENU_FADE_SPEED;
      loopFailsafe += Time.unscaledDeltaTime;
      if ((double) cg.alpha >= 0.949999988079071)
      {
        cg.alpha = 1f;
        break;
      }
      if ((double) loopFailsafe < 2.0)
        yield return (object) null;
      else
        break;
    }
    cg.alpha = 1f;
    cg.interactable = true;
    cg.gameObject.SetActive(true);
    yield return (object) null;
  }

  public IEnumerator FadeInCanvasGroupAlpha(CanvasGroup cg, float endAlpha)
  {
    float loopFailsafe = 0.0f;
    if ((double) endAlpha > 1.0)
      endAlpha = 1f;
    cg.alpha = 0.0f;
    cg.gameObject.SetActive(true);
    while ((double) cg.alpha < (double) endAlpha - 0.05000000074505806)
    {
      cg.alpha += Time.unscaledDeltaTime * this.MENU_FADE_SPEED;
      loopFailsafe += Time.unscaledDeltaTime;
      if ((double) cg.alpha >= (double) endAlpha - 0.05000000074505806)
      {
        cg.alpha = endAlpha;
        break;
      }
      if ((double) loopFailsafe < 2.0)
        yield return (object) null;
      else
        break;
    }
    cg.alpha = endAlpha;
    cg.interactable = true;
    cg.gameObject.SetActive(true);
    yield return (object) null;
  }

  public IEnumerator FadeOutCanvasGroup(CanvasGroup cg)
  {
    float loopFailsafe = 0.0f;
    cg.interactable = false;
    while ((double) cg.alpha > 0.05000000074505806)
    {
      cg.alpha -= Time.unscaledDeltaTime * this.MENU_FADE_SPEED;
      loopFailsafe += Time.unscaledDeltaTime;
      if ((double) cg.alpha > 0.05000000074505806 && (double) loopFailsafe < 2.0)
        yield return (object) null;
      else
        break;
    }
    cg.alpha = 0.0f;
    cg.gameObject.SetActive(false);
    yield return (object) null;
  }

  private IEnumerator FadeInSprite(SpriteRenderer sprite)
  {
    while ((double) sprite.color.a < 1.0)
    {
      sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, sprite.color.a + Time.unscaledDeltaTime * this.MENU_FADE_SPEED);
      yield return (object) null;
    }
    sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1f);
    yield return (object) null;
  }

  private IEnumerator FadeOutSprite(SpriteRenderer sprite)
  {
    while ((double) sprite.color.a > 0.0)
    {
      sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, sprite.color.a - Time.unscaledDeltaTime * this.MENU_FADE_SPEED);
      yield return (object) null;
    }
    sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0.0f);
    yield return (object) null;
  }

  private void EnableChildren(RectTransform parent)
  {
    for (int index = 0; index < parent.childCount; ++index)
      parent.GetChild(index).gameObject.SetActive(true);
  }

  private void EnableChildren(Canvas parent)
  {
    for (int index = 0; index < parent.transform.childCount; ++index)
      parent.transform.GetChild(index).gameObject.SetActive(true);
  }

  private void DisableChildren(Canvas parent)
  {
    for (int index = 0; index < parent.transform.childCount; ++index)
      parent.transform.GetChild(index).gameObject.SetActive(false);
  }

  private float GetAnimationClipLength(Animator animator, string clipName)
  {
    RuntimeAnimatorController animatorController = animator.runtimeAnimatorController;
    for (int index = 0; index < animatorController.animationClips.Length; ++index)
    {
      if (animatorController.animationClips[index].name == clipName)
        return animatorController.animationClips[index].length;
    }
    return -1f;
  }

  public void MakeMenuLean()
  {
    Debug.Log((object) "Making UI menu lean.");
    if ((bool) (UnityEngine.Object) this.saveProfileScreen)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.saveProfileScreen.gameObject);
      this.saveProfileScreen = (CanvasGroup) null;
    }
    if ((bool) (UnityEngine.Object) this.achievementsMenuScreen)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.achievementsMenuScreen.gameObject);
      this.achievementsMenuScreen = (MenuScreen) null;
    }
    if (Platform.Current.WillDisplayGraphicsSettings)
      return;
    if ((bool) (UnityEngine.Object) this.videoMenuScreen)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.videoMenuScreen.gameObject);
      this.videoMenuScreen = (MenuScreen) null;
    }
    if ((bool) (UnityEngine.Object) this.brightnessMenuScreen)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.brightnessMenuScreen.gameObject);
      this.brightnessMenuScreen = (MenuScreen) null;
    }
    if (!(bool) (UnityEngine.Object) this.overscanMenuScreen)
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.overscanMenuScreen.gameObject);
    this.overscanMenuScreen = (MenuScreen) null;
  }

  public MenuScreen currentDynamicMenu { get; set; }

  public static event Action EditMenus
  {
    add
    {
      UIManager._editMenus += value;
      if (!((UnityEngine.Object) UIManager._instance != (UnityEngine.Object) null) || !UIManager._instance.hasCalledEditMenus)
        return;
      value();
    }
    remove => UIManager._editMenus -= value;
  }

  public static event Action BeforeHideDynamicMenu;

  public static UIManager orig_get_instance()
  {
    if ((UnityEngine.Object) UIManager._instance == (UnityEngine.Object) null)
    {
      UIManager._instance = UnityEngine.Object.FindObjectOfType<UIManager>();
      if ((UnityEngine.Object) UIManager._instance == (UnityEngine.Object) null)
        Debug.LogError((object) "Couldn't find a UIManager, make sure one exists in the scene.");
      if (Application.isPlaying)
        UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) UIManager._instance.gameObject);
    }
    return UIManager._instance;
  }

  private Sprite LoadImage()
  {
    return Assembly.GetExecutingAssembly().LoadEmbeddedSprite("Modding.logo.png", 100f);
  }

  private void orig_Awake()
  {
    if ((UnityEngine.Object) UIManager._instance == (UnityEngine.Object) null)
    {
      UIManager._instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else if ((UnityEngine.Object) this != (UnityEngine.Object) UIManager._instance)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
      return;
    }
    this.graphicRaycaster = this.GetComponentInChildren<GraphicRaycaster>();
  }

  private void orig_Start()
  {
    if (!((UnityEngine.Object) this == (UnityEngine.Object) UIManager._instance))
      return;
    this.SetupRefs();
    if (this.gm.IsMenuScene())
    {
      this.startMenuTime = Time.time + 0.5f;
      GameCameras.instance.cameraController.FadeSceneIn();
      this.LoadStoredSettings();
      if (Platform.Current.AreAchievementsFetched)
        this.RefreshAchievementsList();
      else
        Platform.AchievementsFetched += (Platform.AchievementsFetchedDelegate) (() => this.RefreshAchievementsList());
      this.ConfigureMenu();
    }
    if ((bool) (UnityEngine.Object) this.graphicRaycaster && (bool) (UnityEngine.Object) InputHandler.Instance)
      InputHandler.Instance.OnCursorVisibilityChange += (InputHandler.CursorVisibilityChange) (isVisible => this.graphicRaycaster.enabled = isVisible);
    if (!Platform.Current.WillPreloadSaveFiles)
      return;
    this.slotOne.Prepare(this.gm);
    this.slotTwo.Prepare(this.gm);
    this.slotThree.Prepare(this.gm);
    this.slotFour.Prepare(this.gm);
  }

  public IEnumerator orig_HideCurrentMenu()
  {
    this.isFadingMenu = true;
    MenuScreen menu;
    switch (this.menuState)
    {
      case MainMenuState.OPTIONS_MENU:
        menu = this.optionsMenuScreen;
        break;
      case MainMenuState.GAMEPAD_MENU:
        menu = this.gamepadMenuScreen;
        this.gs.SaveGameOptionsSettings();
        break;
      case MainMenuState.KEYBOARD_MENU:
        menu = this.keyboardMenuScreen;
        this.ih.SendKeyBindingsToGameSettings();
        this.gs.SaveKeyboardSettings();
        break;
      case MainMenuState.SAVE_PROFILES:
        yield break;
      case MainMenuState.EXTRAS_CONTENT_MENU:
        yield break;
      case MainMenuState.AUDIO_MENU:
        menu = this.audioMenuScreen;
        this.gs.SaveAudioSettings();
        break;
      case MainMenuState.VIDEO_MENU:
        menu = this.videoMenuScreen;
        this.gs.SaveVideoSettings();
        break;
      case MainMenuState.EXIT_PROMPT:
        menu = this.returnMainMenuPrompt;
        break;
      case MainMenuState.OVERSCAN_MENU:
        menu = this.overscanMenuScreen;
        break;
      case MainMenuState.GAME_OPTIONS_MENU:
        menu = this.gameOptionsMenuScreen;
        this.gs.SaveGameOptionsSettings();
        break;
      case MainMenuState.ACHIEVEMENTS_MENU:
        menu = this.achievementsMenuScreen;
        break;
      case MainMenuState.QUIT_GAME_PROMPT:
        menu = this.quitGamePrompt;
        break;
      case MainMenuState.RESOLUTION_PROMPT:
        menu = this.resolutionPrompt;
        break;
      case MainMenuState.BRIGHTNESS_MENU:
        menu = this.brightnessMenuScreen;
        this.gs.SaveBrightnessSettings();
        break;
      case MainMenuState.PAUSE_MENU:
        menu = this.pauseMenuScreen;
        break;
      case MainMenuState.PLAY_MODE_MENU:
        menu = this.playModeMenuScreen;
        break;
      case MainMenuState.EXTRAS_MENU:
        menu = this.extrasMenuScreen;
        break;
      case MainMenuState.REMAP_GAMEPAD_MENU:
        menu = this.remapGamepadMenuScreen;
        if ((UnityEngine.Object) this.uiButtonSkins.listeningButton != (UnityEngine.Object) null)
        {
          this.uiButtonSkins.listeningButton.StopActionListening();
          this.uiButtonSkins.listeningButton.AbortRebind();
        }
        this.ih.SendButtonBindingsToGameSettings();
        this.gs.SaveGamepadSettings(this.ih.activeGamepadType);
        break;
      case MainMenuState.ENGAGE_MENU:
        menu = this.engageMenuScreen;
        break;
      case MainMenuState.NO_SAVE_MENU:
        menu = this.noSaveMenuScreen;
        break;
      default:
        yield break;
    }
    this.ih.StopUIInput();
    if ((UnityEngine.Object) menu.title != (UnityEngine.Object) null)
    {
      this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(menu.title));
      yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.1f));
    }
    if ((UnityEngine.Object) menu.topFleur != (UnityEngine.Object) null)
    {
      menu.topFleur.ResetTrigger("show");
      menu.topFleur.SetTrigger("hide");
      yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.1f));
    }
    if ((UnityEngine.Object) menu.content != (UnityEngine.Object) null)
      this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(menu.content));
    if ((UnityEngine.Object) menu.controls != (UnityEngine.Object) null)
      this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(menu.controls));
    if ((UnityEngine.Object) menu.bottomFleur != (UnityEngine.Object) null)
    {
      menu.bottomFleur.ResetTrigger("show");
      menu.bottomFleur.SetTrigger("hide");
      yield return (object) this.StartCoroutine((IEnumerator) this.gm.timeTool.TimeScaleIndependentWaitForSeconds(0.1f));
    }
    if ((UnityEngine.Object) menu.screenCanvasGroup != (UnityEngine.Object) null)
      yield return (object) this.StartCoroutine((IEnumerator) this.FadeOutCanvasGroup(menu.screenCanvasGroup));
    this.ih.StartUIInput();
    this.isFadingMenu = false;
  }

  public void UIGoToDynamicMenu(MenuScreen menu)
  {
    this.StartMenuAnimationCoroutine(this.GoToDynamicMenu(menu));
  }

  public IEnumerator GoToDynamicMenu(MenuScreen menu)
  {
    this.ih.StopUIInput();
    yield return (object) this.HideCurrentMenu();
    yield return (object) this.ShowMenu(menu);
    this.currentDynamicMenu = menu;
    this.SetMenuState(MainMenuState.DYNAMIC_MENU);
    this.ih.StartUIInput();
  }

  public void UILeaveDynamicMenu(MenuScreen to, MainMenuState state)
  {
    this.StartMenuAnimationCoroutine(this.LeaveDynamicMenu(to, state));
  }

  public IEnumerator LeaveDynamicMenu(MenuScreen to, MainMenuState state)
  {
    this.ih.StopUIInput();
    yield return (object) this.HideCurrentMenu();
    yield return (object) this.ShowMenu(to);
    this.SetMenuState(state);
    this.ih.StartUIInput();
  }

  public void UIPauseToDynamicMenu(MenuScreen to)
  {
    if (this.uiState == UIState.PAUSED)
      return;
    this.StartMenuAnimationCoroutine(this.PauseToDynamicMenu(to));
    this.uiState = UIState.PAUSED;
  }

  public IEnumerator PauseToDynamicMenu(MenuScreen to)
  {
    this.ih.StopUIInput();
    this.ignoreUnpause = true;
    if (this.uiState == UIState.PAUSED)
    {
      if (this.menuState == MainMenuState.OPTIONS_MENU || this.menuState == MainMenuState.EXIT_PROMPT)
        yield return (object) this.HideCurrentMenu();
    }
    else
      this.StartCoroutine((IEnumerator) this.FadeInCanvasGroupAlpha(this.modalDimmer, 0.8f));
    yield return (object) this.ShowMenu(to);
    this.currentDynamicMenu = to;
    this.SetMenuState(MainMenuState.DYNAMIC_MENU);
    this.ih.StartUIInput();
    this.ignoreUnpause = false;
  }
}
