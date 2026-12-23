// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldGetHideMobileInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the hide Mobile Input value of a UGui InputField component.")]
public class uGuiInputFieldGetHideMobileInput : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (InputField))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the InputField ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The hide Mobile flag value of the UGui InputField component.")]
  public FsmBool hideMobileInput;
  [HutongGames.PlayMaker.Tooltip("Event sent if hide mobile input property is true")]
  public FsmEvent mobileInputHiddenEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if hide mobile input property is false")]
  public FsmEvent mobileInputShownEvent;
  private InputField _inputField;

  public override void Reset()
  {
    this.hideMobileInput = (FsmBool) null;
    this.mobileInputHiddenEvent = (FsmEvent) null;
    this.mobileInputShownEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._inputField = ownerDefaultTarget.GetComponent<InputField>();
    this.DoGetValue();
    this.Finish();
  }

  private void DoGetValue()
  {
    if (!((Object) this._inputField != (Object) null))
      return;
    this.hideMobileInput.Value = this._inputField.shouldHideMobileInput;
    if (this._inputField.shouldHideMobileInput)
      this.Fsm.Event(this.mobileInputHiddenEvent);
    else
      this.Fsm.Event(this.mobileInputShownEvent);
  }
}
