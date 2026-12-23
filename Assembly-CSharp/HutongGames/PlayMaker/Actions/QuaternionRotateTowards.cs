// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.QuaternionRotateTowards
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Quaternion)]
[HutongGames.PlayMaker.Tooltip("Rotates a rotation from towards to. This is essentially the same as Quaternion.Slerp but instead the function will ensure that the angular speed never exceeds maxDegreesDelta. Negative values of maxDegreesDelta pushes the rotation away from to.")]
public class QuaternionRotateTowards : QuaternionBaseAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("From Quaternion.")]
  public FsmQuaternion fromQuaternion;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("To Quaternion.")]
  public FsmQuaternion toQuaternion;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The angular speed never exceeds maxDegreesDelta. Negative values of maxDegreesDelta pushes the rotation away from to.")]
  public FsmFloat maxDegreesDelta;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in this quaternion variable.")]
  public FsmQuaternion storeResult;

  public override void Reset()
  {
    FsmQuaternion fsmQuaternion1 = new FsmQuaternion();
    fsmQuaternion1.UseVariable = true;
    this.fromQuaternion = fsmQuaternion1;
    FsmQuaternion fsmQuaternion2 = new FsmQuaternion();
    fsmQuaternion2.UseVariable = true;
    this.toQuaternion = fsmQuaternion2;
    this.maxDegreesDelta = (FsmFloat) 10f;
    this.storeResult = (FsmQuaternion) null;
    this.everyFrame = true;
    this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
  }

  public override void OnEnter()
  {
    this.DoQuatRotateTowards();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.Update)
      return;
    this.DoQuatRotateTowards();
  }

  public override void OnLateUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.LateUpdate)
      return;
    this.DoQuatRotateTowards();
  }

  public override void OnFixedUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.FixedUpdate)
      return;
    this.DoQuatRotateTowards();
  }

  private void DoQuatRotateTowards()
  {
    this.storeResult.Value = Quaternion.RotateTowards(this.fromQuaternion.Value, this.toQuaternion.Value, this.maxDegreesDelta.Value);
  }
}
