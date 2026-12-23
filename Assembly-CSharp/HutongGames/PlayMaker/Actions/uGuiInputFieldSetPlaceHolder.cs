// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldSetPlaceHolder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the playceholder of a UGui InputField component. Optionally reset on exit")]
public class uGuiInputFieldSetPlaceHolder : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (InputField))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the InputField ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [CheckForComponent(typeof (Graphic))]
  [HutongGames.PlayMaker.Tooltip("The placeholder ( any graphic extended uGui Component) for the UGui InputField component.")]
  public FsmGameObject placeholder;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  private InputField _inputField;
  private Graphic _originalValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.placeholder = (FsmGameObject) null;
    this.resetOnExit = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._inputField = ownerDefaultTarget.GetComponent<InputField>();
    if (this.resetOnExit.Value)
      this._originalValue = this._inputField.placeholder;
    this.DoSetValue();
    this.Finish();
  }

  private void DoSetValue()
  {
    if (!((Object) this._inputField != (Object) null))
      return;
    GameObject gameObject = this.placeholder.Value;
    if ((Object) gameObject == (Object) null)
      this._inputField.placeholder = (Graphic) null;
    else
      this._inputField.placeholder = gameObject.GetComponent<Graphic>();
  }

  public override void OnExit()
  {
    if ((Object) this._inputField == (Object) null || !this.resetOnExit.Value)
      return;
    this._inputField.placeholder = this._originalValue;
  }
}
