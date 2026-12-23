// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.AndroidTVRemoteUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class AndroidTVRemoteUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Android TV Remote";
    this.DeviceNotes = "Android TV Remote on Android TV";
    this.DeviceClass = InputDeviceClass.Remote;
    this.IncludePlatforms = new string[1]{ "Android" };
    this.Matchers = new InputDeviceMatcher[3]
    {
      new InputDeviceMatcher() { NameLiteral = "" },
      new InputDeviceMatcher() { NameLiteral = "touch-input" },
      new InputDeviceMatcher()
      {
        NameLiteral = "navigation-input"
      }
    };
    this.ButtonMappings = new InputControlMapping[2]
    {
      new InputControlMapping()
      {
        Name = "A",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "Back",
        Target = InputControlType.Back,
        Source = InputDeviceProfile.EscapeKey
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
