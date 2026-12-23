// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.LogitechF310ControllerMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class LogitechF310ControllerMacNativeProfile : Xbox360DriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Logitech F310 Controller";
    this.DeviceNotes = "Logitech F310 Controller on Mac";
    this.Matchers = new InputDeviceMatcher[2]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1133,
        ProductID = (OptionalUInt16) (ushort) 49693
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1133,
        ProductID = (OptionalUInt16) (ushort) 49686
      }
    };
  }
}
