// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetQuaternionMultipliedByQuaternion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Quaternion)]
[Tooltip("Get the quaternion from a quaternion multiplied by a quaternion.")]
public class GetQuaternionMultipliedByQuaternion : QuaternionBaseAction
{
  [RequiredField]
  [Tooltip("The first quaternion to multiply")]
  public FsmQuaternion quaternionA;
  [RequiredField]
  [Tooltip("The second quaternion to multiply")]
  public FsmQuaternion quaternionB;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The resulting quaternion")]
  public FsmQuaternion result;

  public override void Reset()
  {
    this.quaternionA = (FsmQuaternion) null;
    this.quaternionB = (FsmQuaternion) null;
    this.result = (FsmQuaternion) null;
    this.everyFrame = false;
    this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
  }

  public override void OnEnter()
  {
    this.DoQuatMult();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.Update)
      return;
    this.DoQuatMult();
  }

  public override void OnLateUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.LateUpdate)
      return;
    this.DoQuatMult();
  }

  public override void OnFixedUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.FixedUpdate)
      return;
    this.DoQuatMult();
  }

  private void DoQuatMult() => this.result.Value = this.quaternionA.Value * this.quaternionB.Value;
}
