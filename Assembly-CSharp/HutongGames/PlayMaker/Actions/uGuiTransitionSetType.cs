// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiTransitionSetType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the transition type of a Selectable Ugui component.")]
public class uGuiTransitionSetType : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Selectable))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Selectable ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The transition value")]
  public Selectable.Transition transition;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  private Selectable _selectable;
  private Selectable.Transition _originalTransition;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.transition = Selectable.Transition.ColorTint;
    this.resetOnExit = (FsmBool) false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._selectable = ownerDefaultTarget.GetComponent<Selectable>();
    if ((Object) this._selectable != (Object) null && this.resetOnExit.Value)
      this._originalTransition = this._selectable.transition;
    this.DoSetValue();
    this.Finish();
  }

  private void DoSetValue()
  {
    if (!((Object) this._selectable != (Object) null))
      return;
    this._selectable.transition = this.transition;
  }

  public override void OnExit()
  {
    if ((Object) this._selectable == (Object) null || !this.resetOnExit.Value)
      return;
    this._selectable.transition = this._originalTransition;
  }
}
