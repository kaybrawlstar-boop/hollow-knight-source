// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiTextSetText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the text value of a UGui Text component.")]
public class uGuiTextSetText : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Text))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the text ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.TextArea)]
  [HutongGames.PlayMaker.Tooltip("The text of the UGui Text component.")]
  public FsmString text;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private Text _text;
  private string _originalString;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.text = (FsmString) null;
    this.resetOnExit = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._text = ownerDefaultTarget.GetComponent<Text>();
    if (this.resetOnExit.Value)
      this._originalString = this._text.text;
    this.DoSetTextValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetTextValue();

  private void DoSetTextValue()
  {
    if (!((Object) this._text != (Object) null))
      return;
    this._text.text = this.text.Value;
  }

  public override void OnExit()
  {
    if ((Object) this._text == (Object) null || !this.resetOnExit.Value)
      return;
    this._text.text = this._originalString;
  }
}
