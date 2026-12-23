// Decompiled with JetBrains decompiler
// Type: AchievementsList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[Serializable]
public class AchievementsList : MonoBehaviour
{
  public List<Achievement> achievements = new List<Achievement>();

  public Achievement FindAchievement(string key)
  {
    for (int index = 0; index < this.achievements.Count; ++index)
    {
      if (string.Equals(this.achievements[index].key, key))
        return this.achievements[index];
    }
    return (Achievement) null;
  }

  public bool AchievementExists(string key)
  {
    for (int index = 0; index < this.achievements.Count; ++index)
    {
      if (string.Equals(this.achievements[index].key, key))
        return true;
    }
    return false;
  }
}
