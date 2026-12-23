// Decompiled with JetBrains decompiler
// Type: PlayMakerUtils_Extensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public static class PlayMakerUtils_Extensions
{
  public static int IndexOf(ArrayList target, object value)
  {
    return PlayMakerUtils_Extensions.IndexOf(target, value, 0, target.Count);
  }

  public static int IndexOf(ArrayList target, object value, int startIndex)
  {
    if (startIndex > target.Count)
      throw new ArgumentOutOfRangeException(nameof (startIndex), "ArgumentOutOfRange_Index");
    return PlayMakerUtils_Extensions.IndexOf(target, value, startIndex, target.Count - startIndex);
  }

  public static int IndexOf(ArrayList target, object value, int startIndex, int count)
  {
    Debug.Log((object) $"{startIndex.ToString()} {count.ToString()}");
    if (startIndex < 0 || startIndex >= target.Count)
      throw new ArgumentOutOfRangeException(nameof (startIndex), "ArgumentOutOfRange_Index");
    if (count < 0 || startIndex > target.Count - count)
      throw new ArgumentOutOfRangeException(nameof (count), "ArgumentOutOfRange_Count");
    if (target.Count == 0)
      return -1;
    int num = startIndex + count;
    if (value == null)
    {
      for (int index = startIndex; index < num; ++index)
      {
        if (target[index] == null)
          return index;
      }
      return -1;
    }
    for (int index = startIndex; index < num; ++index)
    {
      if (target[index] != null && target[index].Equals(value))
        return index;
    }
    return -1;
  }

  public static int LastIndexOf(ArrayList target, object value)
  {
    return PlayMakerUtils_Extensions.LastIndexOf(target, value, target.Count - 1, target.Count);
  }

  public static int LastIndexOf(ArrayList target, object value, int startIndex)
  {
    return PlayMakerUtils_Extensions.LastIndexOf(target, value, startIndex, startIndex + 1);
  }

  public static int LastIndexOf(ArrayList target, object value, int startIndex, int count)
  {
    ArrayList arrayList = target;
    if (arrayList.Count == 0)
      return -1;
    if (startIndex < 0 || startIndex >= target.Count)
      throw new ArgumentOutOfRangeException(nameof (startIndex), "ArgumentOutOfRange_Index");
    if (count < 0 || startIndex > target.Count - count)
      throw new ArgumentOutOfRangeException(nameof (count), "ArgumentOutOfRange_Count");
    int num = startIndex + count - 1;
    if (value == null)
    {
      for (int index = num; index >= startIndex; --index)
      {
        if (arrayList[index] == null)
          return index;
      }
      return -1;
    }
    for (int index = num; index >= startIndex; --index)
    {
      if (arrayList[index] != null && arrayList[index].Equals(value))
        return index;
    }
    return -1;
  }
}
