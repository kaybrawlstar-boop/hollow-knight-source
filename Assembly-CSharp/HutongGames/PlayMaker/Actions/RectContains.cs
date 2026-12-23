// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectContains
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Rect)]
[HutongGames.PlayMaker.Tooltip("Tests if a point is inside a rectangle.")]
public class RectContains : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Rectangle to test.")]
  public FsmRect rectangle;
  [HutongGames.PlayMaker.Tooltip("Point to test.")]
  public FsmVector3 point;
  [HutongGames.PlayMaker.Tooltip("Specify/override X value.")]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("Specify/override Y value.")]
  public FsmFloat y;
  [HutongGames.PlayMaker.Tooltip("Event to send if the Point is inside the Rectangle.")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send if the Point is outside the Rectangle.")]
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a variable.")]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    FsmRect fsmRect = new FsmRect();
    fsmRect.UseVariable = true;
    this.rectangle = fsmRect;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.point = fsmVector3;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
    this.storeResult = (FsmBool) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoRectContains();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoRectContains();

  private void DoRectContains()
  {
    if (this.rectangle.IsNone)
      return;
    Vector3 point = this.point.Value;
    if (!this.x.IsNone)
      point.x = this.x.Value;
    if (!this.y.IsNone)
      point.y = this.y.Value;
    bool flag = this.rectangle.Value.Contains(point);
    this.storeResult.Value = flag;
    this.Fsm.Event(flag ? this.trueEvent : this.falseEvent);
  }
}
