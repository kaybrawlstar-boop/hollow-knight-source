// Decompiled with JetBrains decompiler
// Type: Probability
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class Probability
{
  public static GameObject GetRandomGameObjectByProbability(
    Probability.ProbabilityGameObject[] array)
  {
    if (array.Length > 1)
    {
      List<Probability.ProbabilityGameObject> probabilityGameObjectList = new List<Probability.ProbabilityGameObject>((IEnumerable<Probability.ProbabilityGameObject>) array);
      Probability.ProbabilityGameObject probabilityGameObject1 = (Probability.ProbabilityGameObject) null;
      probabilityGameObjectList.Sort((Comparison<Probability.ProbabilityGameObject>) ((x, y) => x.probability.CompareTo(y.probability)));
      float maxInclusive = 0.0f;
      foreach (Probability.ProbabilityGameObject probabilityGameObject2 in probabilityGameObjectList)
        maxInclusive += (double) probabilityGameObject2.probability != 0.0 ? probabilityGameObject2.probability : 1f;
      float num1 = UnityEngine.Random.Range(0.0f, maxInclusive);
      float num2 = 0.0f;
      foreach (Probability.ProbabilityGameObject probabilityGameObject3 in probabilityGameObjectList)
      {
        if ((double) num1 >= (double) num2)
          probabilityGameObject1 = probabilityGameObject3;
        num2 += probabilityGameObject3.probability;
      }
      return probabilityGameObject1.prefab;
    }
    return array.Length == 1 ? array[0].prefab : (GameObject) null;
  }

  [Serializable]
  public class ProbabilityGameObject
  {
    public GameObject prefab;
    [Tooltip("If probability = 0, it will be considered 1.")]
    public float probability;

    public ProbabilityGameObject() => this.probability = 1f;
  }
}
