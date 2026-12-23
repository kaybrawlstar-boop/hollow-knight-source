// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.MicrosoftXbox360ControllerMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class MicrosoftXbox360ControllerMacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Microsoft Xbox 360 Controller";
    this.DeviceNotes = "Microsoft Xbox 360 Controller on Mac";
    this.Matchers = new InputDeviceMatcher[7]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 654
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 655
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 307
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 63233
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 672
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3695,
        ProductID = (OptionalUInt16) (ushort) 62721
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 672
      }
    };
  }
}
