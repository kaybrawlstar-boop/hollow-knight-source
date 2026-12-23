// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConvertStringToInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Convert)]
[Tooltip("Converts an String value to an Int value.")]
public class ConvertStringToInt : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The String variable to convert to an integer.")]
  public FsmString stringVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the result in an Int variable.")]
  public FsmInt intVariable;
  [Tooltip("Repeat every frame. Useful if the String variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.intVariable = (FsmInt) null;
    this.stringVariable = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoConvertStringToInt();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoConvertStringToInt();

  private void DoConvertStringToInt()
  {
    this.intVariable.Value = int.Parse(this.stringVariable.Value);
  }
}
