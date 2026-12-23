// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DecelerateXY
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Decelerate X and Y separately. Uses multiplication.")]
public class DecelerateXY : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  public FsmFloat decelerationX;
  public FsmFloat decelerationY;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.decelerationX = (FsmFloat) null;
    this.decelerationY = (FsmFloat) null;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.DecelerateSelf();
  }

  public override void OnFixedUpdate() => this.DecelerateSelf();

  private void DecelerateSelf()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 velocity = this.rb2d.velocity;
    if (!this.decelerationX.IsNone)
    {
      if ((double) velocity.x < 0.0)
      {
        velocity.x *= this.decelerationX.Value;
        if ((double) velocity.x > 0.0)
          velocity.x = 0.0f;
      }
      else if ((double) velocity.x > 0.0)
      {
        velocity.x *= this.decelerationX.Value;
        if ((double) velocity.x < 0.0)
          velocity.x = 0.0f;
      }
      if ((double) velocity.x < 1.0 / 1000.0 && (double) velocity.x > -1.0 / 1000.0)
        velocity.x = 0.0f;
    }
    if (!this.decelerationY.IsNone)
    {
      if ((double) velocity.y < 0.0)
      {
        velocity.y *= this.decelerationY.Value;
        if ((double) velocity.y > 0.0)
          velocity.y = 0.0f;
      }
      else if ((double) velocity.y > 0.0)
      {
        velocity.y *= this.decelerationY.Value;
        if ((double) velocity.y < 0.0)
          velocity.y = 0.0f;
      }
      if ((double) velocity.y < 1.0 / 1000.0 && (double) velocity.y > -1.0 / 1000.0)
        velocity.y = 0.0f;
    }
    this.rb2d.velocity = velocity;
  }
}
