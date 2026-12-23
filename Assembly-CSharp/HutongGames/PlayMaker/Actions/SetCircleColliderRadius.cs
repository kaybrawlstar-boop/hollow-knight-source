// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetCircleColliderRadius
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Set BoxCollider2D to active or inactive. Can only be one collider on object. ")]
public class SetCircleColliderRadius : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  public FsmFloat radius;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.radius = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this.SetRadius();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.SetRadius();

  private void SetRadius()
  {
    if (this.gameObject == null)
      return;
    CircleCollider2D component = this.Fsm.GetOwnerDefaultTarget(this.gameObject).GetComponent<CircleCollider2D>();
    if (!((Object) component != (Object) null))
      return;
    component.radius = this.radius.Value;
  }
}
