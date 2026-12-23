// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GhostMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Movement for swaying ghosts, like zote salubra")]
public class GhostMovement : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  public FsmFloat xPosMin;
  public FsmFloat xPosMax;
  public FsmFloat accel_x;
  public FsmFloat speedMax_x;
  public FsmFloat yPosMin;
  public FsmFloat yPosMax;
  public FsmFloat accel_y;
  public FsmFloat speedMax_y;
  private FsmGameObject target;
  private Transform transform;
  public FsmInt direction_x;
  public FsmInt direction_y;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.xPosMin = (FsmFloat) null;
    this.xPosMax = (FsmFloat) null;
    this.accel_x = (FsmFloat) null;
    this.speedMax_x = (FsmFloat) null;
    this.yPosMin = (FsmFloat) null;
    this.yPosMax = (FsmFloat) null;
    this.accel_y = (FsmFloat) null;
    this.speedMax_y = (FsmFloat) null;
    this.target = (FsmGameObject) null;
    this.direction_x = (FsmInt) null;
    this.direction_y = (FsmInt) null;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.target = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.transform = this.target.Value.GetComponent<Transform>();
    this.DoMove();
  }

  public override void OnFixedUpdate() => this.DoMove();

  private void DoMove()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 velocity = this.rb2d.velocity;
    Vector3 position = this.transform.position;
    if (this.direction_x.Value == 0)
    {
      if ((double) velocity.x > -(double) this.speedMax_x.Value)
      {
        velocity.x -= this.accel_x.Value;
        if ((double) velocity.x < -(double) this.speedMax_x.Value)
          velocity.x = -this.speedMax_x.Value;
      }
      if ((double) position.x < (double) this.xPosMin.Value)
        this.direction_x.Value = 1;
    }
    else
    {
      if ((double) velocity.x < (double) this.speedMax_x.Value)
      {
        velocity.x += this.accel_x.Value;
        if ((double) velocity.x > (double) this.speedMax_x.Value)
          velocity.x = this.speedMax_x.Value;
      }
      if ((double) position.x > (double) this.xPosMax.Value)
        this.direction_x.Value = 0;
    }
    if (this.direction_y.Value == 0)
    {
      if ((double) velocity.y > -(double) this.speedMax_y.Value)
      {
        velocity.y -= this.accel_y.Value;
        if ((double) velocity.y < -(double) this.speedMax_y.Value)
          velocity.y = -this.speedMax_y.Value;
      }
      if ((double) position.y < (double) this.yPosMin.Value)
        this.direction_y.Value = 1;
    }
    else
    {
      if ((double) velocity.y < (double) this.speedMax_y.Value)
      {
        velocity.y += this.accel_y.Value;
        if ((double) velocity.y > (double) this.speedMax_y.Value)
          velocity.y = this.speedMax_y.Value;
      }
      if ((double) position.y > (double) this.yPosMax.Value)
        this.direction_y.Value = 0;
    }
    this.rb2d.velocity = velocity;
  }
}
