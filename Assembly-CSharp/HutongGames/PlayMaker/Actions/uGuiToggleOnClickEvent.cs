// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiToggleOnClickEvent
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
[HutongGames.PlayMaker.Tooltip("Fires an event on value changed for a UGui Toggle component. Event bool data will feature the Toggle value")]
public class uGuiToggleOnClickEvent : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Toggle))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Toggle ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Send this event when value changed.")]
  public FsmEvent sendEvent;
  private Toggle _toggle;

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
      this._toggle = ownerDefaultTarget.GetComponent<Toggle>();
      if ((Object) this._toggle != (Object) null)
        this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.DoOnValueChanged));
      else
        this.LogError("Missing UI.Toggle on " + ownerDefaultTarget.name);
    }
    else
      this.LogError("Missing GameObject");
  }

  public override void OnExit()
  {
    if (!((Object) this._toggle != (Object) null))
      return;
    this._toggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.DoOnValueChanged));
  }

  public void DoOnValueChanged(bool value)
  {
    Fsm.EventData.BoolData = value;
    this.Fsm.Event(this.sendEvent);
  }
}
