// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetFloatToSmallest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Sets the value of a Float Variable to the smallest of two values.")]
public class SetFloatToSmallest : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat floatVariable;
  [RequiredField]
  public FsmFloat value1;
  [RequiredField]
  public FsmFloat value2;
  public bool everyFrame;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.value1 = (FsmFloat) null;
    this.value2 = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.floatVariable.Value = (double) this.value1.Value >= (double) this.value2.Value ? this.value2.Value : this.value1.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if ((double) this.value1.Value < (double) this.value2.Value)
      this.floatVariable.Value = this.value1.Value;
    else
      this.floatVariable.Value = this.value2.Value;
  }
}
