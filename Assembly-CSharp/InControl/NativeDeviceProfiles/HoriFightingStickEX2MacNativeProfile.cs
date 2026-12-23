// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.HoriFightingStickEX2MacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class HoriFightingStickEX2MacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Hori Fighting Stick EX2";
    this.DeviceNotes = "Hori Fighting Stick EX2 on Mac";
    this.Matchers = new InputDeviceMatcher[3]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3853,
        ProductID = (OptionalUInt16) (ushort) 10
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 7085,
        ProductID = (OptionalUInt16) (ushort) 62725
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 3853,
        ProductID = (OptionalUInt16) (ushort) 13
      }
    };
  }
}
