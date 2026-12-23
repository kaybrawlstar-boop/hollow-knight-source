// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetFsmArray
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionTarget(typeof (PlayMakerFSM), "gameObject,fsmName", false)]
[Tooltip("Copy an Array Variable in another FSM.")]
public class SetFsmArray : BaseFsmVariableAction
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
  [RequiredField]
  [Tooltip("Set the content of the array variable.")]
  [UIHint(UIHint.Variable)]
  public FsmArray setValue;
  [Tooltip("If true, makes copies. if false, values share the same reference and editing one array item value will affect the source and vice versa. Warning, this only affect the current items of the source array. Adding or removing items doesn't affect other FsmArrays.")]
  public bool copyValues;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.fsmName = (FsmString) "";
    this.variableName = (FsmString) null;
    this.setValue = (FsmArray) null;
    this.copyValues = true;
  }

  public override void OnEnter()
  {
    this.DoSetFsmArrayCopy();
    this.Finish();
  }

  private void DoSetFsmArrayCopy()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.fsmName.Value))
      return;
    FsmArray fsmArray = this.fsm.FsmVariables.GetFsmArray(this.variableName.Value);
    if (fsmArray != null)
    {
      if (fsmArray.ElementType != this.setValue.ElementType)
      {
        string[] strArray = new string[5]
        {
          "Can only copy arrays with the same elements type. Found <",
          null,
          null,
          null,
          null
        };
        VariableType elementType = fsmArray.ElementType;
        strArray[1] = elementType.ToString();
        strArray[2] = "> and <";
        elementType = this.setValue.ElementType;
        strArray[3] = elementType.ToString();
        strArray[4] = ">";
        this.LogError(string.Concat(strArray));
      }
      else
      {
        fsmArray.Resize(0);
        if (this.copyValues)
          fsmArray.Values = this.setValue.Values.Clone() as object[];
        else
          fsmArray.Values = this.setValue.Values;
      }
    }
    else
      this.DoVariableNotFound(this.variableName.Value);
  }
}
