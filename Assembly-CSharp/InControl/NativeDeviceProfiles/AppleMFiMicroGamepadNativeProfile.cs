// Decompiled with JetBrains decompiler
// Type: InControl.NativeDeviceProfiles.AppleMFiMicroGamepadNativeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl.NativeDeviceProfiles;

[Preserve]
[NativeInputDeviceProfile]
public class AppleMFiMicroGamepadNativeProfile : InputDeviceProfile
{
  public override void Define()
  {
    base.Define();
    this.DeviceName = "{NAME} MFi Controller";
    this.DeviceNotes = "MFi Controller on iOS / tvOS / macOS";
    this.DeviceClass = InputDeviceClass.Controller;
    this.DeviceStyle = InputDeviceStyle.AppleMFi;
    this.IncludePlatforms = new string[6]
    {
      "iOS",
      "tvOS",
      "iPhone",
      "iPad",
      "AppleTV",
      "OS X"
    };
    this.Matchers = new InputDeviceMatcher[1]
    {
      new InputDeviceMatcher()
      {
        VendorID = (OptionalUInt16) ushort.MaxValue,
        ProductID = (OptionalUInt16) (ushort) 0,
        VersionNumber = (OptionalUInt32) 1U
      }
    };
    this.ButtonMappings = new InputControlMapping[7]
    {
      new InputControlMapping()
      {
        Name = "A",
        Target = InputControlType.Action1,
        Source = InputDeviceProfile.Button(0)
      },
      new InputControlMapping()
      {
        Name = "X",
        Target = InputControlType.Action2,
        Source = InputDeviceProfile.Button(1)
      },
      new InputControlMapping()
      {
        Name = "DPad Up",
        Target = InputControlType.DPadUp,
        Source = InputDeviceProfile.Button(2)
      },
      new InputControlMapping()
      {
        Name = "DPad Down",
        Target = InputControlType.DPadDown,
        Source = InputDeviceProfile.Button(3)
      },
      new InputControlMapping()
      {
        Name = "DPad Left",
        Target = InputControlType.DPadLeft,
        Source = InputDeviceProfile.Button(4)
      },
      new InputControlMapping()
      {
        Name = "DPad Right",
        Target = InputControlType.DPadRight,
        Source = InputDeviceProfile.Button(5)
      },
      new InputControlMapping()
      {
        Name = "Menu",
        Target = InputControlType.Menu,
        Source = InputDeviceProfile.Button(6)
      }
    };
  }
}
