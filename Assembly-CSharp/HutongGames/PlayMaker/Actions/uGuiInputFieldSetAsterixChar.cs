// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldSetAsterixChar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the Asterix Character of a UGui InputField component.")]
public class uGuiInputFieldSetAsterixChar : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (InputField))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the InputField ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.TextArea)]
  [HutongGames.PlayMaker.Tooltip("The asterix Character used for password field type of the UGui InputField component. Only the first character will be used, the rest of the string will be ignored")]
  public FsmString asterixChar;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  private InputField _inputField;
  private char _originalValue;
  private static char __char__ = ' ';

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.asterixChar = (FsmString) "*";
    this.resetOnExit = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._inputField = ownerDefaultTarget.GetComponent<InputField>();
    if (this.resetOnExit.Value)
      this._originalValue = this._inputField.asteriskChar;
    this.DoSetValue();
    this.Finish();
  }

  private void DoSetValue()
  {
    char ch = uGuiInputFieldSetAsterixChar.__char__;
    if (this.asterixChar.Value.Length > 0)
      ch = this.asterixChar.Value[0];
    if (!((Object) this._inputField != (Object) null))
      return;
    this._inputField.asteriskChar = ch;
  }

  public override void OnExit()
  {
    if ((Object) this._inputField == (Object) null || !this.resetOnExit.Value)
      return;
    this._inputField.asteriskChar = this._originalValue;
  }
}
