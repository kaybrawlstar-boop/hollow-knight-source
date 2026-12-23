// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.IntTestToBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Set bools based on the comparison of 2 ints.")]
public class IntTestToBool : FsmStateAction
{
  [RequiredField]
  [Tooltip("The first int variable.")]
  public FsmInt int1;
  [RequiredField]
  [Tooltip("The second int variable.")]
  public FsmInt int2;
  [Tooltip("Bool set if Int 1 equals Int 2")]
  [UIHint(UIHint.Variable)]
  public FsmBool equalBool;
  [Tooltip("Bool set if Int 1 is less than Int 2")]
  [UIHint(UIHint.Variable)]
  public FsmBool lessThanBool;
  [Tooltip("Bool set if Int 1 is greater than Int 2")]
  [UIHint(UIHint.Variable)]
  public FsmBool greaterThanBool;
  [Tooltip("Repeat every frame. Useful if the variables are changing and you're waiting for a particular result.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.int1 = (FsmInt) 0;
    this.int2 = (FsmInt) 0;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoCompare();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoCompare();

  private void DoCompare()
  {
    this.equalBool.Value = this.int1.Value == this.int2.Value;
    this.lessThanBool.Value = this.int1.Value < this.int2.Value;
    if (this.int1.Value > this.int2.Value)
      this.greaterThanBool.Value = true;
    else
      this.greaterThanBool.Value = false;
  }
}
