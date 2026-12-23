// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FaceAngleV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Object rotates to face direction it is travelling in.")]
public class FaceAngleV2 : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Offset the angle. If sprite faces right, leave as 0.")]
  public FsmFloat angleOffset;
  [HutongGames.PlayMaker.Tooltip("Use local or world space.")]
  public FsmBool worldSpace;
  public bool everyFrame;
  private FsmGameObject target;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.angleOffset = (FsmFloat) 0.0f;
    this.everyFrame = false;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.target = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.DoAngle();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnFixedUpdate() => this.DoAngle();

  private void DoAngle()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 velocity = this.rb2d.velocity;
    float z = Mathf.Atan2(velocity.y, velocity.x) * 57.2957764f + this.angleOffset.Value;
    if (this.worldSpace.Value)
      this.target.Value.transform.eulerAngles = new Vector3(0.0f, 0.0f, z);
    else
      this.target.Value.transform.localEulerAngles = new Vector3(0.0f, 0.0f, z);
  }
}
