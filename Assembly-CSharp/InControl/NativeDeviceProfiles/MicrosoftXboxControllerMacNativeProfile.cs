// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.MicrosoftXboxControllerMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class MicrosoftXboxControllerMacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Microsoft Xbox Controller";
    this.DeviceNotes = "Microsoft Xbox Controller on Mac";
    this.Matchers = new InputDeviceMatcher[7]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) ushort.MaxValue,
        ProductID = (OptionalUInt16) ushort.MaxValue
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 649
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 648
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 645
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 514
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 647
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 648
      }
    };
  }
}
