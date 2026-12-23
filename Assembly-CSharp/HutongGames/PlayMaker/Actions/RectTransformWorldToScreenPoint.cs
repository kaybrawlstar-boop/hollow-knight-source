// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformWorldToScreenPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("RectTransforms position from world space into screen space. Leave the camera to none for default behavior")]
public class RectTransformWorldToScreenPoint : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [CheckForComponent(typeof (Camera))]
  [HutongGames.PlayMaker.Tooltip("The camera to perform the calculation. Leave to none for default behavior")]
  public FsmOwnerDefault camera;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the screen position in a Vector3 Variable. Z will equal zero.")]
  public FsmVector3 screenPoint;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the screen X position in a Float Variable.")]
  public FsmFloat screenX;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the screen Y position in a Float Variable.")]
  public FsmFloat screenY;
  [HutongGames.PlayMaker.Tooltip("Normalize screen coordinates (0-1). Otherwise coordinates are in pixels.")]
  public FsmBool normalize;
  private RectTransform _rt;
  private Camera _cam;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.camera = new FsmOwnerDefault();
    this.camera.OwnerOption = OwnerDefaultOption.SpecifyGameObject;
    FsmOwnerDefault camera = this.camera;
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    camera.GameObject = fsmGameObject;
    this.screenPoint = (FsmVector3) null;
    this.screenX = (FsmFloat) null;
    this.screenY = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._rt = ownerDefaultTarget.GetComponent<RectTransform>();
    if ((Object) this.Fsm.GetOwnerDefaultTarget(this.camera) != (Object) null)
      this._cam = ownerDefaultTarget.GetComponent<Camera>();
    this.DoWorldToScreenPoint();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnActionUpdate() => this.DoWorldToScreenPoint();

  private void DoWorldToScreenPoint()
  {
    Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(this._cam, this._rt.position);
    if (this.normalize.Value)
    {
      screenPoint.x /= (float) Screen.width;
      screenPoint.y /= (float) Screen.height;
    }
    this.screenPoint.Value = (Vector3) screenPoint;
    this.screenX.Value = screenPoint.x;
    this.screenY.Value = screenPoint.y;
  }
}
