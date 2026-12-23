// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiTransitionGetType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the transition type of a Selectable Ugui component.")]
public class uGuiTransitionGetType : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Selectable))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Selectable ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The transition value")]
  public FsmString transition;
  [HutongGames.PlayMaker.Tooltip("Event sent if transition is ColorTint")]
  public FsmEvent colorTintEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if transition is SpriteSwap")]
  public FsmEvent spriteSwapEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if transition is Animation")]
  public FsmEvent animationEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if transition is none")]
  public FsmEvent noTransitionEvent;
  private Selectable _selectable;
  private Selectable.Transition _originalTransition;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.transition = (FsmString) null;
    this.colorTintEvent = (FsmEvent) null;
    this.spriteSwapEvent = (FsmEvent) null;
    this.animationEvent = (FsmEvent) null;
    this.noTransitionEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._selectable = ownerDefaultTarget.GetComponent<Selectable>();
    this.DoGetValue();
    this.Finish();
  }

  private void DoGetValue()
  {
    if ((Object) this._selectable == (Object) null)
      return;
    this.transition.Value = this._selectable.transition.ToString();
    if (this._selectable.transition == Selectable.Transition.None)
      this.Fsm.Event(this.noTransitionEvent);
    else if (this._selectable.transition == Selectable.Transition.ColorTint)
      this.Fsm.Event(this.colorTintEvent);
    else if (this._selectable.transition == Selectable.Transition.SpriteSwap)
    {
      this.Fsm.Event(this.spriteSwapEvent);
    }
    else
    {
      if (this._selectable.transition != Selectable.Transition.Animation)
        return;
      this.Fsm.Event(this.animationEvent);
    }
  }
}
