// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AddRelativeForce2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Adds a relative 2d force to a Game Object. Use Vector2 variable and/or Float variables for each axis.")]
public class AddRelativeForce2d : ComponentAction<Rigidbody2D>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to apply the force to.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Option for applying the force")]
  public ForceMode2D forceMode;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("A Vector2 force to add. Optionally override any axis with the X, Y parameters.")]
  public FsmVector2 vector;
  [HutongGames.PlayMaker.Tooltip("Force along the X axis. To leave unchanged, set to 'None'.")]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("Force along the Y axis. To leave unchanged, set to 'None'.")]
  public FsmFloat y;
  [HutongGames.PlayMaker.Tooltip("A Vector3 force to add. z is ignored")]
  public FsmVector3 vector3;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.forceMode = ForceMode2D.Force;
    this.vector = (FsmVector2) null;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.vector3 = fsmVector3;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
    this.everyFrame = false;
  }

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.DoAddRelativeForce();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnFixedUpdate() => this.DoAddRelativeForce();

  private void DoAddRelativeForce()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    Vector2 relativeForce = this.vector.IsNone ? new Vector2(this.x.Value, this.y.Value) : this.vector.Value;
    if (!this.vector3.IsNone)
    {
      relativeForce.x = this.vector3.Value.x;
      relativeForce.y = this.vector3.Value.y;
    }
    if (!this.x.IsNone)
      relativeForce.x = this.x.Value;
    if (!this.y.IsNone)
      relativeForce.y = this.y.Value;
    this.rigidbody2d.AddRelativeForce(relativeForce, this.forceMode);
  }
}
