// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ChaseObjectV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Object moves more directly toward target")]
public class ChaseObjectV2 : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmGameObject target;
  public FsmFloat speedMax;
  public FsmFloat accelerationForce;
  public FsmFloat offsetX;
  public FsmFloat offsetY;
  private FsmGameObject self;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    this.accelerationForce = (FsmFloat) 0.0f;
    this.speedMax = (FsmFloat) 0.0f;
    this.offsetX = (FsmFloat) 0.0f;
    this.offsetY = (FsmFloat) 0.0f;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.self = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.DoChase();
  }

  public override void OnFixedUpdate() => this.DoChase();

  private void DoChase()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 force = Vector2.ClampMagnitude(new Vector2(this.target.Value.transform.position.x + this.offsetX.Value - this.self.Value.transform.position.x, this.target.Value.transform.position.y + this.offsetY.Value - this.self.Value.transform.position.y), 1f);
    force = new Vector2(force.x * this.accelerationForce.Value, force.y * this.accelerationForce.Value);
    this.rb2d.AddForce(force);
    this.rb2d.velocity = Vector2.ClampMagnitude(this.rb2d.velocity, this.speedMax.Value);
  }
}
