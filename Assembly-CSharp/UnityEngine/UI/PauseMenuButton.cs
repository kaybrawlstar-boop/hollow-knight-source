// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.PauseMenuButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class PauseMenuButton : 
  MenuSelectable,
  ISubmitHandler,
  IEventSystemHandler,
  IPointerClickHandler,
  ICancelHandler
{
  public Animator flashEffect;
  private GameManager gm;
  private UIManager ui;
  private InputHandler ih;
  public PauseMenuButton.PauseButtonType pauseButtonType;

  public CancelAction cancelAction { get; private set; }

  private void Start()
  {
    this.gm = GameManager.instance;
    this.ih = this.gm.inputHandler;
    this.ui = UIManager.instance;
    this.HookUpAudioPlayer();
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (this.pauseButtonType == PauseMenuButton.PauseButtonType.Continue)
    {
      if (!this.ih.pauseAllowed)
        return;
      this.ui.TogglePauseGame();
      this.flashEffect.ResetTrigger("Flash");
      this.flashEffect.SetTrigger("Flash");
      this.ForceDeselect();
      this.PlaySubmitSound();
    }
    else if (this.pauseButtonType == PauseMenuButton.PauseButtonType.Options)
    {
      this.ui.UIGoToOptionsMenu();
      this.flashEffect.ResetTrigger("Flash");
      this.flashEffect.SetTrigger("Flash");
      this.ForceDeselect();
      this.PlaySubmitSound();
    }
    else
    {
      if (this.pauseButtonType != PauseMenuButton.PauseButtonType.Quit)
        return;
      this.ui.UIShowReturnMenuPrompt();
      this.flashEffect.ResetTrigger("Flash");
      this.flashEffect.SetTrigger("Flash");
      this.ForceDeselect();
      this.PlaySubmitSound();
    }
  }

  public new void OnCancel(BaseEventData eventData)
  {
    if (!this.ih.pauseAllowed)
      return;
    this.ui.TogglePauseGame();
    this.flashEffect.ResetTrigger("Flash");
    this.flashEffect.SetTrigger("Flash");
    this.ForceDeselect();
    this.PlaySubmitSound();
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  public enum PauseButtonType
  {
    Continue,
    Options,
    Quit,
  }
}
