// Decompiled with JetBrains decompiler
// Type: InControl.BindingSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.IO;

#nullable disable
namespace InControl;

public abstract class BindingSource : IEquatable<BindingSource>
{
  public abstract float GetValue(InputDevice inputDevice);

  public abstract bool GetState(InputDevice inputDevice);

  public abstract bool Equals(BindingSource other);

  public abstract string Name { get; }

  public abstract string DeviceName { get; }

  public abstract InputDeviceClass DeviceClass { get; }

  public abstract InputDeviceStyle DeviceStyle { get; }

  public static bool operator ==(BindingSource a, BindingSource b)
  {
    if ((object) a == (object) b)
      return true;
    return (object) a != null && (object) b != null && a.BindingSourceType == b.BindingSourceType && a.Equals(b);
  }

  public static bool operator !=(BindingSource a, BindingSource b) => !(a == b);

  public override bool Equals(object obj) => this.Equals((BindingSource) obj);

  public override int GetHashCode() => base.GetHashCode();

  public abstract BindingSourceType BindingSourceType { get; }

  public abstract void Save(BinaryWriter writer);

  public abstract void Load(BinaryReader reader, ushort dataFormatVersion);

  internal PlayerAction BoundTo { get; set; }

  internal virtual bool IsValid => true;
}
