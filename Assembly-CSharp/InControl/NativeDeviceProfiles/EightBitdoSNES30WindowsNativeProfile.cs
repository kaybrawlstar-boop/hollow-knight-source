// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.EightBitdoSNES30WindowsNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class EightBitdoSNES30WindowsNativeProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "8Bitdo SNES30 Controller";
    this.DeviceNotes = "8Bitdo SNES30 Controller on Windows";
    this.DeviceClass = InputDeviceClass.Controller;
    this.DeviceStyle = InputDeviceStyle.NintendoSNES;
    this.IncludePlatforms = new string[1]{ "Windows" };
    this.Matchers = new InputDeviceMatcher[2]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 11720,
        ProductID = (OptionalUInt16) (ushort) 43808
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 11720,
        ProductID = (OptionalUInt16) (ushort) 10304
      }
    };
    this.ButtonMappings = new InputControlMapping[8]
    {
      new InputControlMapping()
      {
        Name = "A",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "B",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "X",
        Target = InputControlType.Action4,
        Source = InputDeviceProfile.Button(3)
      },
      new InputControlMapping()
      {
        Name = "Y",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(4)
      },
      new InputControlMapping()
      {
        Name = "Left Trigger",
        Target = InputControlType.LeftTrigger,
        Source = InputDeviceProfile.Button(6)
      },
      new InputControlMapping()
      {
        Name = "Right Trigger",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Button(7)
      },
      new InputControlMapping()
      {
        Name = "Select",
        Target = InputControlType.Select,
        Source = InputDeviceProfile.Button(10)
      },
      new InputControlMapping()
      {
        Name = "Start",
        Target = InputControlType.Start,
        Source = InputDeviceProfile.Button(11)
      }
    };
    this.AnalogMappings = new InputControlMapping[4]
    {
      new InputControlMapping()
      {
        Name = "DPad Up",
        Target = InputControlType.DPadUp,
        Source = InputDeviceProfile.Analog(2),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "DPad Down",
        Target = InputControlType.DPadDown,
        Source = InputDeviceProfile.Analog(2),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "DPad Left",
        Target = InputControlType.DPadLeft,
        Source = InputDeviceProfile.Analog(3),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "DPad Right",
        Target = InputControlType.DPadRight,
        Source = InputDeviceProfile.Analog(3),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      }
    };
  }
}
