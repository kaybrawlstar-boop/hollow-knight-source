// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetFsmVariable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[ActionTarget(typeof (PlayMakerFSM), "gameObject,fsmName", false)]
[HutongGames.PlayMaker.Tooltip("Get the value of a variable in another FSM and store it in a variable of the same name in this FSM.")]
public class GetFsmVariable : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject that owns the FSM")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.FsmName)]
  [HutongGames.PlayMaker.Tooltip("Optional name of FSM on Game Object")]
  public FsmString fsmName;
  [RequiredField]
  [HideTypeFilter]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the value of the FsmVariable")]
  public FsmVar storeValue;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;
  private GameObject cachedGO;
  private PlayMakerFSM sourceFsm;
  private INamedVariable sourceVariable;
  private NamedVariable targetVariable;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.fsmName = (FsmString) "";
    this.storeValue = new FsmVar();
  }

  public override void OnEnter()
  {
    this.InitFsmVar();
    this.DoGetFsmVariable();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetFsmVariable();

  private void InitFsmVar()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null || !((Object) ownerDefaultTarget != (Object) this.cachedGO))
      return;
    this.sourceFsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
    this.sourceVariable = (INamedVariable) this.sourceFsm.FsmVariables.GetVariable(this.storeValue.variableName);
    this.targetVariable = this.Fsm.Variables.GetVariable(this.storeValue.variableName);
    this.storeValue.Type = this.targetVariable.VariableType;
    if (!string.IsNullOrEmpty(this.storeValue.variableName) && this.sourceVariable == null)
      this.LogWarning("Missing Variable: " + this.storeValue.variableName);
    this.cachedGO = ownerDefaultTarget;
  }

  private void DoGetFsmVariable()
  {
    if (this.storeValue.IsNone)
      return;
    this.InitFsmVar();
    this.storeValue.GetValueFrom(this.sourceVariable);
    this.storeValue.ApplyValueTo((INamedVariable) this.targetVariable);
  }
}
