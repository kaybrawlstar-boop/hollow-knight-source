// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetVelocity2dIfFalse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Sets the 2d Velocity of a Game Object. To leave any axis unchanged, set variable to 'None'. NOTE: Game object must have a rigidbody 2D. If the specified bool is true, ignore.")]
public class SetVelocity2dIfFalse : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmVector2 vector;
  public FsmFloat x;
  public FsmFloat y;
  public FsmBool checkBool;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.vector = (FsmVector2) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
    FsmBool fsmBool = new FsmBool();
    fsmBool.UseVariable = true;
    this.checkBool = fsmBool;
    this.everyFrame = false;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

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
    if ((Object) this.rb2d == (Object) null || this.checkBool.Value)
      return;
    Vector2 vector2 = !this.vector.IsNone ? this.vector.Value : this.rb2d.velocity;
    if (!this.x.IsNone)
      vector2.x = this.x.Value;
    if (!this.y.IsNone)
      vector2.y = this.y.Value;
    this.rb2d.velocity = vector2;
    this.rb2d.angularVelocity = 3f;
  }
}
