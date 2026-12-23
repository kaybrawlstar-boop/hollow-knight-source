// Decompiled with JetBrains decompiler
// Type: VibrationData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public struct VibrationData
{
  [SerializeField]
  private LowFidelityVibrations lowFidelityVibration;
  [SerializeField]
  private TextAsset highFidelityVibration;
  [SerializeField]
  private GamepadVibration gamepadVibration;

  public LowFidelityVibrations LowFidelityVibration => this.lowFidelityVibration;

  public TextAsset HighFidelityVibration => this.highFidelityVibration;

  public GamepadVibration GamepadVibration => this.gamepadVibration;

  public static VibrationData Create(
    LowFidelityVibrations lowFidelityVibration = LowFidelityVibrations.None,
    TextAsset highFidelityVibration = null,
    GamepadVibration gamepadVibration = null)
  {
    return new VibrationData()
    {
      lowFidelityVibration = lowFidelityVibration,
      highFidelityVibration = highFidelityVibration,
      gamepadVibration = gamepadVibration
    };
  }
}
