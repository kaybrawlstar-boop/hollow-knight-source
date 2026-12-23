// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiTextGetText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the text value of a UGui Text component.")]
public class uGuiTextGetText : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Text))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the text ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The text value of the UGui Text component.")]
  public FsmString text;
  [HutongGames.PlayMaker.Tooltip("Runs everyframe. Useful to animate values over time.")]
  public bool everyFrame;
  private Text _text;

  public override void Reset()
  {
    this.text = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._text = ownerDefaultTarget.GetComponent<Text>();
    this.DoGetTextValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetTextValue();

  private void DoGetTextValue()
  {
    if (!((Object) this._text != (Object) null))
      return;
    this.text.Value = this._text.text;
  }
}
