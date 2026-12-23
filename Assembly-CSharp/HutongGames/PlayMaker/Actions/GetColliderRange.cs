// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetColliderRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Returns the X/Y Min and max bounds for a box2d collider (in world space)")]
public class GetColliderRange : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmFloat minX;
  [UIHint(UIHint.Variable)]
  public FsmFloat maxX;
  [UIHint(UIHint.Variable)]
  public FsmFloat minY;
  [UIHint(UIHint.Variable)]
  public FsmFloat maxY;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.minX = (FsmFloat) null;
    this.maxX = (FsmFloat) null;
    this.minY = (FsmFloat) null;
    this.maxY = (FsmFloat) null;
    this.everyFrame = false;
  }

  public void GetRange()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    BoxCollider2D component = ownerDefaultTarget.GetComponent<BoxCollider2D>();
    Vector2 size = component.size;
    Vector3 vector3 = ownerDefaultTarget.transform.TransformPoint((Vector3) component.offset);
    this.maxY.Value = vector3.y + size.y / 2f;
    this.minY.Value = vector3.y - size.y / 2f;
    this.minX.Value = vector3.x - size.x / 2f;
    this.maxX.Value = vector3.x + size.x / 2f;
  }

  public override void OnEnter()
  {
    this.GetRange();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.GetRange();
}
