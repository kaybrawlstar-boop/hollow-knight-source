// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetFsmArrayItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionTarget(typeof (PlayMakerFSM), "gameObject,fsmName", false)]
[Tooltip("Set an item in an Array Variable in another FSM.")]
public class SetFsmArrayItem : BaseFsmVariableIndexAction
{
  [RequiredField]
  [Tooltip("The GameObject that owns the FSM.")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.FsmName)]
  [Tooltip("Optional name of FSM on Game Object.")]
  public FsmString fsmName;
  [RequiredField]
  [UIHint(UIHint.FsmArray)]
  [Tooltip("The name of the FSM variable.")]
  public FsmString variableName;
  [Tooltip("The index into the array.")]
  public FsmInt index;
  [RequiredField]
  [Tooltip("Set the value of the array at the specified index.")]
  public FsmVar value;
  [Tooltip("Repeat every frame. Useful if the value is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.fsmName = (FsmString) "";
    this.value = (FsmVar) null;
  }

  public override void OnEnter()
  {
    this.DoSetFsmArray();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void DoSetFsmArray()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.fsmName.Value))
      return;
    FsmArray fsmArray = this.fsm.FsmVariables.GetFsmArray(this.variableName.Value);
    if (fsmArray != null)
    {
      if (this.index.Value < 0 || this.index.Value >= fsmArray.Length)
      {
        this.Fsm.Event(this.indexOutOfRange);
        this.Finish();
      }
      else if (fsmArray.ElementType == this.value.NamedVar.VariableType)
      {
        this.value.UpdateValue();
        fsmArray.Set(this.index.Value, this.value.GetValue());
      }
      else
        this.LogWarning("Incompatible variable type: " + this.variableName.Value);
    }
    else
      this.DoVariableNotFound(this.variableName.Value);
  }

  public override void OnUpdate() => this.DoSetFsmArray();
}
