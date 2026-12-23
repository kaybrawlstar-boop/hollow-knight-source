// Decompiled with JetBrains decompiler
// Type: SceneManagerSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using UnityEngine;

#nullable disable
[Serializable]
public class SceneManagerSettings
{
  [SerializeField]
  public MapZone mapZone;
  [SerializeField]
  public Color defaultColor;
  public float defaultIntensity;
  public float saturation;
  [SerializeField]
  public AnimationCurve redChannel;
  [SerializeField]
  public AnimationCurve greenChannel;
  [SerializeField]
  public AnimationCurve blueChannel;
  [SerializeField]
  public Color heroLightColor;

  public SceneManagerSettings(
    MapZone mapZone,
    Color defaultColor,
    float defaultIntensity,
    float saturation,
    AnimationCurve redChannel,
    AnimationCurve greenChannel,
    AnimationCurve blueChannel,
    Color heroLightColor)
  {
    this.mapZone = mapZone;
    this.defaultColor = defaultColor;
    this.defaultIntensity = defaultIntensity;
    this.saturation = saturation;
    this.redChannel = redChannel;
    this.greenChannel = greenChannel;
    this.blueChannel = blueChannel;
    this.heroLightColor = heroLightColor;
  }

  public SceneManagerSettings()
  {
  }
}
