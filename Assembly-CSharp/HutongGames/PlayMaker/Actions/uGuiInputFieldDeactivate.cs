// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldDeactivate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Deactivate to begin processing Events for a UGui InputField component. Optionally Activate on state exit")]
public class uGuiInputFieldDeactivate : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (InputField))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the InputField ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Activate when exiting this state.")]
  public FsmBool activateOnExit;
  private InputField _inputField;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.activateOnExit = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._inputField = ownerDefaultTarget.GetComponent<InputField>();
    this.DoAction();
    this.Finish();
  }

  private void DoAction()
  {
    if (!((Object) this._inputField != (Object) null))
      return;
    this._inputField.DeactivateInputField();
  }

  public override void OnExit()
  {
    if ((Object) this._inputField == (Object) null || !this.activateOnExit.Value)
      return;
    this._inputField.ActivateInputField();
  }
}
