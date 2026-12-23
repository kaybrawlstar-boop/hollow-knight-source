// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FloatSubtract
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[HutongGames.PlayMaker.Tooltip("Subtracts a value from a Float Variable.")]
public class FloatSubtract : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The float variable to subtract from.")]
  public FsmFloat floatVariable;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Value to subtract from the float variable.")]
  public FsmFloat subtract;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;
  [HutongGames.PlayMaker.Tooltip("Used with Every Frame. Adds the value over one second to make the operation frame rate independent.")]
  public bool perSecond;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.subtract = (FsmFloat) null;
    this.everyFrame = false;
    this.perSecond = false;
  }

  public override void OnEnter()
  {
    this.DoFloatSubtract();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoFloatSubtract();

  private void DoFloatSubtract()
  {
    if (!this.perSecond)
      this.floatVariable.Value -= this.subtract.Value;
    else
      this.floatVariable.Value -= this.subtract.Value * Time.deltaTime;
  }
}
