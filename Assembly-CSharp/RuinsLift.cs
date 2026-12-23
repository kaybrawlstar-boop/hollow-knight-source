// Decompiled with JetBrains decompiler
// Type: RuinsLift
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class RuinsLift : MonoBehaviour
{
  public float[] stopPositions;
  public Transform chainsParent;
  private List<Transform> chains;

  private void Start()
  {
    if (!(bool) (UnityEngine.Object) this.chainsParent)
      return;
    int childCount = this.chainsParent.childCount;
    this.chains = new List<Transform>(childCount);
    for (int index = 0; index < childCount; ++index)
    {
      Transform child = this.chainsParent.GetChild(index);
      if (child.gameObject.activeSelf)
      {
        SpriteRenderer component = child.GetComponent<SpriteRenderer>();
        if (!(bool) (UnityEngine.Object) component || component.enabled && !((UnityEngine.Object) component.sprite == (UnityEngine.Object) null))
          this.chains.Add(child);
      }
    }
    this.chains.Sort((Comparison<Transform>) ((a, b) => a.transform.position.y.CompareTo(b.transform.position.y)));
    this.chains.Reverse();
    this.StartCoroutine((IEnumerator) this.HideChains());
  }

  private IEnumerator HideChains()
  {
    List<float> floatList = new List<float>((IEnumerable<float>) this.stopPositions);
    floatList.Sort();
    float minYPos = floatList[0];
    float maxYPos = floatList[floatList.Count - 1] - minYPos;
    float lastYPos = 0.0f;
    do
    {
      yield return (object) null;
      continue;
label_1:;
    }
    while ((double) this.transform.position.y == (double) lastYPos);
    lastYPos = this.transform.position.y;
    int num = Mathf.FloorToInt((this.transform.position.y - minYPos) / maxYPos * (float) this.chains.Count);
    for (int index = 0; index < this.chains.Count; ++index)
      this.chains[index].gameObject.SetActive(index >= num);
    goto label_1;
  }

  public float GetPositionY(int position)
  {
    --position;
    if (position < 0 || position + 1 > this.stopPositions.Length)
      position = 0;
    return this.stopPositions[position];
  }

  public bool IsCurrentPositionTerminus(int position)
  {
    bool flag = false;
    if (position == 1 || position == this.stopPositions.Length)
      flag = true;
    return flag;
  }

  public int KeepInBounds(int position)
  {
    --position;
    if (position < 0 || position + 1 > this.stopPositions.Length)
      position = 0;
    return position + 1;
  }
}
