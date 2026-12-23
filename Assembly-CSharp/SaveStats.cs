// Decompiled with JetBrains decompiler
// Type: SaveStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class SaveStats
{
  private PlayTime playTimeStruct;

  public int maxHealth { get; private set; }

  public int geo { get; private set; }

  public MapZone mapZone { get; private set; }

  public float playTime { get; private set; }

  public int maxMPReserve { get; private set; }

  public int permadeathMode { get; private set; }

  public bool bossRushMode { get; private set; }

  public float completionPercentage { get; private set; }

  public bool unlockedCompletionRate { get; private set; }

  public SaveStats(
    int maxHealth,
    int geo,
    MapZone mapZone,
    float playTime,
    int maxMPReserve,
    int permadeathMode,
    bool bossRushMode,
    float completionPercentage,
    bool unlockedCompletionRate)
  {
    this.maxHealth = maxHealth;
    this.geo = geo;
    this.mapZone = mapZone;
    this.playTime = playTime;
    this.maxMPReserve = maxMPReserve;
    this.permadeathMode = permadeathMode;
    this.bossRushMode = bossRushMode;
    this.completionPercentage = completionPercentage;
    this.playTimeStruct.RawTime = playTime;
    this.unlockedCompletionRate = unlockedCompletionRate;
  }

  public string GetPlaytimeHHMM()
  {
    return this.playTimeStruct.HasHours ? $"{(int) this.playTimeStruct.Hours:0}h {(int) this.playTimeStruct.Minutes:00}m" : $"{(int) this.playTimeStruct.Minutes:0}m";
  }

  public string GetPlaytimeHHMMSS()
  {
    if (!this.playTimeStruct.HasHours)
      return $"{(int) this.playTimeStruct.Minutes:0}m {(int) this.playTimeStruct.Seconds:00}s";
    return !this.playTimeStruct.HasMinutes ? $"{(int) this.playTimeStruct.Seconds:0}s" : $"{(int) this.playTimeStruct.Hours:0}h {(int) this.playTimeStruct.Minutes:00}m {(int) this.playTimeStruct.Seconds:00}s";
  }

  public string GetCompletionPercentage() => this.completionPercentage.ToString() + "%";

  public int GetMPSlotsVisible() => (int) ((double) this.maxMPReserve / 33.0);

  public Dictionary<string, string> LoadedMods { get; set; }

  public string Name { get; set; }
}
