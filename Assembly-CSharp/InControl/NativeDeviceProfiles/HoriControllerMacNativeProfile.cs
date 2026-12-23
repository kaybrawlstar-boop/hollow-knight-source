// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.HoriControllerMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class HoriControllerMacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Hori Controller";
    this.DeviceNotes = "Hori Controller on Mac";
    this.Matchers = new InputDeviceMatcher[5]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3853,
        ProductID = (OptionalUInt16) (ushort) 220
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3853,
        ProductID = (OptionalUInt16) (ushort) 103
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3853,
        ProductID = (OptionalUInt16) (ushort) 256 /*0x0100*/
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 7085,
        ProductID = (OptionalUInt16) (ushort) 21760
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 7085,
        ProductID = (OptionalUInt16) (ushort) 654
      }
    };
  }
}
