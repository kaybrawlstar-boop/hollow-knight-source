// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.XTR55_G2_WindowsNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class XTR55_G2_WindowsNativeProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "SAILI Simulator XTR5.5 G2 FMS Controller";
    this.DeviceNotes = "SAILI Simulator XTR5.5 G2 FMS Controller on Windows";
    this.DeviceClass = InputDeviceClass.Controller;
    this.IncludePlatforms = new string[1]{ "Windows" };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) (ushort) 2971,
        ProductID = (OptionalUInt16) (ushort) 16402,
        NameLiteral = "SAILI Simulator --- XTR5.5+G2+FMS Controller"
      }
    };
  }
}
