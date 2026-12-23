// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformSetAnchorRectPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("The position ( normalized or not) in the parent RectTransform keeping the anchor rect size intact. This lets you position the whole Rect in one go. Use this to easily animate movement (like IOS sliding UIView)")]
public class RectTransformSetAnchorRectPosition : FsmStateActionAdvanced
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The reference for the given position")]
  public RectTransformSetAnchorRectPosition.AnchorReference anchorReference;
  [HutongGames.PlayMaker.Tooltip("Are the supplied screen coordinates normalized (0-1), or in pixels.")]
  public FsmBool normalized;
  [HutongGames.PlayMaker.Tooltip("The Vector2 position, and/or set individual axis below.")]
  public FsmVector2 anchor;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat x;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat y;
  private RectTransform _rt;
  private Rect _anchorRect;

  public override void Reset()
  {
    base.Reset();
    this.normalized = (FsmBool) true;
    this.gameObject = (FsmOwnerDefault) null;
    this.anchorReference = RectTransformSetAnchorRectPosition.AnchorReference.BottomLeft;
    this.anchor = (FsmVector2) null;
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
    this.DoSetAnchor();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnActionUpdate() => this.DoSetAnchor();

  private void DoSetAnchor()
  {
    this._anchorRect = new Rect();
    this._anchorRect.min = this._rt.anchorMin;
    this._anchorRect.max = this._rt.anchorMax;
    Vector2 zero = Vector2.zero;
    Vector2 min = this._anchorRect.min;
    if (!this.anchor.IsNone)
    {
      if (this.normalized.Value)
      {
        min = this.anchor.Value;
      }
      else
      {
        min.x = this.anchor.Value.x / (float) Screen.width;
        min.y = this.anchor.Value.y / (float) Screen.height;
      }
    }
    if (!this.x.IsNone)
      min.x = !this.normalized.Value ? this.x.Value / (float) Screen.width : this.x.Value;
    if (!this.y.IsNone)
      min.y = !this.normalized.Value ? this.y.Value / (float) Screen.height : this.y.Value;
    if (this.anchorReference == RectTransformSetAnchorRectPosition.AnchorReference.BottomLeft)
    {
      this._anchorRect.x = min.x;
      this._anchorRect.y = min.y;
    }
    else if (this.anchorReference == RectTransformSetAnchorRectPosition.AnchorReference.Left)
    {
      this._anchorRect.x = min.x;
      this._anchorRect.y = min.y - 0.5f;
    }
    else if (this.anchorReference == RectTransformSetAnchorRectPosition.AnchorReference.TopLeft)
    {
      this._anchorRect.x = min.x;
      this._anchorRect.y = min.y - 1f;
    }
    else if (this.anchorReference == RectTransformSetAnchorRectPosition.AnchorReference.Top)
    {
      this._anchorRect.x = min.x - 0.5f;
      this._anchorRect.y = min.y - 1f;
    }
    else if (this.anchorReference == RectTransformSetAnchorRectPosition.AnchorReference.TopRight)
    {
      this._anchorRect.x = min.x - 1f;
      this._anchorRect.y = min.y - 1f;
    }
    else if (this.anchorReference == RectTransformSetAnchorRectPosition.AnchorReference.Right)
    {
      this._anchorRect.x = min.x - 1f;
      this._anchorRect.y = min.y - 0.5f;
    }
    else if (this.anchorReference == RectTransformSetAnchorRectPosition.AnchorReference.BottomRight)
    {
      this._anchorRect.x = min.x - 1f;
      this._anchorRect.y = min.y;
    }
    else if (this.anchorReference == RectTransformSetAnchorRectPosition.AnchorReference.Bottom)
    {
      this._anchorRect.x = min.x - 0.5f;
      this._anchorRect.y = min.y;
    }
    else if (this.anchorReference == RectTransformSetAnchorRectPosition.AnchorReference.Center)
    {
      this._anchorRect.x = min.x - 0.5f;
      this._anchorRect.y = min.y - 0.5f;
    }
    this._rt.anchorMin = this._anchorRect.min;
    this._rt.anchorMax = this._anchorRect.max;
  }

  public enum AnchorReference
  {
    TopLeft,
    Top,
    TopRight,
    Right,
    BottomRight,
    Bottom,
    BottomLeft,
    Left,
    Center,
  }
}
