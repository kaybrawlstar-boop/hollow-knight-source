// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConvertIntToFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Convert)]
[Tooltip("Converts an Integer value to a Float value.")]
public class ConvertIntToFloat : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Integer variable to convert to a float.")]
  public FsmInt intVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the result in a Float variable.")]
  public FsmFloat floatVariable;
  [Tooltip("Repeat every frame. Useful if the Integer variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.intVariable = (FsmInt) null;
    this.floatVariable = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoConvertIntToFloat();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoConvertIntToFloat();

  private void DoConvertIntToFloat() => this.floatVariable.Value = (float) this.intVariable.Value;
}
