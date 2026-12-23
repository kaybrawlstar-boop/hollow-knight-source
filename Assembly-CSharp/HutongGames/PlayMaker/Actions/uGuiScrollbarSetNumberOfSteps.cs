// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiScrollbarSetNumberOfSteps
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the number of distinct scroll positions allowed of a uGui Scrollbar component.")]
public class uGuiScrollbarSetNumberOfSteps : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Scrollbar))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Scrollbar UGui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The number of distinct scroll positions allowed of the uGui Scrollbar component.")]
  public FsmInt value;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private Scrollbar _scrollbar;
  private int _originalValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.value = (FsmInt) null;
    this.resetOnExit = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._scrollbar = ownerDefaultTarget.GetComponent<Scrollbar>();
    if (this.resetOnExit.Value)
      this._originalValue = this._scrollbar.numberOfSteps;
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
    this._scrollbar.numberOfSteps = this.value.Value;
  }

  public override void OnExit()
  {
    if ((Object) this._scrollbar == (Object) null || !this.resetOnExit.Value)
      return;
    this._scrollbar.numberOfSteps = this._originalValue;
  }
}
