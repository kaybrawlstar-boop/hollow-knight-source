// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.HoriEX2ControllerMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class HoriEX2ControllerMacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Hori EX2 Controller";
    this.DeviceNotes = "Hori EX2 Controller on Mac";
    this.Matchers = new InputDeviceMatcher[3]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3853,
        ProductID = (OptionalUInt16) (ushort) 13
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 7085,
        ProductID = (OptionalUInt16) (ushort) 62721
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 9414,
        ProductID = (OptionalUInt16) (ushort) 21760
      }
    };
  }
}
