// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConvertIntToString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Convert)]
[Tooltip("Converts an Integer value to a String value with an optional format.")]
public class ConvertIntToString : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Int variable to convert.")]
  public FsmInt intVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("A String variable to store the converted value.")]
  public FsmString stringVariable;
  [Tooltip("Optional Format, allows for leading zeroes. E.g., 0000")]
  public FsmString format;
  [Tooltip("Repeat every frame. Useful if the Int variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.intVariable = (FsmInt) null;
    this.stringVariable = (FsmString) null;
    this.everyFrame = false;
    this.format = (FsmString) null;
  }

  public override void OnEnter()
  {
    this.DoConvertIntToString();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoConvertIntToString();

  private void DoConvertIntToString()
  {
    if (this.format.IsNone || string.IsNullOrEmpty(this.format.Value))
      this.stringVariable.Value = this.intVariable.Value.ToString();
    else
      this.stringVariable.Value = this.intVariable.Value.ToString(this.format.Value);
  }
}
