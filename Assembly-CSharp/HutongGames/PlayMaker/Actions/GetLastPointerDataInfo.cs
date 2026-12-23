// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetLastPointerDataInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine.EventSystems;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGUI")]
[Tooltip("Gets pointer data on the last System event.")]
public class GetLastPointerDataInfo : FsmStateAction
{
  public static PointerEventData lastPointeEventData;
  [UIHint(UIHint.Variable)]
  public FsmInt clickCount;
  [UIHint(UIHint.Variable)]
  public FsmFloat clickTime;
  [UIHint(UIHint.Variable)]
  public FsmVector2 delta;
  [UIHint(UIHint.Variable)]
  public FsmBool dragging;
  [UIHint(UIHint.Variable)]
  public FsmBool eligibleForClick;
  [UIHint(UIHint.Variable)]
  public FsmGameObject enterEventCamera;
  [UIHint(UIHint.Variable)]
  public FsmGameObject pressEventCamera;
  [UIHint(UIHint.Variable)]
  public FsmBool isPointerMoving;
  [UIHint(UIHint.Variable)]
  public FsmBool isScrolling;
  [UIHint(UIHint.Variable)]
  public FsmGameObject lastPress;
  [UIHint(UIHint.Variable)]
  public FsmGameObject pointerDrag;
  [UIHint(UIHint.Variable)]
  public FsmGameObject pointerEnter;
  [UIHint(UIHint.Variable)]
  public FsmInt pointerId;
  [UIHint(UIHint.Variable)]
  public FsmGameObject pointerPress;
  [UIHint(UIHint.Variable)]
  public FsmVector2 position;
  [UIHint(UIHint.Variable)]
  public FsmVector2 pressPosition;
  [UIHint(UIHint.Variable)]
  public FsmGameObject rawPointerPress;
  [UIHint(UIHint.Variable)]
  public FsmVector2 scrollDelta;
  [UIHint(UIHint.Variable)]
  public FsmBool used;
  [UIHint(UIHint.Variable)]
  public FsmBool useDragThreshold;
  [UIHint(UIHint.Variable)]
  public FsmVector3 worldNormal;
  [UIHint(UIHint.Variable)]
  public FsmVector3 worldPosition;

  public override void Reset()
  {
    this.clickCount = (FsmInt) null;
    this.clickTime = (FsmFloat) null;
    this.delta = (FsmVector2) null;
    this.dragging = (FsmBool) null;
    this.eligibleForClick = (FsmBool) null;
    this.enterEventCamera = (FsmGameObject) null;
    this.pressEventCamera = (FsmGameObject) null;
    this.isPointerMoving = (FsmBool) null;
    this.isScrolling = (FsmBool) null;
    this.lastPress = (FsmGameObject) null;
    this.pointerDrag = (FsmGameObject) null;
    this.pointerEnter = (FsmGameObject) null;
    this.pointerId = (FsmInt) null;
    this.pointerPress = (FsmGameObject) null;
    this.position = (FsmVector2) null;
    this.pressPosition = (FsmVector2) null;
    this.rawPointerPress = (FsmGameObject) null;
    this.scrollDelta = (FsmVector2) null;
    this.used = (FsmBool) null;
    this.useDragThreshold = (FsmBool) null;
    this.worldNormal = (FsmVector3) null;
    this.worldPosition = (FsmVector3) null;
  }

  public override void OnEnter()
  {
    if (GetLastPointerDataInfo.lastPointeEventData == null)
    {
      this.Finish();
    }
    else
    {
      if (!this.clickCount.IsNone)
        this.clickCount.Value = GetLastPointerDataInfo.lastPointeEventData.clickCount;
      if (!this.clickTime.IsNone)
        this.clickTime.Value = GetLastPointerDataInfo.lastPointeEventData.clickTime;
      if (!this.delta.IsNone)
        this.delta.Value = GetLastPointerDataInfo.lastPointeEventData.delta;
      if (!this.dragging.IsNone)
        this.dragging.Value = GetLastPointerDataInfo.lastPointeEventData.dragging;
      if (!this.eligibleForClick.IsNone)
        this.eligibleForClick.Value = GetLastPointerDataInfo.lastPointeEventData.eligibleForClick;
      if (!this.enterEventCamera.IsNone)
        this.enterEventCamera.Value = GetLastPointerDataInfo.lastPointeEventData.enterEventCamera.gameObject;
      if (!this.isPointerMoving.IsNone)
        this.isPointerMoving.Value = GetLastPointerDataInfo.lastPointeEventData.IsPointerMoving();
      if (!this.isScrolling.IsNone)
        this.isScrolling.Value = GetLastPointerDataInfo.lastPointeEventData.IsScrolling();
      if (!this.lastPress.IsNone)
        this.lastPress.Value = GetLastPointerDataInfo.lastPointeEventData.lastPress;
      if (!this.pointerDrag.IsNone)
        this.pointerDrag.Value = GetLastPointerDataInfo.lastPointeEventData.pointerDrag;
      if (!this.pointerEnter.IsNone)
        this.pointerEnter.Value = GetLastPointerDataInfo.lastPointeEventData.pointerEnter;
      if (!this.pointerId.IsNone)
        this.pointerId.Value = GetLastPointerDataInfo.lastPointeEventData.pointerId;
      if (!this.pointerPress.IsNone)
        this.pointerPress.Value = GetLastPointerDataInfo.lastPointeEventData.pointerPress;
      if (!this.position.IsNone)
        this.position.Value = GetLastPointerDataInfo.lastPointeEventData.position;
      if (!this.pressEventCamera.IsNone)
        this.pressEventCamera.Value = GetLastPointerDataInfo.lastPointeEventData.pressEventCamera.gameObject;
      if (!this.pressPosition.IsNone)
        this.pressPosition.Value = GetLastPointerDataInfo.lastPointeEventData.pressPosition;
      if (!this.rawPointerPress.IsNone)
        this.rawPointerPress.Value = GetLastPointerDataInfo.lastPointeEventData.rawPointerPress;
      if (!this.scrollDelta.IsNone)
        this.scrollDelta.Value = GetLastPointerDataInfo.lastPointeEventData.scrollDelta;
      if (!this.used.IsNone)
        this.used.Value = GetLastPointerDataInfo.lastPointeEventData.used;
      if (!this.useDragThreshold.IsNone)
        this.useDragThreshold.Value = GetLastPointerDataInfo.lastPointeEventData.useDragThreshold;
      if (!this.worldNormal.IsNone)
        this.worldNormal.Value = GetLastPointerDataInfo.lastPointeEventData.worldNormal;
      if (!this.worldPosition.IsNone)
        this.worldPosition.Value = GetLastPointerDataInfo.lastPointeEventData.worldPosition;
      this.Finish();
    }
  }
}
