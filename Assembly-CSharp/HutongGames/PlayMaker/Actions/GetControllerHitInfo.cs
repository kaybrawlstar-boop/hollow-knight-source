// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetControllerHitInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Character)]
[Tooltip("Gets info on the last Character Controller collision and store in variables.")]
public class GetControllerHitInfo : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the GameObject hit in the last collision.")]
  public FsmGameObject gameObjectHit;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the contact point of the last collision in world coordinates.")]
  public FsmVector3 contactPoint;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the normal of the last collision.")]
  public FsmVector3 contactNormal;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the direction of the last move before the collision.")]
  public FsmVector3 moveDirection;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the distance of the last move before the collision.")]
  public FsmFloat moveLength;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the physics material of the Game Object Hit. Useful for triggering different effects. Audio, particles...")]
  public FsmString physicsMaterialName;

  public override void Reset()
  {
    this.gameObjectHit = (FsmGameObject) null;
    this.contactPoint = (FsmVector3) null;
    this.contactNormal = (FsmVector3) null;
    this.moveDirection = (FsmVector3) null;
    this.moveLength = (FsmFloat) null;
    this.physicsMaterialName = (FsmString) null;
  }

  public override void OnPreprocess() => this.Fsm.HandleControllerColliderHit = true;

  private void StoreTriggerInfo()
  {
    if (this.Fsm.ControllerCollider == null)
      return;
    this.gameObjectHit.Value = this.Fsm.ControllerCollider.gameObject;
    this.contactPoint.Value = this.Fsm.ControllerCollider.point;
    this.contactNormal.Value = this.Fsm.ControllerCollider.normal;
    this.moveDirection.Value = this.Fsm.ControllerCollider.moveDirection;
    this.moveLength.Value = this.Fsm.ControllerCollider.moveLength;
    this.physicsMaterialName.Value = this.Fsm.ControllerCollider.collider.material.name;
  }

  public override void OnEnter()
  {
    this.StoreTriggerInfo();
    this.Finish();
  }

  public override string ErrorCheck() => ActionHelpers.CheckOwnerPhysicsSetup(this.Owner);
}
