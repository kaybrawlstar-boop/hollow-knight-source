// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.KeepFloatPositive
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Sets the value of a Float Variable.")]
public class KeepFloatPositive : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat floatVariable;
  public bool everyFrame;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.KeepPositive();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.KeepPositive();

  private void KeepPositive()
  {
    if ((double) this.floatVariable.Value >= 0.0)
      return;
    this.floatVariable.Value *= -1f;
  }
}
