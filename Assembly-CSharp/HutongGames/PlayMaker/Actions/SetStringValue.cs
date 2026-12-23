// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetStringValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[Tooltip("Sets the value of a String Variable.")]
public class SetStringValue : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString stringVariable;
  [UIHint(UIHint.TextArea)]
  public FsmString stringValue;
  public bool everyFrame;

  public override void Reset()
  {
    this.stringVariable = (FsmString) null;
    this.stringValue = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetStringValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetStringValue();

  private void DoSetStringValue()
  {
    if (this.stringVariable == null || this.stringValue == null)
      return;
    this.stringVariable.Value = this.stringValue.Value;
  }
}
