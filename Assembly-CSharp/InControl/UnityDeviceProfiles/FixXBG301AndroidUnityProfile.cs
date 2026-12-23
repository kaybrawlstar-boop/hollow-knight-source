// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.FixXBG301AndroidUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class FixXBG301AndroidUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "FIX XBG-301";
    this.DeviceNotes = "FIX XBG-301 on Android";
    this.DeviceClass = InputDeviceClass.Controller;
    this.IncludePlatforms = new string[1]{ "Android" };
    this.Matchers = new InputDeviceMatcher[2]
    {
      new InputDeviceMatcher()
      {
        NameLiteral = "FIX ALL IN ONE-AN  "
      },
      new InputDeviceMatcher()
      {
        NameLiteral = "FIX ALL IN ONE-AN "
      }
    };
    this.LastResortMatchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        NamePattern = "FIX ALL IN ONE-AN"
      }
    };
    this.ButtonMappings = new InputControlMapping[13]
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
        Name = "Select",
        Target = InputControlType.Select,
        Source = InputDeviceProfile.Button(11)
      },
      new InputControlMapping()
      {
        Name = "Home",
        Target = InputControlType.Home,
        Source = InputDeviceProfile.Button(12)
      },
      new InputControlMapping()
      {
        Name = "Start",
        Target = InputControlType.Start,
        Source = InputDeviceProfile.Button(10)
      },
      new InputControlMapping()
      {
        Name = "L1",
        Target = InputControlType.LeftBumper,
        Source = InputDeviceProfile.Button(4)
      },
      new InputControlMapping()
      {
        Name = "L2",
        Target = InputControlType.LeftTrigger,
        Source = InputDeviceProfile.Button(5)
      },
      new InputControlMapping()
      {
        Name = "R1",
        Target = InputControlType.RightBumper,
        Source = InputDeviceProfile.Button(6)
      },
      new InputControlMapping()
      {
        Name = "R2",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Button(7)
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
