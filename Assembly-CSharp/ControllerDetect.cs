// Decompiled with JetBrains decompiler
// Type: ControllerDetect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Image))]
public class ControllerDetect : MonoBehaviour
{
  private bool verboseMode;
  private GameManager gm;
  private UIManager ui;
  private InputHandler ih;
  private Image controllerImage;
  [Header("Controller Menu Items")]
  public CanvasGroup controllerPrompt;
  public CanvasGroup remapDialog;
  public CanvasGroup menuControls;
  public CanvasGroup remapControls;
  [Header("Controller Menu Preselect")]
  public Selectable controllerMenuPreselect;
  public Selectable remapMenuPreselect;
  [Header("Remap Menu Controls")]
  public MenuSelectable remapApplyButton;
  public MenuSelectable defaultsButton;
  [Header("Controller Menu Controls")]
  public MenuButton applyButton;
  public MenuButton remapButton;
  [SerializeField]
  public ControllerImage[] controllerImages;
  private float profileYPos;

  private void Awake()
  {
    this.gm = GameManager.instance;
    this.ih = this.gm.inputHandler;
    this.ui = UIManager.instance;
    this.controllerImage = this.GetComponent<Image>();
    this.profileYPos = this.GetComponent<RectTransform>().anchoredPosition.y;
  }

  private void OnEnable()
  {
    this.LookForActiveController();
    Debug.LogFormat("Subscribing to controller detection.");
    InputManager.OnActiveDeviceChanged += new Action<InputDevice>(this.ControllerActivated);
    InputManager.OnDeviceAttached += new Action<InputDevice>(this.ControllerAttached);
    InputManager.OnDeviceDetached += new Action<InputDevice>(this.ControllerDetached);
  }

  private void OnDisable()
  {
    Debug.LogFormat("Unsubscribing from controller detection.");
    InputManager.OnActiveDeviceChanged -= new Action<InputDevice>(this.ControllerActivated);
    InputManager.OnDeviceAttached -= new Action<InputDevice>(this.ControllerAttached);
    InputManager.OnDeviceDetached -= new Action<InputDevice>(this.ControllerDetached);
  }

  private void ControllerActivated(InputDevice inputDevice)
  {
    Debug.LogFormat("CD - Controller Activated: {0} : {1}", (object) this.ih.gamepadState, (object) this.ih.activeGamepadType);
    this.LookForActiveController();
  }

  private void ControllerAttached(InputDevice inputDevice)
  {
    Debug.LogFormat("CD - Controller Attached: {0} : {1}", (object) this.ih.gamepadState, (object) this.ih.activeGamepadType);
    this.LookForActiveController();
  }

  private void ControllerDetached(InputDevice inputDevice)
  {
    Debug.LogFormat("CD - Controller Detached: {0} : {1}", (object) this.ih.gamepadState, (object) this.ih.activeGamepadType);
    this.LookForActiveController();
    if (!((UnityEngine.Object) EventSystem.current != (UnityEngine.Object) this.applyButton))
      return;
    this.applyButton.Select();
  }

  private void ShowController(GamepadType gamepadType)
  {
    GamepadType gamepadType1 = gamepadType != GamepadType.PS3_WIN ? gamepadType : GamepadType.PS4;
    for (int index = 0; index < this.controllerImages.Length; ++index)
    {
      if (this.controllerImages[index].gamepadType == gamepadType1)
      {
        this.controllerImage.sprite = this.controllerImages[index].sprite;
        if ((UnityEngine.Object) this.controllerImages[index].buttonPositions != (UnityEngine.Object) null)
          this.controllerImages[index].buttonPositions.gameObject.SetActive(true);
        this.transform.localScale = new Vector3(this.controllerImages[index].displayScale, this.controllerImages[index].displayScale, 1f);
        RectTransform component = this.GetComponent<RectTransform>();
        component.anchoredPosition = component.anchoredPosition with
        {
          y = this.profileYPos + this.controllerImages[index].offsetY
        };
      }
      else if ((UnityEngine.Object) this.controllerImages[index].buttonPositions != (UnityEngine.Object) null)
        this.controllerImages[index].buttonPositions.gameObject.SetActive(false);
    }
  }

  private void HideButtonLabels()
  {
    for (int index = 0; index < this.controllerImages.Length; ++index)
    {
      if ((UnityEngine.Object) this.controllerImages[index].buttonPositions != (UnityEngine.Object) null)
        this.controllerImages[index].buttonPositions.gameObject.SetActive(false);
    }
  }

  private void LookForActiveController()
  {
    if (this.ih.gamepadState == GamepadState.DETACHED)
    {
      this.HideButtonLabels();
      this.controllerImage.sprite = this.controllerImages[0].sprite;
      this.ui.ShowCanvasGroup(this.controllerPrompt);
      this.remapButton.gameObject.SetActive(false);
    }
    else
    {
      if (this.ih.activeGamepadType == GamepadType.NONE)
        return;
      this.ui.HideCanvasGroup(this.controllerPrompt);
      this.remapButton.gameObject.SetActive(true);
      this.ShowController(this.ih.activeGamepadType);
    }
  }
}
