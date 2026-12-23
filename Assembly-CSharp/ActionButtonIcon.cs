// Decompiled with JetBrains decompiler
// Type: ActionButtonIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using System;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (SpriteRenderer))]
public class ActionButtonIcon : ActionButtonIconBase
{
  public HeroActionButton action;
  public bool showForControllerOnly;
  private Vector3? initialScale;

  public override HeroActionButton Action => this.action;

  protected override void OnEnable()
  {
    this.OnIconUpdate += new ActionButtonIconBase.IconUpdateEvent(this.CheckHideIcon);
    base.OnEnable();
  }

  protected override void OnDisable()
  {
    this.OnIconUpdate -= new ActionButtonIconBase.IconUpdateEvent(this.CheckHideIcon);
    base.OnDisable();
  }

  private void CheckHideIcon()
  {
    if (!this.showForControllerOnly || !(bool) (UnityEngine.Object) this.sr)
      return;
    if (!this.initialScale.HasValue)
      this.initialScale = new Vector3?(this.transform.localScale);
    InputHandler instance = InputHandler.Instance;
    if (instance.lastActiveController == BindingSourceType.KeyBindingSource || instance.lastActiveController == BindingSourceType.None)
    {
      this.transform.localScale = Vector3.zero;
    }
    else
    {
      if (instance.lastActiveController != BindingSourceType.DeviceBindingSource)
        return;
      this.transform.localScale = this.initialScale.Value;
    }
  }

  public void SetAction(HeroActionButton action)
  {
    this.action = action;
    this.GetButtonIcon(action);
  }

  public void SetActionString(string action)
  {
    object actionButton = Enum.Parse(typeof (HeroActionButton), action);
    if (actionButton != null)
    {
      this.action = (HeroActionButton) actionButton;
      this.GetButtonIcon((HeroActionButton) actionButton);
    }
    else
      Debug.LogError((object) ("SetAction couldn't convert " + action));
  }
}
