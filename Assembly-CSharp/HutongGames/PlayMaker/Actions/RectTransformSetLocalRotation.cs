// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformSetLocalRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("Set the local rotation of this RectTransform.")]
public class RectTransformSetLocalRotation : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The rotation. Set to none for no effect")]
  public FsmVector3 rotation;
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
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.rotation = fsmVector3;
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
    Vector3 eulerAngles = this._rt.eulerAngles;
    if (!this.rotation.IsNone)
      eulerAngles = this.rotation.Value;
    if (!this.x.IsNone)
      eulerAngles.x = this.x.Value;
    if (!this.y.IsNone)
      eulerAngles.y = this.y.Value;
    if (!this.z.IsNone)
      eulerAngles.z = this.z.Value;
    this._rt.eulerAngles = eulerAngles;
  }
}
