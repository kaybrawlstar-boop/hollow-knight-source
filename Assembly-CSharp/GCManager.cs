// Decompiled with JetBrains decompiler
// Type: GCManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;
using UnityEngine.Profiling;

#nullable disable
public class GCManager : MonoBehaviour
{
  private const long GCPanicLimit = 2936012800 /*0xAF000000*/;
  private const int GCPanicFrameLimit = 108000;
  private static int framesSinceCollect;

  public static bool IsSupported => false;

  public static bool IsAutomaticCollectionEnabled
  {
    get => true;
    set
    {
    }
  }

  public static void Collect()
  {
    GCManager.framesSinceCollect = 0;
    GC.Collect();
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  private static void Init()
  {
    if (!GCManager.IsSupported)
      return;
    GameObject target = new GameObject(nameof (GCManager), (System.Type[]) new System.Type[1]
    {
      typeof (GCManager)
    });
    target.hideFlags |= HideFlags.HideAndDontSave;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
  }

  public static long GetMemoryUsage()
  {
    return Profiler.GetTotalReservedMemoryLong() - Profiler.GetTotalUnusedReservedMemoryLong();
  }

  protected void Update()
  {
    ++GCManager.framesSinceCollect;
    if (GCManager.framesSinceCollect >= 108000)
      GCManager.Collect();
    if (!GCManager.IsSupported)
      return;
    GCManager.IsAutomaticCollectionEnabled = GCManager.GetMemoryUsage() > 2936012800L /*0xAF000000*/;
  }
}
