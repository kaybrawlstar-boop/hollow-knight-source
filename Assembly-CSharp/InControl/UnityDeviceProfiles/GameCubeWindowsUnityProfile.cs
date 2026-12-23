// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.GameCubeWindowsUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class GameCubeWindowsUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "GameCube Controller";
    this.DeviceNotes = "GameCube Controller on Windows";
    this.DeviceClass = InputDeviceClass.Controller;
    this.IncludePlatforms = new string[1]{ "Windows" };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher() { NameLiteral = "USB GamePad" }
    };
    this.ButtonMappings = new InputControlMapping[12]
    {
      new InputControlMapping()
      {
        Name = "A",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "X",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(2)
      },
      new InputControlMapping()
      {
        Name = "B",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "Y",
        Target = InputControlType.Action4,
        Source = InputDeviceProfile.Button(3)
      },
      new InputControlMapping()
      {
        Name = "Start",
        Target = InputControlType.Start,
        Source = InputDeviceProfile.Button(9)
      },
      new InputControlMapping()
      {
        Name = "Z",
        Target = InputControlType.RightBumper,
        Source = InputDeviceProfile.Button(7)
      },
      new InputControlMapping()
      {
        Name = "L",
        Target = InputControlType.LeftTrigger,
        Source = InputDeviceProfile.Button(4)
      },
      new InputControlMapping()
      {
        Name = "R",
        Target = InputControlType.RightTrigger,
        Source = InputDeviceProfile.Button(5)
      },
      new InputControlMapping()
      {
        Name = "DPad Up",
        Target = InputControlType.DPadUp,
        Source = InputDeviceProfile.Button(12)
      },
      new InputControlMapping()
      {
        Name = "DPad Down",
        Target = InputControlType.DPadDown,
        Source = InputDeviceProfile.Button(14)
      },
      new InputControlMapping()
      {
        Name = "DPad Left",
        Target = InputControlType.DPadLeft,
        Source = InputDeviceProfile.Button(15)
      },
      new InputControlMapping()
      {
        Name = "DPad Right",
        Target = InputControlType.DPadRight,
        Source = InputDeviceProfile.Button(13)
      }
    };
    this.AnalogMappings = new InputControlMapping[8]
    {
      InputDeviceProfile.LeftStickLeftMapping(0),
      InputDeviceProfile.LeftStickRightMapping(0),
      InputDeviceProfile.LeftStickUpMapping(1),
      InputDeviceProfile.LeftStickDownMapping(1),
      InputDeviceProfile.RightStickLeftMapping(5),
      InputDeviceProfile.RightStickRightMapping(5),
      InputDeviceProfile.RightStickUpMapping(2),
      InputDeviceProfile.RightStickDownMapping(2)
    };
  }
}
