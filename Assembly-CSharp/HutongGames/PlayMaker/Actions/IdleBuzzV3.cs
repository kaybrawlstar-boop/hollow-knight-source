// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.IdleBuzzV3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Object idly buzzes about within a defined range")]
public class IdleBuzzV3 : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  public FsmFloat waitMin;
  public FsmFloat waitMax;
  public FsmFloat speedMax;
  public FsmFloat accelerationMin;
  public FsmFloat accelerationMax;
  public FsmFloat roamingRangeX;
  public FsmFloat roamingRangeY;
  public FsmVector3 manualStartPos;
  private FsmGameObject target;
  private float startX;
  private float startY;
  private float accelX;
  private float accelY;
  private float waitTime;
  private const float dampener = 1.125f;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.waitMin = (FsmFloat) 0.0f;
    this.waitMax = (FsmFloat) 0.0f;
    this.accelerationMax = (FsmFloat) 0.0f;
    this.roamingRangeX = (FsmFloat) 0.0f;
    this.roamingRangeY = (FsmFloat) 0.0f;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.manualStartPos = fsmVector3;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.target = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.startX = this.target.Value.transform.position.x;
    this.startY = this.target.Value.transform.position.y;
    if (!this.manualStartPos.IsNone)
    {
      this.startX = this.manualStartPos.Value.x;
      this.startY = this.manualStartPos.Value.y;
    }
    this.DoBuzz();
  }

  public override void OnFixedUpdate() => this.DoBuzz();

  private void DoBuzz()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 velocity = this.rb2d.velocity;
    if ((double) this.target.Value.transform.position.y < (double) this.startY - (double) this.roamingRangeY.Value)
    {
      if ((double) velocity.y < 0.0)
      {
        this.accelY = this.accelerationMax.Value;
        this.accelY /= 2000f;
        velocity.y /= 1.125f;
        this.waitTime = Random.Range(this.waitMin.Value, this.waitMax.Value);
      }
    }
    else if ((double) this.target.Value.transform.position.y > (double) this.startY + (double) this.roamingRangeY.Value && (double) velocity.y > 0.0)
    {
      this.accelY = -this.accelerationMax.Value;
      this.accelY /= 2000f;
      velocity.y /= 1.125f;
      this.waitTime = Random.Range(this.waitMin.Value, this.waitMax.Value);
    }
    if ((double) this.target.Value.transform.position.x < (double) this.startX - (double) this.roamingRangeX.Value)
    {
      if ((double) velocity.x < 0.0)
      {
        this.accelX = this.accelerationMax.Value;
        this.accelX /= 2000f;
        velocity.x /= 1.125f;
        this.waitTime = Random.Range(this.waitMin.Value, this.waitMax.Value);
      }
    }
    else if ((double) this.target.Value.transform.position.x > (double) this.startX + (double) this.roamingRangeX.Value && (double) velocity.x > 0.0)
    {
      this.accelX = -this.accelerationMax.Value;
      this.accelX /= 2000f;
      velocity.x /= 1.125f;
      this.waitTime = Random.Range(this.waitMin.Value, this.waitMax.Value);
    }
    if ((double) this.waitTime <= (double) Mathf.Epsilon)
    {
      this.accelY = (double) this.target.Value.transform.position.y >= (double) this.startY - (double) this.roamingRangeY.Value ? ((double) this.target.Value.transform.position.y <= (double) this.startY + (double) this.roamingRangeY.Value ? Random.Range(-this.accelerationMax.Value, this.accelerationMax.Value) : Random.Range(-this.accelerationMax.Value, this.accelerationMin.Value)) : Random.Range(this.accelerationMin.Value, this.accelerationMax.Value);
      this.accelX = (double) this.target.Value.transform.position.x >= (double) this.startX - (double) this.roamingRangeX.Value ? ((double) this.target.Value.transform.position.x <= (double) this.startX + (double) this.roamingRangeX.Value ? Random.Range(-this.accelerationMax.Value, this.accelerationMax.Value) : Random.Range(-this.accelerationMax.Value, this.accelerationMin.Value)) : Random.Range(this.accelerationMin.Value, this.accelerationMax.Value);
      this.accelY /= 2000f;
      this.accelX /= 2000f;
      this.waitTime = Random.Range(this.waitMin.Value, this.waitMax.Value);
    }
    if ((double) this.waitTime > (double) Mathf.Epsilon)
      this.waitTime -= Time.deltaTime;
    velocity.x += this.accelX;
    velocity.y += this.accelY;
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
