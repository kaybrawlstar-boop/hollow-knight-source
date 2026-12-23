// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetColorValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Color)]
[Tooltip("Sets the value of a Color Variable.")]
public class SetColorValue : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmColor colorVariable;
  [RequiredField]
  public FsmColor color;
  public bool everyFrame;

  public override void Reset()
  {
    this.colorVariable = (FsmColor) null;
    this.color = (FsmColor) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetColorValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetColorValue();

  private void DoSetColorValue()
  {
    if (this.colorVariable == null)
      return;
    this.colorVariable.Value = this.color.Value;
  }
}
