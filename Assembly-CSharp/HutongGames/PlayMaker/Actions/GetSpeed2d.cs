// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetSpeed2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Gets the 2d Speed of a Game Object and stores it in a Float Variable. NOTE: The Game Object must have a rigid body 2D.")]
public class GetSpeed2d : ComponentAction<Rigidbody2D>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Rigidbody2D attached")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The speed, or in technical terms: velocity magnitude")]
  public FsmFloat storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.storeResult = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetSpeed();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetSpeed();

  private void DoGetSpeed()
  {
    if (this.storeResult.IsNone || !this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.storeResult.Value = this.rigidbody2d.velocity.magnitude;
  }
}
