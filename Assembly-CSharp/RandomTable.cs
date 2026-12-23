// Decompiled with JetBrains decompiler
// Type: RandomTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class RandomTable
{
  public static bool TrySelectValue<Ty>(this Ty[] items, out Ty value) where Ty : WeightedItem
  {
    if (items.Length == 0)
    {
      value = default (Ty);
      return false;
    }
    float maxInclusive = 0.0f;
    for (int index = 0; index < items.Length; ++index)
    {
      Ty y = items[index];
      maxInclusive += y.Weight;
    }
    float num1 = Random.Range(0.0f, maxInclusive);
    float num2 = 0.0f;
    for (int index = 0; index < items.Length - 1; ++index)
    {
      Ty y = items[index];
      num2 += y.Weight;
      if ((double) num1 < (double) num2)
      {
        value = y;
        return true;
      }
    }
    value = items[items.Length - 1];
    return true;
  }

  public static Ty SelectValue<Ty>(this Ty[] items) where Ty : WeightedItem
  {
    Ty y;
    return !items.TrySelectValue<Ty>(out y) ? default (Ty) : y;
  }
}
