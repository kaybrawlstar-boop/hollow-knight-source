// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetCollision2dInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Gets info on the last collision 2D event and store in variables. See Unity and PlayMaker docs on Unity 2D physics.")]
public class GetCollision2dInfo : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the GameObject hit.")]
  public FsmGameObject gameObjectHit;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the relative velocity of the collision.")]
  public FsmVector3 relativeVelocity;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the relative speed of the collision. Useful for controlling reactions. E.g., selecting an appropriate sound fx.")]
  public FsmFloat relativeSpeed;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the world position of the collision contact. Useful for spawning effects etc.")]
  public FsmVector3 contactPoint;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the collision normal vector. Useful for aligning spawned effects etc.")]
  public FsmVector3 contactNormal;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The number of separate shaped regions in the collider.")]
  public FsmInt shapeCount;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the name of the physics 2D material of the colliding GameObject. Useful for triggering different effects. Audio, particles...")]
  public FsmString physics2dMaterialName;

  public override void Reset()
  {
    this.gameObjectHit = (FsmGameObject) null;
    this.relativeVelocity = (FsmVector3) null;
    this.relativeSpeed = (FsmFloat) null;
    this.contactPoint = (FsmVector3) null;
    this.contactNormal = (FsmVector3) null;
    this.shapeCount = (FsmInt) null;
    this.physics2dMaterialName = (FsmString) null;
  }

  private void StoreCollisionInfo()
  {
    if (this.Fsm.Collision2DInfo == null)
      return;
    this.gameObjectHit.Value = this.Fsm.Collision2DInfo.gameObject;
    this.relativeSpeed.Value = this.Fsm.Collision2DInfo.relativeVelocity.magnitude;
    this.relativeVelocity.Value = (Vector3) this.Fsm.Collision2DInfo.relativeVelocity;
    this.physics2dMaterialName.Value = (Object) this.Fsm.Collision2DInfo.collider.sharedMaterial != (Object) null ? this.Fsm.Collision2DInfo.collider.sharedMaterial.name : "";
    this.shapeCount.Value = this.Fsm.Collision2DInfo.collider.shapeCount;
    if (this.Fsm.Collision2DInfo.contacts == null || this.Fsm.Collision2DInfo.contacts.Length == 0)
      return;
    this.contactPoint.Value = (Vector3) this.Fsm.Collision2DInfo.contacts[0].point;
    this.contactNormal.Value = (Vector3) this.Fsm.Collision2DInfo.contacts[0].normal;
  }

  public override void OnEnter()
  {
    this.StoreCollisionInfo();
    this.Finish();
  }
}
