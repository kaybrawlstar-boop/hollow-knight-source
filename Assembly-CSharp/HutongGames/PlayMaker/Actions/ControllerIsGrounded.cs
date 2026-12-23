// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ControllerIsGrounded
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Character)]
[HutongGames.PlayMaker.Tooltip("Tests if a Character Controller on a Game Object was touching the ground during the last move.")]
public class ControllerIsGrounded : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (CharacterController))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to check.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Event to send if touching the ground.")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send if not touching the ground.")]
  public FsmEvent falseEvent;
  [HutongGames.PlayMaker.Tooltip("Store the result in a bool variable.")]
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;
  private GameObject previousGo;
  private CharacterController controller;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoControllerIsGrounded();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoControllerIsGrounded();

  private void DoControllerIsGrounded()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    if ((Object) ownerDefaultTarget != (Object) this.previousGo)
    {
      this.controller = ownerDefaultTarget.GetComponent<CharacterController>();
      this.previousGo = ownerDefaultTarget;
    }
    if ((Object) this.controller == (Object) null)
      return;
    bool isGrounded = this.controller.isGrounded;
    this.storeResult.Value = isGrounded;
    this.Fsm.Event(isGrounded ? this.trueEvent : this.falseEvent);
  }
}
