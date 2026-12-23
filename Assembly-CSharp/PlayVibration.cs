// Decompiled with JetBrains decompiler
// Type: PlayVibration
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class PlayVibration : FsmStateAction
{
  [ObjectType(typeof (LowFidelityVibrations))]
  public FsmEnum lowFidelityVibration;
  [ObjectType(typeof (TextAsset))]
  public FsmObject highFidelityVibration;
  [ObjectType(typeof (VibrationMotors))]
  public FsmEnum motors;
  public FsmFloat loopTime;
  public FsmBool isLooping;
  public FsmString tag;
  [ObjectType(typeof (GamepadVibration))]
  public FsmObject gamepadVibration;
  private float cooldownTimer;

  public override void Reset()
  {
    base.Reset();
    FsmEnum fsmEnum1 = new FsmEnum();
    fsmEnum1.UseVariable = false;
    this.lowFidelityVibration = fsmEnum1;
    FsmObject fsmObject = new FsmObject();
    fsmObject.UseVariable = false;
    this.highFidelityVibration = fsmObject;
    FsmEnum fsmEnum2 = new FsmEnum();
    fsmEnum2.UseVariable = false;
    fsmEnum2.Value = (Enum) (Enum) VibrationMotors.All;
    this.motors = fsmEnum2;
    FsmFloat fsmFloat = new FsmFloat();
    fsmFloat.UseVariable = true;
    this.loopTime = fsmFloat;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    this.Play(false);
    this.EnqueueNextLoop();
  }

  private void Play(bool loop)
  {
    VibrationMotors motors = VibrationMotors.All;
    if (!this.motors.IsNone)
      motors = (VibrationMotors) this.motors.Value;
    VibrationManager.PlayVibrationClipOneShot(VibrationData.Create((LowFidelityVibrations) this.lowFidelityVibration.Value, this.highFidelityVibration.Value as TextAsset, this.gamepadVibration.Value as GamepadVibration), new VibrationTarget?(new VibrationTarget(motors)), loop, this.tag.Value ?? "");
  }

  public override void OnUpdate()
  {
    base.OnUpdate();
    this.cooldownTimer -= Time.deltaTime;
    if ((double) this.cooldownTimer > 0.0)
      return;
    this.Play(false);
    this.EnqueueNextLoop();
  }

  private void EnqueueNextLoop()
  {
    float num = 0.0f;
    if (!this.loopTime.IsNone)
      num = this.loopTime.Value;
    if ((double) num < (double) Mathf.Epsilon)
      this.Finish();
    else
      this.cooldownTimer = num;
  }
}
