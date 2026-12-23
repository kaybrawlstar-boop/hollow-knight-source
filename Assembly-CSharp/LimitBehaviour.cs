// Decompiled with JetBrains decompiler
// Type: LimitBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class LimitBehaviour : MonoBehaviour
{
  public static Dictionary<string, List<GameObject>> behaviourLists = new Dictionary<string, List<GameObject>>();
  public string id = "";
  public int limit = 5;
  public string forceRemoveEvent = "REMOVE";

  private void OnDisable()
  {
    this.RemoveSelf();
    if (LimitBehaviour.behaviourLists.Count <= 0)
      return;
    bool flag = true;
    foreach (KeyValuePair<string, List<GameObject>> behaviourList in LimitBehaviour.behaviourLists)
    {
      if (behaviourList.Value.Count > 0)
      {
        flag = false;
        break;
      }
    }
    if (!flag)
      return;
    LimitBehaviour.behaviourLists.Clear();
  }

  public void Add()
  {
    if (!(this.id != ""))
      return;
    List<GameObject> gameObjectList;
    if (!LimitBehaviour.behaviourLists.ContainsKey(this.id))
    {
      gameObjectList = new List<GameObject>();
      LimitBehaviour.behaviourLists.Add(this.id, gameObjectList);
    }
    else
      gameObjectList = LimitBehaviour.behaviourLists[this.id];
    if (gameObjectList.Contains(this.gameObject))
      return;
    gameObjectList.Add(this.gameObject);
    if (gameObjectList.Count <= 5)
      return;
    this.RemoveFirst();
  }

  public void RemoveFirst()
  {
    if (!(this.id != "") || !LimitBehaviour.behaviourLists.ContainsKey(this.id))
      return;
    List<GameObject> behaviourList = LimitBehaviour.behaviourLists[this.id];
    GameObject go = behaviourList[0];
    behaviourList.RemoveAt(0);
    FSMUtility.SendEventToGameObject(go, this.forceRemoveEvent);
  }

  public void RemoveSelf()
  {
    if (!(this.id != "") || !LimitBehaviour.behaviourLists.ContainsKey(this.id) || !LimitBehaviour.behaviourLists[this.id].Contains(this.gameObject))
      return;
    LimitBehaviour.behaviourLists[this.id].Remove(this.gameObject);
  }
}
