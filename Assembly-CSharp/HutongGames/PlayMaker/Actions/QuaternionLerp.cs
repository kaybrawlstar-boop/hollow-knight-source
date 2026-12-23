// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.QuaternionLerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Quaternion)]
[HutongGames.PlayMaker.Tooltip("Interpolates between from and to by t and normalizes the result afterwards.")]
public class QuaternionLerp : QuaternionBaseAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("From Quaternion.")]
  public FsmQuaternion fromQuaternion;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("To Quaternion.")]
  public FsmQuaternion toQuaternion;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Interpolate between fromQuaternion and toQuaternion by this amount. Value is clamped to 0-1 range. 0 = fromQuaternion; 1 = toQuaternion; 0.5 = half way between.")]
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat amount;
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
    this.amount = (FsmFloat) 0.5f;
    this.storeResult = (FsmQuaternion) null;
    this.everyFrame = true;
    this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
  }

  public override void OnEnter()
  {
    this.DoQuatLerp();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.Update)
      return;
    this.DoQuatLerp();
  }

  public override void OnLateUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.LateUpdate)
      return;
    this.DoQuatLerp();
  }

  public override void OnFixedUpdate()
  {
    if (this.everyFrameOption != QuaternionBaseAction.everyFrameOptions.FixedUpdate)
      return;
    this.DoQuatLerp();
  }

  private void DoQuatLerp()
  {
    this.storeResult.Value = Quaternion.Lerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
  }
}
