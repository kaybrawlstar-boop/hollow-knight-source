// Decompiled with JetBrains decompiler
// Type: MappableControllerButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using Modding;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class MappableControllerButton : 
  MenuButton,
  ISubmitHandler,
  IEventSystemHandler,
  IPointerClickHandler,
  ICancelHandler
{
  private bool verboseMode;
  private GameManager gm;
  private InputHandler ih;
  private UIManager ui;
  private UIButtonSkins uibs;
  private GameSettings gs;
  private PlayerAction playerAction;
  private bool active;
  private bool isListening;
  private bool changePending;
  private InputControlType currentBinding;
  private List<DeviceBindingSource> unmappableButtons;
  [Space(6f)]
  [Header("Button Mapping")]
  public HeroActionButton actionButtonType;
  public Text buttonmapText;
  public Image buttonmapSprite;
  public Throbber listeningThrobber;
  public PlayerActionSet actionSet;

  private void Start()
  {
    if (!Application.isPlaying)
      return;
    this.active = true;
    this.SetupRefs();
  }

  private new void OnEnable()
  {
    if (!Application.isPlaying)
      return;
    if (!this.active)
      this.Start();
    this.GetBinding();
  }

  private void GetBinding()
  {
    this.SetupRefs();
    if (this.actionSet != null)
      this.currentBinding = this.playerAction.GetControllerButtonBinding();
    else
      this.orig_GetBinding();
  }

  public void ListenForNewButton()
  {
    this.buttonmapSprite.sprite = this.uibs.blankKey;
    this.buttonmapText.text = "";
    this.listeningThrobber.gameObject.SetActive(true);
    this.interactable = false;
    this.SetupBindingListenOptions();
    this.isListening = true;
    this.uibs.ListeningForButtonRebind(this);
    this.playerAction.ListenForBinding();
  }

  public void ShowCurrentBinding()
  {
    this.orig_ShowCurrentBinding();
    if (this.actionSet == null || this.currentBinding == InputControlType.None || !((UnityEngine.Object) this.buttonmapSprite.sprite == (UnityEngine.Object) null) && !((UnityEngine.Object) this.buttonmapSprite.sprite == (UnityEngine.Object) this.uibs.blankKey))
      return;
    this.buttonmapText.text = Enum.GetName(typeof (InputControlType), (object) this.currentBinding);
  }

  public void AbortRebind()
  {
    if (!this.isListening)
      return;
    this.ShowCurrentBinding();
    this.interactable = true;
    this.isListening = false;
  }

  public void StopActionListening() => this.playerAction.StopListeningForBinding();

  public bool OnBindingFound(PlayerAction action, BindingSource binding)
  {
    DeviceBindingSource deviceBindingSource = (DeviceBindingSource) binding;
    if (!this.unmappableButtons.Contains(binding as DeviceBindingSource))
      return true;
    this.uibs.FinishedListeningForButton();
    action.StopListeningForBinding();
    this.AbortRebind();
    if (this.verboseMode)
      Debug.LogFormat("Cancelled new {0} button binding (Not allowed to bind {1})", (object) action.Name, (object) deviceBindingSource.Control);
    return false;
  }

  public void OnBindingAdded(PlayerAction action, BindingSource binding)
  {
    DeviceBindingSource deviceBindingSource = (DeviceBindingSource) binding;
    if (this.verboseMode)
      Debug.Log((object) $"New binding added for {action.Name}: {deviceBindingSource.Control.ToString()}");
    this.uibs.FinishedListeningForButton();
    this.isListening = false;
    this.interactable = true;
    this.changePending = true;
    this.ih.RemapUIButtons();
  }

  public void OnBindingRejected(
    PlayerAction action,
    BindingSource binding,
    BindingSourceRejectionType rejection)
  {
    DeviceBindingSource deviceBindingSource = (DeviceBindingSource) binding;
    switch (rejection)
    {
      case BindingSourceRejectionType.DuplicateBindingOnAction:
        if (this.verboseMode)
          Debug.LogFormat("{0}->{1} is already bound to {2}, cancelling rebind", (object) deviceBindingSource.DeviceName, (object) deviceBindingSource.Control, (object) action.Name);
        this.uibs.FinishedListeningForButton();
        this.AbortRebind();
        action.StopListeningForBinding();
        this.isListening = false;
        break;
      case BindingSourceRejectionType.DuplicateBindingOnActionSet:
        if (!this.verboseMode)
          break;
        string str1 = " |";
        for (int index = 0; index < action.Bindings.Count; ++index)
          str1 = $"{str1}{action.Bindings[index].Name}|";
        string str2 = str1 + "|";
        Debug.LogErrorFormat("{0}->{1} is already bound to another button: {2}", (object) deviceBindingSource.DeviceName, (object) deviceBindingSource.Control, (object) str2);
        break;
      default:
        if (this.verboseMode)
          Debug.Log((object) $"Binding rejected for {action.Name}: {rejection.ToString()}");
        this.uibs.FinishedListeningForButton();
        this.AbortRebind();
        action.StopListeningForBinding();
        this.isListening = false;
        break;
    }
  }

  public new void OnSubmit(BaseEventData eventData)
  {
    if (this.isListening)
      return;
    this.ListenForNewButton();
  }

  public new void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  public new void OnCancel(BaseEventData eventData)
  {
    if (this.isListening)
    {
      if (this.ih.lastActiveController != BindingSourceType.KeyBindingSource)
        return;
      this.StopListeningForNewButton();
    }
    else
      base.OnCancel(eventData);
  }

  private void StopListeningForNewButton()
  {
    this.uibs.FinishedListeningForButton();
    this.StopActionListening();
    this.AbortRebind();
  }

  private void SetupUnmappableButtons()
  {
    if (this.actionSet != null)
    {
      this.unmappableButtons = new List<DeviceBindingSource>();
      this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Command));
      this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Options));
    }
    else
      this.orig_SetupUnmappableButtons();
  }

  private void SetupBindingListenOptions()
  {
    if (this.actionSet != null)
      this.actionSet.ListenOptions = new BindingListenOptions()
      {
        IncludeControllers = true,
        IncludeNonStandardControls = false,
        IncludeMouseButtons = false,
        IncludeKeys = false,
        IncludeModifiersAsFirstClassKeys = false,
        IncludeUnknownControllers = false,
        MaxAllowedBindingsPerType = 1U,
        OnBindingFound = new Func<PlayerAction, BindingSource, bool>(this.OnBindingFound),
        OnBindingAdded = new Action<PlayerAction, BindingSource>(this.OnBindingAdded),
        OnBindingRejected = new Action<PlayerAction, BindingSource, BindingSourceRejectionType>(this.OnBindingRejected),
        UnsetDuplicateBindingsOnSet = false
      };
    else
      this.orig_SetupBindingListenOptions();
  }

  private void SetupRefs()
  {
    if (this.actionSet != null)
    {
      this.gm = GameManager.instance;
      this.ui = this.gm.ui;
      this.uibs = this.ui.uiButtonSkins;
      this.ih = this.gm.inputHandler;
      this.gs = this.gm.gameSettings;
      this.HookUpAudioPlayer();
      this.SetupUnmappableButtons();
      this.uibs.AddMappableControllerButton(this);
    }
    else
      this.orig_SetupRefs();
  }

  private void orig_SetupUnmappableButtons()
  {
    this.unmappableButtons = new List<DeviceBindingSource>();
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.DPadUp));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.DPadDown));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.DPadLeft));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.DPadRight));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.LeftStickUp));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.LeftStickDown));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.LeftStickLeft));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.LeftStickRight));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.RightStickUp));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.RightStickDown));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.RightStickLeft));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.RightStickRight));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.LeftStickButton));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.RightStickButton));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Start));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Select));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Command));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Back));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Menu));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Options));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.TouchPadButton));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Options));
    this.unmappableButtons.Add(new DeviceBindingSource(InputControlType.Share));
  }

  public void InitCustomActions(PlayerActionSet actionSet, PlayerAction playerAction)
  {
    this.actionSet = actionSet;
    this.playerAction = playerAction;
  }

  private new void OnDestroy()
  {
    if ((UnityEngine.Object) this.uibs != (UnityEngine.Object) null)
      this.uibs.RemoveMappableControllerButton(this);
    base.OnDestroy();
  }

  public void GetBindingPublic() => this.GetBinding();

  private void orig_GetBinding()
  {
    this.currentBinding = this.ih.GetButtonBindingForAction(this.playerAction);
  }

  private void orig_SetupBindingListenOptions()
  {
    this.ih.inputActions.ListenOptions = new BindingListenOptions()
    {
      IncludeControllers = true,
      IncludeNonStandardControls = false,
      IncludeMouseButtons = false,
      IncludeKeys = false,
      IncludeModifiersAsFirstClassKeys = false,
      IncludeUnknownControllers = false,
      MaxAllowedBindingsPerType = 1U,
      OnBindingFound = new Func<PlayerAction, BindingSource, bool>(this.OnBindingFound),
      OnBindingAdded = new Action<PlayerAction, BindingSource>(this.OnBindingAdded),
      OnBindingRejected = new Action<PlayerAction, BindingSource, BindingSourceRejectionType>(this.OnBindingRejected),
      UnsetDuplicateBindingsOnSet = true
    };
  }

  public void orig_ShowCurrentBinding()
  {
    if (!this.active)
      this.Start();
    this.GetBinding();
    if (this.currentBinding == InputControlType.None)
    {
      this.buttonmapSprite.sprite = this.uibs.blankKey;
      this.buttonmapText.text = Language.Language.Get("CTRL_UNMAPPED", "MainMenu");
      this.listeningThrobber.gameObject.SetActive(false);
    }
    else
    {
      this.buttonmapSprite.sprite = this.uibs.GetControllerButtonSkinFor(this.playerAction).sprite;
      this.buttonmapText.text = "";
      this.listeningThrobber.gameObject.SetActive(false);
      if ((UnityEngine.Object) this.buttonmapSprite.sprite == (UnityEngine.Object) null)
      {
        Debug.LogError((object) ("Could not find a suitable skin for the new button map: " + this.currentBinding.ToString()));
        this.buttonmapSprite.sprite = this.uibs.blankKey;
      }
    }
    this.interactable = true;
  }

  private void orig_SetupRefs()
  {
    this.gm = GameManager.instance;
    this.ui = this.gm.ui;
    this.uibs = this.ui.uiButtonSkins;
    this.ih = this.gm.inputHandler;
    this.gs = this.gm.gameSettings;
    this.playerAction = this.ih.ActionButtonToPlayerAction(this.actionButtonType);
    this.HookUpAudioPlayer();
    this.SetupUnmappableButtons();
  }
}
