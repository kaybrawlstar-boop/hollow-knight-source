// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ControllerSimpleMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Character)]
[HutongGames.PlayMaker.Tooltip("Moves a Game Object with a Character Controller. Velocity along the y-axis is ignored. Speed is in meters/s. Gravity is automatically applied.")]
public class ControllerSimpleMove : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (CharacterController))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to move.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The movement vector.")]
  public FsmVector3 moveVector;
  [HutongGames.PlayMaker.Tooltip("Multiply the movement vector by a speed factor.")]
  public FsmFloat speed;
  [HutongGames.PlayMaker.Tooltip("Move in local or word space.")]
  public Space space;
  private GameObject previousGo;
  private CharacterController controller;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.moveVector = fsmVector3;
    this.speed = (FsmFloat) 1f;
    this.space = Space.World;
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
    this.controller.SimpleMove((this.space == Space.World ? this.moveVector.Value : ownerDefaultTarget.transform.TransformDirection(this.moveVector.Value)) * this.speed.Value);
  }
}
