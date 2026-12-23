// Decompiled with JetBrains decompiler
// Type: SceneData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[Serializable]
public class SceneData
{
  [SerializeField]
  public List<GeoRockData> geoRocks;
  [SerializeField]
  public List<PersistentBoolData> persistentBoolItems;
  [SerializeField]
  public List<PersistentIntData> persistentIntItems;
  private static SceneData _instance;

  public static SceneData instance
  {
    get
    {
      if (SceneData._instance == null)
        SceneData._instance = new SceneData();
      return SceneData._instance;
    }
    set => SceneData._instance = value;
  }

  protected SceneData() => this.SetupNewSceneData();

  public void Reset() => this.SetupNewSceneData();

  public void SaveMyState(GeoRockData geoRockData)
  {
    int geoRockInList = this.FindGeoRockInList(geoRockData);
    if (geoRockInList == -1)
      this.geoRocks.Add(geoRockData);
    else
      this.geoRocks[geoRockInList] = geoRockData;
  }

  public void SaveMyState(PersistentBoolData persistentBoolData)
  {
    int persistentBoolItemInList = this.FindPersistentBoolItemInList(persistentBoolData);
    if (persistentBoolItemInList == -1)
      this.persistentBoolItems.Add(persistentBoolData);
    else
      this.persistentBoolItems[persistentBoolItemInList] = persistentBoolData;
  }

  public void SaveMyState(PersistentIntData persistentIntData)
  {
    int persistentIntItemInList = this.FindPersistentIntItemInList(persistentIntData);
    if (persistentIntItemInList == -1)
      this.persistentIntItems.Add(persistentIntData);
    else
      this.persistentIntItems[persistentIntItemInList] = persistentIntData;
  }

  public void ResetSemiPersistentItems()
  {
    for (int index = 0; index < this.persistentBoolItems.Count; ++index)
    {
      if (this.persistentBoolItems[index].semiPersistent)
        this.persistentBoolItems[index].activated = false;
    }
    for (int index = 0; index < this.persistentIntItems.Count; ++index)
    {
      if (this.persistentIntItems[index].semiPersistent)
        this.persistentIntItems[index].value = -1;
    }
  }

  public GeoRockData FindMyState(GeoRockData grd)
  {
    int geoRockInList = this.FindGeoRockInList(grd);
    return geoRockInList == -1 ? (GeoRockData) null : this.geoRocks[geoRockInList];
  }

  public PersistentBoolData FindMyState(PersistentBoolData persistentBoolData)
  {
    int persistentBoolItemInList = this.FindPersistentBoolItemInList(persistentBoolData);
    return persistentBoolItemInList == -1 ? (PersistentBoolData) null : this.persistentBoolItems[persistentBoolItemInList];
  }

  public PersistentIntData FindMyState(PersistentIntData persistentIntData)
  {
    int persistentIntItemInList = this.FindPersistentIntItemInList(persistentIntData);
    return persistentIntItemInList == -1 ? (PersistentIntData) null : this.persistentIntItems[persistentIntItemInList];
  }

  private void SetupNewSceneData()
  {
    this.geoRocks = new List<GeoRockData>();
    this.persistentBoolItems = new List<PersistentBoolData>();
    this.persistentIntItems = new List<PersistentIntData>();
  }

  private int FindGeoRockInList(GeoRockData grd)
  {
    for (int index = 0; index < this.geoRocks.Count; ++index)
    {
      if (string.Compare(this.geoRocks[index].sceneName, grd.sceneName, true) == 0 && this.geoRocks[index].id == grd.id)
        return index;
    }
    return -1;
  }

  private int FindPersistentBoolItemInList(PersistentBoolData pbd)
  {
    for (int index = 0; index < this.persistentBoolItems.Count; ++index)
    {
      if (string.Compare(this.persistentBoolItems[index].sceneName, pbd.sceneName, true) == 0 && this.persistentBoolItems[index].id == pbd.id)
        return index;
    }
    return -1;
  }

  private int FindPersistentIntItemInList(PersistentIntData pid)
  {
    for (int index = 0; index < this.persistentIntItems.Count; ++index)
    {
      if (string.Compare(this.persistentIntItems[index].sceneName, pid.sceneName, true) == 0 && this.persistentIntItems[index].id == pid.id)
        return index;
    }
    return -1;
  }
}
