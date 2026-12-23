// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class MenuButton : MenuSelectable, ISubmitHandler, IEventSystemHandler, IPointerClickHandler
{
  public MenuButton.MenuButtonType buttonType;
  public Animator flashEffect;

  private void Start() => this.HookUpAudioPlayer();

  public void OnSubmit(BaseEventData eventData)
  {
    if (this.buttonType == MenuButton.MenuButtonType.CustomSubmit)
    {
      if ((bool) (UnityEngine.Object) this.flashEffect)
      {
        this.flashEffect.ResetTrigger("Flash");
        this.flashEffect.SetTrigger("Flash");
      }
      if (this.proceed)
        this.ForceDeselect();
      Action<MenuButton> submitAction = this.submitAction;
      if (submitAction != null)
        submitAction(this);
    }
    this.orig_OnSubmit(eventData);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  public Action<MenuButton> submitAction { get; set; }

  public bool proceed { get; set; }

  public sealed void orig_OnSubmit(BaseEventData eventData)
  {
    if (this.buttonType == MenuButton.MenuButtonType.Proceed)
    {
      try
      {
        this.flashEffect.ResetTrigger("Flash");
        this.flashEffect.SetTrigger("Flash");
      }
      catch
      {
      }
      this.ForceDeselect();
    }
    else if (this.buttonType == MenuButton.MenuButtonType.Activate)
    {
      try
      {
        this.flashEffect.ResetTrigger("Flash");
        this.flashEffect.SetTrigger("Flash");
      }
      catch
      {
      }
    }
    this.PlaySubmitSound();
  }

  public enum MenuButtonType
  {
    Proceed,
    Activate,
    CustomSubmit,
  }
}
