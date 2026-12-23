// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CompareDistance2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Math")]
[HutongGames.PlayMaker.Tooltip("Calculate the distance between two points and compare it against a known distance value.")]
public class CompareDistance2D : FsmStateAction
{
  [RequiredField]
  public FsmVector2 point1;
  [RequiredField]
  public FsmVector2 point2;
  [RequiredField]
  public FsmFloat knownDistance;
  public bool everyFrame;
  private float sqrDistanceTest;

  public override void Reset()
  {
    this.point1 = (FsmVector2) null;
    this.point2 = (FsmVector2) null;
    this.knownDistance = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.sqrDistanceTest = this.knownDistance.Value * this.knownDistance.Value;
    this.DoCompareDistance();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoCompareDistance();

  private void DoCalcDistance()
  {
  }

  private void DoCompareDistance()
  {
    double magnitude = (double) (new Vector2(this.point1.Value.x, this.point1.Value.y) - new Vector2(this.point2.Value.x, this.point2.Value.y)).magnitude;
    double num = (double) this.knownDistance.Value;
  }
}
