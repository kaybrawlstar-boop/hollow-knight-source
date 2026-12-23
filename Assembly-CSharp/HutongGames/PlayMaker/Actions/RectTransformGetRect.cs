// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformGetRect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("The calculated rectangle in the local space of the Transform.")]
public class RectTransformGetRect : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The rect")]
  public FsmRect rect;
  [UIHint(UIHint.Variable)]
  public FsmFloat x;
  [UIHint(UIHint.Variable)]
  public FsmFloat y;
  [UIHint(UIHint.Variable)]
  public FsmFloat width;
  [UIHint(UIHint.Variable)]
  public FsmFloat height;
  private RectTransform _rt;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.rect = (FsmRect) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.width = fsmFloat3;
    FsmFloat fsmFloat4 = new FsmFloat();
    fsmFloat4.UseVariable = true;
    this.height = fsmFloat4;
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
    if (!this.rect.IsNone)
      this.rect.Value = this._rt.rect;
    Rect rect;
    if (!this.x.IsNone)
    {
      FsmFloat x1 = this.x;
      rect = this._rt.rect;
      double x2 = (double) rect.x;
      x1.Value = (float) x2;
    }
    if (!this.y.IsNone)
    {
      FsmFloat y1 = this.y;
      rect = this._rt.rect;
      double y2 = (double) rect.y;
      y1.Value = (float) y2;
    }
    if (!this.width.IsNone)
    {
      FsmFloat width1 = this.width;
      rect = this._rt.rect;
      double width2 = (double) rect.width;
      width1.Value = (float) width2;
    }
    if (this.height.IsNone)
      return;
    FsmFloat height1 = this.height;
    rect = this._rt.rect;
    double height2 = (double) rect.height;
    height1.Value = (float) height2;
  }
}
