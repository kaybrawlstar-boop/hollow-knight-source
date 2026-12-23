// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldGetPlaceHolder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the placeHolder GameObject of a UGui InputField component.")]
public class uGuiInputFieldGetPlaceHolder : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (InputField))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the InputField ui component.")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The placeholder of the UGui InputField component.")]
  public FsmGameObject placeHolder;
  [HutongGames.PlayMaker.Tooltip("true if placeholder is found")]
  public FsmBool placeHolderDefined;
  [HutongGames.PlayMaker.Tooltip("Event sent if no placeholder is defined")]
  public FsmEvent foundEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if a placeholder is defined")]
  public FsmEvent notFoundEvent;
  private InputField _inputField;

  public override void Reset()
  {
    this.placeHolder = (FsmGameObject) null;
    this.placeHolderDefined = (FsmBool) null;
    this.foundEvent = (FsmEvent) null;
    this.notFoundEvent = (FsmEvent) null;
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
    Graphic placeholder = this._inputField.placeholder;
    this.placeHolderDefined.Value = (Object) placeholder != (Object) null;
    if ((Object) placeholder != (Object) null)
    {
      this.placeHolder.Value = placeholder.gameObject;
      this.Fsm.Event(this.foundEvent);
    }
    else
      this.Fsm.Event(this.notFoundEvent);
  }
}
