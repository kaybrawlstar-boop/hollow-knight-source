// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.PlayStation4UnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class PlayStation4UnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "DUALSHOCK®4 wireless controller";
    this.DeviceNotes = "DUALSHOCK®4 wireless controller on PlayStation®4 system";
    this.DeviceClass = InputDeviceClass.Controller;
    this.DeviceStyle = InputDeviceStyle.PlayStation4;
    this.IncludePlatforms = new string[2]{ "PS4", "ORBIS" };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher() { NamePattern = "controller" }
    };
    this.ButtonMappings = new InputControlMapping[10]
    {
      new InputControlMapping()
      {
        Name = "cross button",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "circle button",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "square button",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(2)
      },
      new InputControlMapping()
      {
        Name = "triangle button",
        Target = InputControlType.Action4,
        Source = InputDeviceProfile.Button(3)
      },
      new InputControlMapping()
      {
        Name = "L1 button",
        Target = InputControlType.LeftBumper,
        Source = InputDeviceProfile.Button(4)
      },
      new InputControlMapping()
      {
        Name = "R1 button",
        Target = InputControlType.RightBumper,
        Source = InputDeviceProfile.Button(5)
      },
      new InputControlMapping()
      {
        Name = "touch pad button",
        Target = InputControlType.TouchPadButton,
        Source = InputDeviceProfile.Button(6)
      },
      new InputControlMapping()
      {
        Name = "OPTIONS button",
        Target = InputControlType.Options,
        Source = InputDeviceProfile.Button(7)
      },
      new InputControlMapping()
      {
        Name = "L3 button",
        Target = InputControlType.LeftStickButton,
        Source = InputDeviceProfile.Button(8)
      },
      new InputControlMapping()
      {
        Name = "R3 button",
        Target = InputControlType.RightStickButton,
        Source = InputDeviceProfile.Button(9)
      }
    };
    this.AnalogMappings = new InputControlMapping[14]
    {
      new InputControlMapping()
      {
        Name = "left stick left",
        Target = InputControlType.LeftStickLeft,
        Source = InputDeviceProfile.Analog(0),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "left stick right",
        Target = InputControlType.LeftStickRight,
        Source = InputDeviceProfile.Analog(0),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "left stick up",
        Target = InputControlType.LeftStickUp,
        Source = InputDeviceProfile.Analog(1),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "left stick down",
        Target = InputControlType.LeftStickDown,
        Source = InputDeviceProfile.Analog(1),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "right stick left",
        Target = InputControlType.RightStickLeft,
        Source = InputDeviceProfile.Analog(3),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "right stick right",
        Target = InputControlType.RightStickRight,
        Source = InputDeviceProfile.Analog(3),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "right stick up",
        Target = InputControlType.RightStickUp,
        Source = InputDeviceProfile.Analog(4),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "right stick down",
        Target = InputControlType.RightStickDown,
        Source = InputDeviceProfile.Analog(4),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "left button",
        Target = InputControlType.DPadLeft,
        Source = InputDeviceProfile.Analog(5),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "right button",
        Target = InputControlType.DPadRight,
        Source = InputDeviceProfile.Analog(5),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "up button",
        Target = InputControlType.DPadUp,
        Source = InputDeviceProfile.Analog(6),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "down button",
        Target = InputControlType.DPadDown,
        Source = InputDeviceProfile.Analog(6),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "L2 button",
        Target = InputControlType.LeftTrigger,
        Source = InputDeviceProfile.Analog(7)
      },
      new InputControlMapping()
      {
        Name = "R2 button",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Analog(2),
        Invert = true
      }
    };
  }
}
