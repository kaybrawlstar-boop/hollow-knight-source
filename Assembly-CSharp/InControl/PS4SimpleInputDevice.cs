// Decompiled with JetBrains decompiler
// Type: InControl.PS4SimpleInputDevice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace InControl;

public class PS4SimpleInputDevice : InputDevice, VibrationManager.IVibrationMixerProvider
{
  private const float LowerDeadZone = 0.2f;
  private const float UpperDeadZone = 0.9f;
  private GamepadVibrationMixer vibrationMixer;
  private const int VibrationMotorMax = 255 /*0xFF*/;

  public PS4SimpleInputDevice()
    : base("DUALSHOCK®4")
  {
    this.Meta = "PS4 DUALSHOCK®4";
    this.AddControl(InputControlType.LeftStickLeft, "Left Stick Left", 0.2f, 0.9f);
    this.AddControl(InputControlType.LeftStickRight, "Left Stick Right", 0.2f, 0.9f);
    this.AddControl(InputControlType.LeftStickUp, "Left Stick Up", 0.2f, 0.9f);
    this.AddControl(InputControlType.LeftStickDown, "Left Stick Down", 0.2f, 0.9f);
    this.AddControl(InputControlType.RightStickLeft, "Right Stick Left", 0.2f, 0.9f);
    this.AddControl(InputControlType.RightStickRight, "Right Stick Right", 0.2f, 0.9f);
    this.AddControl(InputControlType.RightStickUp, "Right Stick Up", 0.2f, 0.9f);
    this.AddControl(InputControlType.RightStickDown, "Right Stick Down", 0.2f, 0.9f);
    this.AddControl(InputControlType.LeftTrigger, "Left Trigger", 0.2f, 0.9f);
    this.AddControl(InputControlType.RightTrigger, "Right Trigger", 0.2f, 0.9f);
    this.AddControl(InputControlType.DPadUp, "DPad Up", 0.2f, 0.9f);
    this.AddControl(InputControlType.DPadDown, "DPad Down", 0.2f, 0.9f);
    this.AddControl(InputControlType.DPadLeft, "DPad Left", 0.2f, 0.9f);
    this.AddControl(InputControlType.DPadRight, "DPad Right", 0.2f, 0.9f);
    this.AddControl(InputControlType.Action1, "Cross");
    this.AddControl(InputControlType.Action2, "Circle");
    this.AddControl(InputControlType.Action3, "Square");
    this.AddControl(InputControlType.Action4, "Triangle");
    this.AddControl(InputControlType.LeftBumper, "Left Bumper");
    this.AddControl(InputControlType.RightBumper, "Right Bumper");
    this.AddControl(InputControlType.LeftStickButton, "Left Stick Button");
    this.AddControl(InputControlType.RightStickButton, "Right Stick Button");
    this.AddControl(InputControlType.TouchPadButton, "Touchpad Click");
    this.AddControl(InputControlType.Options, "Options");
    this.vibrationMixer = new GamepadVibrationMixer(GamepadVibrationMixer.PlatformAdjustments.DualShock);
  }

  public override void Update(ulong updateTick, float deltaTime)
  {
    this.Commit(updateTick, deltaTime);
  }

  private static int GetNativeVibrationValue(float strength)
  {
    return Mathf.Clamp(Mathf.FloorToInt(strength * 256f), 0, (int) byte.MaxValue);
  }

  public bool IsConnected => false;

  VibrationMixer VibrationManager.IVibrationMixerProvider.GetVibrationMixer()
  {
    return (VibrationMixer) null;
  }

  private class ButtonMap
  {
    public InputControlType ControlType;
    public string ButtonName;
    public string UnityKeyName;
  }
}
