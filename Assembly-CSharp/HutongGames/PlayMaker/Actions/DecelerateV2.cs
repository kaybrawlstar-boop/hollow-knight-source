// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DecelerateV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Decelerate X and Y until 0 reached. Multiplies instead of adds.")]
public class DecelerateV2 : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  public FsmFloat deceleration;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.deceleration = (FsmFloat) 0.0f;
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
    if ((double) velocity.x < 0.0)
    {
      velocity.x *= this.deceleration.Value;
      if ((double) velocity.x > 0.0)
        velocity.x = 0.0f;
    }
    else if ((double) velocity.x > 0.0)
    {
      velocity.x *= this.deceleration.Value;
      if ((double) velocity.x < 0.0)
        velocity.x = 0.0f;
    }
    if ((double) velocity.y < 0.0)
    {
      velocity.y *= this.deceleration.Value;
      if ((double) velocity.y > 0.0)
        velocity.y = 0.0f;
    }
    else if ((double) velocity.y > 0.0)
    {
      velocity.y *= this.deceleration.Value;
      if ((double) velocity.y < 0.0)
        velocity.y = 0.0f;
    }
    this.rb2d.velocity = velocity;
  }
}
