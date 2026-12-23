// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectOverlaps
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Rect)]
[HutongGames.PlayMaker.Tooltip("Tests if 2 Rects overlap.")]
public class RectOverlaps : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("First Rectangle.")]
  public FsmRect rect1;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Second Rectangle.")]
  public FsmRect rect2;
  [HutongGames.PlayMaker.Tooltip("Event to send if the Rects overlap.")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send if the Rects do not overlap.")]
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a variable.")]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    FsmRect fsmRect1 = new FsmRect();
    fsmRect1.UseVariable = true;
    this.rect1 = fsmRect1;
    FsmRect fsmRect2 = new FsmRect();
    fsmRect2.UseVariable = true;
    this.rect2 = fsmRect2;
    this.storeResult = (FsmBool) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoRectOverlap();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoRectOverlap();

  private void DoRectOverlap()
  {
    if (this.rect1.IsNone || this.rect2.IsNone)
      return;
    bool flag = RectOverlaps.Intersect(this.rect1.Value, this.rect2.Value);
    this.storeResult.Value = flag;
    this.Fsm.Event(flag ? this.trueEvent : this.falseEvent);
  }

  public static bool Intersect(Rect a, Rect b)
  {
    RectOverlaps.FlipNegative(ref a);
    RectOverlaps.FlipNegative(ref b);
    int num1 = (double) a.xMin < (double) b.xMax ? 1 : 0;
    bool flag1 = (double) a.xMax > (double) b.xMin;
    bool flag2 = (double) a.yMin < (double) b.yMax;
    bool flag3 = (double) a.yMax > (double) b.yMin;
    int num2 = flag1 ? 1 : 0;
    return (num1 & num2 & (flag2 ? 1 : 0) & (flag3 ? 1 : 0)) != 0;
  }

  public static void FlipNegative(ref Rect r)
  {
    if ((double) r.width < 0.0)
      r.x -= (r.width *= -1f);
    if ((double) r.height >= 0.0)
      return;
    r.y -= (r.height *= -1f);
  }
}
