// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiGraphicGetColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the color of a UGui graphic component.")]
public class uGuiGraphicGetColor : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Graphic))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The Color of the UI component")]
  public FsmColor color;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private Graphic _component;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.color = (FsmColor) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._component = ownerDefaultTarget.GetComponent<Graphic>();
    this.DoGetColorValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetColorValue();

  private void DoGetColorValue()
  {
    if (!((Object) this._component != (Object) null))
      return;
    this.color.Value = this._component.color;
  }
}
