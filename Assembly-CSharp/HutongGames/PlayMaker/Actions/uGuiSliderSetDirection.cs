// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSliderSetDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the direction of a UGui Slider component.")]
public class uGuiSliderSetDirection : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Slider))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the slider UGui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The direction of the UGui slider component.")]
  public Slider.Direction direction;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  private Slider _slider;
  private Slider.Direction _originalValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.direction = Slider.Direction.LeftToRight;
    this.resetOnExit = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._slider = ownerDefaultTarget.GetComponent<Slider>();
    if (this.resetOnExit.Value)
      this._originalValue = this._slider.direction;
    this.DoSetValue();
  }

  private void DoSetValue()
  {
    if (!((Object) this._slider != (Object) null))
      return;
    this._slider.direction = this.direction;
  }

  public override void OnExit()
  {
    if ((Object) this._slider == (Object) null || !this.resetOnExit.Value)
      return;
    this._slider.direction = this._originalValue;
  }
}
