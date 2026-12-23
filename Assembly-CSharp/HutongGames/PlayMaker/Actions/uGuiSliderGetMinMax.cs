// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSliderGetMinMax
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the minimum and maximum limits for the value of a UGui Slider component.")]
public class uGuiSliderGetMinMax : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Slider))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the slider UGui component.")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The minimum value of the UGui slider component. Leave to none for no effect")]
  public FsmFloat minValue;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The maximum value of the UGui slider component. Leave to none for no effect")]
  public FsmFloat maxValue;
  private Slider _slider;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.minValue = (FsmFloat) null;
    this.maxValue = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._slider = ownerDefaultTarget.GetComponent<Slider>();
    this.DoGetValue();
  }

  private void DoGetValue()
  {
    if (!((Object) this._slider != (Object) null))
      return;
    if (!this.minValue.IsNone)
      this.minValue.Value = this._slider.minValue;
    if (this.maxValue.IsNone)
      return;
    this.maxValue.Value = this._slider.maxValue;
  }
}
