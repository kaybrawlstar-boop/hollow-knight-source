// Decompiled with JetBrains decompiler
// Type: InControl.SwitchSimpleInputDevice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl;

public class SwitchSimpleInputDevice : InputDevice, VibrationManager.IVibrationMixerProvider
{
  private const float LowerDeadZone = 0.2f;
  private const float UpperDeadZone = 0.9f;
  private const float AnalogStickNormalize = 3.051851E-05f;

  public SwitchSimpleInputDevice()
    : base("Switch")
  {
    this.Meta = "JoyCon/Pro Controller";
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
    this.AddControl(InputControlType.Action1, "B");
    this.AddControl(InputControlType.Action2, "A");
    this.AddControl(InputControlType.Action3, "Y");
    this.AddControl(InputControlType.Action4, "X");
    this.AddControl(InputControlType.LeftBumper, "Left Bumper");
    this.AddControl(InputControlType.RightBumper, "Right Bumper");
    this.AddControl(InputControlType.LeftStickButton, "Left Stick Button");
    this.AddControl(InputControlType.RightStickButton, "Right Stick Button");
    this.AddControl(InputControlType.Select, "Minus");
    this.AddControl(InputControlType.Start, "Plus");
  }

  public override void Update(ulong updateTick, float deltaTime)
  {
    this.Commit(updateTick, deltaTime);
  }

  public bool IsConnected => false;

  VibrationMixer VibrationManager.IVibrationMixerProvider.GetVibrationMixer()
  {
    return (VibrationMixer) null;
  }
}
