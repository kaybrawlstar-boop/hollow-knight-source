// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConvertEnumToString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Convert)]
[Tooltip("Converts an Enum value to a String value.")]
public class ConvertEnumToString : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Enum variable to convert.")]
  public FsmEnum enumVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The String variable to store the converted value.")]
  public FsmString stringVariable;
  [Tooltip("Repeat every frame. Useful if the Enum variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.enumVariable = (FsmEnum) null;
    this.stringVariable = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoConvertEnumToString();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoConvertEnumToString();

  private void DoConvertEnumToString()
  {
    this.stringVariable.Value = this.enumVariable.Value != null ? ((object) this.enumVariable.Value).ToString() : "";
  }
}
