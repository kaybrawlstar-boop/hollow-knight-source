// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ChaseObjectGround
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Object runs towards target")]
public class ChaseObjectGround : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmGameObject target;
  public FsmFloat speedMax;
  public FsmFloat acceleration;
  public bool animateTurnAndRun;
  public FsmString runAnimation;
  public FsmString turnAnimation;
  public FsmFloat turnRange;
  private FsmGameObject self;
  private tk2dSpriteAnimator animator;
  private bool turning;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    this.acceleration = (FsmFloat) 0.0f;
    this.speedMax = (FsmFloat) 0.0f;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.self = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.animator = this.self.Value.GetComponent<tk2dSpriteAnimator>();
    this.DoChase();
  }

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnFixedUpdate() => this.DoChase();

  private void DoChase()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 velocity = this.rb2d.velocity;
    if ((double) this.self.Value.transform.position.x >= (double) this.target.Value.transform.position.x - (double) this.turnRange.Value && (double) this.self.Value.transform.position.x <= (double) this.target.Value.transform.position.x + (double) this.turnRange.Value)
      return;
    if ((double) this.self.Value.transform.position.x < (double) this.target.Value.transform.position.x)
    {
      velocity.x += this.acceleration.Value;
      if (this.animateTurnAndRun)
      {
        if ((double) velocity.x < 0.0 && !this.turning)
        {
          this.animator.Play(this.turnAnimation.Value);
          this.turning = true;
        }
        if ((double) velocity.x > 0.0 && this.turning)
        {
          this.animator.Play(this.runAnimation.Value);
          this.turning = false;
        }
      }
    }
    else
    {
      velocity.x -= this.acceleration.Value;
      if (this.animateTurnAndRun)
      {
        if ((double) velocity.x > 0.0 && !this.turning)
        {
          this.animator.Play(this.turnAnimation.Value);
          this.turning = true;
        }
        if ((double) velocity.x < 0.0 && this.turning)
        {
          this.animator.Play(this.runAnimation.Value);
          this.turning = false;
        }
      }
    }
    if ((double) velocity.x > (double) this.speedMax.Value)
      velocity.x = this.speedMax.Value;
    if ((double) velocity.x < -(double) this.speedMax.Value)
      velocity.x = -this.speedMax.Value;
    this.rb2d.velocity = velocity;
  }
}
