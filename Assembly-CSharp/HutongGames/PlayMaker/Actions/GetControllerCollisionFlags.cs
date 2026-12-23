// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetControllerCollisionFlags
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Character)]
[HutongGames.PlayMaker.Tooltip("Gets the Collision Flags from a Character Controller on a Game Object. Collision flags give you a broad overview of where the character collided with any other object.")]
public class GetControllerCollisionFlags : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (CharacterController))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with a Character Controller component.")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("True if the Character Controller capsule is on the ground")]
  public FsmBool isGrounded;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("True if no collisions in last move.")]
  public FsmBool none;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("True if the Character Controller capsule was hit on the sides.")]
  public FsmBool sides;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("True if the Character Controller capsule was hit from above.")]
  public FsmBool above;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("True if the Character Controller capsule was hit from below.")]
  public FsmBool below;
  private GameObject previousGo;
  private CharacterController controller;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isGrounded = (FsmBool) null;
    this.none = (FsmBool) null;
    this.sides = (FsmBool) null;
    this.above = (FsmBool) null;
    this.below = (FsmBool) null;
  }

  public override void OnUpdate()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    if ((Object) ownerDefaultTarget != (Object) this.previousGo)
    {
      this.controller = ownerDefaultTarget.GetComponent<CharacterController>();
      this.previousGo = ownerDefaultTarget;
    }
    if (!((Object) this.controller != (Object) null))
      return;
    this.isGrounded.Value = this.controller.isGrounded;
    this.none.Value = (this.controller.collisionFlags & CollisionFlags.None) != 0;
    this.sides.Value = (this.controller.collisionFlags & CollisionFlags.Sides) != 0;
    this.above.Value = (this.controller.collisionFlags & CollisionFlags.Above) != 0;
    this.below.Value = (this.controller.collisionFlags & CollisionFlags.Below) != 0;
  }
}
