// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DistanceFlySmooth
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Flies and keeps a certain distance from target, with smoother movement")]
public class DistanceFlySmooth : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmGameObject target;
  public FsmFloat distance;
  public FsmFloat speedMax;
  public FsmFloat accelerationForce;
  public FsmFloat targetRadius;
  public FsmFloat deceleration;
  public FsmVector3 offset;
  private float distanceAway;
  private FsmGameObject self;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    this.accelerationForce = (FsmFloat) 0.0f;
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
    this.distanceAway = Mathf.Sqrt(Mathf.Pow(this.self.Value.transform.position.x - (this.target.Value.transform.position.x + this.offset.Value.x), 2f) + Mathf.Pow(this.self.Value.transform.position.y - (this.target.Value.transform.position.y + this.offset.Value.y), 2f));
    Vector2 velocity1 = this.rb2d.velocity;
    if ((double) this.distanceAway <= (double) this.distance.Value - (double) this.targetRadius.Value || (double) this.distanceAway >= (double) this.distance.Value + (double) this.targetRadius.Value)
    {
      Vector2 force = Vector2.ClampMagnitude(new Vector2(this.target.Value.transform.position.x + this.offset.Value.x - this.self.Value.transform.position.x, this.target.Value.transform.position.y + this.offset.Value.y - this.self.Value.transform.position.y), 1f);
      force = new Vector2(force.x * this.accelerationForce.Value, force.y * this.accelerationForce.Value);
      if ((double) this.distanceAway < (double) this.distance.Value)
        force = new Vector2(-force.x, -force.y);
      this.rb2d.AddForce(force);
      this.rb2d.velocity = Vector2.ClampMagnitude(velocity1, this.speedMax.Value);
    }
    else
    {
      Vector2 velocity2 = this.rb2d.velocity;
      if ((double) velocity2.x < 0.0)
      {
        velocity2.x *= this.deceleration.Value;
        if ((double) velocity2.x > 0.0)
          velocity2.x = 0.0f;
      }
      else if ((double) velocity2.x > 0.0)
      {
        velocity2.x *= this.deceleration.Value;
        if ((double) velocity2.x < 0.0)
          velocity2.x = 0.0f;
      }
      if ((double) velocity2.y < 0.0)
      {
        velocity2.y *= this.deceleration.Value;
        if ((double) velocity2.y > 0.0)
          velocity2.y = 0.0f;
      }
      else if ((double) velocity2.y > 0.0)
      {
        velocity2.y *= this.deceleration.Value;
        if ((double) velocity2.y < 0.0)
          velocity2.y = 0.0f;
      }
      this.rb2d.velocity = velocity2;
    }
  }
}
