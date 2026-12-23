// Decompiled with JetBrains decompiler
// Type: MappableKey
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
public class MappableKey : 
  MenuButton,
  ISubmitHandler,
  IEventSystemHandler,
  IPointerClickHandler,
  ICancelHandler
{
  private GameManager gm;
  private InputHandler ih;
  private UIManager ui;
  private UIButtonSkins uibs;
  private GameSettings gs;
  private PlayerAction playerAction;
  private bool active;
  private bool isListening;
  private bool changePending;
  private int oldFontSize;
  private TextAnchor oldAlignment;
  private Sprite oldSprite;
  private string oldText;
  private InputHandler.KeyOrMouseBinding currentBinding;
  private List<KeyBindingSource> unmappableKeys;
  private float sqrX = 32f;
  private float sqrWidth = 65f;
  private bool sqrBestFit = true;
  private int sqrFontSize = 46;
  private int sqrMinFont = 20;
  private int sqrMaxFont = 46;
  private HorizontalWrapMode sqrHOverflow;
  private TextAnchor sqrAlignment = TextAnchor.MiddleCenter;
  private float wideX;
  private float wideWidth = 137f;
  private bool wideBestFit;
  private int wideFontSize = 34;
  private HorizontalWrapMode wideHOverflow;
  private TextAnchor wideAlignment = TextAnchor.MiddleCenter;
  private float blankX;
  private float blankWidth = 162f;
  private bool blankBestFit;
  private int blankFontSize = 46;
  private HorizontalWrapMode blankOverflow = HorizontalWrapMode.Overflow;
  private TextAnchor blankAlignment = TextAnchor.MiddleRight;
  [Space(6f)]
  [Header("Button Mapping")]
  public HeroActionButton actionButtonType;
  public Text keymapText;
  public Image keymapSprite;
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

  public void GetBinding()
  {
    this.SetupRefs();
    if (this.actionSet != null)
      this.currentBinding = this.playerAction.GetKeyOrMouseBinding();
    else
      this.orig_GetBinding();
  }

  public void ListenForNewButton()
  {
    this.playerAction.ClearBindings();
    this.oldFontSize = this.keymapText.fontSize;
    this.oldAlignment = this.keymapText.alignment;
    this.oldSprite = this.keymapSprite.sprite;
    this.oldText = this.keymapText.text;
    this.keymapSprite.sprite = this.uibs.blankKey;
    this.keymapText.text = Language.Language.Get("KEYBOARD_PRESSKEY", "MainMenu");
    this.keymapText.fontSize = this.blankFontSize;
    this.keymapText.alignment = this.blankAlignment;
    this.keymapText.horizontalOverflow = this.blankOverflow;
    this.interactable = false;
    this.SetupBindingListenOptions();
    this.isListening = true;
    this.uibs.ListeningForKeyRebind(this);
    this.playerAction.ListenForBinding();
  }

  public void ShowCurrentBinding()
  {
    if (!this.active)
      this.Start();
    if (InputHandler.KeyOrMouseBinding.IsNone(this.currentBinding))
    {
      this.keymapSprite.sprite = this.uibs.blankKey;
      this.keymapText.text = Language.Language.Get("KEYBOARD_UNMAPPED", "MainMenu");
      this.keymapText.fontSize = this.blankFontSize;
      this.keymapText.alignment = this.blankAlignment;
      this.keymapText.resizeTextForBestFit = this.blankBestFit;
      this.keymapText.horizontalOverflow = this.blankOverflow;
      this.keymapText.GetComponent<FixVerticalAlign>().AlignText();
    }
    else
    {
      ButtonSkin keyboardSkinFor = this.uibs.GetKeyboardSkinFor(this.playerAction);
      this.keymapSprite.sprite = keyboardSkinFor.sprite;
      this.keymapText.text = keyboardSkinFor.symbol;
      if (keyboardSkinFor.skinType == ButtonSkinType.SQUARE)
      {
        this.keymapText.fontSize = this.sqrFontSize;
        this.keymapText.alignment = this.sqrAlignment;
        this.keymapText.rectTransform.anchoredPosition = new Vector2(this.sqrX, this.keymapText.rectTransform.anchoredPosition.y);
        this.keymapText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this.sqrWidth);
        this.keymapText.resizeTextForBestFit = this.sqrBestFit;
        this.keymapText.resizeTextMinSize = this.sqrMinFont;
        this.keymapText.resizeTextMaxSize = this.sqrMaxFont;
        this.keymapText.horizontalOverflow = this.sqrHOverflow;
      }
      else if (keyboardSkinFor.skinType == ButtonSkinType.WIDE)
      {
        this.keymapText.fontSize = this.wideFontSize;
        this.keymapText.alignment = this.wideAlignment;
        this.keymapText.rectTransform.anchoredPosition = new Vector2(this.wideX, this.keymapText.rectTransform.anchoredPosition.y);
        this.keymapText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this.wideWidth);
        this.keymapText.resizeTextForBestFit = this.wideBestFit;
        this.keymapText.horizontalOverflow = this.wideHOverflow;
      }
      else
        this.keymapText.alignment = this.uibs.labelAlignment;
      if ((UnityEngine.Object) this.keymapSprite.sprite == (UnityEngine.Object) null)
      {
        Debug.LogError((object) ("Could not find a suitable skin for the new button map: " + this.currentBinding.ToString()));
        this.keymapSprite.sprite = this.uibs.blankKey;
      }
      this.keymapText.GetComponent<FixVerticalAlign>().AlignTextKeymap();
    }
    this.interactable = true;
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
    if (!this.unmappableKeys.Contains(binding as KeyBindingSource))
      return true;
    this.uibs.FinishedListeningForKey();
    action.StopListeningForBinding();
    this.AbortRebind();
    Debug.LogFormat("Cancelled new {0} button binding", (object) action.Name);
    return false;
  }

  public void OnBindingAdded(PlayerAction action, BindingSource binding)
  {
    Debug.Log((object) $"New binding added for {action.Name}: {binding.Name}");
    this.isListening = false;
    this.interactable = true;
    this.changePending = true;
    this.uibs.FinishedListeningForKey();
  }

  public void OnBindingRejected(
    PlayerAction action,
    BindingSource binding,
    BindingSourceRejectionType rejection)
  {
    if (rejection == BindingSourceRejectionType.DuplicateBindingOnAction)
    {
      Debug.LogFormat("{0} is already bound to {1}, cancelling rebind", (object) binding.Name, (object) action.Name);
      this.uibs.FinishedListeningForKey();
      this.AbortRebind();
      action.StopListeningForBinding();
      this.isListening = false;
    }
    else if (rejection == BindingSourceRejectionType.DuplicateBindingOnActionSet)
    {
      Debug.LogErrorFormat("{0} is already bound to another key.", (object) binding.Name);
    }
    else
    {
      Debug.Log((object) $"Binding rejected for {action.Name}: {rejection.ToString()}");
      this.uibs.FinishedListeningForKey();
      this.AbortRebind();
      action.StopListeningForBinding();
      this.isListening = false;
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
      this.StopListeningForNewKey();
    else
      base.OnCancel(eventData);
  }

  private void StopListeningForNewKey()
  {
    this.uibs.FinishedListeningForKey();
    this.StopActionListening();
    this.AbortRebind();
  }

  private void SetupUnmappableKeys()
  {
    this.unmappableKeys = new List<KeyBindingSource>();
    this.unmappableKeys.Add(new KeyBindingSource(new Key[1]
    {
      Key.Escape
    }));
    this.unmappableKeys.Add(new KeyBindingSource(new Key[1]
    {
      Key.Return
    }));
    this.unmappableKeys.Add(new KeyBindingSource(new Key[1]
    {
      Key.Numlock
    }));
    this.unmappableKeys.Add(new KeyBindingSource(new Key[1]
    {
      Key.LeftCommand
    }));
    this.unmappableKeys.Add(new KeyBindingSource(new Key[1]
    {
      Key.RightCommand
    }));
  }

  private void SetupBindingListenOptions()
  {
    if (this.actionSet != null)
      this.actionSet.ListenOptions = new BindingListenOptions()
      {
        IncludeControllers = false,
        IncludeNonStandardControls = false,
        IncludeMouseButtons = true,
        IncludeKeys = true,
        IncludeModifiersAsFirstClassKeys = true,
        IncludeUnknownControllers = false,
        MaxAllowedBindingsPerType = 1U,
        OnBindingFound = new Func<PlayerAction, BindingSource, bool>(this.OnBindingFound),
        OnBindingAdded = new Action<PlayerAction, BindingSource>(this.OnBindingAdded),
        OnBindingRejected = new Action<PlayerAction, BindingSource, BindingSourceRejectionType>(this.OnBindingRejected),
        UnsetDuplicateBindingsOnSet = true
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
      this.SetupUnmappableKeys();
      this.uibs.AddMappableKey(this);
    }
    else
      this.orig_SetupRefs();
  }

  public void InitCustomActions(PlayerActionSet actionSet, PlayerAction playerAction)
  {
    this.actionSet = actionSet;
    this.playerAction = playerAction;
  }

  private new void OnDestroy()
  {
    if ((UnityEngine.Object) this.uibs != (UnityEngine.Object) null)
      this.uibs.RemoveMappableKey(this);
    base.OnDestroy();
  }

  public void orig_GetBinding()
  {
    this.currentBinding = this.ih.GetKeyBindingForAction(this.playerAction);
  }

  private void orig_SetupBindingListenOptions()
  {
    this.ih.inputActions.ListenOptions = new BindingListenOptions()
    {
      IncludeControllers = false,
      IncludeNonStandardControls = false,
      IncludeMouseButtons = true,
      IncludeKeys = true,
      IncludeModifiersAsFirstClassKeys = true,
      IncludeUnknownControllers = false,
      MaxAllowedBindingsPerType = 1U,
      OnBindingFound = new Func<PlayerAction, BindingSource, bool>(this.OnBindingFound),
      OnBindingAdded = new Action<PlayerAction, BindingSource>(this.OnBindingAdded),
      OnBindingRejected = new Action<PlayerAction, BindingSource, BindingSourceRejectionType>(this.OnBindingRejected),
      UnsetDuplicateBindingsOnSet = true
    };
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
    this.SetupUnmappableKeys();
  }
}
