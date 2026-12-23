// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.SteelSeriesFreeLinuxUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class SteelSeriesFreeLinuxUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "SteelSeries Free";
    this.DeviceNotes = "SteelSeries Free on Linux";
    this.DeviceClass = InputDeviceClass.Controller;
    this.IncludePlatforms = new string[1]{ "Linux" };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        NameLiteral = "Zeemote: SteelSeries FREE"
      }
    };
    this.ButtonMappings = new InputControlMapping[8]
    {
      new InputControlMapping()
      {
        Name = "4",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "3",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "1",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(3)
      },
      new InputControlMapping()
      {
        Name = "2",
        Target = InputControlType.Action4,
        Source = InputDeviceProfile.Button(4)
      },
      new InputControlMapping()
      {
        Name = "Left Bumper",
        Target = InputControlType.LeftBumper,
        Source = InputDeviceProfile.Button(6)
      },
      new InputControlMapping()
      {
        Name = "Right Bumper",
        Target = InputControlType.RightBumper,
        Source = InputDeviceProfile.Button(7)
      },
      new InputControlMapping()
      {
        Name = "Back",
        Target = InputControlType.Select,
        Source = InputDeviceProfile.Button(12)
      },
      new InputControlMapping()
      {
        Name = "Start",
        Target = InputControlType.Start,
        Source = InputDeviceProfile.Button(11)
      }
    };
    this.AnalogMappings = new InputControlMapping[12]
    {
      InputDeviceProfile.LeftStickLeftMapping(0),
      InputDeviceProfile.LeftStickRightMapping(0),
      InputDeviceProfile.LeftStickUpMapping(1),
      InputDeviceProfile.LeftStickDownMapping(1),
      InputDeviceProfile.RightStickLeftMapping(2),
      InputDeviceProfile.RightStickRightMapping(2),
      InputDeviceProfile.RightStickUpMapping(3),
      InputDeviceProfile.RightStickDownMapping(3),
      InputDeviceProfile.DPadLeftMapping(4),
      InputDeviceProfile.DPadRightMapping(4),
      InputDeviceProfile.DPadUpMapping(5),
      InputDeviceProfile.DPadDownMapping(5)
    };
  }
}
