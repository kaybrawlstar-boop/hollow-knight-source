// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSliderOnClickEvent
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
[HutongGames.PlayMaker.Tooltip("Fires an event on value changed for a UGui Slider component. Event float data will feature the slider value")]
public class uGuiSliderOnClickEvent : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Slider))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Slider ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Send this event when Clicked.")]
  public FsmEvent sendEvent;
  private Slider _slider;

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
      this._slider = ownerDefaultTarget.GetComponent<Slider>();
      if ((Object) this._slider != (Object) null)
        this._slider.onValueChanged.AddListener(new UnityAction<float>(this.DoOnValueChanged));
      else
        this.LogError("Missing UI.Slider on " + ownerDefaultTarget.name);
    }
    else
      this.LogError("Missing GameObject");
  }

  public override void OnExit()
  {
    if (!((Object) this._slider != (Object) null))
      return;
    this._slider.onValueChanged.RemoveListener(new UnityAction<float>(this.DoOnValueChanged));
  }

  public void DoOnValueChanged(float value)
  {
    Fsm.EventData.FloatData = value;
    this.Fsm.Event(this.sendEvent);
  }
}
