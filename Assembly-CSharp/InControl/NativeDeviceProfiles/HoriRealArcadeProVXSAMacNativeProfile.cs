// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.HoriRealArcadeProVXSAMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class HoriRealArcadeProVXSAMacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Hori Real Arcade Pro VX SA";
    this.DeviceNotes = "Hori Real Arcade Pro VX SA on Mac";
    this.Matchers = new InputDeviceMatcher[2]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 7085,
        ProductID = (OptionalUInt16) (ushort) 62722
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 9414,
        ProductID = (OptionalUInt16) (ushort) 21761
      }
    };
  }
}
