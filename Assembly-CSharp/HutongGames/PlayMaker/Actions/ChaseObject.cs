// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ChaseObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Object buzzes towards target")]
public class ChaseObject : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmGameObject target;
  public FsmFloat speedMax;
  public FsmFloat acceleration;
  public FsmFloat targetSpread;
  public FsmFloat spreadResetTimeMin;
  public FsmFloat spreadResetTimeMax;
  private bool spreadSet;
  private float spreadResetTime;
  private float spreadX;
  private float spreadY;
  private FsmGameObject self;
  private float timer;
  private float spreadResetTimer;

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
    this.DoBuzz();
  }

  public override void OnFixedUpdate() => this.DoBuzz();

  private void DoBuzz()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    if ((double) this.targetSpread.Value > 0.0)
    {
      if ((double) this.timer >= (double) this.spreadResetTime)
      {
        this.spreadX = Random.Range(-this.targetSpread.Value, this.targetSpread.Value);
        this.spreadY = Random.Range(-this.targetSpread.Value, this.targetSpread.Value);
        this.timer = 0.0f;
        this.spreadResetTime = Random.Range(this.spreadResetTimeMin.Value, this.spreadResetTimeMax.Value);
      }
      else
        this.timer += Time.deltaTime;
    }
    Vector2 velocity = this.rb2d.velocity;
    if ((double) this.self.Value.transform.position.x < (double) this.target.Value.transform.position.x + (double) this.spreadX)
      velocity.x += this.acceleration.Value;
    else
      velocity.x -= this.acceleration.Value;
    if ((double) this.self.Value.transform.position.y < (double) this.target.Value.transform.position.y + (double) this.spreadY)
      velocity.y += this.acceleration.Value;
    else
      velocity.y -= this.acceleration.Value;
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
