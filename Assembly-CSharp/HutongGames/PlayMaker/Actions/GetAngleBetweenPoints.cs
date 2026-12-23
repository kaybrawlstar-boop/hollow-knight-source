// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAngleBetweenPoints
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Math")]
[HutongGames.PlayMaker.Tooltip("Get the angle between two vector3 positions. 0 is right, 90 is up etc.")]
public class GetAngleBetweenPoints : FsmStateAction
{
  [RequiredField]
  public FsmVector3 point1;
  [RequiredField]
  public FsmVector3 point2;
  [RequiredField]
  public FsmFloat storeAngle;
  private FsmFloat x;
  private FsmFloat y;
  public bool everyFrame;

  public override void Reset()
  {
  }

  public override void OnEnter()
  {
    this.DoGetAngle();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    this.DoGetAngle();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void DoGetAngle()
  {
    float num = Mathf.Atan2(this.point1.Value.y - this.point2.Value.y, this.point1.Value.x - this.point2.Value.x) * 57.2957764f;
    while ((double) num < 0.0)
      num += 360f;
    this.storeAngle.Value = num;
  }
}
