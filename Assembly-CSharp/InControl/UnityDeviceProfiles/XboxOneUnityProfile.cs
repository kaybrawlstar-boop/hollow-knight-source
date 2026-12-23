// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.XboxOneUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class XboxOneUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Xbox One Controller";
    this.DeviceNotes = "Xbox One Controller on Xbox One";
    this.DeviceClass = InputDeviceClass.Controller;
    this.DeviceStyle = InputDeviceStyle.XboxOne;
    this.IncludePlatforms = new string[2]
    {
      "XBOXONE",
      "DURANGOOS"
    };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        NameLiteral = "Windows.Xbox.Input.Gamepad"
      }
    };
    this.ButtonMappings = new InputControlMapping[10]
    {
      new InputControlMapping()
      {
        Name = "A",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "B",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "X",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(2)
      },
      new InputControlMapping()
      {
        Name = "Y",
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
        Name = "Left Stick Button",
        Target = InputControlType.LeftStickButton,
        Source = InputDeviceProfile.Button(8)
      },
      new InputControlMapping()
      {
        Name = "Right Stick Button",
        Target = InputControlType.RightStickButton,
        Source = InputDeviceProfile.Button(9)
      },
      new InputControlMapping()
      {
        Name = "View",
        Target = InputControlType.View,
        Source = InputDeviceProfile.Button(6)
      },
      new InputControlMapping()
      {
        Name = "Menu",
        Target = InputControlType.Menu,
        Source = InputDeviceProfile.Button(7)
      }
    };
    this.AnalogMappings = new InputControlMapping[16 /*0x10*/]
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
        Source = InputDeviceProfile.Analog(2),
        SourceRange = InputRangeType.ZeroToOne,
        TargetRange = InputRangeType.ZeroToOne
      },
      new InputControlMapping()
      {
        Name = "Right Trigger",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Analog(2),
        SourceRange = InputRangeType.ZeroToMinusOne,
        TargetRange = InputRangeType.ZeroToOne
      },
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
