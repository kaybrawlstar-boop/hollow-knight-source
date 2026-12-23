// Decompiled with JetBrains decompiler
// Type: AchievementIDMap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
[CreateAssetMenu(fileName = "AchievementIDMap", menuName = "Hollow Knight/Achievement ID Map", order = 1900)]
public class AchievementIDMap : ScriptableObject
{
  [SerializeField]
  private AchievementIDMap.AchievementIDPair[] pairs;
  private Dictionary<string, int> serviceIdsByInternalId;

  public int? GetServiceIdForInternalId(string internalId)
  {
    if (this.serviceIdsByInternalId == null)
    {
      this.serviceIdsByInternalId = new Dictionary<string, int>();
      for (int index = 0; index < this.pairs.Length; ++index)
      {
        AchievementIDMap.AchievementIDPair pair = this.pairs[index];
        this.serviceIdsByInternalId.Add(pair.InternalId, pair.ServiceId);
      }
    }
    int num;
    return !this.serviceIdsByInternalId.TryGetValue(internalId, out num) ? new int?() : new int?(num);
  }

  [Serializable]
  public class AchievementIDPair
  {
    [SerializeField]
    [FormerlySerializedAs("achievementId")]
    private string internalId;
    [SerializeField]
    [FormerlySerializedAs("trophyId")]
    private int serviceId;

    public string InternalId => this.internalId;

    public int ServiceId => this.serviceId;
  }
}
