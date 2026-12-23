// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.AppleTVRemoteUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class AppleTVRemoteUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Apple TV Remote";
    this.DeviceNotes = "Apple TV Remote on tvOS";
    this.DeviceClass = InputDeviceClass.Remote;
    this.DeviceStyle = InputDeviceStyle.AppleMFi;
    this.IncludePlatforms = new string[1]{ "AppleTV" };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher() { NamePattern = "Remote" }
    };
    this.LowerDeadZone = 0.05f;
    this.UpperDeadZone = 0.95f;
    this.ButtonMappings = new InputControlMapping[3]
    {
      new InputControlMapping()
      {
        Name = "TouchPad Click",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(14)
      },
      new InputControlMapping()
      {
        Name = "Play/Pause",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(15)
      },
      new InputControlMapping()
      {
        Name = "Menu",
        Target = InputControlType.Menu,
        Source = InputDeviceProfile.Button(0)
      }
    };
    this.AnalogMappings = new InputControlMapping[11]
    {
      InputDeviceProfile.LeftStickLeftMapping(0),
      InputDeviceProfile.LeftStickRightMapping(0),
      InputDeviceProfile.LeftStickUpMapping(1),
      InputDeviceProfile.LeftStickDownMapping(1),
      new InputControlMapping()
      {
        Name = "TouchPad X",
        Target = InputControlType.TouchPadXAxis,
        Source = InputDeviceProfile.Analog(0),
        Raw = true
      },
      new InputControlMapping()
      {
        Name = "TouchPad Y",
        Target = InputControlType.TouchPadYAxis,
        Source = InputDeviceProfile.Analog(1),
        Raw = true
      },
      new InputControlMapping()
      {
        Name = "Orientation X",
        Target = InputControlType.TiltX,
        Source = InputDeviceProfile.Analog(15),
        Passive = true
      },
      new InputControlMapping()
      {
        Name = "Orientation Y",
        Target = InputControlType.TiltY,
        Source = InputDeviceProfile.Analog(16 /*0x10*/),
        Passive = true
      },
      new InputControlMapping()
      {
        Name = "Orientation Z",
        Target = InputControlType.TiltZ,
        Source = InputDeviceProfile.Analog(17),
        Passive = true
      },
      new InputControlMapping()
      {
        Name = "Acceleration X",
        Target = InputControlType.Analog0,
        Source = InputDeviceProfile.Analog(18),
        Passive = true
      },
      new InputControlMapping()
      {
        Name = "Acceleration Y",
        Target = InputControlType.Analog1,
        Source = InputDeviceProfile.Analog(19),
        Passive = true
      }
    };
  }
}
