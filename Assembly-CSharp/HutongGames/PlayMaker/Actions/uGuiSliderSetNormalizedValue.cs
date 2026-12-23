// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSliderSetNormalizedValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the normalized value ( between 0 and 1) of a UGui Slider component.")]
public class uGuiSliderSetNormalizedValue : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Slider))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the slider UGui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HasFloatSlider(0.0f, 1f)]
  [HutongGames.PlayMaker.Tooltip("The normalized value ( between 0 and 1) of the UGui slider component.")]
  public FsmFloat value;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private Slider _slider;
  private float _originalValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.value = (FsmFloat) null;
    this.resetOnExit = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._slider = ownerDefaultTarget.GetComponent<Slider>();
    if (this.resetOnExit.Value)
      this._originalValue = this._slider.normalizedValue;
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
    this._slider.normalizedValue = this.value.Value;
  }

  public override void OnExit()
  {
    if ((Object) this._slider == (Object) null || !this.resetOnExit.Value)
      return;
    this._slider.normalizedValue = this._originalValue;
  }
}
