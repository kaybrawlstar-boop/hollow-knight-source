// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.PlayStation4MacFirefoxUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class PlayStation4MacFirefoxUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "PlayStation 4 Controller";
    this.DeviceNotes = "PlayStation 4 Controller on Mac Firefox";
    this.DeviceClass = InputDeviceClass.Controller;
    this.DeviceStyle = InputDeviceStyle.PlayStation4;
    this.IncludePlatforms = new string[1]{ "Mac Firefox" };
    this.Matchers = new InputDeviceMatcher[2]
    {
      new InputDeviceMatcher()
      {
        NameLiteral = "54c-5c4-Wireless Controller"
      },
      new InputDeviceMatcher()
      {
        NameLiteral = "54c-9cc-Wireless Controller"
      }
    };
    this.LastResortMatchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        NamePattern = "Wireless Controller"
      }
    };
    this.ButtonMappings = new InputControlMapping[16 /*0x10*/]
    {
      new InputControlMapping()
      {
        Name = "Cross",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "Circle",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(2)
      },
      new InputControlMapping()
      {
        Name = "Square",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "Triangle",
        Target = InputControlType.Action4,
        Source = InputDeviceProfile.Button(3)
      },
      new InputControlMapping()
      {
        Name = "Left Bumper",
        Target = InputControlType.LeftBumper,
        Source = InputDeviceProfile.Button(4)
      },
      new InputControlMapping()
      {
        Name = "Right Bumper",
        Target = InputControlType.RightBumper,
        Source = InputDeviceProfile.Button(5)
      },
      new InputControlMapping()
      {
        Name = "Share",
        Target = InputControlType.Share,
        Source = InputDeviceProfile.Button(8)
      },
      new InputControlMapping()
      {
        Name = "Options",
        Target = InputControlType.Options,
        Source = InputDeviceProfile.Button(9)
      },
      new InputControlMapping()
      {
        Name = "Left Stick Button",
        Target = InputControlType.LeftStickButton,
        Source = InputDeviceProfile.Button(10)
      },
      new InputControlMapping()
      {
        Name = "Right Stick Button",
        Target = InputControlType.RightStickButton,
        Source = InputDeviceProfile.Button(11)
      },
      new InputControlMapping()
      {
        Name = "PlayStation",
        Target = InputControlType.System,
        Source = InputDeviceProfile.Button(12)
      },
      new InputControlMapping()
      {
        Name = "Touch Pad Button",
        Target = InputControlType.TouchPadButton,
        Source = InputDeviceProfile.Button(13)
      },
      new InputControlMapping()
      {
        Name = "DPad Up",
        Target = InputControlType.DPadUp,
        Source = InputDeviceProfile.Button(14)
      },
      new InputControlMapping()
      {
        Name = "DPad Down",
        Target = InputControlType.DPadDown,
        Source = InputDeviceProfile.Button(15)
      },
      new InputControlMapping()
      {
        Name = "DPad Left",
        Target = InputControlType.DPadLeft,
        Source = InputDeviceProfile.Button(16 /*0x10*/)
      },
      new InputControlMapping()
      {
        Name = "DPad Right",
        Target = InputControlType.DPadRight,
        Source = InputDeviceProfile.Button(17)
      }
    };
    this.AnalogMappings = new InputControlMapping[10]
    {
      new InputControlMapping()
      {
        Name = "Left Stick Left",
        Target = InputControlType.LeftStickLeft,
        Source = InputDeviceProfile.Analog(0),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Left Stick Right",
        Target = InputControlType.LeftStickRight,
        Source = InputDeviceProfile.Analog(0),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Left Stick Up",
        Target = InputControlType.LeftStickUp,
        Source = InputDeviceProfile.Analog(1),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Left Stick Down",
        Target = InputControlType.LeftStickDown,
        Source = InputDeviceProfile.Analog(1),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Right Stick Left",
        Target = InputControlType.RightStickLeft,
        Source = InputDeviceProfile.Analog(2),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Right Stick Right",
        Target = InputControlType.RightStickRight,
        Source = InputDeviceProfile.Analog(2),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Left Trigger",
        Target = InputControlType.LeftTrigger,
        Source = InputDeviceProfile.Analog(3),
        SourceRange = InputRangeType.MinusOneToOne,
        TargetRange = InputRangeType.ZeroToOne,
        IgnoreInitialZeroValue = true
      },
      new InputControlMapping()
      {
        Name = "Right Trigger",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Analog(4),
        SourceRange = InputRangeType.MinusOneToOne,
        TargetRange = InputRangeType.ZeroToOne,
        IgnoreInitialZeroValue = true
      },
      new InputControlMapping()
      {
        Name = "Right Stick Up",
        Target = InputControlType.RightStickUp,
        Source = InputDeviceProfile.Analog(5),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Right Stick Down",
        Target = InputControlType.RightStickDown,
        Source = InputDeviceProfile.Analog(5),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      }
    };
  }
}
