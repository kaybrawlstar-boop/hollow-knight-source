// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformSetOffsetMin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("The offset of the lower left corner of the rectangle relative to the lower left anchor.")]
public class RectTransformSetOffsetMin : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The Vector2 offsetMin. Set to none for no effect, and/or set individual axis below.")]
  public FsmVector2 offsetMin;
  [HutongGames.PlayMaker.Tooltip("Setting only the x value. Overides offsetMin x value if set. Set to none for no effect")]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("Setting only the x value. Overides offsetMin y value if set. Set to none for no effect")]
  public FsmFloat y;
  private RectTransform _rt;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.offsetMin = (FsmVector2) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._rt = ownerDefaultTarget.GetComponent<RectTransform>();
    this.DoSetOffsetMin();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnActionUpdate() => this.DoSetOffsetMin();

  private void DoSetOffsetMin()
  {
    Vector2 offsetMin = this._rt.offsetMin;
    if (!this.offsetMin.IsNone)
      offsetMin = this.offsetMin.Value;
    if (!this.x.IsNone)
      offsetMin.x = this.x.Value;
    if (!this.y.IsNone)
      offsetMin.y = this.y.Value;
    this._rt.offsetMin = offsetMin;
  }
}
