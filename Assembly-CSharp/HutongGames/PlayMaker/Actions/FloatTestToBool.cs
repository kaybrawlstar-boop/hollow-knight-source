// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FloatTestToBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Set bools based on the comparison of 2 Floats.")]
public class FloatTestToBool : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The first float variable.")]
  public FsmFloat float1;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The second float variable.")]
  public FsmFloat float2;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Tolerance for the Equal test (almost equal).")]
  public FsmFloat tolerance;
  [HutongGames.PlayMaker.Tooltip("Bool set if Float 1 equals Float 2")]
  [UIHint(UIHint.Variable)]
  public FsmBool equalBool;
  [HutongGames.PlayMaker.Tooltip("Bool set if Float 1 is less than Float 2")]
  [UIHint(UIHint.Variable)]
  public FsmBool lessThanBool;
  [HutongGames.PlayMaker.Tooltip("Bool set if Float 1 is greater than Float 2")]
  [UIHint(UIHint.Variable)]
  public FsmBool greaterThanBool;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if the variables are changing and you're waiting for a particular result.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.float1 = (FsmFloat) 0.0f;
    this.float2 = (FsmFloat) 0.0f;
    this.tolerance = (FsmFloat) 0.0f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoCompare();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoCompare();

  private void DoCompare()
  {
    this.equalBool.Value = (double) Mathf.Abs(this.float1.Value - this.float2.Value) <= (double) this.tolerance.Value;
    this.lessThanBool.Value = (double) this.float1.Value < (double) this.float2.Value;
    if ((double) this.float1.Value > (double) this.float2.Value)
      this.greaterThanBool.Value = true;
    else
      this.greaterThanBool.Value = false;
  }
}
