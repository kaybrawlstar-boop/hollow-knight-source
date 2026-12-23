// Decompiled with JetBrains decompiler
// Type: InputHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using Modding;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
[RequireComponent(typeof (GameManager))]
public class InputHandler : MonoBehaviour
{
  public static InputHandler Instance;
  private bool verboseMode;
  private GameManager gm;
  private GameSettings gs;
  private GameConfig gc;
  public InputDevice gameController;
  public HeroActions inputActions;
  public BindingSourceType lastActiveController;
  public InputDeviceStyle lastInputDeviceStyle;
  public GamepadType activeGamepadType;
  public GamepadState gamepadState;
  private HeroController heroCtrl;
  private HeroControllerStates cState;
  private PlayerData playerData;
  private OnScreenDebugInfo debugInfo;
  private List<PlayerAction> nonMappableControllerActions;
  public float inputX;
  public float inputY;
  public bool acceptingInput;
  public bool skippingCutscene;
  private bool readyToSkipCutscene;
  private bool controllerDetected;
  private ControllerProfile currentControllerProfile;
  private InputHandler.TFRMode tfrMode;
  private bool isGameplayScene;
  private bool isTitleScreenScene;
  private bool isMenuScene;
  private bool isStagTravelScene;
  private float stagLockoutDuration = 1.2f;
  private bool stagLockoutActive;
  private float skipCooldownTime;
  private bool controllerPressed;

  public event InputHandler.CursorVisibilityChange OnCursorVisibilityChange;

  public List<PlayerAction> mappableControllerActions { get; private set; }

  public List<PlayerAction> unmappedActions { get; private set; }

  [SerializeField]
  public bool pauseAllowed { get; private set; }

  public SkipPromptMode skipMode { get; private set; }

  public event InputHandler.ActiveControllerSwitch RefreshActiveControllerEvent;

  public void Awake()
  {
    InputHandler.Instance = this;
    this.gm = this.GetComponent<GameManager>();
    this.debugInfo = this.GetComponent<OnScreenDebugInfo>();
    this.gs = this.gm.gameSettings;
    this.gc = this.gm.gameConfig;
    this.inputActions = new HeroActions();
    this.acceptingInput = true;
    this.pauseAllowed = true;
    this.skipMode = SkipPromptMode.NOT_SKIPPABLE;
    SaveDataUpgradeHandler.UpgradeSystemData<InputHandler>(this);
  }

  public void Start()
  {
    this.playerData = this.gm.playerData;
    this.SetupNonMappableBindings();
    this.gs.LoadKeyboardSettings();
    this.MapKeyboardLayoutFromGameSettings();
    InputManager.OnDeviceAttached += new Action<InputDevice>(this.ControllerAttached);
    InputManager.OnActiveDeviceChanged += new Action<InputDevice>(this.ControllerActivated);
    InputManager.OnDeviceDetached += new Action<InputDevice>(this.ControllerDetached);
    if (InputManager.ActiveDevice != null && InputManager.ActiveDevice.IsAttached)
      this.ControllerActivated(InputManager.ActiveDevice);
    else
      this.gameController = InputDevice.Null;
    Debug.LogFormat("Game controller set to {0}.", (object) this.gameController.Name);
    this.lastActiveController = BindingSourceType.None;
  }

  private void OnDestroy()
  {
    InputManager.OnDeviceAttached -= new Action<InputDevice>(this.ControllerAttached);
    InputManager.OnActiveDeviceChanged -= new Action<InputDevice>(this.ControllerActivated);
    InputManager.OnDeviceDetached -= new Action<InputDevice>(this.ControllerDetached);
    this.inputActions.Destroy();
  }

  public void SceneInit()
  {
    this.isGameplayScene = this.gm.IsGameplayScene();
    this.isTitleScreenScene = this.gm.IsTitleScreenScene();
    this.isMenuScene = this.gm.IsMenuScene();
    if (this.gm.IsStagTravelScene())
    {
      this.isStagTravelScene = true;
      this.stagLockoutActive = true;
      this.Invoke("UnlockStagInput", this.stagLockoutDuration);
    }
    else
      this.isStagTravelScene = false;
  }

  private void OnGUI()
  {
    Cursor.lockState = CursorLockMode.None;
    if (this.isTitleScreenScene)
      Cursor.visible = false;
    else if (!this.isMenuScene)
      ModHooks.OnCursor(this.gm);
    else if (this.controllerPressed)
      Cursor.visible = false;
    else
      Cursor.visible = true;
  }

  private void SetCursorVisible(bool value)
  {
    InputHandler.SetCursorEnabled(value);
    if (this.OnCursorVisibilityChange == null)
      return;
    this.OnCursorVisibilityChange(value);
  }

  private static void SetCursorEnabled(bool isEnabled)
  {
    if (isEnabled && Platform.Current.IsMouseSupported)
    {
      Cursor.visible = true;
      Cursor.lockState = CursorLockMode.None;
    }
    else
    {
      Cursor.visible = false;
      Cursor.lockState = CursorLockMode.Locked;
    }
  }

  private void Update()
  {
    this.UpdateActiveController();
    if (this.acceptingInput)
    {
      if (this.gm.gameState == GameState.PLAYING)
        this.PlayingInput();
      else if (this.gm.gameState == GameState.CUTSCENE)
      {
        if (this.isStagTravelScene)
        {
          if (!this.stagLockoutActive)
            this.StagCutsceneInput();
        }
        else
          this.CutsceneInput();
      }
      if (this.inputActions.pause.WasPressed && this.pauseAllowed && !this.playerData.GetBool("disablePause") && (this.gm.gameState == GameState.PLAYING || this.gm.gameState == GameState.PAUSED))
        this.StartCoroutine((IEnumerator) this.gm.PauseGameToggle());
    }
    if (this.gc.enableDebugButtons)
    {
      if (Input.GetKeyDown(KeyCode.End) || Input.GetKeyDown(KeyCode.Quote))
        this.debugInfo.ShowGameInfo();
      if (Input.GetKeyDown(KeyCode.Home) || Input.GetKeyDown(KeyCode.Semicolon))
      {
        this.debugInfo.ShowFPS();
        this.debugInfo.ShowLoadingTime();
        this.debugInfo.ShowTargetFrameRate();
      }
    }
    if (this.controllerPressed)
    {
      if ((double) Mathf.Abs(Input.GetAxisRaw("mouse x")) <= 0.10000000149011612)
        return;
      this.controllerPressed = false;
    }
    else
    {
      if (!this.inputActions.ActiveDevice.AnyButtonIsPressed && !this.inputActions.moveVector.WasPressed)
        return;
      this.controllerPressed = true;
    }
  }

  private void ControllerAttached(InputDevice inputDevice)
  {
    this.gamepadState = GamepadState.ATTACHED;
    this.gameController = inputDevice;
    Debug.LogFormat("Game controller {0} attached", (object) inputDevice.Name);
    this.SetActiveGamepadType(inputDevice);
  }

  private void ControllerActivated(InputDevice inputDevice)
  {
    this.gamepadState = GamepadState.ACTIVATED;
    this.gameController = inputDevice;
    Debug.LogFormat("Game controller set to {0}.", (object) inputDevice.Name);
    this.SetActiveGamepadType(inputDevice);
  }

  private void ControllerDetached(InputDevice inputDevice)
  {
    this.gamepadState = GamepadState.DETACHED;
    this.activeGamepadType = GamepadType.NONE;
    this.gameController = InputDevice.Null;
    Debug.LogFormat("Game controller {0} detached.", (object) inputDevice.Name);
    UIManager instance = UIManager.instance;
    if (!((UnityEngine.Object) instance.uiButtonSkins.listeningButton != (UnityEngine.Object) null))
      return;
    instance.uiButtonSkins.listeningButton.StopActionListening();
    instance.uiButtonSkins.listeningButton.AbortRebind();
    instance.uiButtonSkins.RefreshButtonMappings();
  }

  private void PlayingInput()
  {
  }

  private void CutsceneInput()
  {
    if (!Input.anyKeyDown && !this.gameController.AnyButton.WasPressed || this.skippingCutscene)
      return;
    switch (this.skipMode)
    {
      case SkipPromptMode.SKIP_PROMPT:
        if (!this.readyToSkipCutscene)
        {
          this.gm.ui.ShowCutscenePrompt(CinematicSkipPopup.Texts.Skip);
          this.readyToSkipCutscene = true;
          this.CancelInvoke("StopCutsceneInput");
          this.Invoke("StopCutsceneInput", 5f * Time.timeScale);
          this.skipCooldownTime = Time.time + 0.3f;
          break;
        }
        if ((double) Time.time < (double) this.skipCooldownTime)
          break;
        this.CancelInvoke("StopCutsceneInput");
        this.readyToSkipCutscene = false;
        this.skippingCutscene = true;
        this.gm.SkipCutscene();
        break;
      case SkipPromptMode.SKIP_INSTANT:
        this.skippingCutscene = true;
        this.gm.SkipCutscene();
        break;
      case SkipPromptMode.NOT_SKIPPABLE_DUE_TO_LOADING:
        this.gm.ui.ShowCutscenePrompt(CinematicSkipPopup.Texts.Loading);
        this.CancelInvoke("StopCutsceneInput");
        this.Invoke("StopCutsceneInput", 5f * Time.timeScale);
        break;
    }
  }

  private void StagCutsceneInput()
  {
    if (!Input.anyKeyDown && !this.gameController.AnyButton.WasPressed)
      return;
    this.gm.SkipCutscene();
  }

  private void BetaEndInput()
  {
    if (!Input.anyKeyDown && !this.gameController.AnyButton.WasPressed)
      return;
    this.StartCoroutine((IEnumerator) this.gm.ReturnToMainMenu(GameManager.ReturnToMainMenuSaveModes.SaveAndContinueOnFail));
  }

  public void AttachHeroController(HeroController heroController)
  {
    this.heroCtrl = heroController;
    this.cState = this.heroCtrl.cState;
  }

  public void StopAcceptingInput() => this.acceptingInput = false;

  public void StartAcceptingInput() => this.acceptingInput = true;

  public void PreventPause() => this.pauseAllowed = false;

  public void AllowPause() => this.pauseAllowed = true;

  public void UpdateActiveController()
  {
    if (this.lastActiveController == this.inputActions.LastInputType && this.lastInputDeviceStyle == this.inputActions.LastDeviceStyle)
      return;
    this.lastActiveController = this.inputActions.LastInputType;
    this.lastInputDeviceStyle = this.inputActions.LastDeviceStyle;
    if (this.RefreshActiveControllerEvent == null)
      return;
    this.RefreshActiveControllerEvent();
  }

  public void StopUIInput()
  {
    this.acceptingInput = false;
    EventSystem.current.sendNavigationEvents = false;
    UIManager.instance.inputModule.allowMouseInput = false;
  }

  public void StartUIInput()
  {
    this.acceptingInput = true;
    EventSystem.current.sendNavigationEvents = true;
    UIManager.instance.inputModule.allowMouseInput = true;
  }

  public void StopMouseInput() => UIManager.instance.inputModule.allowMouseInput = false;

  public void EnableMouseInput() => UIManager.instance.inputModule.allowMouseInput = true;

  public void SetSkipMode(SkipPromptMode newMode)
  {
    Debug.Log((object) ("Setting skip mode: " + newMode.ToString()));
    switch (newMode)
    {
      case SkipPromptMode.SKIP_PROMPT:
        this.readyToSkipCutscene = false;
        this.StartAcceptingInput();
        break;
      case SkipPromptMode.SKIP_INSTANT:
        this.StartAcceptingInput();
        break;
      case SkipPromptMode.NOT_SKIPPABLE:
        this.StopAcceptingInput();
        break;
      case SkipPromptMode.NOT_SKIPPABLE_DUE_TO_LOADING:
        this.readyToSkipCutscene = false;
        this.StartAcceptingInput();
        break;
    }
    this.skipMode = newMode;
  }

  public void RefreshPlayerData() => this.playerData = PlayerData.instance;

  public void ResetDefaultKeyBindings()
  {
    if (this.verboseMode)
      Debug.LogFormat("Active Device: {0} GamePadState: {1} GamePadType: {2}", (object) InputManager.ActiveDevice.Name, (object) this.gamepadState, (object) this.activeGamepadType);
    this.inputActions.jump.ClearBindings();
    this.inputActions.attack.ClearBindings();
    this.inputActions.dash.ClearBindings();
    this.inputActions.cast.ClearBindings();
    this.inputActions.superDash.ClearBindings();
    this.inputActions.dreamNail.ClearBindings();
    this.inputActions.quickMap.ClearBindings();
    this.inputActions.openInventory.ClearBindings();
    this.inputActions.quickCast.ClearBindings();
    this.inputActions.up.ClearBindings();
    this.inputActions.down.ClearBindings();
    this.inputActions.left.ClearBindings();
    this.inputActions.right.ClearBindings();
    this.MapDefaultKeyboardLayout();
    this.gs.jumpKey = Key.Z.ToString();
    this.gs.attackKey = Key.X.ToString();
    this.gs.dashKey = Key.C.ToString();
    this.gs.castKey = Key.A.ToString();
    this.gs.superDashKey = Key.S.ToString();
    this.gs.dreamNailKey = Key.D.ToString();
    this.gs.quickMapKey = Key.Tab.ToString();
    this.gs.inventoryKey = Key.I.ToString();
    this.gs.quickCastKey = Key.F.ToString();
    this.gs.upKey = Key.UpArrow.ToString();
    this.gs.downKey = Key.DownArrow.ToString();
    this.gs.leftKey = Key.LeftArrow.ToString();
    this.gs.rightKey = Key.RightArrow.ToString();
    this.gs.SaveKeyboardSettings();
    if (this.gameController == InputDevice.Null)
      return;
    this.SetActiveGamepadType(this.gameController);
  }

  public void ResetDefaultControllerButtonBindings()
  {
    if (this.verboseMode)
      Debug.LogFormat("Active Device: {0} GamePadState: {1} GamePadType: {2}", (object) InputManager.ActiveDevice.Name, (object) this.gamepadState, (object) this.activeGamepadType);
    this.inputActions.jump.ClearBindings();
    this.inputActions.attack.ClearBindings();
    this.inputActions.dash.ClearBindings();
    this.inputActions.cast.ClearBindings();
    this.inputActions.superDash.ClearBindings();
    this.inputActions.dreamNail.ClearBindings();
    this.inputActions.quickMap.ClearBindings();
    this.inputActions.quickCast.ClearBindings();
    this.MapKeyboardLayoutFromGameSettings();
    this.gs.ResetGamepadSettings(this.activeGamepadType);
    this.gs.SaveGamepadSettings(this.activeGamepadType);
    this.MapControllerButtons(this.activeGamepadType);
  }

  public void ResetAllControllerButtonBindings()
  {
    int length = Enum.GetNames(typeof (GamepadType)).Length;
    for (int index = 0; index < length; ++index)
    {
      GamepadType gamepadType = (GamepadType) index;
      if (this.gs.LoadGamepadSettings(gamepadType))
      {
        this.gs.ResetGamepadSettings(gamepadType);
        this.gs.SaveGamepadSettings(gamepadType);
      }
    }
  }

  public void SendKeyBindingsToGameSettings()
  {
    this.gs.jumpKey = this.GetKeyBindingForAction(this.inputActions.jump).ToString();
    this.gs.attackKey = this.GetKeyBindingForAction(this.inputActions.attack).ToString();
    this.gs.dashKey = this.GetKeyBindingForAction(this.inputActions.dash).ToString();
    this.gs.castKey = this.GetKeyBindingForAction(this.inputActions.cast).ToString();
    this.gs.superDashKey = this.GetKeyBindingForAction(this.inputActions.superDash).ToString();
    this.gs.dreamNailKey = this.GetKeyBindingForAction(this.inputActions.dreamNail).ToString();
    this.gs.quickMapKey = this.GetKeyBindingForAction(this.inputActions.quickMap).ToString();
    this.gs.inventoryKey = this.GetKeyBindingForAction(this.inputActions.openInventory).ToString();
    this.gs.upKey = this.GetKeyBindingForAction(this.inputActions.up).ToString();
    this.gs.downKey = this.GetKeyBindingForAction(this.inputActions.down).ToString();
    this.gs.leftKey = this.GetKeyBindingForAction(this.inputActions.left).ToString();
    this.gs.rightKey = this.GetKeyBindingForAction(this.inputActions.right).ToString();
    this.gs.quickCastKey = this.GetKeyBindingForAction(this.inputActions.quickCast).ToString();
  }

  public void SendButtonBindingsToGameSettings()
  {
    this.gs.controllerMapping.jump = this.GetButtonBindingForAction(this.inputActions.jump);
    this.gs.controllerMapping.attack = this.GetButtonBindingForAction(this.inputActions.attack);
    this.gs.controllerMapping.dash = this.GetButtonBindingForAction(this.inputActions.dash);
    this.gs.controllerMapping.cast = this.GetButtonBindingForAction(this.inputActions.cast);
    this.gs.controllerMapping.superDash = this.GetButtonBindingForAction(this.inputActions.superDash);
    this.gs.controllerMapping.dreamNail = this.GetButtonBindingForAction(this.inputActions.dreamNail);
    this.gs.controllerMapping.quickMap = this.GetButtonBindingForAction(this.inputActions.quickMap);
    this.gs.controllerMapping.quickCast = this.GetButtonBindingForAction(this.inputActions.quickCast);
  }

  public void MapControllerButtons(GamepadType gamePadType)
  {
    this.inputActions.Reset();
    this.MapKeyboardLayoutFromGameSettings();
    if (!this.gs.LoadGamepadSettings(gamePadType))
      this.gs.ResetGamepadSettings(gamePadType);
    this.inputActions.jump.AddBinding((BindingSource) new DeviceBindingSource(this.gs.controllerMapping.jump));
    this.inputActions.attack.AddBinding((BindingSource) new DeviceBindingSource(this.gs.controllerMapping.attack));
    this.inputActions.dash.AddBinding((BindingSource) new DeviceBindingSource(this.gs.controllerMapping.dash));
    this.inputActions.cast.AddBinding((BindingSource) new DeviceBindingSource(this.gs.controllerMapping.cast));
    this.inputActions.superDash.AddBinding((BindingSource) new DeviceBindingSource(this.gs.controllerMapping.superDash));
    this.inputActions.dreamNail.AddBinding((BindingSource) new DeviceBindingSource(this.gs.controllerMapping.dreamNail));
    this.inputActions.quickMap.AddBinding((BindingSource) new DeviceBindingSource(this.gs.controllerMapping.quickMap));
    this.inputActions.quickCast.AddBinding((BindingSource) new DeviceBindingSource(this.gs.controllerMapping.quickCast));
    if (gamePadType == GamepadType.XBOX_360)
      this.inputActions.openInventory.AddBinding((BindingSource) new DeviceBindingSource(InputControlType.Back));
    else if (gamePadType == GamepadType.PS4)
    {
      this.inputActions.openInventory.AddBinding((BindingSource) new DeviceBindingSource(InputControlType.TouchPadButton));
      this.inputActions.pause.AddDefaultBinding((BindingSource) new DeviceBindingSource(InputControlType.Options));
    }
    else if (this.activeGamepadType == GamepadType.XBOX_ONE)
    {
      this.inputActions.openInventory.AddBinding((BindingSource) new DeviceBindingSource(InputControlType.View));
      this.inputActions.openInventory.AddBinding((BindingSource) new DeviceBindingSource(InputControlType.Back));
      this.inputActions.pause.AddDefaultBinding((BindingSource) new DeviceBindingSource(InputControlType.Menu));
    }
    else if (gamePadType == GamepadType.PS3_WIN)
      this.inputActions.openInventory.AddBinding((BindingSource) new DeviceBindingSource(InputControlType.Select));
    else if (this.activeGamepadType == GamepadType.SWITCH_JOYCON_DUAL || this.activeGamepadType == GamepadType.SWITCH_PRO_CONTROLLER)
    {
      this.inputActions.openInventory.AddBinding((BindingSource) new DeviceBindingSource(InputControlType.Select));
      this.inputActions.pause.AddDefaultBinding((BindingSource) new DeviceBindingSource(InputControlType.Start));
    }
    else
    {
      if (gamePadType != GamepadType.UNKNOWN)
        return;
      this.inputActions.openInventory.AddBinding((BindingSource) new DeviceBindingSource(InputControlType.Select));
    }
  }

  public void RemapUIButtons()
  {
    this.inputActions.menuSubmit.ResetBindings();
    this.inputActions.menuCancel.ResetBindings();
    this.inputActions.paneLeft.ResetBindings();
    this.inputActions.paneRight.ResetBindings();
  }

  public PlayerAction ActionButtonToPlayerAction(HeroActionButton actionButtonType)
  {
    switch (actionButtonType)
    {
      case HeroActionButton.JUMP:
        return this.inputActions.jump;
      case HeroActionButton.ATTACK:
        return this.inputActions.attack;
      case HeroActionButton.DASH:
        return this.inputActions.dash;
      case HeroActionButton.SUPER_DASH:
        return this.inputActions.superDash;
      case HeroActionButton.CAST:
        return this.inputActions.cast;
      case HeroActionButton.QUICK_MAP:
        return this.inputActions.quickMap;
      case HeroActionButton.INVENTORY:
        return this.inputActions.openInventory;
      case HeroActionButton.MENU_SUBMIT:
        return this.inputActions.menuSubmit;
      case HeroActionButton.MENU_CANCEL:
        return this.inputActions.menuCancel;
      case HeroActionButton.DREAM_NAIL:
        return this.inputActions.dreamNail;
      case HeroActionButton.UP:
        return this.inputActions.up;
      case HeroActionButton.DOWN:
        return this.inputActions.down;
      case HeroActionButton.LEFT:
        return this.inputActions.left;
      case HeroActionButton.RIGHT:
        return this.inputActions.right;
      case HeroActionButton.QUICK_CAST:
        return this.inputActions.quickCast;
      case HeroActionButton.MENU_PANE_LEFT:
        return this.inputActions.paneLeft;
      case HeroActionButton.MENU_PANE_RIGHT:
        return this.inputActions.paneRight;
      default:
        Debug.Log((object) ("No PlayerAction could be matched to HeroActionButton: " + actionButtonType.ToString()));
        return (PlayerAction) null;
    }
  }

  public InputHandler.KeyOrMouseBinding GetKeyBindingForAction(PlayerAction action)
  {
    if (this.inputActions.Actions.Contains(action))
    {
      int count = action.Bindings.Count;
      switch (count)
      {
        case 0:
          if (this.verboseMode)
            Debug.LogFormat("{0} has no key or button bindings.", (object) action.Name);
          return new InputHandler.KeyOrMouseBinding(Key.None);
        case 1:
          BindingSource binding1 = action.Bindings[0];
          if (binding1.BindingSourceType == BindingSourceType.KeyBindingSource || binding1.BindingSourceType == BindingSourceType.MouseBindingSource)
            return this.GetKeyBindingForActionBinding(action, action.Bindings[0]);
          if (this.verboseMode)
            Debug.LogFormat("{0} has no key bindings, only a single other binding ({1}: {2}).", (object) action.Name, (object) action.Bindings[0].BindingSourceType, (object) action.Bindings[0].DeviceName);
          return new InputHandler.KeyOrMouseBinding(Key.None);
        default:
          if (count > 1)
          {
            foreach (BindingSource binding2 in action.Bindings)
            {
              if (binding2.BindingSourceType == BindingSourceType.KeyBindingSource || binding2.BindingSourceType == BindingSourceType.MouseBindingSource)
              {
                InputHandler.KeyOrMouseBinding forActionBinding = this.GetKeyBindingForActionBinding(action, binding2);
                if (!InputHandler.KeyOrMouseBinding.IsNone(forActionBinding))
                  return forActionBinding;
              }
            }
            if (this.verboseMode)
              Debug.LogFormat("This action has bindings but none are keyboard keys ({0})", (object) action.Name);
            return new InputHandler.KeyOrMouseBinding(Key.None);
          }
          break;
      }
    }
    if (this.verboseMode)
      Debug.LogFormat("This action is not in inputActions set. ({0})", (object) action.Name);
    return new InputHandler.KeyOrMouseBinding(Key.None);
  }

  private InputHandler.KeyOrMouseBinding GetKeyBindingForActionBinding(
    PlayerAction action,
    BindingSource bindingSource)
  {
    KeyBindingSource keyBindingSource = bindingSource as KeyBindingSource;
    if ((BindingSource) keyBindingSource != (BindingSource) null)
    {
      KeyCombo control = keyBindingSource.Control;
      if (control.Count == 0)
      {
        Debug.LogErrorFormat("This action has no key mapped but registered a key binding. ({0})", (object) action.Name);
        return new InputHandler.KeyOrMouseBinding(Key.None);
      }
      control = keyBindingSource.Control;
      if (control.Count == 1)
      {
        control = keyBindingSource.Control;
        return new InputHandler.KeyOrMouseBinding(control.Get(0));
      }
      control = keyBindingSource.Control;
      if (control.Count <= 1)
        return new InputHandler.KeyOrMouseBinding(Key.None);
      if (this.verboseMode)
        Debug.LogFormat("This action has a KeyCombo mapped, this is unsupported ({0})", (object) action.Name);
      return new InputHandler.KeyOrMouseBinding(Key.None);
    }
    MouseBindingSource mouseBindingSource = bindingSource as MouseBindingSource;
    if ((BindingSource) mouseBindingSource != (BindingSource) null)
      return new InputHandler.KeyOrMouseBinding(mouseBindingSource.Control);
    Debug.LogErrorFormat("Keybinding Error - Action: {0} returned a null binding.", (object) action.Name);
    return new InputHandler.KeyOrMouseBinding(Key.None);
  }

  public InputControlType GetButtonBindingForAction(PlayerAction action)
  {
    if (this.inputActions.Actions.Contains(action))
    {
      if (action.Bindings.Count > 0)
      {
        for (int index = 0; index < action.Bindings.Count; ++index)
        {
          if (action.Bindings[index].BindingSourceType == BindingSourceType.DeviceBindingSource)
          {
            DeviceBindingSource binding = action.Bindings[index] as DeviceBindingSource;
            if ((BindingSource) binding != (BindingSource) null)
              return binding.Control;
          }
        }
        if (this.verboseMode)
        {
          string str = "|";
          for (int index = 0; index < action.Bindings.Count; ++index)
            str = $"{str}{action.Bindings[index].Name}|";
        }
        return InputControlType.None;
      }
      if (this.verboseMode)
        Debug.Log((object) ("No bindings found for this action: " + action.Name));
      return InputControlType.None;
    }
    if (this.verboseMode)
      Debug.LogFormat("InputActions does not contain {0} as an action.", (object) action.Name);
    return InputControlType.None;
  }

  public PlayerAction GetActionForMappableControllerButton(InputControlType button)
  {
    for (int index = 0; index < this.mappableControllerActions.Count; ++index)
    {
      PlayerAction controllerAction = this.mappableControllerActions[index];
      if (this.GetButtonBindingForAction(controllerAction) == button)
        return controllerAction;
    }
    return (PlayerAction) null;
  }

  public PlayerAction GetActionForDefaultControllerButton(InputControlType button)
  {
    InputControl control = InputManager.ActiveDevice.GetControl(button);
    if (control != null)
    {
      if (this.verboseMode)
        Debug.LogFormat("{0} button is mapped to {1}", (object) button, (object) control);
    }
    else if (this.verboseMode)
      Debug.LogFormat("{0} button is not mapped to anything", (object) button);
    return (PlayerAction) null;
  }

  public void PrintMappings(PlayerAction action)
  {
    if (this.inputActions.Actions.Contains(action))
    {
      foreach (BindingSource binding in action.Bindings)
      {
        if (binding.BindingSourceType == BindingSourceType.DeviceBindingSource)
        {
          DeviceBindingSource deviceBindingSource = (DeviceBindingSource) binding;
          Debug.LogFormat("{0} : {1} of type {2}", (object) action.Name, (object) deviceBindingSource.Control, (object) binding.BindingSourceType);
        }
        else
          Debug.LogFormat("{0} : {1} of type {2}", (object) action.Name, (object) binding.Name, (object) binding.BindingSourceType);
      }
    }
    else
      Debug.Log((object) "Action Not Found");
  }

  public string ActionButtonLocalizedKey(PlayerAction action)
  {
    return this.ActionButtonLocalizedKey(action.Name);
  }

  public string ActionButtonLocalizedKey(string actionName)
  {
    switch (actionName)
    {
      case "Jump":
        return "BUTTON_JUMP";
      case "Attack":
        return "BUTTON_ATTACK";
      case "Dash":
        return "BUTTON_DASH";
      case "Cast":
        return "BUTTON_CAST";
      case "Super Dash":
        return "BUTTON_SUPER_DASH";
      case "Quick Map":
        return "BUTTON_MAP";
      case "Quick Cast":
        return "BUTTON_QCAST";
      case "Inventory":
        return "BUTTON_INVENTORY";
      case "Move":
        return "BUTTON_MOVE";
      case "Look":
        return "BUTTON_LOOK";
      case "Pause":
        return "BUTTON_PAUSE";
      case "Dream Nail":
        return "BUTTON_DREAM_NAIL";
      default:
        Debug.Log((object) ("IH Unknown Key for action: " + actionName));
        return "unknownkey";
    }
  }

  private void StopCutsceneInput()
  {
    this.readyToSkipCutscene = false;
    this.gm.ui.HideCutscenePrompt();
  }

  private void UnlockStagInput() => this.stagLockoutActive = false;

  private IEnumerator SetupGamepadUIInputActions()
  {
    if (this.gm.ui.menuState == MainMenuState.GAMEPAD_MENU)
      yield return (object) new WaitForSeconds(0.5f);
    else
      yield return (object) new WaitForEndOfFrame();
    switch (Platform.Current.AcceptRejectInputStyle)
    {
      case Platform.AcceptRejectInputStyles.NonJapaneseStyle:
        this.inputActions.menuSubmit.AddDefaultBinding(InputControlType.Action1);
        this.inputActions.menuCancel.AddDefaultBinding(InputControlType.Action2);
        break;
      case Platform.AcceptRejectInputStyles.JapaneseStyle:
        this.inputActions.menuSubmit.AddDefaultBinding(InputControlType.Action2);
        this.inputActions.menuCancel.AddDefaultBinding(InputControlType.Action1);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private void RemoveGamepadUIInputActions()
  {
    this.inputActions.menuSubmit.RemoveBinding((BindingSource) new DeviceBindingSource(InputControlType.Action1));
    this.inputActions.menuSubmit.RemoveBinding((BindingSource) new DeviceBindingSource(InputControlType.Action2));
    this.inputActions.menuCancel.RemoveBinding((BindingSource) new DeviceBindingSource(InputControlType.Action1));
    this.inputActions.menuCancel.RemoveBinding((BindingSource) new DeviceBindingSource(InputControlType.Action2));
  }

  private void DestroyCurrentActionSet() => this.inputActions.Destroy();

  public void SetActiveGamepadType(InputDevice inputDevice)
  {
    if (this.verboseMode)
      Debug.LogFormat("Setting Active Input Device: {0} Meta: {1}", (object) inputDevice.Name, (object) inputDevice.Meta);
    if (this.gamepadState == GamepadState.DETACHED)
      return;
    InputDeviceStyle deviceStyle = inputDevice.DeviceStyle;
    Debug.Log((object) ("Controller Type: " + deviceStyle.ToString()));
    if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.LinuxPlayer || Application.platform == RuntimePlatform.LinuxEditor)
    {
      deviceStyle = inputDevice.DeviceStyle;
      switch (deviceStyle)
      {
        case InputDeviceStyle.Xbox360:
          this.activeGamepadType = GamepadType.XBOX_360;
          break;
        case InputDeviceStyle.XboxOne:
          this.activeGamepadType = GamepadType.XBOX_ONE;
          break;
        case InputDeviceStyle.PlayStation3:
          this.activeGamepadType = GamepadType.PS3_WIN;
          break;
        case InputDeviceStyle.PlayStation4:
          this.activeGamepadType = GamepadType.PS4;
          break;
        case InputDeviceStyle.NintendoSwitch:
          this.activeGamepadType = GamepadType.SWITCH_PRO_CONTROLLER;
          break;
        default:
          Debug.LogError((object) $"Unable to match controller of name ({inputDevice.Name}), will attempt default mapping set.");
          this.activeGamepadType = GamepadType.XBOX_360;
          break;
      }
    }
    else
    {
      Debug.LogError((object) ("Unsupported platform for InputHander " + Application.platform.ToString()));
      this.activeGamepadType = GamepadType.XBOX_360;
    }
    Debug.Log((object) ("Active Gamepad Type: " + this.activeGamepadType.ToString()));
    this.MapControllerButtons(this.activeGamepadType);
    this.UpdateActiveController();
    this.SetupMappableControllerBindingsList();
    this.StartCoroutine((IEnumerator) this.SetupGamepadUIInputActions());
  }

  private void MapDefaultKeyboardLayout()
  {
    this.inputActions.jump.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.Z
    }));
    this.inputActions.attack.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.X
    }));
    this.inputActions.dash.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.C
    }));
    this.inputActions.cast.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.A
    }));
    this.inputActions.superDash.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.S
    }));
    this.inputActions.dreamNail.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.D
    }));
    this.inputActions.quickMap.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.Tab
    }));
    this.inputActions.openInventory.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.I
    }));
    this.inputActions.quickCast.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.F
    }));
    this.inputActions.up.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.UpArrow
    }));
    this.inputActions.down.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.DownArrow
    }));
    this.inputActions.left.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.LeftArrow
    }));
    this.inputActions.right.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
    {
      Key.RightArrow
    }));
  }

  private void MapKeyboardLayoutFromGameSettings()
  {
    InputHandler.AddKeyBinding(this.inputActions.jump, this.gs.jumpKey);
    InputHandler.AddKeyBinding(this.inputActions.attack, this.gs.attackKey);
    InputHandler.AddKeyBinding(this.inputActions.dash, this.gs.dashKey);
    InputHandler.AddKeyBinding(this.inputActions.cast, this.gs.castKey);
    InputHandler.AddKeyBinding(this.inputActions.superDash, this.gs.superDashKey);
    InputHandler.AddKeyBinding(this.inputActions.dreamNail, this.gs.dreamNailKey);
    InputHandler.AddKeyBinding(this.inputActions.quickMap, this.gs.quickMapKey);
    InputHandler.AddKeyBinding(this.inputActions.openInventory, this.gs.inventoryKey);
    InputHandler.AddKeyBinding(this.inputActions.quickCast, this.gs.quickCastKey);
    InputHandler.AddKeyBinding(this.inputActions.up, this.gs.upKey);
    InputHandler.AddKeyBinding(this.inputActions.down, this.gs.downKey);
    InputHandler.AddKeyBinding(this.inputActions.left, this.gs.leftKey);
    InputHandler.AddKeyBinding(this.inputActions.right, this.gs.rightKey);
  }

  private static void AddKeyBinding(PlayerAction action, string savedBinding)
  {
    Mouse result1 = Mouse.None;
    Key result2;
    if (!Enum.TryParse<Key>(savedBinding, out result2) && !Enum.TryParse<Mouse>(savedBinding, out result1))
      return;
    if (result1 != Mouse.None)
      action.AddBinding((BindingSource) new MouseBindingSource(result1));
    else
      action.AddBinding((BindingSource) new KeyBindingSource(new Key[1]
      {
        result2
      }));
  }

  private void SetupNonMappableBindings()
  {
    this.inputActions = new HeroActions();
    this.inputActions.menuSubmit.AddDefaultBinding(Key.Return);
    this.inputActions.menuCancel.AddDefaultBinding(Key.Escape);
    this.inputActions.left.AddDefaultBinding(InputControlType.DPadLeft);
    this.inputActions.left.AddDefaultBinding(InputControlType.LeftStickLeft);
    this.inputActions.right.AddDefaultBinding(InputControlType.DPadRight);
    this.inputActions.right.AddDefaultBinding(InputControlType.LeftStickRight);
    this.inputActions.up.AddDefaultBinding(InputControlType.DPadUp);
    this.inputActions.up.AddDefaultBinding(InputControlType.LeftStickUp);
    this.inputActions.down.AddDefaultBinding(InputControlType.DPadDown);
    this.inputActions.down.AddDefaultBinding(InputControlType.LeftStickDown);
    this.inputActions.rs_up.AddDefaultBinding(InputControlType.RightStickUp);
    this.inputActions.rs_down.AddDefaultBinding(InputControlType.RightStickDown);
    this.inputActions.rs_left.AddDefaultBinding(InputControlType.RightStickLeft);
    this.inputActions.rs_right.AddDefaultBinding(InputControlType.RightStickRight);
    this.inputActions.textSpeedup.AddDefaultBinding(Key.Z);
    this.inputActions.textSpeedup.AddDefaultBinding(Key.Return);
    this.inputActions.textSpeedup.AddDefaultBinding(Key.Space);
    this.inputActions.textSpeedup.AddDefaultBinding(InputControlType.Action1);
    this.inputActions.skipCutscene.AddDefaultBinding(Key.Return);
    this.inputActions.skipCutscene.AddDefaultBinding(Key.Space);
    this.inputActions.skipCutscene.AddDefaultBinding(InputControlType.Action2);
    this.inputActions.pause.AddDefaultBinding(Key.Escape);
    this.inputActions.pause.AddDefaultBinding(InputControlType.Start);
    this.inputActions.paneRight.AddDefaultBinding(Key.RightBracket);
    this.inputActions.paneRight.AddDefaultBinding(InputControlType.RightTrigger);
    this.inputActions.paneRight.AddDefaultBinding(InputControlType.RightBumper);
    this.inputActions.paneLeft.AddDefaultBinding(Key.LeftBracket);
    this.inputActions.paneLeft.AddDefaultBinding(InputControlType.LeftTrigger);
    this.inputActions.paneLeft.AddDefaultBinding(InputControlType.LeftBumper);
    this.nonMappableControllerActions = new List<PlayerAction>();
    this.nonMappableControllerActions.Add(this.inputActions.paneLeft);
    this.nonMappableControllerActions.Add(this.inputActions.paneRight);
    this.nonMappableControllerActions.Add(this.inputActions.pause);
    this.nonMappableControllerActions.Add(this.inputActions.textSpeedup);
  }

  private void SetupMappableControllerBindingsList()
  {
    this.mappableControllerActions = new List<PlayerAction>();
    this.mappableControllerActions.Add(this.inputActions.jump);
    this.mappableControllerActions.Add(this.inputActions.attack);
    this.mappableControllerActions.Add(this.inputActions.dash);
    this.mappableControllerActions.Add(this.inputActions.cast);
    this.mappableControllerActions.Add(this.inputActions.superDash);
    this.mappableControllerActions.Add(this.inputActions.dreamNail);
    this.mappableControllerActions.Add(this.inputActions.quickMap);
    this.mappableControllerActions.Add(this.inputActions.quickCast);
    this.mappableControllerActions.Add(this.inputActions.openInventory);
    this.mappableControllerActions.Add(this.inputActions.up);
    this.mappableControllerActions.Add(this.inputActions.down);
    this.mappableControllerActions.Add(this.inputActions.left);
    this.mappableControllerActions.Add(this.inputActions.right);
  }

  public readonly struct KeyOrMouseBinding
  {
    public readonly Key Key;
    public readonly Mouse Mouse;

    public KeyOrMouseBinding(Key key)
    {
      this.Key = key;
      this.Mouse = Mouse.None;
    }

    public KeyOrMouseBinding(Mouse mouse)
    {
      this.Key = Key.None;
      this.Mouse = mouse;
    }

    public static bool IsNone(InputHandler.KeyOrMouseBinding val)
    {
      return val.Key == Key.None && val.Mouse == Mouse.None;
    }

    public override string ToString()
    {
      return this.Mouse != Mouse.None ? this.Mouse.ToString() : this.Key.ToString();
    }
  }

  public delegate void CursorVisibilityChange(bool isVisible);

  private enum TFRMode
  {
    Off,
    MatchFrameRate,
    DoubleFrameRate,
  }

  public delegate void ActiveControllerSwitch();
}
