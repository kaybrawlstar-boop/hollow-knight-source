// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.PlayStation4SteamLinkMacUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class PlayStation4SteamLinkMacUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "PlayStation 4 Controller via Steam Link";
    this.DeviceNotes = "PlayStation 4 Controller on Mac via Steam Link";
    this.DeviceClass = InputDeviceClass.Controller;
    this.IncludePlatforms = new string[1]{ "OS X" };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        NameLiteral = "Microsoft StreamingGamePad-1"
      }
    };
    this.ButtonMappings = new InputControlMapping[15]
    {
      new InputControlMapping()
      {
        Name = "Cross",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(16 /*0x10*/)
      },
      new InputControlMapping()
      {
        Name = "Circle",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(17)
      },
      new InputControlMapping()
      {
        Name = "Square",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(18)
      },
      new InputControlMapping()
      {
        Name = "Triangle",
        Target = InputControlType.Action4,
        Source = InputDeviceProfile.Button(19)
      },
      new InputControlMapping()
      {
        Name = "Left Bumper",
        Target = InputControlType.LeftBumper,
        Source = InputDeviceProfile.Button(13)
      },
      new InputControlMapping()
      {
        Name = "Right Bumper",
        Target = InputControlType.RightBumper,
        Source = InputDeviceProfile.Button(14)
      },
      new InputControlMapping()
      {
        Name = "Share",
        Target = InputControlType.Share,
        Source = InputDeviceProfile.Button(10)
      },
      new InputControlMapping()
      {
        Name = "Options",
        Target = InputControlType.Options,
        Source = InputDeviceProfile.Button(9)
      },
      new InputControlMapping()
      {
        Name = "DPad Up",
        Target = InputControlType.DPadUp,
        Source = InputDeviceProfile.Button(5)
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
        Source = InputDeviceProfile.Button(8)
      },
      new InputControlMapping()
      {
        Name = "Left Stick Button",
        Target = InputControlType.LeftStickButton,
        Source = InputDeviceProfile.Button(11)
      },
      new InputControlMapping()
      {
        Name = "Right Stick Button",
        Target = InputControlType.RightStickButton,
        Source = InputDeviceProfile.Button(12)
      },
      new InputControlMapping()
      {
        Name = "System",
        Target = InputControlType.System,
        Source = InputDeviceProfile.Button(15)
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
      InputDeviceProfile.LeftTriggerMapping(4),
      InputDeviceProfile.RightTriggerMapping(5)
    };
  }
}
