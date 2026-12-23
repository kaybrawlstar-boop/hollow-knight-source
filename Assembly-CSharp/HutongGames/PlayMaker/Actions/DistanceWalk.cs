// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DistanceWalk
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Try to keep a certain distance from target.")]
public class DistanceWalk : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmGameObject target;
  public FsmFloat distance;
  public FsmFloat speed;
  public FsmFloat range;
  public bool changeAnimation;
  public bool spriteFacesRight;
  public FsmString forwardAnimation;
  public FsmString backAnimation;
  private float distanceAway;
  private FsmGameObject self;
  private tk2dSpriteAnimator animator;
  private bool movingRight;
  private float ANIM_CHANGE_TIME = 0.6f;
  private float changeTimer;
  private bool randomStart;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    this.speed = (FsmFloat) 0.0f;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.self = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (this.changeAnimation)
      this.animator = this.self.Value.GetComponent<tk2dSpriteAnimator>();
    this.DoWalk();
  }

  public override void OnUpdate()
  {
    if ((double) this.changeTimer <= 0.0)
      return;
    this.changeTimer -= Time.deltaTime;
  }

  public override void OnFixedUpdate() => this.DoWalk();

  private void DoWalk()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    this.distanceAway = this.self.Value.transform.position.x - this.target.Value.transform.position.x;
    if ((double) this.distanceAway < 0.0)
      this.distanceAway *= -1f;
    Vector2 velocity = this.rb2d.velocity;
    if ((double) this.distanceAway > (double) this.distance.Value + (double) this.range.Value)
    {
      if ((double) this.self.Value.transform.position.x < (double) this.target.Value.transform.position.x)
      {
        if (!this.movingRight && (double) this.changeTimer <= 0.0)
        {
          velocity.x = this.speed.Value;
          this.movingRight = true;
          this.changeTimer = this.ANIM_CHANGE_TIME;
        }
      }
      else if (this.movingRight && (double) this.changeTimer <= 0.0)
      {
        velocity.x = -this.speed.Value;
        this.movingRight = false;
        this.changeTimer = this.ANIM_CHANGE_TIME;
      }
    }
    else if ((double) this.distanceAway < (double) this.distance.Value - (double) this.range.Value)
    {
      if ((double) this.self.Value.transform.position.x < (double) this.target.Value.transform.position.x)
      {
        if (this.movingRight && (double) this.changeTimer <= 0.0)
        {
          velocity.x = -this.speed.Value;
          this.movingRight = false;
          this.changeTimer = this.ANIM_CHANGE_TIME;
        }
      }
      else if (!this.movingRight && (double) this.changeTimer <= 0.0)
      {
        velocity.x = this.speed.Value;
        this.movingRight = true;
        this.changeTimer = this.ANIM_CHANGE_TIME;
      }
    }
    if ((double) this.rb2d.velocity.x > -0.10000000149011612 && (double) this.rb2d.velocity.x < 0.10000000149011612)
    {
      if ((double) Random.value > 0.5)
      {
        velocity.x = this.speed.Value;
        this.movingRight = true;
      }
      else
      {
        velocity.x = -this.speed.Value;
        this.movingRight = false;
      }
      this.randomStart = true;
    }
    this.rb2d.velocity = velocity;
    if (!this.changeAnimation)
      return;
    if ((double) this.self.Value.transform.localScale.x > 0.0)
    {
      if (this.spriteFacesRight && this.movingRight || !this.spriteFacesRight && !this.movingRight)
        this.animator.Play(this.forwardAnimation.Value);
      if ((this.spriteFacesRight || !this.movingRight) && (!this.spriteFacesRight || this.movingRight))
        return;
      this.animator.Play(this.backAnimation.Value);
    }
    else
    {
      if (this.spriteFacesRight && this.movingRight || !this.spriteFacesRight && !this.movingRight)
        this.animator.Play(this.backAnimation.Value);
      if ((this.spriteFacesRight || !this.movingRight) && (!this.spriteFacesRight || this.movingRight))
        return;
      this.animator.Play(this.forwardAnimation.Value);
    }
  }
}
