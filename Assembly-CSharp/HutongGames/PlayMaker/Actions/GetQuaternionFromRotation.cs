// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetQuaternionFromRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Quaternion)]
[HutongGames.PlayMaker.Tooltip("Creates a rotation which rotates from fromDirection to toDirection. Usually you use this to rotate a transform so that one of its axes eg. the y-axis - follows a target direction toDirection in world space.")]
public class GetQuaternionFromRotation : QuaternionBaseAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("the 'from' direction")]
  public FsmVector3 fromDirection;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("the 'to' direction")]
  public FsmVector3 toDirection;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("the resulting quaternion")]
  public FsmQuaternion result;

  public override void Reset()
  {
    this.fromDirection = (FsmVector3) null;
    this.toDirection = (FsmVector3) null;
    this.result = (FsmQuaternion) null;
    this.everyFrame = false;
    this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
  }

  public override void OnEnter()
  {
    this.DoQuatFromRotation();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.Update)
      return;
    this.DoQuatFromRotation();
  }

  public override void OnLateUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.LateUpdate)
      return;
    this.DoQuatFromRotation();
  }

  public override void OnFixedUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.FixedUpdate)
      return;
    this.DoQuatFromRotation();
  }

  private void DoQuatFromRotation()
  {
    this.result.Value = Quaternion.FromToRotation(this.fromDirection.Value, this.toDirection.Value);
  }
}
