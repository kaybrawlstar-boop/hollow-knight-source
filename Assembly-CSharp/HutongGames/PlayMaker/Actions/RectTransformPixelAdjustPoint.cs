// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformPixelAdjustPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("Convert a given point in screen space into a pixel correct point.")]
public class RectTransformPixelAdjustPoint : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [CheckForComponent(typeof (Canvas))]
  [HutongGames.PlayMaker.Tooltip("The canvas. Leave to none to use the canvas of the gameObject")]
  public FsmGameObject canvas;
  [HutongGames.PlayMaker.Tooltip("The screen position.")]
  public FsmVector2 screenPoint;
  [ActionSection("Result")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Pixel adjusted point from the screen position.")]
  [UIHint(UIHint.Variable)]
  public FsmVector2 pixelPoint;
  private RectTransform _rt;
  private Canvas _canvas;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.canvas = fsmGameObject;
    this.screenPoint = (FsmVector2) null;
    this.pixelPoint = (FsmVector2) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._rt = ownerDefaultTarget.GetComponent<RectTransform>();
    GameObject gameObject = this.canvas.Value;
    if ((Object) gameObject != (Object) null)
      this._canvas = gameObject.GetComponent<Canvas>();
    if ((Object) this._canvas == (Object) null && (Object) ownerDefaultTarget != (Object) null)
    {
      Graphic component = ownerDefaultTarget.GetComponent<Graphic>();
      if ((Object) component != (Object) null)
        this._canvas = component.canvas;
    }
    this.DoAction();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnActionUpdate() => this.DoAction();

  private void DoAction()
  {
    this.pixelPoint.Value = RectTransformUtility.PixelAdjustPoint(this.screenPoint.Value, (Transform) this._rt, this._canvas);
  }
}
