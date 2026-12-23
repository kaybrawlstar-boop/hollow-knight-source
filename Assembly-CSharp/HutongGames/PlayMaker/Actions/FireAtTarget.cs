// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FireAtTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Travel in a straight line towards target at set speed.")]
public class FireAtTarget : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmGameObject target;
  [RequiredField]
  public FsmFloat speed;
  public FsmVector3 position;
  public FsmFloat spread;
  private FsmGameObject self;
  private FsmFloat x;
  private FsmFloat y;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    FsmFloat fsmFloat = new FsmFloat();
    fsmFloat.UseVariable = true;
    this.speed = fsmFloat;
    this.everyFrame = false;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.self = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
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
    float num = Mathf.Atan2(this.target.Value.transform.position.y + this.position.Value.y - this.self.Value.transform.position.y, this.target.Value.transform.position.x + this.position.Value.x - this.self.Value.transform.position.x) * 57.2957764f;
    if (!this.spread.IsNone)
      num += UnityEngine.Random.Range(-this.spread.Value, this.spread.Value);
    this.x = (FsmFloat) (this.speed.Value * Mathf.Cos(num * ((float) Math.PI / 180f)));
    this.y = (FsmFloat) (this.speed.Value * Mathf.Sin(num * ((float) Math.PI / 180f)));
    Vector2 vector2;
    vector2.x = this.x.Value;
    vector2.y = this.y.Value;
    this.rb2d.velocity = vector2;
  }
}
