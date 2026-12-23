// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiLayoutElementGetValues
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets various values of a UGui Layout Element component.")]
public class uGuiLayoutElementGetValues : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (LayoutElement))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Layout Element component.")]
  public FsmOwnerDefault gameObject;
  [ActionSection("Values")]
  [HutongGames.PlayMaker.Tooltip("Is this element use Layout constraints")]
  [UIHint(UIHint.Variable)]
  public FsmBool ignoreLayout;
  [HutongGames.PlayMaker.Tooltip("The minimum width enabled state")]
  [UIHint(UIHint.Variable)]
  public FsmBool minWidthEnabled;
  [HutongGames.PlayMaker.Tooltip("The minimum width this layout element should have.")]
  [UIHint(UIHint.Variable)]
  public FsmFloat minWidth;
  [HutongGames.PlayMaker.Tooltip("The minimum height enabled state")]
  [UIHint(UIHint.Variable)]
  public FsmBool minHeightEnabled;
  [HutongGames.PlayMaker.Tooltip("The minimum height this layout element should have.")]
  [UIHint(UIHint.Variable)]
  public FsmFloat minHeight;
  [HutongGames.PlayMaker.Tooltip("The preferred width enabled state")]
  [UIHint(UIHint.Variable)]
  public FsmBool preferredWidthEnabled;
  [HutongGames.PlayMaker.Tooltip("The preferred width this layout element should have before additional available width is allocated.")]
  [UIHint(UIHint.Variable)]
  public FsmFloat preferredWidth;
  [HutongGames.PlayMaker.Tooltip("The preferred height enabled state")]
  [UIHint(UIHint.Variable)]
  public FsmBool preferredHeightEnabled;
  [HutongGames.PlayMaker.Tooltip("The preferred height this layout element should have before additional available height is allocated.")]
  [UIHint(UIHint.Variable)]
  public FsmFloat preferredHeight;
  [HutongGames.PlayMaker.Tooltip("The flexible width enabled state")]
  [UIHint(UIHint.Variable)]
  public FsmBool flexibleWidthEnabled;
  [HutongGames.PlayMaker.Tooltip("The relative amount of additional available width this layout element should fill out relative to its siblings.")]
  [UIHint(UIHint.Variable)]
  public FsmFloat flexibleWidth;
  [HutongGames.PlayMaker.Tooltip("The flexible height enabled state")]
  [UIHint(UIHint.Variable)]
  public FsmBool flexibleHeightEnabled;
  [HutongGames.PlayMaker.Tooltip("The relative amount of additional available height this layout element should fill out relative to its siblings.")]
  [UIHint(UIHint.Variable)]
  public FsmFloat flexibleHeight;
  [ActionSection("Options")]
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private LayoutElement _layoutElement;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.ignoreLayout = (FsmBool) null;
    this.minWidthEnabled = (FsmBool) null;
    this.minHeightEnabled = (FsmBool) null;
    this.preferredWidthEnabled = (FsmBool) null;
    this.preferredHeightEnabled = (FsmBool) null;
    this.flexibleWidthEnabled = (FsmBool) null;
    this.flexibleHeightEnabled = (FsmBool) null;
    this.minWidth = (FsmFloat) null;
    this.minHeight = (FsmFloat) null;
    this.preferredWidth = (FsmFloat) null;
    this.preferredHeight = (FsmFloat) null;
    this.flexibleWidth = (FsmFloat) null;
    this.flexibleHeight = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._layoutElement = ownerDefaultTarget.GetComponent<LayoutElement>();
    this.DoGetValues();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetValues();

  private void DoGetValues()
  {
    if (!((Object) this._layoutElement != (Object) null))
      return;
    if (!this.ignoreLayout.IsNone)
      this.ignoreLayout.Value = this._layoutElement.ignoreLayout;
    if (!this.minWidthEnabled.IsNone)
      this.minWidthEnabled.Value = (double) this._layoutElement.minWidth == 0.0;
    if (!this.minWidth.IsNone)
      this.minWidth.Value = this._layoutElement.minWidth;
    if (!this.minHeightEnabled.IsNone)
      this.minHeightEnabled.Value = (double) this._layoutElement.minHeight == 0.0;
    if (!this.minHeight.IsNone)
      this.minHeight.Value = this._layoutElement.minHeight;
    if (!this.preferredWidthEnabled.IsNone)
      this.preferredWidthEnabled.Value = (double) this._layoutElement.preferredWidth == 0.0;
    if (!this.preferredWidth.IsNone)
      this.preferredWidth.Value = this._layoutElement.preferredWidth;
    if (!this.preferredHeightEnabled.IsNone)
      this.preferredHeightEnabled.Value = (double) this._layoutElement.preferredHeight == 0.0;
    if (!this.preferredHeight.IsNone)
      this.preferredHeight.Value = this._layoutElement.preferredHeight;
    if (!this.flexibleWidthEnabled.IsNone)
      this.flexibleWidthEnabled.Value = (double) this._layoutElement.flexibleWidth == 0.0;
    if (!this.flexibleWidth.IsNone)
      this.flexibleWidth.Value = this._layoutElement.flexibleWidth;
    if (!this.flexibleHeightEnabled.IsNone)
      this.flexibleHeightEnabled.Value = (double) this._layoutElement.flexibleHeight == 0.0;
    if (this.flexibleHeight.IsNone)
      return;
    this.flexibleHeight.Value = this._layoutElement.flexibleHeight;
  }
}
