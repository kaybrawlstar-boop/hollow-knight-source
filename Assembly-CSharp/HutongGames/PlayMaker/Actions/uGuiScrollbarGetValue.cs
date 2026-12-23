// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiScrollbarGetValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the value of a UGui Scrollbar component.")]
public class uGuiScrollbarGetValue : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Scrollbar))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Scrollbar UGui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The value of the UGui Scrollbar component.")]
  public FsmFloat value;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private Scrollbar _scrollbar;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.value = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._scrollbar = ownerDefaultTarget.GetComponent<Scrollbar>();
    this.DoGetValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetValue();

  private void DoGetValue()
  {
    if (!((Object) this._scrollbar != (Object) null))
      return;
    this.value.Value = this._scrollbar.value;
  }
}
