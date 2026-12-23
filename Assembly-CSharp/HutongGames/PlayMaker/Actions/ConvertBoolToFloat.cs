// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConvertBoolToFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Convert)]
[Tooltip("Converts a Bool value to a Float value.")]
public class ConvertBoolToFloat : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Bool variable to test.")]
  public FsmBool boolVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Float variable to set based on the Bool variable value.")]
  public FsmFloat floatVariable;
  [Tooltip("Float value if Bool variable is false.")]
  public FsmFloat falseValue;
  [Tooltip("Float value if Bool variable is true.")]
  public FsmFloat trueValue;
  [Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.boolVariable = (FsmBool) null;
    this.floatVariable = (FsmFloat) null;
    this.falseValue = (FsmFloat) 0.0f;
    this.trueValue = (FsmFloat) 1f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoConvertBoolToFloat();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoConvertBoolToFloat();

  private void DoConvertBoolToFloat()
  {
    this.floatVariable.Value = this.boolVariable.Value ? this.trueValue.Value : this.falseValue.Value;
  }
}
