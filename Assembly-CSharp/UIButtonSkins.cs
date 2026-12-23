// Decompiled with JetBrains decompiler
// Type: UIButtonSkins
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using Modding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class UIButtonSkins : MonoBehaviour
{
  [Header("Empty Button")]
  public Sprite blankKey;
  [Header("Keyboard Button Skins")]
  public Sprite squareKey;
  public Sprite rectangleKey;
  public Sprite upArrowKey;
  public Sprite downArrowKey;
  public Sprite leftArrowKey;
  public Sprite rightArrowKey;
  [Space]
  public Sprite leftMouseButton;
  public Sprite rightMouseButton;
  public Sprite middleMouseButton;
  [Header("Default Font Settings")]
  public int labelFontSize;
  public TextAnchor labelAlignment;
  [Space(10f)]
  public int buttonFontSize;
  public TextAnchor buttonAlignment;
  [Space(10f)]
  public int wideButtonFontSize;
  public TextAnchor wideButtonAlignment;
  [Header("Universal Controller Buttons")]
  public Sprite a;
  public Sprite b;
  public Sprite x;
  public Sprite y;
  public Sprite lb;
  public Sprite lt;
  public Sprite rb;
  public Sprite rt;
  public Sprite start;
  public Sprite select;
  public Sprite dpadLeft;
  public Sprite dpadRight;
  public Sprite dpadUp;
  public Sprite dpadDown;
  [Header("XBone Controller Buttons")]
  public Sprite view;
  public Sprite menu;
  [Header("PS4 Controller Buttons")]
  public Sprite options;
  public Sprite share;
  public Sprite touchpadButton;
  public Sprite ps4x;
  public Sprite ps4square;
  public Sprite ps4triangle;
  public Sprite ps4circle;
  public Sprite ps4lb;
  public Sprite ps4lt;
  public Sprite ps4rb;
  public Sprite ps4rt;
  [Header("Switch HID Buttons")]
  [SerializeField]
  private Sprite switchHidB;
  [SerializeField]
  private Sprite switchHidA;
  [SerializeField]
  private Sprite switchHidY;
  [SerializeField]
  private Sprite switchHidX;
  [SerializeField]
  private Sprite switchHidLeftBumper;
  [SerializeField]
  private Sprite switchHidLeftTrigger;
  [SerializeField]
  private Sprite switchHidRightBumper;
  [SerializeField]
  private Sprite switchHidRightTrigger;
  [SerializeField]
  private Sprite switchHidMinus;
  [SerializeField]
  private Sprite switchHidPlus;
  [SerializeField]
  private Sprite switchHidDPadUp;
  [SerializeField]
  private Sprite switchHidDPadDown;
  [SerializeField]
  private Sprite switchHidDPadLeft;
  [SerializeField]
  private Sprite switchHidDPadRight;
  private bool active;
  private GameManager gm;
  private InputHandler ih;
  [Header("Keyboard Menu")]
  public RectTransform mappableKeyboardButtons;
  [Header("Controller Menu")]
  public RectTransform mappableControllerButtons;
  private HashSet<MappableKey> customKeys;
  private HashSet<MappableControllerButton> customButtons;

  public MappableKey listeningKey { get; private set; }

  public MappableControllerButton listeningButton { get; private set; }

  private void Start() => this.SetupRefs();

  private void OnEnable()
  {
    if (this.active)
      return;
    this.SetupRefs();
  }

  public ButtonSkin GetButtonSkinFor(PlayerAction action)
  {
    ButtonSkin buttonSkinFor;
    switch (this.ih.lastActiveController)
    {
      case BindingSourceType.None:
      case BindingSourceType.KeyBindingSource:
      case BindingSourceType.MouseBindingSource:
        buttonSkinFor = this.GetKeyboardSkinFor(action);
        break;
      case BindingSourceType.DeviceBindingSource:
        buttonSkinFor = this.GetControllerButtonSkinFor(action);
        break;
      default:
        buttonSkinFor = (ButtonSkin) null;
        break;
    }
    return buttonSkinFor;
  }

  public ButtonSkin GetKeyboardSkinFor(PlayerAction action)
  {
    return this.GetButtonSkinFor(action.GetKeyOrMouseBinding().ToString());
  }

  public ButtonSkin GetControllerButtonSkinFor(PlayerAction action)
  {
    return this.GetButtonSkinFor(action.GetControllerButtonBinding());
  }

  public ButtonSkin GetButtonSkinFor(HeroActionButton actionButton)
  {
    if (!((Object) this.ih == (Object) null))
      return this.GetButtonSkinFor(this.ih.ActionButtonToPlayerAction(actionButton));
    Debug.LogWarning((object) "Attempting to get button skins before the Input Handler is ready.", (Object) this);
    return this.GetButtonSkinFor(Key.None.ToString());
  }

  public IEnumerator ShowCurrentKeyboardMappings()
  {
    if (this.customKeys != null)
    {
      foreach (MappableKey customKey in this.customKeys)
      {
        if (!((Object) customKey == (Object) null))
        {
          customKey.GetBinding();
          customKey.ShowCurrentBinding();
          yield return (object) null;
        }
      }
    }
    IEnumerator enumerator = this.orig_ShowCurrentKeyboardMappings();
    while (enumerator.MoveNext())
      yield return enumerator.Current;
  }

  public IEnumerator ShowCurrentButtonMappings()
  {
    if (this.customButtons != null)
    {
      foreach (MappableControllerButton customButton in this.customButtons)
      {
        if (!((Object) customButton == (Object) null))
        {
          customButton.ShowCurrentBinding();
          yield return (object) null;
        }
      }
    }
    IEnumerator enumerator = this.orig_ShowCurrentButtonMappings();
    while (enumerator.MoveNext())
      yield return enumerator.Current;
  }

  public void RefreshKeyMappings()
  {
    if (this.customKeys != null)
    {
      foreach (MappableKey customKey in this.customKeys)
      {
        if (!((Object) customKey == (Object) null))
        {
          customKey.GetBinding();
          customKey.ShowCurrentBinding();
        }
      }
    }
    this.orig_RefreshKeyMappings();
  }

  public void RefreshButtonMappings()
  {
    if (this.customButtons != null)
    {
      foreach (MappableControllerButton customButton in this.customButtons)
      {
        if (!((Object) customButton == (Object) null))
          customButton.ShowCurrentBinding();
      }
    }
    this.orig_RefreshButtonMappings();
  }

  public void ListeningForKeyRebind(MappableKey mappableKey)
  {
    if ((Object) this.listeningKey == (Object) null)
    {
      this.listeningKey = mappableKey;
    }
    else
    {
      this.listeningKey.AbortRebind();
      this.listeningKey = mappableKey;
    }
  }

  public void ListeningForButtonRebind(MappableControllerButton mappableButton)
  {
    if ((Object) this.listeningButton != (Object) null)
      this.listeningButton.AbortRebind();
    this.listeningButton = mappableButton;
  }

  public void FinishedListeningForKey()
  {
    this.listeningKey = (MappableKey) null;
    this.RefreshKeyMappings();
  }

  public void FinishedListeningForButton()
  {
    this.listeningButton = (MappableControllerButton) null;
    this.StartCoroutine((IEnumerator) this.ShowCurrentButtonMappings());
  }

  private ButtonSkin GetButtonSkinFor(InputControlType inputControlType)
  {
    if ((Object) this.ih == (Object) null)
      this.ih = InputHandler.Instance;
    return this.orig_GetButtonSkinFor(inputControlType);
  }

  private ButtonSkin GetButtonSkinFor(string buttonName)
  {
    ButtonSkin buttonSkinFor = new ButtonSkin(this.blankKey, buttonName, ButtonSkinType.BLANK);
    if (buttonName.Length == 1)
    {
      if (char.IsLetter(buttonName[0]))
      {
        buttonSkinFor.sprite = this.squareKey;
        buttonSkinFor.symbol = buttonName;
        buttonSkinFor.skinType = ButtonSkinType.SQUARE;
      }
    }
    else
    {
      switch (buttonName)
      {
        case "Backquote":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "~";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Backslash":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "\\";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Backspace":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "Comma":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = ",";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Delete":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "Del";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "DownArrow":
          buttonSkinFor.sprite = this.downArrowKey;
          buttonSkinFor.symbol = "";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "End":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "End";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Equals":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "=";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Escape":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "Esc";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F1":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F10":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F11":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F12":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F2":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F3":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F4":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F5":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F6":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F7":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F8":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "F9":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Home":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "Home";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Insert":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "Ins";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key0":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "0";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key1":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "1";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key2":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "2";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key3":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "3";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key4":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "4";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key5":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "5";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key6":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "6";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key7":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "7";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key8":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "8";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Key9":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "9";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Left Bracket":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "[";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "LeftAlt":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.symbol = "L Alt";
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "LeftArrow":
          buttonSkinFor.sprite = this.leftArrowKey;
          buttonSkinFor.symbol = "";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "LeftBracket":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "[";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "LeftButton":
          buttonSkinFor.sprite = this.leftMouseButton;
          buttonSkinFor.symbol = "";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "LeftControl":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.symbol = "L Ctrl";
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "LeftShift":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.symbol = "L Shift";
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "MiddleButton":
          buttonSkinFor.sprite = this.middleMouseButton;
          buttonSkinFor.symbol = "";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Minus":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "-";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad0":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "0";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad1":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "1";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad2":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "2";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad3":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "3";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad4":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "4";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad5":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "5";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad6":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "6";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad7":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "7";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad8":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "8";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Pad9":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "9";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "PadDivide":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "/";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "PadEnter":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "Ent";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "PadMinus":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "-";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "PadMultiply":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "*";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "PadPeriod":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = ".";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "PadPlus":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "+";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "PageDown":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "PgDn";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "PageUp":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "PgUp";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Period":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = ".";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Quote":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "'";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Return":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.symbol = "Enter";
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "Right Bracket":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "]";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "RightAlt":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.symbol = "R Alt";
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "RightArrow":
          buttonSkinFor.sprite = this.rightArrowKey;
          buttonSkinFor.symbol = "";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "RightBracket":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "]";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "RightButton":
          buttonSkinFor.sprite = this.rightMouseButton;
          buttonSkinFor.symbol = "";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "RightControl":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.symbol = "R Ctrl";
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "RightShift":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.symbol = "R Shift";
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "Semicolon":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = ";";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Slash":
          buttonSkinFor.sprite = this.squareKey;
          buttonSkinFor.symbol = "/";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        case "Space":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "Tab":
          buttonSkinFor.sprite = this.rectangleKey;
          buttonSkinFor.skinType = ButtonSkinType.WIDE;
          break;
        case "UpArrow":
          buttonSkinFor.sprite = this.upArrowKey;
          buttonSkinFor.symbol = "";
          buttonSkinFor.skinType = ButtonSkinType.SQUARE;
          break;
        default:
          buttonSkinFor.skinType = ButtonSkinType.BLANK;
          buttonSkinFor.symbol = buttonName;
          break;
      }
    }
    return buttonSkinFor;
  }

  private void SetupRefs()
  {
    this.customKeys = new HashSet<MappableKey>();
    this.customButtons = new HashSet<MappableControllerButton>();
    this.orig_SetupRefs();
  }

  public void AddMappableKey(MappableKey b) => this.customKeys.Add(b);

  public void RemoveMappableKey(MappableKey b) => this.customKeys.Remove(b);

  public void AddMappableControllerButton(MappableControllerButton b) => this.customButtons.Add(b);

  public void RemoveMappableControllerButton(MappableControllerButton b)
  {
    this.customButtons.Remove(b);
  }

  public void orig_RefreshKeyMappings()
  {
    foreach (MappableKey componentsInChild in this.mappableKeyboardButtons.GetComponentsInChildren<MappableKey>())
    {
      componentsInChild.GetBinding();
      componentsInChild.ShowCurrentBinding();
    }
  }

  public IEnumerator orig_ShowCurrentKeyboardMappings()
  {
    MappableKey[] mappableKeyArray = this.mappableKeyboardButtons.GetComponentsInChildren<MappableKey>();
    for (int index = 0; index < mappableKeyArray.Length; ++index)
    {
      MappableKey mappableKey = mappableKeyArray[index];
      mappableKey.GetBinding();
      mappableKey.ShowCurrentBinding();
      yield return (object) null;
    }
    mappableKeyArray = (MappableKey[]) null;
    yield return (object) null;
  }

  public void orig_RefreshButtonMappings()
  {
    foreach (MappableControllerButton componentsInChild in this.mappableControllerButtons.GetComponentsInChildren<MappableControllerButton>())
      componentsInChild.ShowCurrentBinding();
  }

  public IEnumerator orig_ShowCurrentButtonMappings()
  {
    foreach (MappableControllerButton componentsInChild in this.mappableControllerButtons.GetComponentsInChildren<MappableControllerButton>())
    {
      componentsInChild.ShowCurrentBinding();
      yield return (object) null;
    }
    yield return (object) null;
  }

  private ButtonSkin orig_GetButtonSkinFor(InputControlType inputControlType)
  {
    ButtonSkin buttonSkinFor = new ButtonSkin(this.blankKey, "", ButtonSkinType.CONTROLLER);
    if (this.ih.activeGamepadType == GamepadType.PS4)
    {
      switch (inputControlType)
      {
        case InputControlType.DPadUp:
          buttonSkinFor.sprite = this.dpadUp;
          break;
        case InputControlType.DPadDown:
          buttonSkinFor.sprite = this.dpadDown;
          break;
        case InputControlType.DPadLeft:
          buttonSkinFor.sprite = this.dpadLeft;
          break;
        case InputControlType.DPadRight:
          buttonSkinFor.sprite = this.dpadRight;
          break;
        case InputControlType.LeftTrigger:
          buttonSkinFor.sprite = this.ps4lt;
          break;
        case InputControlType.RightTrigger:
          buttonSkinFor.sprite = this.ps4rt;
          break;
        case InputControlType.LeftBumper:
          buttonSkinFor.sprite = this.ps4lb;
          break;
        case InputControlType.RightBumper:
          buttonSkinFor.sprite = this.ps4rb;
          break;
        case InputControlType.Action1:
          buttonSkinFor.sprite = this.ps4x;
          break;
        case InputControlType.Action2:
          buttonSkinFor.sprite = this.ps4circle;
          break;
        case InputControlType.Action3:
          buttonSkinFor.sprite = this.ps4square;
          break;
        case InputControlType.Action4:
          buttonSkinFor.sprite = this.ps4triangle;
          break;
        case InputControlType.Start:
          buttonSkinFor.sprite = this.start;
          break;
        case InputControlType.Select:
          buttonSkinFor.sprite = this.select;
          break;
        case InputControlType.Options:
          buttonSkinFor.sprite = this.options;
          break;
        case InputControlType.Share:
          buttonSkinFor.sprite = this.share;
          break;
        case InputControlType.TouchPadButton:
          buttonSkinFor.sprite = this.touchpadButton;
          break;
      }
    }
    else if (this.ih.activeGamepadType == GamepadType.SWITCH_JOYCON_DUAL || this.ih.activeGamepadType == GamepadType.SWITCH_PRO_CONTROLLER)
    {
      switch (inputControlType)
      {
        case InputControlType.DPadUp:
          buttonSkinFor.sprite = this.switchHidDPadUp;
          break;
        case InputControlType.DPadDown:
          buttonSkinFor.sprite = this.switchHidDPadDown;
          break;
        case InputControlType.DPadLeft:
          buttonSkinFor.sprite = this.switchHidDPadLeft;
          break;
        case InputControlType.DPadRight:
          buttonSkinFor.sprite = this.switchHidDPadRight;
          break;
        case InputControlType.LeftTrigger:
          buttonSkinFor.sprite = this.switchHidLeftTrigger;
          break;
        case InputControlType.RightTrigger:
          buttonSkinFor.sprite = this.switchHidRightTrigger;
          break;
        case InputControlType.LeftBumper:
          buttonSkinFor.sprite = this.switchHidLeftBumper;
          break;
        case InputControlType.RightBumper:
          buttonSkinFor.sprite = this.switchHidRightBumper;
          break;
        case InputControlType.Action1:
          buttonSkinFor.sprite = this.switchHidB;
          break;
        case InputControlType.Action2:
          buttonSkinFor.sprite = this.switchHidA;
          break;
        case InputControlType.Action3:
          buttonSkinFor.sprite = this.switchHidY;
          break;
        case InputControlType.Action4:
          buttonSkinFor.sprite = this.switchHidX;
          break;
        case InputControlType.Start:
          buttonSkinFor.sprite = this.switchHidPlus;
          break;
        case InputControlType.Select:
          buttonSkinFor.sprite = this.switchHidMinus;
          break;
      }
    }
    else
    {
      switch (inputControlType)
      {
        case InputControlType.DPadUp:
          buttonSkinFor.sprite = this.dpadUp;
          break;
        case InputControlType.DPadDown:
          buttonSkinFor.sprite = this.dpadDown;
          break;
        case InputControlType.DPadLeft:
          buttonSkinFor.sprite = this.dpadLeft;
          break;
        case InputControlType.DPadRight:
          buttonSkinFor.sprite = this.dpadRight;
          break;
        case InputControlType.LeftTrigger:
          buttonSkinFor.sprite = this.lt;
          break;
        case InputControlType.RightTrigger:
          buttonSkinFor.sprite = this.rt;
          break;
        case InputControlType.LeftBumper:
          buttonSkinFor.sprite = this.lb;
          break;
        case InputControlType.RightBumper:
          buttonSkinFor.sprite = this.rb;
          break;
        case InputControlType.Action1:
          buttonSkinFor.sprite = this.a;
          break;
        case InputControlType.Action2:
          buttonSkinFor.sprite = this.b;
          break;
        case InputControlType.Action3:
          buttonSkinFor.sprite = this.x;
          break;
        case InputControlType.Action4:
          buttonSkinFor.sprite = this.y;
          break;
        case InputControlType.Back:
          buttonSkinFor.sprite = this.select;
          break;
        case InputControlType.Start:
          buttonSkinFor.sprite = this.start;
          break;
        case InputControlType.Select:
          buttonSkinFor.sprite = this.select;
          break;
        case InputControlType.Menu:
          buttonSkinFor.sprite = this.menu;
          break;
        case InputControlType.View:
          buttonSkinFor.sprite = this.view;
          break;
      }
    }
    return buttonSkinFor;
  }

  private void orig_SetupRefs()
  {
    this.ih = GameManager.instance.inputHandler;
    this.active = true;
  }
}
