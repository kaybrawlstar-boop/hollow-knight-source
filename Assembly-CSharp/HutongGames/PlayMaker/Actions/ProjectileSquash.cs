// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ProjectileSquash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Squash projectile to match speed")]
public class ProjectileSquash : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Increase this value to make the object's stretch more pronounced")]
  public FsmFloat stretchFactor = (FsmFloat) 1.4f;
  [HutongGames.PlayMaker.Tooltip("Minimum scale value for X.")]
  public float stretchMinX = 0.5f;
  [HutongGames.PlayMaker.Tooltip("Maximum scale value for Y")]
  public float stretchMaxY = 2f;
  [HutongGames.PlayMaker.Tooltip("After other calculations, multiply scale by this modifier.")]
  public FsmFloat scaleModifier;
  public bool everyFrame;
  private FsmGameObject target;
  private float stretchX = 1f;
  private float stretchY = 1f;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.scaleModifier = (FsmFloat) 1f;
    this.everyFrame = false;
    this.stretchX = 1f;
    this.stretchY = 1f;
  }

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.target = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.DoStretch();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnFixedUpdate() => this.DoStretch();

  private void DoStretch()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 velocity = this.rb2d.velocity;
    this.stretchY = (float) (1.0 - (double) velocity.magnitude * (double) this.stretchFactor.Value * 0.0099999997764825821);
    velocity = this.rb2d.velocity;
    this.stretchX = (float) (1.0 + (double) velocity.magnitude * (double) this.stretchFactor.Value * 0.0099999997764825821);
    if ((double) this.stretchX < (double) this.stretchMinX)
      this.stretchX = this.stretchMinX;
    if ((double) this.stretchY > (double) this.stretchMaxY)
      this.stretchY = this.stretchMaxY;
    this.stretchY *= this.scaleModifier.Value;
    this.stretchX *= this.scaleModifier.Value;
    this.target.Value.transform.localScale = new Vector3(this.stretchX, this.stretchY, this.target.Value.transform.localScale.z);
  }
}
