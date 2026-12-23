// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiScrollbarSetDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the direction of a UGui Scrollbar component.")]
public class uGuiScrollbarSetDirection : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Scrollbar))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Scrollbar UGui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The direction of the UGui Scrollbar component.")]
  public Scrollbar.Direction direction;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  private Scrollbar _scrollbar;
  private Scrollbar.Direction _originalValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.direction = Scrollbar.Direction.LeftToRight;
    this.resetOnExit = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._scrollbar = ownerDefaultTarget.GetComponent<Scrollbar>();
    if (this.resetOnExit.Value)
      this._originalValue = this._scrollbar.direction;
    this.DoSetValue();
    this.Finish();
  }

  private void DoSetValue()
  {
    if (!((Object) this._scrollbar != (Object) null))
      return;
    this._scrollbar.direction = this.direction;
  }

  public override void OnExit()
  {
    if ((Object) this._scrollbar == (Object) null || !this.resetOnExit.Value)
      return;
    this._scrollbar.direction = this._originalValue;
  }
}
