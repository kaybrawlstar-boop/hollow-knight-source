// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DeviceOrientationEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Device)]
[HutongGames.PlayMaker.Tooltip("Sends an Event based on the Orientation of the mobile device.")]
public class DeviceOrientationEvent : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("Note: If device is physically situated between discrete positions, as when (for example) rotated diagonally, system will report Unknown orientation.")]
  public DeviceOrientation orientation;
  [HutongGames.PlayMaker.Tooltip("The event to send if the device orientation matches Orientation.")]
  public FsmEvent sendEvent;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if you want to wait for the orientation to be true.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.orientation = DeviceOrientation.Portrait;
    this.sendEvent = (FsmEvent) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoDetectDeviceOrientation();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoDetectDeviceOrientation();

  private void DoDetectDeviceOrientation()
  {
    if (Input.deviceOrientation != this.orientation)
      return;
    this.Fsm.Event(this.sendEvent);
  }
}
