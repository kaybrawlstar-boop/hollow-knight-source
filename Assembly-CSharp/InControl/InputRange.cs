// Decompiled with JetBrains decompiler
// Type: InControl.InputRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace InControl;

[Serializable]
public struct InputRange
{
  public static readonly InputRange None = new InputRange(0.0f, 0.0f, InputRangeType.None);
  public static readonly InputRange MinusOneToOne = new InputRange(-1f, 1f, InputRangeType.MinusOneToOne);
  public static readonly InputRange OneToMinusOne = new InputRange(1f, -1f, InputRangeType.OneToMinusOne);
  public static readonly InputRange ZeroToOne = new InputRange(0.0f, 1f, InputRangeType.ZeroToOne);
  public static readonly InputRange ZeroToMinusOne = new InputRange(0.0f, -1f, InputRangeType.ZeroToMinusOne);
  public static readonly InputRange OneToZero = new InputRange(1f, 0.0f, InputRangeType.OneToZero);
  public static readonly InputRange MinusOneToZero = new InputRange(-1f, 0.0f, InputRangeType.MinusOneToZero);
  private static readonly InputRange[] typeToRange = new InputRange[7]
  {
    InputRange.None,
    InputRange.MinusOneToOne,
    InputRange.OneToMinusOne,
    InputRange.ZeroToOne,
    InputRange.ZeroToMinusOne,
    InputRange.OneToZero,
    InputRange.MinusOneToZero
  };
  public readonly float Value0;
  public readonly float Value1;
  public readonly InputRangeType Type;

  private InputRange(float value0, float value1, InputRangeType type)
  {
    this.Value0 = value0;
    this.Value1 = value1;
    this.Type = type;
  }

  public InputRange(InputRangeType type)
  {
    this.Value0 = InputRange.typeToRange[(int) type].Value0;
    this.Value1 = InputRange.typeToRange[(int) type].Value1;
    this.Type = type;
  }

  public bool Includes(float value) => !this.Excludes(value);

  private bool Excludes(float value)
  {
    return this.Type == InputRangeType.None || (double) value < (double) Mathf.Min(this.Value0, this.Value1) || (double) value > (double) Mathf.Max(this.Value0, this.Value1);
  }

  public static bool Excludes(InputRangeType rangeType, float value)
  {
    return InputRange.typeToRange[(int) rangeType].Excludes(value);
  }

  private static float Remap(float value, InputRange sourceRange, InputRange targetRange)
  {
    if (sourceRange.Excludes(value))
      return 0.0f;
    float t = Mathf.InverseLerp(sourceRange.Value0, sourceRange.Value1, value);
    return Mathf.Lerp(targetRange.Value0, targetRange.Value1, t);
  }

  public static float Remap(
    float value,
    InputRangeType sourceRangeType,
    InputRangeType targetRangeType)
  {
    InputRange sourceRange = InputRange.typeToRange[(int) sourceRangeType];
    InputRange targetRange = InputRange.typeToRange[(int) targetRangeType];
    return InputRange.Remap(value, sourceRange, targetRange);
  }
}
