// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DeviceShakeEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Device)]
[HutongGames.PlayMaker.Tooltip("Sends an Event when the mobile device is shaken.")]
public class DeviceShakeEvent : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Amount of acceleration required to trigger the event. Higher numbers require a harder shake.")]
  public FsmFloat shakeThreshold;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Event to send when Shake Threshold is exceded.")]
  public FsmEvent sendEvent;

  public override void Reset()
  {
    this.shakeThreshold = (FsmFloat) 3f;
    this.sendEvent = (FsmEvent) null;
  }

  public override void OnUpdate()
  {
    if ((double) Input.acceleration.sqrMagnitude <= (double) this.shakeThreshold.Value * (double) this.shakeThreshold.Value)
      return;
    this.Fsm.Event(this.sendEvent);
  }
}
