// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformGetSizeDelta
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("Get the size of this RectTransform relative to the distances between the anchors. this is the 'Width' and 'Height' values in the RectTransform inspector.")]
public class RectTransformGetSizeDelta : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The sizeDelta")]
  [UIHint(UIHint.Variable)]
  public FsmVector2 sizeDelta;
  [HutongGames.PlayMaker.Tooltip("The x component of the sizeDelta, the width.")]
  [UIHint(UIHint.Variable)]
  public FsmFloat width;
  [HutongGames.PlayMaker.Tooltip("The y component of the sizeDelta, the height")]
  [UIHint(UIHint.Variable)]
  public FsmFloat height;
  private RectTransform _rt;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.sizeDelta = (FsmVector2) null;
    this.width = (FsmFloat) null;
    this.height = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._rt = ownerDefaultTarget.GetComponent<RectTransform>();
    this.DoGetValues();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnActionUpdate() => this.DoGetValues();

  private void DoGetValues()
  {
    if (!this.sizeDelta.IsNone)
      this.sizeDelta.Value = this._rt.sizeDelta;
    if (!this.width.IsNone)
      this.width.Value = this._rt.sizeDelta.x;
    if (this.height.IsNone)
      return;
    this.height.Value = this._rt.sizeDelta.y;
  }
}
