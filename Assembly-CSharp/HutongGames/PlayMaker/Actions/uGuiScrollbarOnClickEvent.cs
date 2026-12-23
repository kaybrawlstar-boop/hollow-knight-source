// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiScrollbarOnClickEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Fires an event on value changed for a UGui Scrollbar component. Event float data will feature the slider value")]
public class uGuiScrollbarOnClickEvent : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Scrollbar))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Scrollbar ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Send this event when Clicked.")]
  public FsmEvent sendEvent;
  private Scrollbar _scrollbar;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.sendEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
    {
      this._scrollbar = ownerDefaultTarget.GetComponent<Scrollbar>();
      if ((Object) this._scrollbar != (Object) null)
        this._scrollbar.onValueChanged.AddListener(new UnityAction<float>(this.DoOnValueChanged));
      else
        this.LogError("Missing UI.Scrollbar on " + ownerDefaultTarget.name);
    }
    else
      this.LogError("Missing GameObject");
  }

  public override void OnExit()
  {
    if (!((Object) this._scrollbar != (Object) null))
      return;
    this._scrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.DoOnValueChanged));
  }

  public void DoOnValueChanged(float value)
  {
    Fsm.EventData.FloatData = value;
    this.Fsm.Event(this.sendEvent);
  }
}
