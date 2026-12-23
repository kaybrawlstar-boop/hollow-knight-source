// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AnimateRect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("AnimateVariables")]
[HutongGames.PlayMaker.Tooltip("Animates the value of a Rect Variable using an Animation Curve.")]
public class AnimateRect : AnimateFsmAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmRect rectVariable;
  [RequiredField]
  public FsmAnimationCurve curveX;
  [HutongGames.PlayMaker.Tooltip("Calculation lets you set a type of curve deformation that will be applied to rectVariable.x.")]
  public AnimateFsmAction.Calculation calculationX;
  [RequiredField]
  public FsmAnimationCurve curveY;
  [HutongGames.PlayMaker.Tooltip("Calculation lets you set a type of curve deformation that will be applied to rectVariable.y.")]
  public AnimateFsmAction.Calculation calculationY;
  [RequiredField]
  public FsmAnimationCurve curveW;
  [HutongGames.PlayMaker.Tooltip("Calculation lets you set a type of curve deformation that will be applied to rectVariable.width.")]
  public AnimateFsmAction.Calculation calculationW;
  [RequiredField]
  public FsmAnimationCurve curveH;
  [HutongGames.PlayMaker.Tooltip("Calculation lets you set a type of curve deformation that will be applied to rectVariable.height.")]
  public AnimateFsmAction.Calculation calculationH;
  private bool finishInNextStep;

  public override void Reset()
  {
    base.Reset();
    FsmRect fsmRect = new FsmRect();
    fsmRect.UseVariable = true;
    this.rectVariable = fsmRect;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    this.finishInNextStep = false;
    this.resultFloats = new float[4];
    this.fromFloats = new float[4];
    float[] fromFloats1 = this.fromFloats;
    Rect rect;
    double num1;
    if (!this.rectVariable.IsNone)
    {
      rect = this.rectVariable.Value;
      num1 = (double) rect.x;
    }
    else
      num1 = 0.0;
    fromFloats1[0] = (float) num1;
    float[] fromFloats2 = this.fromFloats;
    double num2;
    if (!this.rectVariable.IsNone)
    {
      rect = this.rectVariable.Value;
      num2 = (double) rect.y;
    }
    else
      num2 = 0.0;
    fromFloats2[1] = (float) num2;
    float[] fromFloats3 = this.fromFloats;
    double num3;
    if (!this.rectVariable.IsNone)
    {
      rect = this.rectVariable.Value;
      num3 = (double) rect.width;
    }
    else
      num3 = 0.0;
    fromFloats3[2] = (float) num3;
    float[] fromFloats4 = this.fromFloats;
    double num4;
    if (!this.rectVariable.IsNone)
    {
      rect = this.rectVariable.Value;
      num4 = (double) rect.height;
    }
    else
      num4 = 0.0;
    fromFloats4[3] = (float) num4;
    this.curves = new AnimationCurve[4];
    this.curves[0] = this.curveX.curve;
    this.curves[1] = this.curveY.curve;
    this.curves[2] = this.curveW.curve;
    this.curves[3] = this.curveH.curve;
    this.calculations = new AnimateFsmAction.Calculation[4];
    this.calculations[0] = this.calculationX;
    this.calculations[1] = this.calculationY;
    this.calculations[2] = this.calculationW;
    this.calculations[3] = this.calculationH;
    this.Init();
    if ((double) Math.Abs(this.delay.Value) >= 0.0099999997764825821)
      return;
    this.UpdateVariableValue();
  }

  private void UpdateVariableValue()
  {
    if (this.rectVariable.IsNone)
      return;
    this.rectVariable.Value = new Rect(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2], this.resultFloats[3]);
  }

  public override void OnUpdate()
  {
    base.OnUpdate();
    if (this.isRunning)
      this.UpdateVariableValue();
    if (this.finishInNextStep && !this.looping)
    {
      this.Finish();
      this.Fsm.Event(this.finishEvent);
    }
    if (!this.finishAction || this.finishInNextStep)
      return;
    this.UpdateVariableValue();
    this.finishInNextStep = true;
  }
}
