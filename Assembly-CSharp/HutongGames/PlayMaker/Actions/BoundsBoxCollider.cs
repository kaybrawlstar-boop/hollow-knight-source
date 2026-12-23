// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.BoundsBoxCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Get the dimensions of the BoxCollider 2D")]
public class BoundsBoxCollider : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject1;
  [HutongGames.PlayMaker.Tooltip("Store the dimensions of the BoxCollider2D")]
  [UIHint(UIHint.Variable)]
  public FsmVector2 scaleVector2;
  [UIHint(UIHint.Variable)]
  public FsmFloat scaleX;
  [UIHint(UIHint.Variable)]
  public FsmFloat scaleY;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject1 = (FsmOwnerDefault) null;
    this.scaleX = (FsmFloat) null;
    this.scaleY = (FsmFloat) null;
    this.everyFrame = false;
  }

  public void GetEm()
  {
    Vector2 size = (Vector2) this.Fsm.GetOwnerDefaultTarget(this.gameObject1).GetComponent<BoxCollider2D>().bounds.size;
    if (this.scaleVector2 != null)
      this.scaleVector2.Value = size;
    if (this.scaleX != null)
      this.scaleX.Value = size.x;
    if (this.scaleY == null)
      return;
    this.scaleY.Value = size.y;
  }

  public override void OnEnter()
  {
    this.GetEm();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.GetEm();
}
