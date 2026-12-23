// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.ThrustMasterFerrari430RacingWheelMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class ThrustMasterFerrari430RacingWheelMacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "ThrustMaster Ferrari 430 Racing Wheel";
    this.DeviceNotes = "ThrustMaster Ferrari 430 Racing Wheel on Mac";
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1103,
        ProductID = (OptionalUInt16) (ushort) 46683
      }
    };
  }
}
