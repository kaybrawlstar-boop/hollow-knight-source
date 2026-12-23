// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FloatClamp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[HutongGames.PlayMaker.Tooltip("Clamps the value of Float Variable to a Min/Max range.")]
public class FloatClamp : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Float variable to clamp.")]
  public FsmFloat floatVariable;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The minimum value.")]
  public FsmFloat minValue;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The maximum value.")]
  public FsmFloat maxValue;
  [HutongGames.PlayMaker.Tooltip("Repeate every frame. Useful if the float variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.minValue = (FsmFloat) null;
    this.maxValue = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoClamp();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoClamp();

  private void DoClamp()
  {
    this.floatVariable.Value = Mathf.Clamp(this.floatVariable.Value, this.minValue.Value, this.maxValue.Value);
  }
}
