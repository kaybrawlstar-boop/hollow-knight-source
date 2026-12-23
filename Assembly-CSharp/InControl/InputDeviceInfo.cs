// Decompiled with JetBrains decompiler
// Type: InControl.InputDeviceInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Runtime.InteropServices;

#nullable disable
namespace InControl;

public struct InputDeviceInfo
{
  [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128 /*0x80*/)]
  public string name;
  [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128 /*0x80*/)]
  public string location;
  [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64 /*0x40*/)]
  public string serialNumber;
  public ushort vendorID;
  public ushort productID;
  public uint versionNumber;
  public InputDeviceDriverType driverType;
  public InputDeviceTransportType transportType;
  public uint numButtons;
  public uint numAnalogs;

  public bool HasSameVendorID(InputDeviceInfo deviceInfo)
  {
    return (int) this.vendorID == (int) deviceInfo.vendorID;
  }

  public bool HasSameProductID(InputDeviceInfo deviceInfo)
  {
    return (int) this.productID == (int) deviceInfo.productID;
  }

  public bool HasSameVersionNumber(InputDeviceInfo deviceInfo)
  {
    return (int) this.versionNumber == (int) deviceInfo.versionNumber;
  }

  public bool HasSameLocation(InputDeviceInfo deviceInfo)
  {
    return !string.IsNullOrEmpty(this.location) && this.location == deviceInfo.location;
  }

  public bool HasSameSerialNumber(InputDeviceInfo deviceInfo)
  {
    return !string.IsNullOrEmpty(this.serialNumber) && this.serialNumber == deviceInfo.serialNumber;
  }
}
