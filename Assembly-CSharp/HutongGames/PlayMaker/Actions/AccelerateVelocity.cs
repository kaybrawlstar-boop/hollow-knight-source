// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AccelerateVelocity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Accelerates objects velocity, and clamps top speed")]
public class AccelerateVelocity : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  public FsmFloat xAccel;
  public FsmFloat yAccel;
  public FsmFloat xMaxSpeed;
  public FsmFloat yMaxSpeed;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.xAccel = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.yAccel = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.xMaxSpeed = fsmFloat3;
    FsmFloat fsmFloat4 = new FsmFloat();
    fsmFloat4.UseVariable = true;
    this.yMaxSpeed = fsmFloat4;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
  }

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnFixedUpdate() => this.DoSetVelocity();

  private void DoSetVelocity()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 vector2 = this.rb2d.velocity;
    if (!this.xAccel.IsNone)
      vector2 = new Vector2(Mathf.Clamp(vector2.x + this.xAccel.Value, -this.xMaxSpeed.Value, this.xMaxSpeed.Value), vector2.y);
    if (!this.yAccel.IsNone)
    {
      float y = Mathf.Clamp(vector2.y + this.yAccel.Value, -this.yMaxSpeed.Value, this.yMaxSpeed.Value);
      vector2 = new Vector2(vector2.x, y);
    }
    this.rb2d.velocity = vector2;
  }
}
