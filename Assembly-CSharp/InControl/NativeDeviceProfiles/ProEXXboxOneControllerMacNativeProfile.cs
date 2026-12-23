// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.ProEXXboxOneControllerMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class ProEXXboxOneControllerMacNativeProfile : XboxOneDriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Pro EX Xbox One Controller";
    this.DeviceNotes = "Pro EX Xbox One Controller on Mac";
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 9414,
        ProductID = (OptionalUInt16) (ushort) 21562
      }
    };
  }
}
