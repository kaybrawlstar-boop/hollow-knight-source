// Decompiled with JetBrains decompiler
// Type: TeamCherry.SceneDefaultSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TeamCherry;

[Serializable]
public class SceneDefaultSettings : ScriptableObject
{
  [SerializeField]
  public int selection;
  [SerializeField]
  public List<SceneManagerSettings> settingsList;

  public void OnEnable()
  {
    if (this.settingsList != null)
      return;
    this.settingsList = new List<SceneManagerSettings>();
  }

  public SceneManagerSettings GetMapZoneSettings(MapZone mapZone)
  {
    foreach (SceneManagerSettings settings in this.settingsList)
    {
      if (settings.mapZone == mapZone)
        return settings;
    }
    return (SceneManagerSettings) null;
  }

  public SceneManagerSettings GetCurrentMapZoneSettings()
  {
    return this.GetMapZoneSettings((MapZone) this.selection);
  }

  public void SaveSettings(SceneManagerSettings sms)
  {
    SceneManagerSettings mapZoneSettings = this.GetMapZoneSettings(sms.mapZone);
    if (mapZoneSettings != null)
    {
      mapZoneSettings.defaultColor = new Color(sms.defaultColor.r, sms.defaultColor.g, sms.defaultColor.b, sms.defaultColor.a);
      mapZoneSettings.defaultIntensity = sms.defaultIntensity;
      mapZoneSettings.saturation = sms.saturation;
      mapZoneSettings.redChannel = new AnimationCurve(sms.redChannel.keys.Clone() as Keyframe[]);
      mapZoneSettings.greenChannel = new AnimationCurve(sms.greenChannel.keys.Clone() as Keyframe[]);
      mapZoneSettings.blueChannel = new AnimationCurve(sms.blueChannel.keys.Clone() as Keyframe[]);
      mapZoneSettings.heroLightColor = new Color(sms.heroLightColor.r, sms.heroLightColor.g, sms.heroLightColor.b, sms.heroLightColor.a);
    }
    else
      this.settingsList.Add(new SceneManagerSettings(sms.mapZone, new Color(sms.defaultColor.r, sms.defaultColor.g, sms.defaultColor.b), sms.defaultIntensity, sms.saturation, new AnimationCurve(sms.redChannel.keys.Clone() as Keyframe[]), new AnimationCurve(sms.greenChannel.keys.Clone() as Keyframe[]), new AnimationCurve(sms.blueChannel.keys.Clone() as Keyframe[]), new Color(sms.heroLightColor.r, sms.heroLightColor.g, sms.heroLightColor.b, sms.heroLightColor.a)));
  }

  public MapZone GetCurrentSelection() => (MapZone) this.selection;
}
