// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.AppleTVWirelessControllerUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class AppleTVWirelessControllerUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Apple TV Controller";
    this.DeviceNotes = "Apple TV Controller on tvOS";
    this.DeviceClass = InputDeviceClass.Controller;
    this.DeviceStyle = InputDeviceStyle.AppleMFi;
    this.IncludePlatforms = new string[1]{ "AppleTV" };
    this.Matchers = new InputDeviceMatcher[3]
    {
      new InputDeviceMatcher() { NamePattern = "controller" },
      new InputDeviceMatcher() { NamePattern = "basic" },
      new InputDeviceMatcher() { NamePattern = "extended" }
    };
    this.LowerDeadZone = 0.05f;
    this.UpperDeadZone = 0.95f;
    this.ButtonMappings = new InputControlMapping[11]
    {
      new InputControlMapping()
      {
        Name = "A",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(14)
      },
      new InputControlMapping()
      {
        Name = "B",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(13)
      },
      new InputControlMapping()
      {
        Name = "X",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(15)
      },
      new InputControlMapping()
      {
        Name = "Y",
        Target = InputControlType.Action4,
        Source = InputDeviceProfile.Button(12)
      },
      new InputControlMapping()
      {
        Name = "DPad Up",
        Target = InputControlType.DPadUp,
        Source = InputDeviceProfile.Button(4)
      },
      new InputControlMapping()
      {
        Name = "DPad Down",
        Target = InputControlType.DPadDown,
        Source = InputDeviceProfile.Button(6)
      },
      new InputControlMapping()
      {
        Name = "DPad Left",
        Target = InputControlType.DPadLeft,
        Source = InputDeviceProfile.Button(7)
      },
      new InputControlMapping()
      {
        Name = "DPad Right",
        Target = InputControlType.DPadRight,
        Source = InputDeviceProfile.Button(5)
      },
      new InputControlMapping()
      {
        Name = "Left Bumper",
        Target = InputControlType.LeftBumper,
        Source = InputDeviceProfile.Button(8)
      },
      new InputControlMapping()
      {
        Name = "Right Bumper",
        Target = InputControlType.RightBumper,
        Source = InputDeviceProfile.Button(9)
      },
      new InputControlMapping()
      {
        Name = "Menu",
        Target = InputControlType.Menu,
        Source = InputDeviceProfile.Button(0)
      }
    };
    this.AnalogMappings = new InputControlMapping[10]
    {
      InputDeviceProfile.LeftStickLeftMapping(0),
      InputDeviceProfile.LeftStickRightMapping(0),
      InputDeviceProfile.LeftStickUpMapping(1),
      InputDeviceProfile.LeftStickDownMapping(1),
      InputDeviceProfile.RightStickLeftMapping(2),
      InputDeviceProfile.RightStickRightMapping(2),
      InputDeviceProfile.RightStickUpMapping(3),
      InputDeviceProfile.RightStickDownMapping(3),
      new InputControlMapping()
      {
        Name = "Left Trigger",
        Target = InputControlType.LeftTrigger,
        Source = InputDeviceProfile.Analog(10)
      },
      new InputControlMapping()
      {
        Name = "Right Trigger",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Analog(11)
      }
    };
  }
}
