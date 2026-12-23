// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.QuaternionEuler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Quaternion)]
[HutongGames.PlayMaker.Tooltip("Returns a rotation that rotates z degrees around the z axis, x degrees around the x axis, and y degrees around the y axis (in that order).")]
public class QuaternionEuler : QuaternionBaseAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Euler angles.")]
  public FsmVector3 eulerAngles;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the euler angles of this quaternion variable.")]
  public FsmQuaternion result;

  public override void Reset()
  {
    this.eulerAngles = (FsmVector3) null;
    this.result = (FsmQuaternion) null;
    this.everyFrame = true;
    this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
  }

  public override void OnEnter()
  {
    this.DoQuatEuler();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.Update)
      return;
    this.DoQuatEuler();
  }

  public override void OnLateUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.LateUpdate)
      return;
    this.DoQuatEuler();
  }

  public override void OnFixedUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.FixedUpdate)
      return;
    this.DoQuatEuler();
  }

  private void DoQuatEuler() => this.result.Value = Quaternion.Euler(this.eulerAngles.Value);
}
