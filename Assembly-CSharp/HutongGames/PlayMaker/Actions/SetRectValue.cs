// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetRectValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Rect)]
[Tooltip("Sets the value of a Rect Variable.")]
public class SetRectValue : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmRect rectVariable;
  [RequiredField]
  public FsmRect rectValue;
  public bool everyFrame;

  public override void Reset()
  {
    this.rectVariable = (FsmRect) null;
    this.rectValue = (FsmRect) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.rectVariable.Value = this.rectValue.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.rectVariable.Value = this.rectValue.Value;
}
