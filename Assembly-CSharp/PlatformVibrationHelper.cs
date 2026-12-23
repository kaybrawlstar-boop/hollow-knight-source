// Decompiled with JetBrains decompiler
// Type: PlatformVibrationHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine;

#nullable disable
public class PlatformVibrationHelper
{
  private GamepadVibrationMixer vibrationMixer;
  private InputDevice lastVibratingInputDevice;
  private bool lastVibrationWasEmpty;

  public PlatformVibrationHelper() => this.vibrationMixer = new GamepadVibrationMixer();

  public void Destroy()
  {
    if (this.lastVibratingInputDevice == null)
      return;
    this.lastVibratingInputDevice.StopVibration();
    this.lastVibratingInputDevice = (InputDevice) null;
  }

  public void UpdateVibration()
  {
    this.vibrationMixer.Update(Time.deltaTime);
    GamepadVibrationMixer.GamepadVibrationEmission.Values currentValues = this.vibrationMixer.CurrentValues;
    InputDevice activeDevice = InputManager.ActiveDevice;
    if (this.lastVibratingInputDevice != activeDevice)
    {
      if (this.lastVibratingInputDevice != null)
      {
        this.lastVibratingInputDevice.StopVibration();
        this.lastVibratingInputDevice = (InputDevice) null;
      }
      this.lastVibratingInputDevice = activeDevice;
      if (this.lastVibratingInputDevice != null)
        this.lastVibratingInputDevice.StopVibration();
      this.lastVibrationWasEmpty = false;
    }
    if (this.lastVibratingInputDevice == null)
      return;
    if (!this.lastVibrationWasEmpty || !currentValues.IsNearlyZero)
      this.lastVibratingInputDevice.Vibrate(currentValues.Small, currentValues.Large);
    this.lastVibrationWasEmpty = currentValues.IsNearlyZero;
  }

  public VibrationMixer GetMixer() => (VibrationMixer) this.vibrationMixer;
}
