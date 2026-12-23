// Decompiled with JetBrains decompiler
// Type: InControl.OptionalInputDeviceDriverType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace InControl;

[Serializable]
public struct OptionalInputDeviceDriverType(InputDeviceDriverType value)
{
  [SerializeField]
  private bool hasValue = true;
  [SerializeField]
  private InputDeviceDriverType value = value;

  public bool HasValue => this.hasValue;

  public bool HasNoValue => !this.hasValue;

  public InputDeviceDriverType Value
  {
    get
    {
      if (!this.hasValue)
        throw new OptionalTypeHasNoValueException("Trying to get a value from an OptionalInputDeviceDriverType that has no value.");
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
    this.value = InputDeviceDriverType.Unknown;
    this.hasValue = false;
  }

  public InputDeviceDriverType GetValueOrDefault(InputDeviceDriverType defaultValue)
  {
    return !this.hasValue ? defaultValue : this.value;
  }

  public InputDeviceDriverType GetValueOrZero()
  {
    return !this.hasValue ? InputDeviceDriverType.Unknown : this.value;
  }

  public void SetValue(InputDeviceDriverType value)
  {
    this.value = value;
    this.hasValue = true;
  }

  public override bool Equals(object other)
  {
    return other == null && !this.hasValue || this.value.Equals(other);
  }

  public bool Equals(OptionalInputDeviceDriverType other)
  {
    return this.hasValue && other.hasValue && this.value == other.value;
  }

  public bool Equals(InputDeviceDriverType other) => this.hasValue && this.value == other;

  public static bool operator ==(OptionalInputDeviceDriverType a, OptionalInputDeviceDriverType b)
  {
    return a.hasValue && b.hasValue && a.value == b.value;
  }

  public static bool operator !=(OptionalInputDeviceDriverType a, OptionalInputDeviceDriverType b)
  {
    return !(a == b);
  }

  public static bool operator ==(OptionalInputDeviceDriverType a, InputDeviceDriverType b)
  {
    return a.hasValue && a.value == b;
  }

  public static bool operator !=(OptionalInputDeviceDriverType a, InputDeviceDriverType b)
  {
    return !a.hasValue || a.value != b;
  }

  private static int CombineHashCodes(int h1, int h2) => (h1 << 5) + h1 ^ h2;

  public override int GetHashCode()
  {
    return OptionalInputDeviceDriverType.CombineHashCodes(this.hasValue.GetHashCode(), this.value.GetHashCode());
  }

  public override string ToString() => !this.hasValue ? "" : this.value.ToString();

  public static implicit operator OptionalInputDeviceDriverType(InputDeviceDriverType value)
  {
    return new OptionalInputDeviceDriverType(value);
  }

  public static explicit operator InputDeviceDriverType(OptionalInputDeviceDriverType optional)
  {
    return optional.Value;
  }
}
