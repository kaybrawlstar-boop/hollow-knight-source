// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldScreenToLocal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Rebuild a UGui InputField component.")]
public class uGuiInputFieldScreenToLocal : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (InputField))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the InputField ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The screen position")]
  public FsmVector2 screen;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The resulting local position")]
  public FsmVector2 local;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private InputField _inputField;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.screen = (FsmVector2) null;
    this.local = (FsmVector2) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._inputField = ownerDefaultTarget.GetComponent<InputField>();
    this.DoAction();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoAction();

  private void DoAction()
  {
    if (!((Object) this._inputField != (Object) null))
      return;
    this.local.Value = this._inputField.ScreenToLocal(this.screen.Value);
  }
}
