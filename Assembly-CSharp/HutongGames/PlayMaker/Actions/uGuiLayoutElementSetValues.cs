// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiLayoutElementSetValues
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets various values of a UGui Layout Element component.")]
public class uGuiLayoutElementSetValues : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (LayoutElement))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Layout Element component.")]
  public FsmOwnerDefault gameObject;
  [ActionSection("Values")]
  [HutongGames.PlayMaker.Tooltip("The minimum width this layout element should have.")]
  public FsmFloat minWidth;
  [HutongGames.PlayMaker.Tooltip("The minimum height this layout element should have.")]
  public FsmFloat minHeight;
  [HutongGames.PlayMaker.Tooltip("The preferred width this layout element should have before additional available width is allocated.")]
  public FsmFloat preferredWidth;
  [HutongGames.PlayMaker.Tooltip("The preferred height this layout element should have before additional available height is allocated.")]
  public FsmFloat preferredHeight;
  [HutongGames.PlayMaker.Tooltip("The relative amount of additional available width this layout element should fill out relative to its siblings.")]
  public FsmFloat flexibleWidth;
  [HutongGames.PlayMaker.Tooltip("The relative amount of additional available height this layout element should fill out relative to its siblings.")]
  public FsmFloat flexibleHeight;
  [ActionSection("Options")]
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private LayoutElement _layoutElement;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.minWidth = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.minHeight = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.preferredWidth = fsmFloat3;
    FsmFloat fsmFloat4 = new FsmFloat();
    fsmFloat4.UseVariable = true;
    this.preferredHeight = fsmFloat4;
    FsmFloat fsmFloat5 = new FsmFloat();
    fsmFloat5.UseVariable = true;
    this.flexibleWidth = fsmFloat5;
    FsmFloat fsmFloat6 = new FsmFloat();
    fsmFloat6.UseVariable = true;
    this.flexibleHeight = fsmFloat6;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._layoutElement = ownerDefaultTarget.GetComponent<LayoutElement>();
    this.DoSetValues();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetValues();

  private void DoSetValues()
  {
    if (!((Object) this._layoutElement != (Object) null))
      return;
    if (!this.minWidth.IsNone)
      this._layoutElement.minWidth = this.minWidth.Value;
    if (!this.minHeight.IsNone)
      this._layoutElement.minHeight = this.minHeight.Value;
    if (!this.preferredWidth.IsNone)
      this._layoutElement.preferredWidth = this.preferredWidth.Value;
    if (!this.preferredHeight.IsNone)
      this._layoutElement.preferredHeight = this.preferredHeight.Value;
    if (!this.flexibleWidth.IsNone)
      this._layoutElement.flexibleWidth = this.flexibleWidth.Value;
    if (this.flexibleHeight.IsNone)
      return;
    this._layoutElement.flexibleHeight = this.flexibleHeight.Value;
  }
}
