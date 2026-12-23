// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DistanceFlyV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Try to keep a certain distance from target. Optionally try to stay on left or right of target")]
public class DistanceFlyV2 : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmGameObject target;
  public FsmFloat distance;
  public FsmFloat speedMax;
  public FsmFloat acceleration;
  [HutongGames.PlayMaker.Tooltip("If true, object tries to keep to a certain height relative to target")]
  public bool targetsHeight;
  public FsmFloat height;
  public FsmBool stayLeft;
  public FsmBool stayRight;
  private float distanceAway;
  private FsmGameObject self;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    this.targetsHeight = false;
    this.height = (FsmFloat) null;
    this.acceleration = (FsmFloat) 0.0f;
    this.speedMax = (FsmFloat) 0.0f;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.self = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.DoBuzz();
  }

  public override void OnFixedUpdate() => this.DoBuzz();

  private void DoBuzz()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    this.distanceAway = Mathf.Sqrt(Mathf.Pow(this.self.Value.transform.position.x - this.target.Value.transform.position.x, 2f) + Mathf.Pow(this.self.Value.transform.position.y - this.target.Value.transform.position.y, 2f));
    Vector2 velocity = this.rb2d.velocity;
    if ((double) this.distanceAway > (double) this.distance.Value)
    {
      if (this.stayLeft.Value && (double) this.self.Value.transform.position.x > (double) this.target.Value.transform.position.x + 1.0)
        velocity.x -= this.acceleration.Value;
      else if (this.stayRight.Value && (double) this.self.Value.transform.position.x < (double) this.target.Value.transform.position.x - 1.0)
        velocity.x += this.acceleration.Value;
      else if ((double) this.self.Value.transform.position.x < (double) this.target.Value.transform.position.x)
        velocity.x += this.acceleration.Value;
      else
        velocity.x -= this.acceleration.Value;
      if (!this.targetsHeight)
      {
        if ((double) this.self.Value.transform.position.y < (double) this.target.Value.transform.position.y)
          velocity.y += this.acceleration.Value;
        else
          velocity.y -= this.acceleration.Value;
      }
    }
    else
    {
      if (this.stayLeft.Value && (double) this.self.Value.transform.position.x > (double) this.target.Value.transform.position.x + 1.0)
        velocity.x -= this.acceleration.Value;
      else if (this.stayRight.Value && (double) this.self.Value.transform.position.x < (double) this.target.Value.transform.position.x - 1.0)
        velocity.x += this.acceleration.Value;
      else if ((double) this.self.Value.transform.position.x < (double) this.target.Value.transform.position.x)
        velocity.x -= this.acceleration.Value;
      else
        velocity.x += this.acceleration.Value;
      if (!this.targetsHeight)
      {
        if ((double) this.self.Value.transform.position.y < (double) this.target.Value.transform.position.y)
          velocity.y -= this.acceleration.Value;
        else
          velocity.y += this.acceleration.Value;
      }
    }
    if (this.targetsHeight)
    {
      if ((double) this.self.Value.transform.position.y < (double) this.target.Value.transform.position.y + (double) this.height.Value)
        velocity.y += this.acceleration.Value;
      if ((double) this.self.Value.transform.position.y > (double) this.target.Value.transform.position.y + (double) this.height.Value)
        velocity.y -= this.acceleration.Value;
    }
    if ((double) velocity.x > (double) this.speedMax.Value)
      velocity.x = this.speedMax.Value;
    if ((double) velocity.x < -(double) this.speedMax.Value)
      velocity.x = -this.speedMax.Value;
    if ((double) velocity.y > (double) this.speedMax.Value)
      velocity.y = this.speedMax.Value;
    if ((double) velocity.y < -(double) this.speedMax.Value)
      velocity.y = -this.speedMax.Value;
    this.rb2d.velocity = velocity;
  }
}
