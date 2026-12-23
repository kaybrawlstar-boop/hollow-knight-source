// Decompiled with JetBrains decompiler
// Type: PrefabSwapper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class PrefabSwapper : MonoBehaviour
{
  public GameObject objToSwapout;
  public string[] ignoreList;
  public bool preserveZDepth = true;
  public bool ignorePrefabs = true;

  public bool contains(string testGo)
  {
    foreach (string ignore in this.ignoreList)
    {
      if (ignore == testGo)
        return true;
    }
    return false;
  }
}
