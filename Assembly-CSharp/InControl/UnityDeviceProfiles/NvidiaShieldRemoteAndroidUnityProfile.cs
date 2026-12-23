// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.NvidiaShieldRemoteAndroidUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class NvidiaShieldRemoteAndroidUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "NVIDIA Shield Remote";
    this.DeviceNotes = "NVIDIA Shield Remote on Android";
    this.DeviceClass = InputDeviceClass.Remote;
    this.DeviceStyle = InputDeviceStyle.NVIDIAShield;
    this.IncludePlatforms = new string[1]{ "Android" };
    this.Matchers = new InputDeviceMatcher[2]
    {
      new InputDeviceMatcher() { NameLiteral = "SHIELD Remote" },
      new InputDeviceMatcher() { NamePattern = "SHIELD Remote" }
    };
    this.ButtonMappings = new InputControlMapping[1]
    {
      new InputControlMapping()
      {
        Name = "A",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(0)
      }
    };
    this.AnalogMappings = new InputControlMapping[4]
    {
      InputDeviceProfile.DPadLeftMapping(4),
      InputDeviceProfile.DPadRightMapping(4),
      InputDeviceProfile.DPadUpMapping(5),
      InputDeviceProfile.DPadDownMapping(5)
    };
  }
}
