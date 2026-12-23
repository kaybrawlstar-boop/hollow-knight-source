// Decompiled with JetBrains decompiler
// Type: ObjectPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Modding;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public sealed class ObjectPool : MonoBehaviour
{
  private static List<GameObject> tempList = new List<GameObject>();
  private static List<GameObject> destroyList = new List<GameObject>();
  private Dictionary<GameObject, List<GameObject>> pooledObjects = new Dictionary<GameObject, List<GameObject>>();
  private Dictionary<GameObject, GameObject> spawnedObjects = new Dictionary<GameObject, GameObject>();
  public ObjectPool.StartupPool[] startupPools;
  private bool startupPoolsCreated;
  private static Vector2 activeStashLocation = new Vector2(-20f, -20f);
  private static bool isRecycling;
  private static ObjectPool _instance;

  public static ObjectPool instance
  {
    get
    {
      if ((UnityEngine.Object) ObjectPool._instance == (UnityEngine.Object) null)
      {
        ObjectPool._instance = UnityEngine.Object.FindObjectOfType<ObjectPool>();
        if ((UnityEngine.Object) ObjectPool._instance == (UnityEngine.Object) null)
          Debug.LogError((object) "Couldn't find an Object Pool, make sure a Game Manager exists in the scene.");
        else
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) ObjectPool._instance.gameObject);
      }
      return ObjectPool._instance;
    }
  }

  private void Awake()
  {
    if ((UnityEngine.Object) ObjectPool._instance == (UnityEngine.Object) null)
    {
      ObjectPool._instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else
    {
      if (!((UnityEngine.Object) this != (UnityEngine.Object) ObjectPool._instance))
        return;
      Debug.LogErrorFormat("An extra Global Object Pool has been created by {0} please remove this script. Master Object Pool: {1} (Scene: {2} at time: {3})", (object) this.transform.parent.name, (object) ObjectPool._instance.name, (object) Application.loadedLevelName, (object) Time.realtimeSinceStartup);
      if (this.transform.parent.name == "_GameManager")
      {
        Debug.Log((object) ("Object Pool instance is no longer set to master object pool, another Object Pool exists in this scene. Instance currently set to : " + ObjectPool._instance.name));
        ObjectPool._instance = this;
      }
      else
        UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
  }

  private void Start()
  {
    if (!ObjectPool.instance.startupPoolsCreated)
    {
      ObjectPool.CreateStartupPools();
    }
    else
    {
      for (int index = 0; index < this.startupPools.Length; ++index)
        this.startupPools[index].prefab.CreatePool(this.startupPools[index].size);
    }
  }

  public static void CreateStartupPools()
  {
    if (ObjectPool.instance.startupPoolsCreated)
      return;
    ObjectPool.instance.startupPoolsCreated = true;
    ObjectPool.StartupPool[] startupPools = ObjectPool.instance.startupPools;
    if (startupPools == null || startupPools.Length == 0)
      return;
    for (int index = 0; index < startupPools.Length; ++index)
      ObjectPool.CreatePool(startupPools[index].prefab, startupPools[index].size);
  }

  public static void CreatePool<T>(T prefab, int initialPoolSize) where T : Component
  {
    ObjectPool.CreatePool(prefab.gameObject, initialPoolSize);
  }

  public static void CreatePool(GameObject prefab, int initialPoolSize)
  {
    try
    {
      ObjectPool.orig_CreatePool(prefab, initialPoolSize);
    }
    catch (NullReferenceException ex) when (!ModLoader.LoadState.HasFlag((Enum) ModLoader.ModLoadState.Preloaded))
    {
    }
  }

  public void RevertToStartState()
  {
    ObjectPool.RecycleAll();
    List<GameObject> gameObjectList1 = new List<GameObject>();
    foreach (KeyValuePair<GameObject, List<GameObject>> pooledObject in this.pooledObjects)
    {
      GameObject key = pooledObject.Key;
      List<GameObject> gameObjectList2 = pooledObject.Value;
      int num = 0;
      for (int index = 0; index < this.startupPools.Length; ++index)
      {
        ObjectPool.StartupPool startupPool = this.startupPools[index];
        if ((UnityEngine.Object) startupPool.prefab == (UnityEngine.Object) key)
        {
          num = startupPool.size;
          break;
        }
      }
      while (gameObjectList2.Count > num)
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) gameObjectList2[0]);
        gameObjectList2.RemoveAt(0);
      }
      if (gameObjectList2.Count < num)
        ObjectPool.CreatePool(key, num - gameObjectList2.Count);
      else if (num == 0)
        gameObjectList1.Add(key);
    }
    foreach (GameObject key in gameObjectList1)
      this.pooledObjects.Remove(key);
  }

  public static T Spawn<T>(T prefab, Transform parent, Vector3 position, Quaternion rotation) where T : Component
  {
    return ObjectPool.Spawn(prefab.gameObject, parent, position, rotation).GetComponent<T>();
  }

  public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
  {
    return ObjectPool.Spawn(prefab.gameObject, (Transform) null, position, rotation).GetComponent<T>();
  }

  public static T Spawn<T>(T prefab, Transform parent, Vector3 position) where T : Component
  {
    return ObjectPool.Spawn(prefab.gameObject, parent, position, Quaternion.identity).GetComponent<T>();
  }

  public static T Spawn<T>(T prefab, Vector3 position) where T : Component
  {
    return ObjectPool.Spawn(prefab.gameObject, (Transform) null, position, Quaternion.identity).GetComponent<T>();
  }

  public static T Spawn<T>(T prefab, Transform parent) where T : Component
  {
    return ObjectPool.Spawn(prefab.gameObject, parent, Vector3.zero, Quaternion.identity).GetComponent<T>();
  }

  public static T Spawn<T>(T prefab) where T : Component
  {
    return ObjectPool.Spawn(prefab.gameObject, (Transform) null, Vector3.zero, Quaternion.identity).GetComponent<T>();
  }

  public static GameObject Spawn(
    GameObject prefab,
    Transform parent,
    Vector3 position,
    Quaternion rotation)
  {
    try
    {
      return ModHooks.OnObjectPoolSpawn(ObjectPool.orig_Spawn(prefab, parent, position, rotation));
    }
    catch (NullReferenceException ex) when (!ModLoader.LoadState.HasFlag((Enum) ModLoader.ModLoadState.Preloaded))
    {
      return (GameObject) null;
    }
  }

  public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position)
  {
    return ObjectPool.Spawn(prefab, parent, position, Quaternion.identity);
  }

  public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
  {
    return ObjectPool.Spawn(prefab, (Transform) null, position, rotation);
  }

  public static GameObject Spawn(GameObject prefab, Transform parent)
  {
    return ObjectPool.Spawn(prefab, parent, Vector3.zero, Quaternion.identity);
  }

  public static GameObject Spawn(GameObject prefab, Vector3 position)
  {
    return ObjectPool.Spawn(prefab, (Transform) null, position, Quaternion.identity);
  }

  public static GameObject Spawn(GameObject prefab)
  {
    return ObjectPool.Spawn(prefab, (Transform) null, Vector3.zero, Quaternion.identity);
  }

  public static void Recycle<T>(T obj) where T : Component => ObjectPool.Recycle(obj.gameObject);

  public static void Recycle(GameObject obj)
  {
    GameObject prefab;
    if ((UnityEngine.Object) ObjectPool.instance != (UnityEngine.Object) null && ObjectPool.instance.spawnedObjects.TryGetValue(obj, out prefab))
    {
      ObjectPool.Recycle(obj, prefab);
    }
    else
    {
      ObjectPoolAuditor.RecordDespawned(obj, false);
      UnityEngine.Object.Destroy((UnityEngine.Object) obj);
    }
  }

  private static void Recycle(GameObject obj, GameObject prefab)
  {
    ObjectPool.isRecycling = true;
    if ((UnityEngine.Object) obj != (UnityEngine.Object) null && (UnityEngine.Object) prefab != (UnityEngine.Object) null)
    {
      ObjectPool.instance.pooledObjects[prefab].Add(obj);
      ObjectPool.instance.spawnedObjects.Remove(obj);
      obj.transform.parent = ObjectPool.instance.transform;
      if ((UnityEngine.Object) obj.GetComponent<ActiveRecycler>() != (UnityEngine.Object) null)
      {
        obj.transform.SetPosition2D(ObjectPool.activeStashLocation);
        FSMUtility.SendEventToGameObject(obj, "A RECYCLE");
      }
      else
        obj.SetActive(false);
      ObjectPoolAuditor.RecordDespawned(obj, true);
    }
    ObjectPool.isRecycling = false;
  }

  public static void RecycleAll<T>(T prefab) where T : Component
  {
    ObjectPool.RecycleAll(prefab.gameObject);
  }

  public static void RecycleAll(GameObject prefab)
  {
    foreach (KeyValuePair<GameObject, GameObject> spawnedObject in ObjectPool.instance.spawnedObjects)
    {
      if ((UnityEngine.Object) spawnedObject.Value == (UnityEngine.Object) prefab)
        ObjectPool.tempList.Add(spawnedObject.Key);
    }
    for (int index = 0; index < ObjectPool.tempList.Count; ++index)
      ObjectPool.Recycle(ObjectPool.tempList[index]);
    ObjectPool.tempList.Clear();
  }

  public static void RecycleAll()
  {
    ObjectPool.tempList.AddRange((IEnumerable<GameObject>) ObjectPool.instance.spawnedObjects.Keys);
    for (int index = 0; index < ObjectPool.tempList.Count; ++index)
      ObjectPool.Recycle(ObjectPool.tempList[index]);
    ObjectPool.tempList.Clear();
  }

  public static bool IsSpawned(GameObject obj)
  {
    return ObjectPool.instance.spawnedObjects.ContainsKey(obj);
  }

  public static int CountPooled<T>(T prefab) where T : Component
  {
    return ObjectPool.CountPooled(prefab.gameObject);
  }

  public static int CountPooled(GameObject prefab)
  {
    List<GameObject> gameObjectList;
    return ObjectPool.instance.pooledObjects.TryGetValue(prefab, out gameObjectList) ? gameObjectList.Count : 0;
  }

  public static int CountSpawned<T>(T prefab) where T : Component
  {
    return ObjectPool.CountSpawned(prefab.gameObject);
  }

  public static int CountSpawned(GameObject prefab)
  {
    int num = 0;
    foreach (GameObject gameObject in ObjectPool.instance.spawnedObjects.Values)
    {
      if ((UnityEngine.Object) prefab == (UnityEngine.Object) gameObject)
        ++num;
    }
    return num;
  }

  public static int CountAllPooled()
  {
    int num = 0;
    foreach (List<GameObject> gameObjectList in ObjectPool.instance.pooledObjects.Values)
      num += gameObjectList.Count;
    return num;
  }

  public static List<GameObject> GetPooled(
    GameObject prefab,
    List<GameObject> list,
    bool appendList)
  {
    if (list == null)
      list = new List<GameObject>();
    if (!appendList)
      list.Clear();
    List<GameObject> collection;
    if (ObjectPool.instance.pooledObjects.TryGetValue(prefab, out collection))
      list.AddRange((IEnumerable<GameObject>) collection);
    return list;
  }

  public static List<T> GetPooled<T>(T prefab, List<T> list, bool appendList) where T : Component
  {
    if (list == null)
      list = new List<T>();
    if (!appendList)
      list.Clear();
    List<GameObject> gameObjectList;
    if (ObjectPool.instance.pooledObjects.TryGetValue(prefab.gameObject, out gameObjectList))
    {
      for (int index = 0; index < gameObjectList.Count; ++index)
        list.Add(gameObjectList[index].GetComponent<T>());
    }
    return list;
  }

  public static List<GameObject> GetSpawned(
    GameObject prefab,
    List<GameObject> list,
    bool appendList)
  {
    if (list == null)
      list = new List<GameObject>();
    if (!appendList)
      list.Clear();
    foreach (KeyValuePair<GameObject, GameObject> spawnedObject in ObjectPool.instance.spawnedObjects)
    {
      if ((UnityEngine.Object) spawnedObject.Value == (UnityEngine.Object) prefab)
        list.Add(spawnedObject.Key);
    }
    return list;
  }

  public static List<T> GetSpawned<T>(T prefab, List<T> list, bool appendList) where T : Component
  {
    if (list == null)
      list = new List<T>();
    if (!appendList)
      list.Clear();
    GameObject gameObject = prefab.gameObject;
    foreach (KeyValuePair<GameObject, GameObject> spawnedObject in ObjectPool.instance.spawnedObjects)
    {
      if ((UnityEngine.Object) spawnedObject.Value == (UnityEngine.Object) gameObject)
        list.Add(spawnedObject.Key.GetComponent<T>());
    }
    return list;
  }

  public static void DestroyPooled(GameObject prefab)
  {
    List<GameObject> gameObjectList;
    if (!ObjectPool.instance.pooledObjects.TryGetValue(prefab, out gameObjectList))
      return;
    for (int index = 0; index < gameObjectList.Count; ++index)
      UnityEngine.Object.Destroy((UnityEngine.Object) gameObjectList[index]);
    gameObjectList.Clear();
  }

  public static void DestroyPooled<T>(T prefab) where T : Component
  {
    ObjectPool.DestroyPooled(prefab.gameObject);
  }

  public static void DestroyPooled(GameObject prefab, int amountToRemove)
  {
    ObjectPool.RecycleAll(prefab);
    List<GameObject> gameObjectList;
    if (!ObjectPool.instance.pooledObjects.TryGetValue(prefab, out gameObjectList))
      return;
    for (int index = 0; index < amountToRemove && gameObjectList.Count > 0; ++index)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) gameObjectList[0]);
      gameObjectList.RemoveAt(0);
    }
  }

  public static void DestroyPooled<T>(T prefab, int amount) where T : Component
  {
    ObjectPool.DestroyPooled(prefab.gameObject, amount);
  }

  public static void DestroyAll(GameObject prefab)
  {
    ObjectPool.RecycleAll(prefab);
    ObjectPool.DestroyPooled(prefab);
  }

  public static void DestroyAll<T>(T prefab) where T : Component
  {
    ObjectPool.DestroyAll(prefab.gameObject);
  }

  public static GameObject orig_Spawn(
    GameObject prefab,
    Transform parent,
    Vector3 position,
    Quaternion rotation)
  {
    bool flag = (UnityEngine.Object) prefab.GetComponent<ActiveRecycler>() != (UnityEngine.Object) null;
    List<GameObject> gameObjectList;
    if (ObjectPool.instance.pooledObjects.TryGetValue(prefab, out gameObjectList))
    {
      GameObject gameObject1 = (GameObject) null;
      if (gameObjectList.Count > 0)
      {
        while ((UnityEngine.Object) gameObject1 == (UnityEngine.Object) null && gameObjectList.Count > 0)
        {
          gameObject1 = gameObjectList[0];
          gameObjectList.RemoveAt(0);
        }
        if ((UnityEngine.Object) gameObject1 != (UnityEngine.Object) null)
        {
          Transform transform = gameObject1.transform;
          transform.parent = parent;
          transform.localPosition = position;
          transform.localRotation = rotation;
          if (flag)
            FSMUtility.SendEventToGameObject(gameObject1, "A SPAWN");
          else
            gameObject1.SetActive(true);
          ObjectPool.instance.spawnedObjects.Add(gameObject1, prefab);
          ObjectPoolAuditor.RecordSpawned(prefab, false);
          return gameObject1;
        }
      }
      Debug.LogWarningFormat("Object Pool attached to {0} has run out of {1} prefabs, Instantiating an additional one.", (object) ObjectPool.instance.name, (object) prefab.name);
      GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(prefab);
      Transform transform1 = gameObject2.transform;
      transform1.parent = parent;
      transform1.localPosition = position;
      transform1.localRotation = rotation;
      if (flag)
        FSMUtility.SendEventToGameObject(gameObject2, "A SPAWN");
      ObjectPool.instance.spawnedObjects.Add(gameObject2, prefab);
      ObjectPoolAuditor.RecordSpawned(prefab, true);
      return gameObject2;
    }
    if ((UnityEngine.Object) prefab == (UnityEngine.Object) null)
    {
      Debug.LogErrorFormat("Object Pool attached to {0} was asked for a NULL prefab.", (object) ObjectPool.instance.name);
      return (GameObject) null;
    }
    Debug.LogWarningFormat("Object Pool attached to {0} could not find a copy of {1}, Instantiating a new one.", (object) ObjectPool.instance.name, (object) prefab.name);
    ObjectPool.CreatePool(prefab.gameObject, 1);
    return ObjectPool.Spawn(prefab);
  }

  public static void orig_CreatePool(GameObject prefab, int initialPoolSize)
  {
    ObjectPoolAuditor.RecordPoolCreated(prefab, initialPoolSize);
    if ((UnityEngine.Object) prefab != (UnityEngine.Object) null)
    {
      List<GameObject> gameObjectList;
      if (!ObjectPool.instance.pooledObjects.ContainsKey(prefab))
      {
        gameObjectList = new List<GameObject>();
        ObjectPool.instance.pooledObjects.Add(prefab, gameObjectList);
        if (initialPoolSize > 0)
        {
          bool activeSelf = prefab.activeSelf;
          bool flag;
          if ((UnityEngine.Object) prefab.GetComponent<ActiveRecycler>() != (UnityEngine.Object) null)
          {
            flag = true;
            prefab.SetActive(true);
          }
          else
          {
            flag = false;
            prefab.SetActive(false);
          }
          Transform transform = ObjectPool.instance.transform;
          while (gameObjectList.Count < initialPoolSize)
          {
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab);
            gameObject.transform.parent = transform;
            if (flag)
              gameObject.transform.SetPosition2D(ObjectPool.activeStashLocation);
            gameObjectList.Add(gameObject);
          }
          prefab.SetActive(activeSelf);
        }
      }
      else
      {
        gameObjectList = ObjectPool.instance.pooledObjects[prefab];
        if (initialPoolSize > 0)
        {
          int num = gameObjectList.Count + initialPoolSize;
          bool activeSelf = prefab.activeSelf;
          bool flag;
          if ((UnityEngine.Object) prefab.GetComponent<ActiveRecycler>() != (UnityEngine.Object) null)
          {
            flag = true;
            prefab.SetActive(true);
          }
          else
          {
            flag = false;
            prefab.SetActive(false);
          }
          Transform transform = ObjectPool.instance.transform;
          while (gameObjectList.Count < num)
          {
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab);
            gameObject.transform.parent = transform;
            if (flag)
              gameObject.transform.SetPosition2D(ObjectPool.activeStashLocation);
            gameObjectList.Add(gameObject);
          }
          prefab.SetActive(activeSelf);
        }
      }
      if (gameObjectList == null)
        return;
      foreach (GameObject gameObject in gameObjectList)
      {
        foreach (tk2dBaseSprite componentsInChild in gameObject.GetComponentsInChildren<tk2dSprite>(true))
          componentsInChild.ForceBuild();
      }
    }
    else
    {
      if (!((UnityEngine.Object) prefab == (UnityEngine.Object) null))
        return;
      Debug.LogError((object) "Trying to create an Object Pool for a prefab that is null.");
    }
  }

  [Serializable]
  public class StartupPool
  {
    public int size;
    public GameObject prefab;
  }
}
