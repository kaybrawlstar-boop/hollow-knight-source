// Decompiled with JetBrains decompiler
// Type: GodfinderGateIconManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class GodfinderGateIconManager : MonoBehaviour
{
  public GodfinderGateIcon[] gateIcons;
  public float offsetX = 8f;

  private void OnValidate() => this.DoLayout();

  private void OnEnable()
  {
    foreach (GodfinderGateIcon gateIcon in this.gateIcons)
      gateIcon.Evaluate();
    this.DoLayout();
  }

  private void DoLayout()
  {
    Vector3 a = this.transform.position + new Vector3((float) (-(double) this.offsetX / 2.0), 0.0f);
    Vector3 b = this.transform.position + new Vector3(this.offsetX / 2f, 0.0f);
    List<GodfinderGateIcon> godfinderGateIconList = new List<GodfinderGateIcon>();
    foreach (GodfinderGateIcon gateIcon in this.gateIcons)
    {
      if (gateIcon.gameObject.activeSelf)
        godfinderGateIconList.Add(gateIcon);
    }
    for (int index = 0; index < godfinderGateIconList.Count; ++index)
    {
      if ((bool) (Object) godfinderGateIconList[index])
        godfinderGateIconList[index].transform.position = (Vector3) Vector2.Lerp((Vector2) a, (Vector2) b, (float) index / (float) (godfinderGateIconList.Count - 1));
    }
  }
}
