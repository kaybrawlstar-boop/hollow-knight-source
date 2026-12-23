// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSliderSetIsOn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the isOn property of a UGui Toggle component.")]
public class uGuiSliderSetIsOn : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Toggle))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Toggle UGui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Should the toggle be on?")]
  public FsmBool isOn;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  private Toggle _toggle;
  private bool _originalValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isOn = (FsmBool) null;
    this.resetOnExit = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._toggle = ownerDefaultTarget.GetComponent<Toggle>();
    if (this.resetOnExit.Value)
      this._originalValue = this._toggle.isOn;
    this.DoSetValue();
    this.Finish();
  }

  private void DoSetValue()
  {
    if (!((Object) this._toggle != (Object) null))
      return;
    this._toggle.isOn = this.isOn.Value;
  }

  public override void OnExit()
  {
    if ((Object) this._toggle == (Object) null || !this.resetOnExit.Value)
      return;
    this._toggle.isOn = this._originalValue;
  }
}
