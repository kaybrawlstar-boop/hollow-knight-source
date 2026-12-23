// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetEnumValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Enum)]
[Tooltip("Sets the value of an Enum Variable.")]
public class SetEnumValue : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [Tooltip("The Enum Variable to set.")]
  public FsmEnum enumVariable;
  [MatchFieldType("enumVariable")]
  [Tooltip("The Enum value to set the variable to.")]
  public FsmEnum enumValue;
  [Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.enumVariable = (FsmEnum) null;
    this.enumValue = (FsmEnum) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetEnumValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetEnumValue();

  private void DoSetEnumValue() => this.enumVariable.Value = this.enumValue.Value;
}
