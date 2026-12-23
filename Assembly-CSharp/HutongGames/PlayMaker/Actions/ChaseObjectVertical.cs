// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ChaseObjectVertical
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Object chases target on Y axis")]
public class ChaseObjectVertical : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmGameObject target;
  public FsmFloat speedMax;
  public FsmFloat acceleration;
  private FsmGameObject self;
  private bool turning;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    this.acceleration = (FsmFloat) 0.0f;
    this.speedMax = (FsmFloat) 0.0f;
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
    Vector2 velocity = this.rb2d.velocity;
    if ((double) this.self.Value.transform.position.y >= (double) this.target.Value.transform.position.y && (double) this.self.Value.transform.position.y <= (double) this.target.Value.transform.position.y)
      return;
    if ((double) this.self.Value.transform.position.y < (double) this.target.Value.transform.position.y)
      velocity.y += this.acceleration.Value;
    else
      velocity.y -= this.acceleration.Value;
    if ((double) velocity.y > (double) this.speedMax.Value)
      velocity.y = this.speedMax.Value;
    if ((double) velocity.y < -(double) this.speedMax.Value)
      velocity.y = -this.speedMax.Value;
    this.rb2d.velocity = velocity;
  }
}
