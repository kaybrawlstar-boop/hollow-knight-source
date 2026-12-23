// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetAngularVelocity2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Sets the Angular Velocity of a Game Object. NOTE: Game object must have a rigidbody 2D.")]
public class SetAngularVelocity2d : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  public FsmFloat angularVelocity;
  public bool everyFrame;

  public override void Reset()
  {
    this.angularVelocity = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.DoSetVelocity();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnFixedUpdate()
  {
    this.DoSetVelocity();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void DoSetVelocity()
  {
    if ((Object) this.rb2d == (Object) null || this.angularVelocity.IsNone)
      return;
    this.rb2d.angularVelocity = this.angularVelocity.Value;
  }
}
