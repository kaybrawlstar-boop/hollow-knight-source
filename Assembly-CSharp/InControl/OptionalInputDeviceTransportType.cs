// Decompiled with JetBrains decompiler
// Type: InControl.OptionalInputDeviceTransportType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace InControl;

[Serializable]
public struct OptionalInputDeviceTransportType(InputDeviceTransportType value)
{
  [SerializeField]
  private bool hasValue = true;
  [SerializeField]
  private InputDeviceTransportType value = value;

  public bool HasValue => this.hasValue;

  public bool HasNoValue => !this.hasValue;

  public InputDeviceTransportType Value
  {
    get
    {
      if (!this.hasValue)
        throw new OptionalTypeHasNoValueException("Trying to get a value from an OptionalInputDeviceTransportType that has no value.");
      return this.value;
    }
    set
    {
      this.value = value;
      this.hasValue = true;
    }
  }

  public void Clear()
  {
    this.value = InputDeviceTransportType.Unknown;
    this.hasValue = false;
  }

  public InputDeviceTransportType GetValueOrDefault(InputDeviceTransportType defaultValue)
  {
    return !this.hasValue ? defaultValue : this.value;
  }

  public InputDeviceTransportType GetValueOrZero()
  {
    return !this.hasValue ? InputDeviceTransportType.Unknown : this.value;
  }

  public void SetValue(InputDeviceTransportType value)
  {
    this.value = value;
    this.hasValue = true;
  }

  public override bool Equals(object other)
  {
    return other == null && !this.hasValue || this.value.Equals(other);
  }

  public bool Equals(OptionalInputDeviceTransportType other)
  {
    return this.hasValue && other.hasValue && this.value == other.value;
  }

  public bool Equals(InputDeviceTransportType other) => this.hasValue && this.value == other;

  public static bool operator ==(
    OptionalInputDeviceTransportType a,
    OptionalInputDeviceTransportType b)
  {
    return a.hasValue && b.hasValue && a.value == b.value;
  }

  public static bool operator !=(
    OptionalInputDeviceTransportType a,
    OptionalInputDeviceTransportType b)
  {
    return !(a == b);
  }

  public static bool operator ==(OptionalInputDeviceTransportType a, InputDeviceTransportType b)
  {
    return a.hasValue && a.value == b;
  }

  public static bool operator !=(OptionalInputDeviceTransportType a, InputDeviceTransportType b)
  {
    return !a.hasValue || a.value != b;
  }

  private static int CombineHashCodes(int h1, int h2) => (h1 << 5) + h1 ^ h2;

  public override int GetHashCode()
  {
    return OptionalInputDeviceTransportType.CombineHashCodes(this.hasValue.GetHashCode(), this.value.GetHashCode());
  }

  public override string ToString() => !this.hasValue ? "" : this.value.ToString();

  public static implicit operator OptionalInputDeviceTransportType(InputDeviceTransportType value)
  {
    return new OptionalInputDeviceTransportType(value);
  }

  public static explicit operator InputDeviceTransportType(OptionalInputDeviceTransportType optional)
  {
    return optional.Value;
  }
}
