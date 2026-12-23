// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldGetSelectionColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the selection's color of a UGui InputField component. This is the color of the highlighter to show what characters are selected")]
public class uGuiInputFieldGetSelectionColor : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (InputField))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the InputField ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("This is the color of the highlighter to show what characters are selected of the UGui InputField component.")]
  public FsmColor selectionColor;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private InputField _inputField;

  public override void Reset()
  {
    this.selectionColor = (FsmColor) null;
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
    this.selectionColor.Value = this._inputField.selectionColor;
  }
}
