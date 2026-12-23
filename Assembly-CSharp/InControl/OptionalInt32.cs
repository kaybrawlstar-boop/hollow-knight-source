// Decompiled with JetBrains decompiler
// Type: InControl.OptionalInt32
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
public struct OptionalInt32(int value)
{
  [SerializeField]
  private bool hasValue = true;
  [SerializeField]
  private int value = value;

  public bool HasValue => this.hasValue;

  public bool HasNoValue => !this.hasValue;

  public int Value
  {
    get
    {
      if (!this.hasValue)
        throw new OptionalTypeHasNoValueException("Trying to get a value from an OptionalInt32 that has no value.");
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
    this.value = 0;
    this.hasValue = false;
  }

  public int GetValueOrDefault(int defaultValue) => !this.hasValue ? defaultValue : this.value;

  public int GetValueOrZero() => !this.hasValue ? 0 : this.value;

  public void SetValue(int value)
  {
    this.value = value;
    this.hasValue = true;
  }

  public override bool Equals(object other)
  {
    return other == null && !this.hasValue || this.value.Equals(other);
  }

  public bool Equals(OptionalInt32 other)
  {
    return this.hasValue && other.hasValue && this.value == other.value;
  }

  public bool Equals(int other) => this.hasValue && this.value == other;

  public static bool operator ==(OptionalInt32 a, OptionalInt32 b)
  {
    return a.hasValue && b.hasValue && a.value == b.value;
  }

  public static bool operator !=(OptionalInt32 a, OptionalInt32 b) => !(a == b);

  public static bool operator ==(OptionalInt32 a, int b) => a.hasValue && a.value == b;

  public static bool operator !=(OptionalInt32 a, int b) => !a.hasValue || a.value != b;

  private static int CombineHashCodes(int h1, int h2) => (h1 << 5) + h1 ^ h2;

  public override int GetHashCode()
  {
    return OptionalInt32.CombineHashCodes(this.hasValue.GetHashCode(), this.value.GetHashCode());
  }

  public override string ToString()
  {
    return !this.hasValue ? "" : this.value.ToString((IFormatProvider) CultureInfo.InvariantCulture);
  }

  public static implicit operator OptionalInt32(int value) => new OptionalInt32(value);

  public static explicit operator int(OptionalInt32 optional) => optional.Value;
}
