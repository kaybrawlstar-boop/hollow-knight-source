// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.BoxColliderOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Get the offset of the BoxCollider 2D as a Vector2")]
public class BoxColliderOffset : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject1;
  [HutongGames.PlayMaker.Tooltip("Vector2 where the offset of the BoxCollider2D is stored")]
  [UIHint(UIHint.Variable)]
  public FsmVector2 offsetVector2;
  [UIHint(UIHint.Variable)]
  public FsmFloat offsetX;
  [UIHint(UIHint.Variable)]
  public FsmFloat offsetY;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject1 = (FsmOwnerDefault) null;
    this.offsetX = (FsmFloat) null;
    this.offsetY = (FsmFloat) null;
    this.everyFrame = false;
  }

  public void GetOffset()
  {
    Vector2 offset = this.Fsm.GetOwnerDefaultTarget(this.gameObject1).GetComponent<BoxCollider2D>().offset;
    if (this.offsetVector2 != null)
      this.offsetVector2.Value = offset;
    if (this.offsetX != null)
      this.offsetX.Value = offset.x;
    if (this.offsetY == null)
      return;
    this.offsetY.Value = offset.y;
  }

  public override void OnEnter()
  {
    this.GetOffset();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.GetOffset();
}
