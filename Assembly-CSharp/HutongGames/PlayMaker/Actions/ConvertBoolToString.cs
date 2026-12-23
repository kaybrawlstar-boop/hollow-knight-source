// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConvertBoolToString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Convert)]
[Tooltip("Converts a Bool value to a String value.")]
public class ConvertBoolToString : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Bool variable to test.")]
  public FsmBool boolVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The String variable to set based on the Bool variable value.")]
  public FsmString stringVariable;
  [Tooltip("String value if Bool variable is false.")]
  public FsmString falseString;
  [Tooltip("String value if Bool variable is true.")]
  public FsmString trueString;
  [Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.boolVariable = (FsmBool) null;
    this.stringVariable = (FsmString) null;
    this.falseString = (FsmString) "False";
    this.trueString = (FsmString) "True";
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoConvertBoolToString();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoConvertBoolToString();

  private void DoConvertBoolToString()
  {
    this.stringVariable.Value = this.boolVariable.Value ? this.trueString.Value : this.falseString.Value;
  }
}
