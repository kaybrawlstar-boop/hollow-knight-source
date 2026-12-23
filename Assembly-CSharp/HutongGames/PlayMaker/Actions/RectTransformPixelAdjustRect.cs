// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformPixelAdjustRect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("Given a rect transform, return the corner points in pixel accurate coordinates.")]
public class RectTransformPixelAdjustRect : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [CheckForComponent(typeof (Canvas))]
  [HutongGames.PlayMaker.Tooltip("The canvas. Leave to none to use the canvas of the gameObject")]
  public FsmGameObject canvas;
  [ActionSection("Result")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Pixel adjusted rect.")]
  [UIHint(UIHint.Variable)]
  public FsmRect pixelRect;
  private RectTransform _rt;
  private Canvas _canvas;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.canvas = fsmGameObject;
    this.pixelRect = (FsmRect) null;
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
    this.pixelRect.Value = RectTransformUtility.PixelAdjustRect(this._rt, this._canvas);
  }
}
