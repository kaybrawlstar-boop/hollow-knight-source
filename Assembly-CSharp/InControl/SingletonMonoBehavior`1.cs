// Decompiled with JetBrains decompiler
// Type: InControl.SingletonMonoBehavior`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace InControl;

public abstract class SingletonMonoBehavior<TComponent> : MonoBehaviour where TComponent : MonoBehaviour
{
  private static TComponent instance;
  private static bool hasInstance;
  private static int instanceId;
  private static readonly object lockObject = new object();

  public static TComponent Instance
  {
    get
    {
      lock (SingletonMonoBehavior<TComponent>.lockObject)
      {
        if (SingletonMonoBehavior<TComponent>.hasInstance)
          return SingletonMonoBehavior<TComponent>.instance;
        SingletonMonoBehavior<TComponent>.instance = SingletonMonoBehavior<TComponent>.FindFirstInstance();
        if ((UnityEngine.Object) SingletonMonoBehavior<TComponent>.instance == (UnityEngine.Object) null)
          throw new Exception($"The instance of singleton component {typeof (TComponent)?.ToString()} was requested, but it doesn't appear to exist in the scene.");
        SingletonMonoBehavior<TComponent>.hasInstance = true;
        SingletonMonoBehavior<TComponent>.instanceId = SingletonMonoBehavior<TComponent>.instance.GetInstanceID();
        return SingletonMonoBehavior<TComponent>.instance;
      }
    }
  }

  protected bool EnforceSingleton
  {
    get
    {
      if (this.GetInstanceID() == SingletonMonoBehavior<TComponent>.Instance.GetInstanceID())
        return false;
      if (Application.isPlaying)
        this.enabled = false;
      return true;
    }
  }

  protected bool IsTheSingleton
  {
    get
    {
      lock (SingletonMonoBehavior<TComponent>.lockObject)
        return this.GetInstanceID() == SingletonMonoBehavior<TComponent>.instanceId;
    }
  }

  protected bool IsNotTheSingleton
  {
    get
    {
      lock (SingletonMonoBehavior<TComponent>.lockObject)
        return this.GetInstanceID() != SingletonMonoBehavior<TComponent>.instanceId;
    }
  }

  private static TComponent[] FindInstances()
  {
    TComponent[] objectsOfType = UnityEngine.Object.FindObjectsOfType<TComponent>();
    Array.Sort<TComponent>(objectsOfType, (Comparison<TComponent>) ((a, b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex())));
    return objectsOfType;
  }

  private static TComponent FindFirstInstance()
  {
    TComponent[] instances = SingletonMonoBehavior<TComponent>.FindInstances();
    return instances.Length == 0 ? default (TComponent) : instances[0];
  }

  protected virtual void Awake()
  {
    if (!Application.isPlaying || !(bool) (UnityEngine.Object) SingletonMonoBehavior<TComponent>.Instance)
      return;
    if (this.GetInstanceID() != SingletonMonoBehavior<TComponent>.instanceId)
      this.enabled = false;
    foreach (TComponent component in ((IEnumerable<TComponent>) SingletonMonoBehavior<TComponent>.FindInstances()).Where<TComponent>((Func<TComponent, bool>) (o => o.GetInstanceID() != SingletonMonoBehavior<TComponent>.instanceId)))
      component.enabled = false;
  }

  protected virtual void OnDestroy()
  {
    lock (SingletonMonoBehavior<TComponent>.lockObject)
    {
      if (this.GetInstanceID() != SingletonMonoBehavior<TComponent>.instanceId)
        return;
      SingletonMonoBehavior<TComponent>.hasInstance = false;
    }
  }
}
