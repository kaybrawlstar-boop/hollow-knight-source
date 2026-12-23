// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DistanceBetweenPoints2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Math")]
[HutongGames.PlayMaker.Tooltip("Calculate the distance between two points and store it as a float.")]
public class DistanceBetweenPoints2D : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat distanceResult;
  [RequiredField]
  public FsmVector2 point1;
  [RequiredField]
  public FsmVector2 point2;
  public bool everyFrame;

  public override void Reset()
  {
    this.distanceResult = (FsmFloat) null;
    this.point1 = (FsmVector2) null;
    this.point2 = (FsmVector2) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoCalcDistance();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoCalcDistance();

  private void DoCalcDistance()
  {
    if (this.distanceResult == null)
      return;
    this.distanceResult.Value = Vector2.Distance(new Vector2(this.point1.Value.x, this.point1.Value.y), new Vector2(this.point2.Value.x, this.point2.Value.y));
  }
}
