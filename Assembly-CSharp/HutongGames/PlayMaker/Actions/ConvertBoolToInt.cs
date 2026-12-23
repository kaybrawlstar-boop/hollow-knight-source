// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConvertBoolToInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Convert)]
[Tooltip("Converts a Bool value to an Integer value.")]
public class ConvertBoolToInt : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Bool variable to test.")]
  public FsmBool boolVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Integer variable to set based on the Bool variable value.")]
  public FsmInt intVariable;
  [Tooltip("Integer value if Bool variable is false.")]
  public FsmInt falseValue;
  [Tooltip("Integer value if Bool variable is false.")]
  public FsmInt trueValue;
  [Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.boolVariable = (FsmBool) null;
    this.intVariable = (FsmInt) null;
    this.falseValue = (FsmInt) 0;
    this.trueValue = (FsmInt) 1;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoConvertBoolToInt();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoConvertBoolToInt();

  private void DoConvertBoolToInt()
  {
    this.intVariable.Value = this.boolVariable.Value ? this.trueValue.Value : this.falseValue.Value;
  }
}
