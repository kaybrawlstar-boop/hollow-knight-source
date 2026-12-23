// Decompiled with JetBrains decompiler
// Type: InControl.OptionalFloat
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
public struct OptionalFloat(float value)
{
  [SerializeField]
  private bool hasValue = true;
  [SerializeField]
  private float value = value;
  private const float epsilon = 1E-07f;

  public bool HasValue => this.hasValue;

  public bool HasNoValue => !this.hasValue;

  public float Value
  {
    get
    {
      if (!this.hasValue)
        throw new OptionalTypeHasNoValueException("Trying to get a value from an OptionalFloat that has no value.");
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
    this.value = 0.0f;
    this.hasValue = false;
  }

  public float GetValueOrDefault(float defaultValue) => !this.hasValue ? defaultValue : this.value;

  public float GetValueOrZero() => !this.hasValue ? 0.0f : this.value;

  public void SetValue(float value)
  {
    this.value = value;
    this.hasValue = true;
  }

  public override bool Equals(object other)
  {
    return other == null && !this.hasValue || this.value.Equals(other);
  }

  public bool Equals(OptionalFloat other)
  {
    return this.hasValue && other.hasValue && OptionalFloat.IsApproximatelyEqual(this.value, other.value);
  }

  public bool Equals(float other)
  {
    return this.hasValue && OptionalFloat.IsApproximatelyEqual(this.value, other);
  }

  public static bool operator ==(OptionalFloat a, OptionalFloat b)
  {
    return a.hasValue && b.hasValue && OptionalFloat.IsApproximatelyEqual(a.value, b.value);
  }

  public static bool operator !=(OptionalFloat a, OptionalFloat b) => !(a == b);

  public static bool operator ==(OptionalFloat a, float b)
  {
    return a.hasValue && OptionalFloat.IsApproximatelyEqual(a.value, b);
  }

  public static bool operator !=(OptionalFloat a, float b)
  {
    return !a.hasValue || !OptionalFloat.IsApproximatelyEqual(a.value, b);
  }

  private static int CombineHashCodes(int h1, int h2) => (h1 << 5) + h1 ^ h2;

  public override int GetHashCode()
  {
    return OptionalFloat.CombineHashCodes(this.hasValue.GetHashCode(), this.value.GetHashCode());
  }

  public override string ToString()
  {
    return !this.hasValue ? "" : this.value.ToString((IFormatProvider) CultureInfo.InvariantCulture);
  }

  public static implicit operator OptionalFloat(float value) => new OptionalFloat(value);

  public static explicit operator float(OptionalFloat optional) => optional.Value;

  private static bool IsApproximatelyEqual(float a, float b)
  {
    float num = a - b;
    return (double) num >= -1.0000000116860974E-07 && (double) num <= 1.0000000116860974E-07;
  }

  public bool ApproximatelyEquals(float other)
  {
    if (!this.hasValue)
      return false;
    float num = this.value - other;
    return (double) num >= -1.0000000116860974E-07 && (double) num <= 1.0000000116860974E-07;
  }
}
