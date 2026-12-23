// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformGetAnchorMin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("Get the normalized position in the parent RectTransform that the lower left corner is anchored to.")]
public class RectTransformGetAnchorMin : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The anchorMin")]
  [UIHint(UIHint.Variable)]
  public FsmVector2 anchorMin;
  [HutongGames.PlayMaker.Tooltip("The x component of the anchorMin")]
  [UIHint(UIHint.Variable)]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("The y component of the anchorMin")]
  [UIHint(UIHint.Variable)]
  public FsmFloat y;
  private RectTransform _rt;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.anchorMin = (FsmVector2) null;
    this.x = (FsmFloat) null;
    this.y = (FsmFloat) null;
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
    if (!this.anchorMin.IsNone)
      this.anchorMin.Value = this._rt.anchorMin;
    if (!this.x.IsNone)
      this.x.Value = this._rt.anchorMin.x;
    if (this.y.IsNone)
      return;
    this.y.Value = this._rt.anchorMin.y;
  }
}
