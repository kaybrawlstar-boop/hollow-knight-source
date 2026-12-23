// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetFsmVariables
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[ActionTarget(typeof (PlayMakerFSM), "gameObject,fsmName", false)]
[HutongGames.PlayMaker.Tooltip("Get the values of multiple variables in another FSM and store in variables of the same name in this FSM.")]
public class GetFsmVariables : FsmStateAction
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
  [HutongGames.PlayMaker.Tooltip("Store the values of the FsmVariables")]
  public FsmVar[] getVariables;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;
  private GameObject cachedGO;
  private PlayMakerFSM sourceFsm;
  private INamedVariable[] sourceVariables;
  private NamedVariable[] targetVariables;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.fsmName = (FsmString) "";
    this.getVariables = (FsmVar[]) null;
  }

  private void InitFsmVars()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null || !((Object) ownerDefaultTarget != (Object) this.cachedGO))
      return;
    this.sourceVariables = new INamedVariable[this.getVariables.Length];
    this.targetVariables = new NamedVariable[this.getVariables.Length];
    for (int index = 0; index < this.getVariables.Length; ++index)
    {
      string variableName = this.getVariables[index].variableName;
      this.sourceFsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
      this.sourceVariables[index] = (INamedVariable) this.sourceFsm.FsmVariables.GetVariable(variableName);
      this.targetVariables[index] = this.Fsm.Variables.GetVariable(variableName);
      this.getVariables[index].Type = this.targetVariables[index].VariableType;
      if (!string.IsNullOrEmpty(variableName) && this.sourceVariables[index] == null)
        this.LogWarning("Missing Variable: " + variableName);
      this.cachedGO = ownerDefaultTarget;
    }
  }

  public override void OnEnter()
  {
    this.InitFsmVars();
    this.DoGetFsmVariables();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetFsmVariables();

  private void DoGetFsmVariables()
  {
    this.InitFsmVars();
    for (int index = 0; index < this.getVariables.Length; ++index)
    {
      this.getVariables[index].GetValueFrom(this.sourceVariables[index]);
      this.getVariables[index].ApplyValueTo((INamedVariable) this.targetVariables[index]);
    }
  }
}
