// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.PDPAfterglowPrismaticControllerMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class PDPAfterglowPrismaticControllerMacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "PDP Afterglow Prismatic Controller";
    this.DeviceNotes = "PDP Afterglow Prismatic Controller on Mac";
    this.Matchers = new InputDeviceMatcher[3]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 313
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 691
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 696
      }
    };
  }
}
