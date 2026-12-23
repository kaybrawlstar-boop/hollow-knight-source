// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.GameCubeMayflashWindowsNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class GameCubeMayflashWindowsNativeProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "GameCube Controller";
    this.DeviceNotes = "GameCube Controller on Windows via MAYFLASH adapter";
    this.DeviceClass = InputDeviceClass.Controller;
    this.DeviceStyle = InputDeviceStyle.NintendoGameCube;
    this.UpperDeadZone = 0.7f;
    this.IncludePlatforms = new string[1]{ "Windows" };
    this.Matchers = new InputDeviceMatcher[2]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 121,
        ProductID = (OptionalUInt16) (ushort) 6211
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 121,
        ProductID = (OptionalUInt16) (ushort) 6212
      }
    };
    this.ButtonMappings = new InputControlMapping[12]
    {
      new InputControlMapping()
      {
        Name = "A",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "B",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(2)
      },
      new InputControlMapping()
      {
        Name = "X",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "Y",
        Target = InputControlType.Action4,
        Source = InputDeviceProfile.Button(3)
      },
      new InputControlMapping()
      {
        Name = "Left Trigger Button",
        Target = InputControlType.Action5,
        Source = InputDeviceProfile.Button(4)
      },
      new InputControlMapping()
      {
        Name = "Right Trigger Button",
        Target = InputControlType.Action6,
        Source = InputDeviceProfile.Button(5)
      },
      new InputControlMapping()
      {
        Name = "Z",
        Target = InputControlType.RightBumper,
        Source = InputDeviceProfile.Button(7)
      },
      new InputControlMapping()
      {
        Name = "Start",
        Target = InputControlType.Start,
        Source = InputDeviceProfile.Button(9)
      },
      new InputControlMapping()
      {
        Name = "DPad Up",
        Target = InputControlType.DPadUp,
        Source = InputDeviceProfile.Button(12)
      },
      new InputControlMapping()
      {
        Name = "DPad Right",
        Target = InputControlType.DPadRight,
        Source = InputDeviceProfile.Button(13)
      },
      new InputControlMapping()
      {
        Name = "DPad Down",
        Target = InputControlType.DPadDown,
        Source = InputDeviceProfile.Button(14)
      },
      new InputControlMapping()
      {
        Name = "DPad Left",
        Target = InputControlType.DPadLeft,
        Source = InputDeviceProfile.Button(15)
      }
    };
    this.AnalogMappings = new InputControlMapping[14]
    {
      new InputControlMapping()
      {
        Name = "C Left",
        Target = InputControlType.RightStickLeft,
        Source = InputDeviceProfile.Analog(0),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "C Right",
        Target = InputControlType.RightStickRight,
        Source = InputDeviceProfile.Analog(0),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "C Up",
        Target = InputControlType.RightStickUp,
        Source = InputDeviceProfile.Analog(1),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "C Down",
        Target = InputControlType.RightStickDown,
        Source = InputDeviceProfile.Analog(1),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Left Stick Up",
        Target = InputControlType.LeftStickUp,
        Source = InputDeviceProfile.Analog(2),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Left Stick Down",
        Target = InputControlType.LeftStickDown,
        Source = InputDeviceProfile.Analog(2),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Left Stick Left",
        Target = InputControlType.LeftStickLeft,
        Source = InputDeviceProfile.Analog(3),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Left Stick Right",
        Target = InputControlType.LeftStickRight,
        Source = InputDeviceProfile.Analog(3),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Right Trigger",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Analog(4),
        SourceRange = InputRangeType.MinusOneToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Left Trigger",
        Target = InputControlType.LeftTrigger,
        Source = InputDeviceProfile.Analog(5),
        SourceRange = InputRangeType.MinusOneToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "DPad Left",
        Target = InputControlType.DPadLeft,
        Source = InputDeviceProfile.Analog(6),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "DPad Right",
        Target = InputControlType.DPadRight,
        Source = InputDeviceProfile.Analog(6),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "DPad Up",
        Target = InputControlType.DPadUp,
        Source = InputDeviceProfile.Analog(7),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "DPad Down",
        Target = InputControlType.DPadDown,
        Source = InputDeviceProfile.Analog(7),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      }
    };
  }
}
