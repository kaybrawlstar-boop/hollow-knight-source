// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldOnValueChangeEvent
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
[HutongGames.PlayMaker.Tooltip("Fires an event on value change for a UGui InputField component. Event string data will feature the text value")]
public class uGuiInputFieldOnValueChangeEvent : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (InputField))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the InputField ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Send this event when value changed.")]
  public FsmEvent sendEvent;
  private InputField _inputField;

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
      this._inputField = ownerDefaultTarget.GetComponent<InputField>();
      if ((Object) this._inputField != (Object) null)
        this._inputField.onValueChange.AddListener(new UnityAction<string>(this.DoOnValueChange));
      else
        this.LogError("Missing UI.InputField on " + ownerDefaultTarget.name);
    }
    else
      this.LogError("Missing GameObject");
  }

  public override void OnExit()
  {
    if (!((Object) this._inputField != (Object) null))
      return;
    this._inputField.onValueChange.RemoveListener(new UnityAction<string>(this.DoOnValueChange));
  }

  public void DoOnValueChange(string value)
  {
    Fsm.EventData.StringData = value;
    this.Fsm.Event(this.sendEvent);
  }
}
