// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.QuaternionAngleAxis
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Quaternion)]
[HutongGames.PlayMaker.Tooltip("Creates a rotation which rotates angle degrees around axis.")]
public class QuaternionAngleAxis : QuaternionBaseAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The angle.")]
  public FsmFloat angle;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The rotation axis.")]
  public FsmVector3 axis;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the rotation of this quaternion variable.")]
  public FsmQuaternion result;

  public override void Reset()
  {
    this.angle = (FsmFloat) null;
    this.axis = (FsmVector3) null;
    this.result = (FsmQuaternion) null;
    this.everyFrame = true;
    this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
  }

  public override void OnEnter()
  {
    this.DoQuatAngleAxis();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.Update)
      return;
    this.DoQuatAngleAxis();
  }

  public override void OnLateUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.LateUpdate)
      return;
    this.DoQuatAngleAxis();
  }

  public override void OnFixedUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.FixedUpdate)
      return;
    this.DoQuatAngleAxis();
  }

  private void DoQuatAngleAxis()
  {
    this.result.Value = Quaternion.AngleAxis(this.angle.Value, this.axis.Value);
  }
}
