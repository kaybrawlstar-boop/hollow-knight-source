// Decompiled with JetBrains decompiler
// Type: ControllerButtonLabel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Text))]
public class ControllerButtonLabel : MonoBehaviour
{
  [Header("Button Text")]
  private Text buttonText;
  [Header("Button Label")]
  public string overrideLabelKey;
  [Header("Button Mapping")]
  public InputControlType controllerButton;
  private InputHandler ih;
  private UIManager ui;

  private void Awake()
  {
    this.ih = GameManager.instance.inputHandler;
    this.ui = UIManager.instance;
    this.buttonText = this.GetComponent<Text>();
  }

  private void OnEnable()
  {
    if (!string.IsNullOrEmpty(this.overrideLabelKey))
      this.buttonText.text = Language.Language.Get(this.overrideLabelKey, "MainMenu");
    else
      this.ShowCurrentBinding();
  }

  private void ShowCurrentBinding()
  {
    this.buttonText.text = "+";
    if (this.controllerButton != InputControlType.None)
    {
      PlayerAction controllerButton1 = this.ih.GetActionForMappableControllerButton(this.controllerButton);
      if (controllerButton1 != null)
      {
        this.buttonText.text = Language.Language.Get(this.ih.ActionButtonLocalizedKey(controllerButton1), "MainMenu");
      }
      else
      {
        PlayerAction controllerButton2 = this.ih.GetActionForDefaultControllerButton(this.controllerButton);
        if (controllerButton2 != null)
          this.buttonText.text = Language.Language.Get(this.ih.ActionButtonLocalizedKey(controllerButton2), "MainMenu");
        else
          this.buttonText.text = Language.Language.Get("CTRL_UNMAPPED", "MainMenu");
      }
    }
    else
      this.buttonText.text = Language.Language.Get("CTRL_UNMAPPED", "MainMenu");
  }
}
