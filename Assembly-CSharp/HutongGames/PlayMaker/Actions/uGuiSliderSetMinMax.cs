// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSliderSetMinMax
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the minimum and maximum limits for the value of a UGui Slider component. Optionally resets on exit")]
public class uGuiSliderSetMinMax : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Slider))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the slider UGui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The minimum value of the UGui slider component. Leave to none for no effect")]
  public FsmFloat minValue;
  [HutongGames.PlayMaker.Tooltip("The maximum value of the UGui slider component. Leave to none for no effect")]
  public FsmFloat maxValue;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private Slider _slider;
  private float _originalMinValue;
  private float _originalMaxValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.minValue = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.maxValue = fsmFloat2;
    this.resetOnExit = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._slider = ownerDefaultTarget.GetComponent<Slider>();
    if (this.resetOnExit.Value)
    {
      this._originalMinValue = this._slider.minValue;
      this._originalMaxValue = this._slider.maxValue;
    }
    this.DoSetValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetValue();

  private void DoSetValue()
  {
    if (!((Object) this._slider != (Object) null))
      return;
    if (!this.minValue.IsNone)
      this._slider.minValue = this.minValue.Value;
    if (this.maxValue.IsNone)
      return;
    this._slider.maxValue = this.maxValue.Value;
  }

  public override void OnExit()
  {
    if ((Object) this._slider == (Object) null || !this.resetOnExit.Value)
      return;
    this._slider.minValue = this._originalMinValue;
    this._slider.maxValue = this._originalMaxValue;
  }
}
