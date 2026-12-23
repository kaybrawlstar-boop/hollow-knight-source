// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformSetLocalPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("Set the local position of this RectTransform.")]
public class RectTransformSetLocalPosition : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The position. Set to none for no effect")]
  public FsmVector2 position2d;
  [HutongGames.PlayMaker.Tooltip("Or the 3d position. Set to none for no effect")]
  public FsmVector3 position;
  [HutongGames.PlayMaker.Tooltip("The x component of the rotation. Set to none for no effect")]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("The y component of the rotation. Set to none for no effect")]
  public FsmFloat y;
  [HutongGames.PlayMaker.Tooltip("The z component of the rotation. Set to none for no effect")]
  public FsmFloat z;
  private RectTransform _rt;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    FsmVector2 fsmVector2 = new FsmVector2();
    fsmVector2.UseVariable = true;
    this.position2d = fsmVector2;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.position = fsmVector3;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.z = fsmFloat3;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._rt = ownerDefaultTarget.GetComponent<RectTransform>();
    this.DoSetValues();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnActionUpdate() => this.DoSetValues();

  private void DoSetValues()
  {
    if ((Object) this._rt == (Object) null)
      return;
    Vector3 localPosition = this._rt.localPosition;
    if (!this.position.IsNone)
      localPosition = this.position.Value;
    if (!this.position2d.IsNone)
    {
      localPosition.x = this.position2d.Value.x;
      localPosition.y = this.position2d.Value.y;
    }
    if (!this.x.IsNone)
      localPosition.x = this.x.Value;
    if (!this.y.IsNone)
      localPosition.y = this.y.Value;
    if (!this.z.IsNone)
      localPosition.z = this.z.Value;
    this._rt.localPosition = localPosition;
  }
}
