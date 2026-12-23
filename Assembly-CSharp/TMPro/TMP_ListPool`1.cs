// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_ListPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine.Events;

#nullable disable
namespace TMPro;

internal static class TMP_ListPool<T>
{
  private static readonly TMP_ObjectPool<List<T>> s_ListPool = new TMP_ObjectPool<List<T>>((UnityAction<List<T>>) null, (UnityAction<List<T>>) (l => l.Clear()));

  public static List<T> Get() => TMP_ListPool<T>.s_ListPool.Get();

  public static void Release(List<T> toRelease) => TMP_ListPool<T>.s_ListPool.Release(toRelease);
}
