// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetQuaternionEulerAngles
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Quaternion)]
[Tooltip("Gets a quaternion as euler angles.")]
public class GetQuaternionEulerAngles : QuaternionBaseAction
{
  [RequiredField]
  [Tooltip("The rotation")]
  public FsmQuaternion quaternion;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The euler angles of the quaternion.")]
  public FsmVector3 eulerAngles;

  public override void Reset()
  {
    this.quaternion = (FsmQuaternion) null;
    this.eulerAngles = (FsmVector3) null;
    this.everyFrame = true;
    this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
  }

  public override void OnEnter()
  {
    this.GetQuatEuler();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.Update)
      return;
    this.GetQuatEuler();
  }

  public override void OnLateUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.LateUpdate)
      return;
    this.GetQuatEuler();
  }

  public override void OnFixedUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.FixedUpdate)
      return;
    this.GetQuatEuler();
  }

  private void GetQuatEuler() => this.eulerAngles.Value = this.quaternion.Value.eulerAngles;
}
