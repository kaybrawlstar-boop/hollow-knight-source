// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetVelocityAsAngle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Gets the 2d Velocity of a Game Object and stores it in a Vector2 Variable or each Axis in a Float Variable. NOTE: The Game Object must have a Rigid Body 2D.")]
public class GetVelocityAsAngle : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmFloat storeAngle;
  public bool everyFrame;

  public override void Reset()
  {
    this.storeAngle = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.DoGetVelocity();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetVelocity();

  private void DoGetVelocity()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 velocity = this.rb2d.velocity;
    float num = (float) ((double) Mathf.Atan2(velocity.x, -velocity.y) * 180.0 / 3.1415927410125732 - 90.0);
    if ((double) num < 0.0)
      num += 360f;
    this.storeAngle.Value = num;
  }
}
