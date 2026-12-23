// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiGetIsInteractable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the interactable flag of a Selectable Ugui component.")]
public class uGuiGetIsInteractable : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Selectable))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Selectable ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The Interactable value")]
  [UIHint(UIHint.Variable)]
  public FsmBool isInteractable;
  [HutongGames.PlayMaker.Tooltip("Event sent if Component is Interactable")]
  public FsmEvent isInteractableEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if Component is not Interactable")]
  public FsmEvent isNotInteractableEvent;
  private Selectable _selectable;
  private bool _originalState;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isInteractable = (FsmBool) null;
    this.isInteractableEvent = (FsmEvent) null;
    this.isNotInteractableEvent = (FsmEvent) null;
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
    bool flag = this._selectable.IsInteractable();
    this.isInteractable.Value = flag;
    if (flag)
      this.Fsm.Event(this.isInteractableEvent);
    else
      this.Fsm.Event(this.isNotInteractableEvent);
  }
}
