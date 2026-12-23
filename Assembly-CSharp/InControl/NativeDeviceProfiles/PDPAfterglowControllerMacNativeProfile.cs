// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.PDPAfterglowControllerMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class PDPAfterglowControllerMacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "PDP Afterglow Controller";
    this.DeviceNotes = "PDP Afterglow Controller on Mac";
    this.Matchers = new InputDeviceMatcher[13]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 9414,
        ProductID = (OptionalUInt16) (ushort) 64252
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 7085,
        ProductID = (OptionalUInt16) (ushort) 63751
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 9414,
        ProductID = (OptionalUInt16) (ushort) 64253
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 742
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 7085,
        ProductID = (OptionalUInt16) (ushort) 768 /*0x0300*/
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 9414,
        ProductID = (OptionalUInt16) (ushort) 22554
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 1043
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 7085,
        ProductID = (OptionalUInt16) (ushort) 63744
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 63744
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 275
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 531
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 4779,
        ProductID = (OptionalUInt16) (ushort) 769
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 4371
      }
    };
  }
}
