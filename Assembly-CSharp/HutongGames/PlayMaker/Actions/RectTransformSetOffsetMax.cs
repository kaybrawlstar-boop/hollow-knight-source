// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformSetOffsetMax
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("\tThe offset of the upper right corner of the rectangle relative to the upper right anchor.")]
public class RectTransformSetOffsetMax : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The Vector2 offsetMax. Set to none for no effect, and/or set individual axis below.")]
  public FsmVector2 offsetMax;
  [HutongGames.PlayMaker.Tooltip("Setting only the x value. Overides offsetMax x value if set. Set to none for no effect")]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("Setting only the y value. Overides offsetMax y value if set. Set to none for no effect")]
  public FsmFloat y;
  private RectTransform _rt;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.offsetMax = (FsmVector2) null;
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
    this.DoSetOffsetMax();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnActionUpdate() => this.DoSetOffsetMax();

  private void DoSetOffsetMax()
  {
    Vector2 offsetMax = this._rt.offsetMax;
    if (!this.offsetMax.IsNone)
      offsetMax = this.offsetMax.Value;
    if (!this.x.IsNone)
      offsetMax.x = this.x.Value;
    if (!this.y.IsNone)
      offsetMax.y = this.y.Value;
    this._rt.offsetMax = offsetMax;
  }
}
