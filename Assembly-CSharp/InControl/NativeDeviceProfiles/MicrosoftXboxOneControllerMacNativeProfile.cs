// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.MicrosoftXboxOneControllerMacNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class MicrosoftXboxOneControllerMacNativeProfile : XboxOneDriverMacNativeProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "Microsoft Xbox One Controller";
    this.DeviceNotes = "Microsoft Xbox One Controller on Mac";
    this.Matchers = new InputDeviceMatcher[2]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 721
      },
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 1118,
        ProductID = (OptionalUInt16) (ushort) 733
      }
    };
  }
}
