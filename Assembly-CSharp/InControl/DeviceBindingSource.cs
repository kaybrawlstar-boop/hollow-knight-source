// Decompiled with JetBrains decompiler
// Type: InControl.DeviceBindingSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.IO;

#nullable disable
namespace InControl;

public class DeviceBindingSource : BindingSource
{
  public InputControlType Control { get; protected set; }

  internal DeviceBindingSource() => this.Control = InputControlType.None;

  public DeviceBindingSource(InputControlType control) => this.Control = control;

  public override float GetValue(InputDevice inputDevice)
  {
    return inputDevice == null ? 0.0f : inputDevice.GetControl(this.Control).Value;
  }

  public override bool GetState(InputDevice inputDevice)
  {
    return inputDevice != null && inputDevice.GetControl(this.Control).State;
  }

  public override string Name
  {
    get
    {
      if (this.BoundTo == null)
        return "";
      InputDevice device = this.BoundTo.Device;
      return device.GetControl(this.Control) == InputControl.Null ? this.Control.ToString() : device.GetControl(this.Control).Handle;
    }
  }

  public override string DeviceName
  {
    get
    {
      if (this.BoundTo == null)
        return "";
      InputDevice device = this.BoundTo.Device;
      return device == InputDevice.Null ? "Controller" : device.Name;
    }
  }

  public override InputDeviceClass DeviceClass
  {
    get => this.BoundTo != null ? this.BoundTo.Device.DeviceClass : InputDeviceClass.Unknown;
  }

  public override InputDeviceStyle DeviceStyle
  {
    get => this.BoundTo != null ? this.BoundTo.Device.DeviceStyle : InputDeviceStyle.Unknown;
  }

  public override bool Equals(BindingSource other)
  {
    if (other == (BindingSource) null)
      return false;
    DeviceBindingSource deviceBindingSource = other as DeviceBindingSource;
    return (BindingSource) deviceBindingSource != (BindingSource) null && this.Control == deviceBindingSource.Control;
  }

  public override bool Equals(object other)
  {
    if (other == null)
      return false;
    DeviceBindingSource deviceBindingSource = other as DeviceBindingSource;
    return (BindingSource) deviceBindingSource != (BindingSource) null && this.Control == deviceBindingSource.Control;
  }

  public override int GetHashCode() => this.Control.GetHashCode();

  public override BindingSourceType BindingSourceType => BindingSourceType.DeviceBindingSource;

  public override void Save(BinaryWriter writer) => writer.Write((int) this.Control);

  public override void Load(BinaryReader reader, ushort dataFormatVersion)
  {
    this.Control = (InputControlType) reader.ReadInt32();
  }

  internal override bool IsValid
  {
    get
    {
      if (this.BoundTo == null)
      {
        Logger.LogError("Cannot query property 'IsValid' for unbound BindingSource.");
        return false;
      }
      return this.BoundTo.Device.HasControl(this.Control) || Utility.TargetIsStandard(this.Control);
    }
  }
}
