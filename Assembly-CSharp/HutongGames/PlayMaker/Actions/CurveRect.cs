// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CurveRect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("AnimateVariables")]
[HutongGames.PlayMaker.Tooltip("Animates the value of a Rect Variable FROM-TO with assistance of Deformation Curves.")]
public class CurveRect : CurveFsmAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmRect rectVariable;
  [RequiredField]
  public FsmRect fromValue;
  [RequiredField]
  public FsmRect toValue;
  [RequiredField]
  public FsmAnimationCurve curveX;
  [HutongGames.PlayMaker.Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.x and toValue.x.")]
  public CurveFsmAction.Calculation calculationX;
  [RequiredField]
  public FsmAnimationCurve curveY;
  [HutongGames.PlayMaker.Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.y and toValue.y.")]
  public CurveFsmAction.Calculation calculationY;
  [RequiredField]
  public FsmAnimationCurve curveW;
  [HutongGames.PlayMaker.Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.width and toValue.width.")]
  public CurveFsmAction.Calculation calculationW;
  [RequiredField]
  public FsmAnimationCurve curveH;
  [HutongGames.PlayMaker.Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.height and toValue.height.")]
  public CurveFsmAction.Calculation calculationH;
  private Rect rct;
  private bool finishInNextStep;

  public override void Reset()
  {
    base.Reset();
    FsmRect fsmRect1 = new FsmRect();
    fsmRect1.UseVariable = true;
    this.rectVariable = fsmRect1;
    FsmRect fsmRect2 = new FsmRect();
    fsmRect2.UseVariable = true;
    this.toValue = fsmRect2;
    FsmRect fsmRect3 = new FsmRect();
    fsmRect3.UseVariable = true;
    this.fromValue = fsmRect3;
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
    if (!this.fromValue.IsNone)
    {
      rect = this.fromValue.Value;
      num1 = (double) rect.x;
    }
    else
      num1 = 0.0;
    fromFloats1[0] = (float) num1;
    float[] fromFloats2 = this.fromFloats;
    double num2;
    if (!this.fromValue.IsNone)
    {
      rect = this.fromValue.Value;
      num2 = (double) rect.y;
    }
    else
      num2 = 0.0;
    fromFloats2[1] = (float) num2;
    float[] fromFloats3 = this.fromFloats;
    double num3;
    if (!this.fromValue.IsNone)
    {
      rect = this.fromValue.Value;
      num3 = (double) rect.width;
    }
    else
      num3 = 0.0;
    fromFloats3[2] = (float) num3;
    float[] fromFloats4 = this.fromFloats;
    double num4;
    if (!this.fromValue.IsNone)
    {
      rect = this.fromValue.Value;
      num4 = (double) rect.height;
    }
    else
      num4 = 0.0;
    fromFloats4[3] = (float) num4;
    this.toFloats = new float[4];
    float[] toFloats1 = this.toFloats;
    double num5;
    if (!this.toValue.IsNone)
    {
      rect = this.toValue.Value;
      num5 = (double) rect.x;
    }
    else
      num5 = 0.0;
    toFloats1[0] = (float) num5;
    float[] toFloats2 = this.toFloats;
    double num6;
    if (!this.toValue.IsNone)
    {
      rect = this.toValue.Value;
      num6 = (double) rect.y;
    }
    else
      num6 = 0.0;
    toFloats2[1] = (float) num6;
    float[] toFloats3 = this.toFloats;
    double num7;
    if (!this.toValue.IsNone)
    {
      rect = this.toValue.Value;
      num7 = (double) rect.width;
    }
    else
      num7 = 0.0;
    toFloats3[2] = (float) num7;
    float[] toFloats4 = this.toFloats;
    double num8;
    if (!this.toValue.IsNone)
    {
      rect = this.toValue.Value;
      num8 = (double) rect.height;
    }
    else
      num8 = 0.0;
    toFloats4[3] = (float) num8;
    this.curves = new AnimationCurve[4];
    this.curves[0] = this.curveX.curve;
    this.curves[1] = this.curveY.curve;
    this.curves[2] = this.curveW.curve;
    this.curves[3] = this.curveH.curve;
    this.calculations = new CurveFsmAction.Calculation[4];
    this.calculations[0] = this.calculationX;
    this.calculations[1] = this.calculationY;
    this.calculations[2] = this.calculationW;
    this.calculations[2] = this.calculationH;
    this.Init();
  }

  public override void OnExit()
  {
  }

  public override void OnUpdate()
  {
    base.OnUpdate();
    if (!this.rectVariable.IsNone && this.isRunning)
    {
      this.rct = new Rect(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2], this.resultFloats[3]);
      this.rectVariable.Value = this.rct;
    }
    if (this.finishInNextStep && !this.looping)
    {
      this.Finish();
      if (this.finishEvent != null)
        this.Fsm.Event(this.finishEvent);
    }
    if (!this.finishAction || this.finishInNextStep)
      return;
    if (!this.rectVariable.IsNone)
    {
      this.rct = new Rect(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2], this.resultFloats[3]);
      this.rectVariable.Value = this.rct;
    }
    this.finishInNextStep = true;
  }
}
