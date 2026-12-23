// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FloatInRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Checks whether a float value is within a certain range (inclusive)")]
public class FloatInRange : FsmStateAction
{
  [RequiredField]
  [Tooltip("The float variable to test.")]
  public FsmFloat floatVariable;
  [RequiredField]
  public FsmFloat lowerValue;
  [RequiredField]
  public FsmFloat upperValue;
  [UIHint(UIHint.Variable)]
  public FsmBool boolVariable;
  public FsmEvent trueEvent;
  public FsmEvent falseEvent;
  [Tooltip("Repeat every frame. Useful if the variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.lowerValue = (FsmFloat) null;
    this.upperValue = (FsmFloat) null;
    this.boolVariable = (FsmBool) null;
    this.everyFrame = false;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this.DoFloatRange();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoFloatRange();

  private void DoFloatRange()
  {
    if (this.floatVariable.IsNone)
      return;
    if ((double) this.floatVariable.Value <= (double) this.upperValue.Value && (double) this.floatVariable.Value >= (double) this.lowerValue.Value)
    {
      this.boolVariable.Value = true;
      this.Fsm.Event(this.trueEvent);
    }
    else
    {
      this.boolVariable.Value = false;
      this.Fsm.Event(this.falseEvent);
    }
  }
}
