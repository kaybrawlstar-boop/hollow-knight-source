// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DistanceBetweenPoints
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Math")]
[HutongGames.PlayMaker.Tooltip("Calculate the distance between two points and store it as a float.")]
public class DistanceBetweenPoints : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat distanceResult;
  [RequiredField]
  public FsmVector3 point1;
  [RequiredField]
  public FsmVector3 point2;
  public bool ignoreZ;
  public bool everyFrame;

  public override void Reset()
  {
    this.distanceResult = (FsmFloat) null;
    this.point1 = (FsmVector3) null;
    this.point2 = (FsmVector3) null;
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
    if (this.ignoreZ)
      this.distanceResult.Value = Vector2.Distance(new Vector2(this.point1.Value.x, this.point1.Value.y), new Vector2(this.point2.Value.x, this.point2.Value.y));
    else
      this.distanceResult.Value = Vector3.Distance(new Vector3(this.point1.Value.x, this.point1.Value.y, this.point1.Value.z), (Vector3) (Vector2) new Vector3(this.point2.Value.x, this.point2.Value.y, this.point2.Value.z));
  }
}
