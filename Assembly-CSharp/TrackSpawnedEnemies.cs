// Decompiled with JetBrains decompiler
// Type: TrackSpawnedEnemies
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class TrackSpawnedEnemies : MonoBehaviour
{
  private List<HealthManager> trackedEnemies = new List<HealthManager>();

  public int TotalTracked => this.trackedEnemies.Count;

  public int TotalAlive
  {
    get
    {
      return this.trackedEnemies.Where<HealthManager>((Func<HealthManager, bool>) (enemy => (bool) (UnityEngine.Object) enemy && enemy.hp > 0)).ToList<HealthManager>().Count;
    }
  }

  public void Add(HealthManager enemyHealthManager) => this.trackedEnemies.Add(enemyHealthManager);
}
