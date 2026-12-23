// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.QuaternionInverse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Quaternion)]
[HutongGames.PlayMaker.Tooltip("Inverse a quaternion")]
public class QuaternionInverse : QuaternionBaseAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("the rotation")]
  public FsmQuaternion rotation;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the inverse of the rotation variable.")]
  public FsmQuaternion result;

  public override void Reset()
  {
    this.rotation = (FsmQuaternion) null;
    this.result = (FsmQuaternion) null;
    this.everyFrame = true;
    this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
  }

  public override void OnEnter()
  {
    this.DoQuatInverse();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.Update)
      return;
    this.DoQuatInverse();
  }

  public override void OnLateUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.LateUpdate)
      return;
    this.DoQuatInverse();
  }

  public override void OnFixedUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.FixedUpdate)
      return;
    this.DoQuatInverse();
  }

  private void DoQuatInverse() => this.result.Value = Quaternion.Inverse(this.rotation.Value);
}
