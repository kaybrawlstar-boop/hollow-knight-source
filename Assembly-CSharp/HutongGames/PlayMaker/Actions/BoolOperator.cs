// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.BoolOperator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Performs boolean operations on 2 Bool Variables.")]
public class BoolOperator : FsmStateAction
{
  [RequiredField]
  [Tooltip("The first Bool variable.")]
  public FsmBool bool1;
  [RequiredField]
  [Tooltip("The second Bool variable.")]
  public FsmBool bool2;
  [Tooltip("Boolean Operation.")]
  public BoolOperator.Operation operation;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the result in a Bool Variable.")]
  public FsmBool storeResult;
  [Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.bool1 = (FsmBool) false;
    this.bool2 = (FsmBool) false;
    this.operation = BoolOperator.Operation.AND;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoBoolOperator();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoBoolOperator();

  private void DoBoolOperator()
  {
    bool flag1 = this.bool1.Value;
    bool flag2 = this.bool2.Value;
    switch (this.operation)
    {
      case BoolOperator.Operation.AND:
        this.storeResult.Value = flag1 & flag2;
        break;
      case BoolOperator.Operation.NAND:
        this.storeResult.Value = !(flag1 & flag2);
        break;
      case BoolOperator.Operation.OR:
        this.storeResult.Value = flag1 | flag2;
        break;
      case BoolOperator.Operation.XOR:
        this.storeResult.Value = flag1 ^ flag2;
        break;
    }
  }

  public enum Operation
  {
    AND,
    NAND,
    OR,
    XOR,
  }
}
