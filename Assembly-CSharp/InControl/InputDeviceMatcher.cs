// Decompiled with JetBrains decompiler
// Type: InControl.InputDeviceMatcher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Text.RegularExpressions;
using UnityEngine;

#nullable disable
namespace InControl;

[Serializable]
public struct InputDeviceMatcher
{
  [SerializeField]
  [Hexadecimal]
  private OptionalUInt16 vendorID;
  [SerializeField]
  private OptionalUInt16 productID;
  [SerializeField]
  [Hexadecimal]
  private OptionalUInt32 versionNumber;
  [SerializeField]
  private OptionalInputDeviceDriverType driverType;
  [SerializeField]
  private OptionalInputDeviceTransportType transportType;
  [SerializeField]
  private string nameLiteral;
  [SerializeField]
  private string namePattern;

  public OptionalUInt16 VendorID
  {
    get => this.vendorID;
    set => this.vendorID = value;
  }

  public OptionalUInt16 ProductID
  {
    get => this.productID;
    set => this.productID = value;
  }

  public OptionalUInt32 VersionNumber
  {
    get => this.versionNumber;
    set => this.versionNumber = value;
  }

  public OptionalInputDeviceDriverType DriverType
  {
    get => this.driverType;
    set => this.driverType = value;
  }

  public OptionalInputDeviceTransportType TransportType
  {
    get => this.transportType;
    set => this.transportType = value;
  }

  public string NameLiteral
  {
    get => this.nameLiteral;
    set => this.nameLiteral = value;
  }

  public string NamePattern
  {
    get => this.namePattern;
    set => this.namePattern = value;
  }

  internal bool Matches(InputDeviceInfo deviceInfo)
  {
    return (!this.VendorID.HasValue || (int) this.VendorID.Value == (int) deviceInfo.vendorID) && (!this.ProductID.HasValue || (int) this.ProductID.Value == (int) deviceInfo.productID) && (!this.VersionNumber.HasValue || (int) this.VersionNumber.Value == (int) deviceInfo.versionNumber) && (!this.DriverType.HasValue || this.DriverType.Value == deviceInfo.driverType) && (!this.TransportType.HasValue || this.TransportType.Value == deviceInfo.transportType) && (this.NameLiteral == null || string.Equals(deviceInfo.name, this.NameLiteral, StringComparison.OrdinalIgnoreCase)) && (this.NamePattern == null || Regex.IsMatch(deviceInfo.name, this.NamePattern, RegexOptions.IgnoreCase));
  }
}
