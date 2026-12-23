// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSliderGetWholeNumbers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the wholeNumbers property of a UGui Slider component. If true, the slider is constrained to integer values")]
public class uGuiSliderGetWholeNumbers : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Slider))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the slider UGui component.")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Is the slider constrained to integer values?")]
  public FsmBool wholeNumbers;
  [HutongGames.PlayMaker.Tooltip("Event sent if slider is showing integers")]
  public FsmEvent isShowingWholeNumbersEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if slider is showing floats")]
  public FsmEvent isNotShowingWholeNumbersEvent;
  private Slider _slider;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isShowingWholeNumbersEvent = (FsmEvent) null;
    this.isNotShowingWholeNumbersEvent = (FsmEvent) null;
    this.wholeNumbers = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._slider = ownerDefaultTarget.GetComponent<Slider>();
    this.DoGetValue();
    this.Finish();
  }

  private void DoGetValue()
  {
    bool flag = false;
    if ((Object) this._slider != (Object) null)
      flag = this._slider.wholeNumbers;
    this.wholeNumbers.Value = flag;
    if (flag)
      this.Fsm.Event(this.isShowingWholeNumbersEvent);
    else
      this.Fsm.Event(this.isNotShowingWholeNumbersEvent);
  }
}
