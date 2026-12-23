// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.BuffaloClassicAmazonUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class BuffaloClassicAmazonUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Buffalo Class Gamepad";
    this.DeviceNotes = "Buffalo Class Gamepad on Amazon Fire TV";
    this.DeviceClass = InputDeviceClass.Controller;
    this.IncludePlatforms = new string[1]{ "Amazon AFT" };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        NameLiteral = "USB,2-axis 8-button gamepad  "
      }
    };
    this.ButtonMappings = new InputControlMapping[5]
    {
      new InputControlMapping()
      {
        Name = "A",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(15)
      },
      new InputControlMapping()
      {
        Name = "B",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(16 /*0x10*/)
      },
      new InputControlMapping()
      {
        Name = "X",
        Target = InputControlType.Action4,
        Source = InputDeviceProfile.Button(17)
      },
      new InputControlMapping()
      {
        Name = "Y",
        Target = InputControlType.Action3,
        Source = InputDeviceProfile.Button(18)
      },
      new InputControlMapping()
      {
        Name = "Left Bumper",
        Target = InputControlType.LeftBumper,
        Source = InputDeviceProfile.Button(19)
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
