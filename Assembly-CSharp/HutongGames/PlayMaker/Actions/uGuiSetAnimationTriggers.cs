// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSetAnimationTriggers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the Animation Triggers of a Selectable Ugui component. Modifications will not be visible if transition is not Animation")]
public class uGuiSetAnimationTriggers : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Selectable))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Selectable ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The normal trigger value. Leave to none for no effect")]
  public FsmString normalTrigger;
  [HutongGames.PlayMaker.Tooltip("The highlighted trigger value. Leave to none for no effect")]
  public FsmString highlightedTrigger;
  [HutongGames.PlayMaker.Tooltip("The pressed trigger value. Leave to none for no effect")]
  public FsmString pressedTrigger;
  [HutongGames.PlayMaker.Tooltip("The disabled trigger value. Leave to none for no effect")]
  public FsmString disabledTrigger;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  private Selectable _selectable;
  private AnimationTriggers _animationTriggers;
  private AnimationTriggers _originalAnimationTriggers;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmString fsmString1 = new FsmString();
    fsmString1.UseVariable = true;
    this.normalTrigger = fsmString1;
    FsmString fsmString2 = new FsmString();
    fsmString2.UseVariable = true;
    this.highlightedTrigger = fsmString2;
    FsmString fsmString3 = new FsmString();
    fsmString3.UseVariable = true;
    this.pressedTrigger = fsmString3;
    FsmString fsmString4 = new FsmString();
    fsmString4.UseVariable = true;
    this.disabledTrigger = fsmString4;
    this.resetOnExit = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._selectable = ownerDefaultTarget.GetComponent<Selectable>();
    if ((Object) this._selectable != (Object) null && this.resetOnExit.Value)
      this._originalAnimationTriggers = this._selectable.animationTriggers;
    this.DoSetValue();
    this.Finish();
  }

  private void DoSetValue()
  {
    if ((Object) this._selectable == (Object) null)
      return;
    this._animationTriggers = this._selectable.animationTriggers;
    if (!this.normalTrigger.IsNone)
      this._animationTriggers.normalTrigger = this.normalTrigger.Value;
    if (!this.highlightedTrigger.IsNone)
      this._animationTriggers.highlightedTrigger = this.highlightedTrigger.Value;
    if (!this.pressedTrigger.IsNone)
      this._animationTriggers.pressedTrigger = this.pressedTrigger.Value;
    if (!this.disabledTrigger.IsNone)
      this._animationTriggers.disabledTrigger = this.disabledTrigger.Value;
    this._selectable.animationTriggers = this._animationTriggers;
  }

  public override void OnExit()
  {
    if ((Object) this._selectable == (Object) null || !this.resetOnExit.Value)
      return;
    this._selectable.animationTriggers = this._originalAnimationTriggers;
  }
}
