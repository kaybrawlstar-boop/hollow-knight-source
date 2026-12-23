// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.MaxFireBlaze5WindowsUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class MaxFireBlaze5WindowsUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "MaxFire Blaze5";
    this.DeviceNotes = "MaxFire Blaze5 Controller on Windows";
    this.DeviceClass = InputDeviceClass.Controller;
    this.IncludePlatforms = new string[1]{ "Windows" };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        NameLiteral = "Controller (MaxFire Blaze5)"
      }
    };
    this.ButtonMappings = new InputControlMapping[10]
    {
      new InputControlMapping()
      {
        Name = "1",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "2",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "3",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(2)
      },
      new InputControlMapping()
      {
        Name = "4",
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
        Name = "Start",
        Target = InputControlType.Start,
        Source = InputDeviceProfile.Button(7)
      },
      new InputControlMapping()
      {
        Name = "Select",
        Target = InputControlType.Select,
        Source = InputDeviceProfile.Button(6)
      },
      new InputControlMapping()
      {
        Name = "Left Stick Button",
        Target = InputControlType.LeftStickButton,
        Source = InputDeviceProfile.Button(8)
      },
      new InputControlMapping()
      {
        Name = "Right Stick Button",
        Target = InputControlType.RightStickButton,
        Source = InputDeviceProfile.Button(9)
      }
    };
    this.AnalogMappings = new InputControlMapping[14]
    {
      InputDeviceProfile.LeftStickLeftMapping(0),
      InputDeviceProfile.LeftStickRightMapping(0),
      InputDeviceProfile.LeftStickUpMapping(1),
      InputDeviceProfile.LeftStickDownMapping(1),
      InputDeviceProfile.RightStickLeftMapping(3),
      InputDeviceProfile.RightStickRightMapping(3),
      InputDeviceProfile.RightStickUpMapping(4),
      InputDeviceProfile.RightStickDownMapping(4),
      InputDeviceProfile.DPadLeftMapping(5),
      InputDeviceProfile.DPadRightMapping(5),
      InputDeviceProfile.DPadUpMapping2(6),
      InputDeviceProfile.DPadDownMapping2(6),
      new InputControlMapping()
      {
        Name = "Left Trigger",
        Target = InputControlType.LeftTrigger,
        Source = InputDeviceProfile.Analog(8),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Right Trigger",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Analog(9),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      }
    };
  }
}
