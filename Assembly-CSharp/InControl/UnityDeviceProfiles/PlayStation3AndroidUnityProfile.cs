// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.PlayStation3AndroidUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class PlayStation3AndroidUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "PlayStation 3 Controller";
    this.DeviceNotes = "PlayStation 3 Controller on Android";
    this.DeviceClass = InputDeviceClass.Controller;
    this.DeviceStyle = InputDeviceStyle.PlayStation3;
    this.IncludePlatforms = new string[1]{ "Android" };
    this.Matchers = new InputDeviceMatcher[3]
    {
      new InputDeviceMatcher()
      {
        NameLiteral = "PLAYSTATION(R)3 Controller"
      },
      new InputDeviceMatcher()
      {
        NameLiteral = "SHENGHIC 2009/0708ZXW-V1Inc. PLAYSTATION(R)3Conteroller"
      },
      new InputDeviceMatcher()
      {
        NameLiteral = "Sony PLAYSTATION(R)3 Controller"
      }
    };
    this.LastResortMatchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher() { NamePattern = "PLAYSTATION(R)3" }
    };
    this.ButtonMappings = new InputControlMapping[10]
    {
      new InputControlMapping()
      {
        Name = "Cross",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "Circle",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "Square",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(2)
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
        Name = "Start",
        Target = InputControlType.Start,
        Source = InputDeviceProfile.Button(10)
      },
      new InputControlMapping()
      {
        Name = "System",
        Target = InputControlType.System,
        Source = InputDeviceProfile.MenuKey
      }
    };
    this.AnalogMappings = new InputControlMapping[14]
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
      InputDeviceProfile.DPadDownMapping(5),
      new InputControlMapping()
      {
        Name = "Left Trigger",
        Target = InputControlType.LeftTrigger,
        Source = InputDeviceProfile.Analog(6)
      },
      new InputControlMapping()
      {
        Name = "Right Trigger",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Analog(7)
      }
    };
  }
}
