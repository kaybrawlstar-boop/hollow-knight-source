// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiButtonOnClickEvent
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
[HutongGames.PlayMaker.Tooltip("Fires an event on click for a UGui Slider component.")]
public class uGuiButtonOnClickEvent : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Button))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the UGui button component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Send this event when Clicked.")]
  public FsmEvent sendEvent;
  private Button button;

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
      this.button = ownerDefaultTarget.GetComponent<Button>();
      if ((Object) this.button != (Object) null)
        this.button.onClick.AddListener(new UnityAction(this.DoOnClick));
      else
        this.LogError("Missing UI.Button on " + ownerDefaultTarget.name);
    }
    else
      this.LogError("Missing GameObject ");
  }

  public override void OnExit()
  {
    if (!((Object) this.button != (Object) null))
      return;
    this.button.onClick.RemoveListener(new UnityAction(this.DoOnClick));
  }

  public void DoOnClick() => this.Fsm.Event(this.sendEvent);
}
