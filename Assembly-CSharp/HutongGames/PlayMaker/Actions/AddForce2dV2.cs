// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AddForce2dV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Adds a 2d force to a Game Object. Use Vector2 variable and/or Float variables for each axis. I added the ability to limit speed.")]
public class AddForce2dV2 : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to apply the force to.")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Optionally apply the force at a position on the object. This will also add some torque. The position is often returned from MousePick or GetCollision2dInfo actions.")]
  public FsmVector2 atPosition;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("A Vector2 force to add. Optionally override any axis with the X, Y parameters.")]
  public FsmVector2 vector;
  [HutongGames.PlayMaker.Tooltip("Force along the X axis. To leave unchanged, set to 'None'.")]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("Force along the Y axis. To leave unchanged, set to 'None'.")]
  public FsmFloat y;
  [HutongGames.PlayMaker.Tooltip("A Vector3 force to add. z is ignored")]
  public FsmVector3 vector3;
  public FsmFloat maxSpeed;
  public FsmFloat maxSpeedX;
  public FsmFloat maxSpeedY;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmVector2 fsmVector2 = new FsmVector2();
    fsmVector2.UseVariable = true;
    this.atPosition = fsmVector2;
    this.vector = (FsmVector2) null;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.vector3 = fsmVector3;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
    this.maxSpeed = (FsmFloat) null;
    this.maxSpeedX = (FsmFloat) null;
    this.maxSpeedY = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnPreprocess()
  {
    base.OnPreprocess();
    this.Fsm.HandleFixedUpdate = true;
  }

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.DoAddForce();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnFixedUpdate() => this.DoAddForce();

  private void DoAddForce()
  {
    if (!(bool) (Object) this.rb2d)
      return;
    Vector2 force = this.vector.IsNone ? new Vector2(this.x.Value, this.y.Value) : this.vector.Value;
    if (!this.vector3.IsNone)
    {
      force.x = this.vector3.Value.x;
      force.y = this.vector3.Value.y;
    }
    if (!this.x.IsNone)
      force.x = this.x.Value;
    if (!this.y.IsNone)
      force.y = this.y.Value;
    if (!this.atPosition.IsNone)
      this.rb2d.AddForceAtPosition(force, this.atPosition.Value);
    else
      this.rb2d.AddForce(force);
    if (this.maxSpeedX != null)
    {
      Vector2 vector2 = this.rb2d.velocity;
      if ((double) vector2.x > (double) this.maxSpeedX.Value)
        vector2 = new Vector2(this.maxSpeedX.Value, vector2.y);
      if ((double) vector2.x < -(double) this.maxSpeedX.Value)
        vector2 = new Vector2(-this.maxSpeedX.Value, vector2.y);
      this.rb2d.velocity = vector2;
    }
    if (this.maxSpeedY != null)
    {
      Vector2 vector2 = this.rb2d.velocity;
      if ((double) vector2.y > (double) this.maxSpeedY.Value)
        vector2 = new Vector2(vector2.x, this.maxSpeedY.Value);
      if ((double) vector2.y < -(double) this.maxSpeedY.Value)
        vector2 = new Vector2(vector2.x, -this.maxSpeedY.Value);
      this.rb2d.velocity = vector2;
    }
    if (this.maxSpeed == null)
      return;
    this.rb2d.velocity = Vector2.ClampMagnitude(this.rb2d.velocity, this.maxSpeed.Value);
  }
}
