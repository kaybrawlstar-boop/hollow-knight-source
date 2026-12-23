// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.BuffaloClassicWindowsUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class BuffaloClassicWindowsUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Buffalo Class Gamepad";
    this.DeviceNotes = "Buffalo Class Gamepad on Windows";
    this.DeviceClass = InputDeviceClass.Controller;
    this.IncludePlatforms = new string[1]{ "Windows" };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        NameLiteral = "USB,2-axis 8-button gamepad  "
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
        Source = InputDeviceProfile.Button(2)
      },
      new InputControlMapping()
      {
        Name = "Y",
        Target = InputControlType.Action3,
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
        Name = "Select",
        Target = InputControlType.Select,
        Source = InputDeviceProfile.Button(6)
      },
      new InputControlMapping()
      {
        Name = "Start",
        Target = InputControlType.Start,
        Source = InputDeviceProfile.Button(7)
      }
    };
    this.AnalogMappings = new InputControlMapping[4]
    {
      InputDeviceProfile.DPadLeftMapping(0),
      InputDeviceProfile.DPadRightMapping(0),
      InputDeviceProfile.DPadUpMapping(1),
      InputDeviceProfile.DPadDownMapping(1)
    };
  }
}
