// Decompiled with JetBrains decompiler
// Type: Singleton`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
  private static T _instance;
  private static object _lock = new object();
  private static bool applicationIsQuitting = false;

  public static T instance
  {
    get
    {
      if (Singleton<T>.applicationIsQuitting)
      {
        Debug.LogWarning((object) $"[Singleton] Instance '{typeof (T)?.ToString()}' already destroyed on application quit. Won't create again - returning null.");
        return default (T);
      }
      lock (Singleton<T>._lock)
      {
        if ((UnityEngine.Object) Singleton<T>._instance == (UnityEngine.Object) null)
        {
          Singleton<T>._instance = (T) UnityEngine.Object.FindObjectOfType((System.Type) typeof (T));
          if (UnityEngine.Object.FindObjectsOfType((System.Type) typeof (T)).Length > 1)
          {
            Debug.LogError((object) "[Singleton] Something went really wrong  - there should never be more than one singleton! Reopening the scene might fix it.");
            return Singleton<T>._instance;
          }
          if ((UnityEngine.Object) Singleton<T>._instance == (UnityEngine.Object) null)
          {
            GameObject target = new GameObject();
            Singleton<T>._instance = target.AddComponent<T>();
            target.name = "(singleton) " + typeof (T).ToString();
            UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
            Debug.Log((object) $"[Singleton] An instance of {typeof (T)?.ToString()} is needed in the scene, so '{((object) target)?.ToString()}' was created with DontDestroyOnLoad.");
          }
        }
        return Singleton<T>._instance;
      }
    }
  }

  public void Awake()
  {
    Debug.Log((object) ("TEST1 - AWAKE - " + this.GetInstanceID().ToString()));
    if ((UnityEngine.Object) Singleton<T>._instance == (UnityEngine.Object) null)
    {
      Debug.Log((object) ("TEST2 - NEW INSTANCE - " + this.GetInstanceID().ToString()));
      Singleton<T>._instance = this.gameObject as T;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    }
    else if ((UnityEngine.Object) this != (UnityEngine.Object) Singleton<T>._instance)
    {
      Debug.Log((object) ("TEST3 - DESTROYED - " + this.GetInstanceID().ToString()));
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.gameObject);
    }
    else
      Debug.Log((object) ("TEST4 - CORRECT INSTANCE - " + this.GetInstanceID().ToString()));
  }

  public void OnDestroy() => Singleton<T>.applicationIsQuitting = true;
}
