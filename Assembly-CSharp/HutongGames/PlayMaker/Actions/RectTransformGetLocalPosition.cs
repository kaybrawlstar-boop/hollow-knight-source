// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformGetLocalPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("Get the Local position of this RectTransform. This is Screen Space values using the anchoring as reference, so 0,0 is the center of the screen if the anchor is te center of the screen.")]
public class RectTransformGetLocalPosition : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  public RectTransformGetLocalPosition.LocalPositionReference reference;
  [HutongGames.PlayMaker.Tooltip("The position")]
  [UIHint(UIHint.Variable)]
  public FsmVector3 position;
  [HutongGames.PlayMaker.Tooltip("The position in a Vector 2d ")]
  [UIHint(UIHint.Variable)]
  public FsmVector2 position2d;
  [HutongGames.PlayMaker.Tooltip("The x component of the Position")]
  [UIHint(UIHint.Variable)]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("The y component of the Position")]
  [UIHint(UIHint.Variable)]
  public FsmFloat y;
  [HutongGames.PlayMaker.Tooltip("The z component of the Position")]
  [UIHint(UIHint.Variable)]
  public FsmFloat z;
  private RectTransform _rt;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = RectTransformGetLocalPosition.LocalPositionReference.Anchor;
    this.position = (FsmVector3) null;
    this.position2d = (FsmVector2) null;
    this.x = (FsmFloat) null;
    this.y = (FsmFloat) null;
    this.z = (FsmFloat) null;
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
    if ((Object) this._rt == (Object) null)
      return;
    Vector3 localPosition = this._rt.localPosition;
    if (this.reference == RectTransformGetLocalPosition.LocalPositionReference.CenterPosition)
    {
      localPosition.x += this._rt.rect.center.x;
      localPosition.y += this._rt.rect.center.y;
    }
    if (!this.position.IsNone)
      this.position.Value = localPosition;
    if (!this.position2d.IsNone)
      this.position2d.Value = new Vector2(localPosition.x, localPosition.y);
    if (!this.x.IsNone)
      this.x.Value = localPosition.x;
    if (!this.y.IsNone)
      this.y.Value = localPosition.y;
    if (this.z.IsNone)
      return;
    this.z.Value = localPosition.z;
  }

  public enum LocalPositionReference
  {
    Anchor,
    CenterPosition,
  }
}
