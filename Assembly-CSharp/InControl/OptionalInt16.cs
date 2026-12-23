// Decompiled with JetBrains decompiler
// Type: InControl.OptionalInt16
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Globalization;
using UnityEngine;

#nullable disable
namespace InControl;

[Serializable]
public struct OptionalInt16(short value)
{
  [SerializeField]
  private bool hasValue = true;
  [SerializeField]
  private short value = value;

  public bool HasValue => this.hasValue;

  public bool HasNoValue => !this.hasValue;

  public short Value
  {
    get
    {
      if (!this.hasValue)
        throw new OptionalTypeHasNoValueException("Trying to get a value from an OptionalInt16 that has no value.");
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
    this.value = (short) 0;
    this.hasValue = false;
  }

  public short GetValueOrDefault(short defaultValue) => !this.hasValue ? defaultValue : this.value;

  public short GetValueOrZero() => !this.hasValue ? (short) 0 : this.value;

  public void SetValue(short value)
  {
    this.value = value;
    this.hasValue = true;
  }

  public override bool Equals(object other)
  {
    return other == null && !this.hasValue || this.value.Equals(other);
  }

  public bool Equals(OptionalInt16 other)
  {
    return this.hasValue && other.hasValue && (int) this.value == (int) other.value;
  }

  public bool Equals(short other) => this.hasValue && (int) this.value == (int) other;

  public static bool operator ==(OptionalInt16 a, OptionalInt16 b)
  {
    return a.hasValue && b.hasValue && (int) a.value == (int) b.value;
  }

  public static bool operator !=(OptionalInt16 a, OptionalInt16 b) => !(a == b);

  public static bool operator ==(OptionalInt16 a, short b)
  {
    return a.hasValue && (int) a.value == (int) b;
  }

  public static bool operator !=(OptionalInt16 a, short b)
  {
    return !a.hasValue || (int) a.value != (int) b;
  }

  private static int CombineHashCodes(int h1, int h2) => (h1 << 5) + h1 ^ h2;

  public override int GetHashCode()
  {
    return OptionalInt16.CombineHashCodes(this.hasValue.GetHashCode(), this.value.GetHashCode());
  }

  public override string ToString()
  {
    return !this.hasValue ? "" : this.value.ToString((IFormatProvider) CultureInfo.InvariantCulture);
  }

  public static implicit operator OptionalInt16(short value) => new OptionalInt16(value);

  public static explicit operator short(OptionalInt16 optional) => optional.Value;
}
