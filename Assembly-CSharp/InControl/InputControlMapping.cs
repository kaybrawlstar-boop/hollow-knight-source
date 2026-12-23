// Decompiled with JetBrains decompiler
// Type: InControl.InputControlMapping
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace InControl;

[Serializable]
public class InputControlMapping
{
  [SerializeField]
  private string name = "";
  [SerializeField]
  private bool invert;
  [SerializeField]
  private float scale = 1f;
  [SerializeField]
  private bool raw;
  [SerializeField]
  private bool passive;
  [SerializeField]
  private bool ignoreInitialZeroValue;
  [SerializeField]
  private float sensitivity = 1f;
  [SerializeField]
  private float lowerDeadZone;
  [SerializeField]
  private float upperDeadZone = 1f;
  [SerializeField]
  private InputControlSource source;
  [SerializeField]
  private InputControlType target;
  [SerializeField]
  private InputRangeType sourceRange = InputRangeType.MinusOneToOne;
  [SerializeField]
  private InputRangeType targetRange = InputRangeType.MinusOneToOne;

  public string Name
  {
    get => !string.IsNullOrEmpty(this.name) ? this.name : this.Target.ToString();
    set => this.name = value;
  }

  public bool Invert
  {
    get => this.invert;
    set => this.invert = value;
  }

  public float Scale
  {
    get => this.scale;
    set => this.scale = value;
  }

  public bool Raw
  {
    get => this.raw;
    set => this.raw = value;
  }

  public bool Passive
  {
    get => this.passive;
    set => this.passive = value;
  }

  public bool IgnoreInitialZeroValue
  {
    get => this.ignoreInitialZeroValue;
    set => this.ignoreInitialZeroValue = value;
  }

  public float Sensitivity
  {
    get => this.sensitivity;
    set => this.sensitivity = Mathf.Clamp01(value);
  }

  public float LowerDeadZone
  {
    get => this.lowerDeadZone;
    set => this.lowerDeadZone = Mathf.Clamp01(value);
  }

  public float UpperDeadZone
  {
    get => this.upperDeadZone;
    set => this.upperDeadZone = Mathf.Clamp01(value);
  }

  public InputControlSource Source
  {
    get => this.source;
    set => this.source = value;
  }

  public InputControlType Target
  {
    get => this.target;
    set => this.target = value;
  }

  public InputRangeType SourceRange
  {
    get => this.sourceRange;
    set => this.sourceRange = value;
  }

  public InputRangeType TargetRange
  {
    get => this.targetRange;
    set => this.targetRange = value;
  }

  public float ApplyToValue(float value)
  {
    if (this.Raw)
    {
      value *= this.Scale;
      value = InputRange.Excludes(this.sourceRange, value) ? 0.0f : value;
    }
    else
    {
      value = Mathf.Clamp(value * this.Scale, -1f, 1f);
      value = InputRange.Remap(value, this.sourceRange, this.targetRange);
    }
    if (this.Invert)
      value = -value;
    return value;
  }
}
