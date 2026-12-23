// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiScrollbarSetSize
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the fractional size of the handle of a UGui Scrollbar component. Ranges from 0.0 to 1.0.")]
public class uGuiScrollbarSetSize : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Scrollbar))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Scrollbar UGui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The fractional size of the handle UGui Scrollbar component. Ranges from 0.0 to 1.0.")]
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat value;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private Scrollbar _scrollbar;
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
      this._scrollbar = ownerDefaultTarget.GetComponent<Scrollbar>();
    if (this.resetOnExit.Value)
      this._originalValue = this._scrollbar.size;
    this.DoSetValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetValue();

  private void DoSetValue()
  {
    if (!((Object) this._scrollbar != (Object) null))
      return;
    this._scrollbar.size = this.value.Value;
  }

  public override void OnExit()
  {
    if ((Object) this._scrollbar == (Object) null || !this.resetOnExit.Value)
      return;
    this._scrollbar.size = this._originalValue;
  }
}
