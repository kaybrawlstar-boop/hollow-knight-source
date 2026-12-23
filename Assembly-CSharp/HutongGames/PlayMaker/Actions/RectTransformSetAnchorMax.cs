// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformSetAnchorMax
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("The normalized position in the parent RectTransform that the upper right corner is anchored to. This is relative screen space, values ranges from 0 to 1")]
public class RectTransformSetAnchorMax : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The Vector2 anchor. Set to none for no effect, and/or set individual axis below.")]
  public FsmVector2 anchorMax;
  [HasFloatSlider(0.0f, 1f)]
  [HutongGames.PlayMaker.Tooltip("Setting only the x value. Overides anchorMax x value if set. Set to none for no effect")]
  public FsmFloat x;
  [HasFloatSlider(0.0f, 1f)]
  [HutongGames.PlayMaker.Tooltip("Setting only the x value. Overides anchorMax x value if set. Set to none for no effect")]
  public FsmFloat y;
  private RectTransform _rt;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.anchorMax = (FsmVector2) null;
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
    this.DoSetAnchorMax();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnActionUpdate() => this.DoSetAnchorMax();

  private void DoSetAnchorMax()
  {
    Vector2 anchorMax = this._rt.anchorMax;
    if (!this.anchorMax.IsNone)
      anchorMax = this.anchorMax.Value;
    if (!this.x.IsNone)
      anchorMax.x = this.x.Value;
    if (!this.y.IsNone)
      anchorMax.y = this.y.Value;
    this._rt.anchorMax = anchorMax;
  }
}
