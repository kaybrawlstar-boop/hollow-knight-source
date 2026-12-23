// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformGetOffsetMin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("Get the offset of the lower left corner of the rectangle relative to the lower left anchor")]
public class RectTransformGetOffsetMin : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The offsetMin")]
  [UIHint(UIHint.Variable)]
  public FsmVector2 offsetMin;
  [HutongGames.PlayMaker.Tooltip("The x component of the offsetMin")]
  [UIHint(UIHint.Variable)]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("The y component of the offsetMin")]
  [UIHint(UIHint.Variable)]
  public FsmFloat y;
  private RectTransform _rt;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.offsetMin = (FsmVector2) null;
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
    if (!this.offsetMin.IsNone)
      this.offsetMin.Value = this._rt.offsetMin;
    if (!this.x.IsNone)
      this.x.Value = this._rt.offsetMin.x;
    if (this.y.IsNone)
      return;
    this.y.Value = this._rt.offsetMin.y;
  }
}
