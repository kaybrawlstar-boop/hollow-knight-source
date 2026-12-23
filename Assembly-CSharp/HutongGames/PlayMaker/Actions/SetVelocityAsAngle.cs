// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetVelocityAsAngle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Sets the 2d Velocity of a Game Object, using an angle and a speed value. For the angle, 0 is to the right and the degrees increase clockwise.")]
public class SetVelocityAsAngle : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmFloat angle;
  [RequiredField]
  public FsmFloat speed;
  private FsmFloat x;
  private FsmFloat y;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.angle = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.speed = fsmFloat2;
    this.everyFrame = false;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.DoSetVelocity();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnFixedUpdate()
  {
    this.DoSetVelocity();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void DoSetVelocity()
  {
    if ((UnityEngine.Object) this.rb2d == (UnityEngine.Object) null)
      return;
    this.x = (FsmFloat) (this.speed.Value * Mathf.Cos(this.angle.Value * ((float) Math.PI / 180f)));
    this.y = (FsmFloat) (this.speed.Value * Mathf.Sin(this.angle.Value * ((float) Math.PI / 180f)));
    Vector2 vector2;
    vector2.x = this.x.Value;
    vector2.y = this.y.Value;
    this.rb2d.velocity = vector2;
  }
}
