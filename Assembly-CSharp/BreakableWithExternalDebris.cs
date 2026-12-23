// Decompiled with JetBrains decompiler
// Type: BreakableWithExternalDebris
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BreakableWithExternalDebris : Breakable
{
  [SerializeField]
  private float debrisPrefabPositionVariance;
  [SerializeField]
  private BreakableWithExternalDebris.ExternalDebris[] externalDebris;
  [SerializeField]
  private BreakableWithExternalDebris.WeightedExternalDebrisItem[] externalDebrisVariants;
  private static List<IExternalDebris> externalDebrisResponders = new List<IExternalDebris>();

  protected override void CreateAdditionalDebrisParts(List<GameObject> debrisParts)
  {
    base.CreateAdditionalDebrisParts(debrisParts);
    for (int index = 0; index < this.externalDebris.Length; ++index)
      this.Spawn(this.externalDebris[index], debrisParts);
    BreakableWithExternalDebris.WeightedExternalDebrisItem externalDebrisItem = this.externalDebrisVariants.SelectValue<BreakableWithExternalDebris.WeightedExternalDebrisItem>();
    if (externalDebrisItem == null)
      return;
    this.Spawn(externalDebrisItem.Value, debrisParts);
  }

  private void Spawn(
    BreakableWithExternalDebris.ExternalDebris externalDebris,
    List<GameObject> debrisParts)
  {
    for (int index1 = 0; index1 < externalDebris.Count; ++index1)
    {
      if (!((UnityEngine.Object) externalDebris.Prefab == (UnityEngine.Object) null))
      {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(externalDebris.Prefab);
        gameObject.GetComponents<IExternalDebris>((List<IExternalDebris>) BreakableWithExternalDebris.externalDebrisResponders);
        for (int index2 = 0; index2 < BreakableWithExternalDebris.externalDebrisResponders.Count; ++index2)
          BreakableWithExternalDebris.externalDebrisResponders[index2].InitExternalDebris();
        BreakableWithExternalDebris.externalDebrisResponders.Clear();
        gameObject.transform.position = this.transform.position + new Vector3(UnityEngine.Random.Range(-this.debrisPrefabPositionVariance, this.debrisPrefabPositionVariance), UnityEngine.Random.Range(-this.debrisPrefabPositionVariance, this.debrisPrefabPositionVariance), 0.0f);
        gameObject.SetActive(false);
        debrisParts.Add(gameObject);
      }
    }
  }

  [Serializable]
  public struct ExternalDebris
  {
    public GameObject Prefab;
    public int Count;
  }

  [Serializable]
  public class WeightedExternalDebrisItem : WeightedItem
  {
    public BreakableWithExternalDebris.ExternalDebris Value;
  }
}
