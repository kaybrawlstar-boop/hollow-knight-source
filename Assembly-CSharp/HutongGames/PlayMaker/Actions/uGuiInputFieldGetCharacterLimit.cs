// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldGetCharacterLimit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the Character Limit value of a UGui InputField component. This is the maximum number of characters that the user can type into the field.")]
public class uGuiInputFieldGetCharacterLimit : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (InputField))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the InputField ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The maximum number of characters that the user can type into the UGui InputField component.")]
  public FsmInt characterLimit;
  [HutongGames.PlayMaker.Tooltip("Event sent if limit is infinite (equal to 0)")]
  public FsmEvent hasNoLimitEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if limit is more than 0")]
  public FsmEvent isLimitedEvent;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame, useful for animation")]
  public bool everyFrame;
  private InputField _inputField;

  public override void Reset()
  {
    this.characterLimit = (FsmInt) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._inputField = ownerDefaultTarget.GetComponent<InputField>();
    this.DoGetValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetValue();

  private void DoGetValue()
  {
    if (!((Object) this._inputField != (Object) null))
      return;
    this.characterLimit.Value = this._inputField.characterLimit;
    if (this._inputField.characterLimit > 0)
      this.Fsm.Event(this.isLimitedEvent);
    else
      this.Fsm.Event(this.hasNoLimitEvent);
  }
}
