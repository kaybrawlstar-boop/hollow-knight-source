// Decompiled with JetBrains decompiler
// Type: InControl.UnityDeviceProfiles.AmazonFireTVRemoteUnityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.UnityDeviceProfiles;

[Preserve]
[UnityInputDeviceProfile]
public class AmazonFireTVRemoteUnityProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Amazon Fire TV Remote";
    this.DeviceNotes = "Amazon Fire TV Remote on Amazon Fire TV";
    this.DeviceClass = InputDeviceClass.Remote;
    this.DeviceStyle = InputDeviceStyle.AmazonFireTV;
    this.IncludePlatforms = new string[1]{ "Amazon AFT" };
    this.Matchers = new InputDeviceMatcher[2]
    {
      new InputDeviceMatcher() { NameLiteral = "" },
      new InputDeviceMatcher()
      {
        NameLiteral = "Amazon Fire TV Remote"
      }
    };
    this.ButtonMappings = new InputControlMapping[3]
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
      },
      new InputControlMapping()
      {
        Name = "Menu",
        Target = InputControlType.Menu,
        Source = InputDeviceProfile.MenuKey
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
