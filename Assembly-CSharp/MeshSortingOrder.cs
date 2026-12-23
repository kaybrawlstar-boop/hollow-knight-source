// Decompiled with JetBrains decompiler
// Type: MeshSortingOrder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class MeshSortingOrder : MonoBehaviour
{
  public string layerName;
  public int order;
  private MeshRenderer rend;

  private void Awake()
  {
    this.rend = this.GetComponent<MeshRenderer>();
    this.rend.sortingLayerName = this.layerName;
    this.rend.sortingOrder = this.order;
  }

  public void Update()
  {
    if (this.rend.sortingLayerName != this.layerName)
      this.rend.sortingLayerName = this.layerName;
    if (this.rend.sortingOrder == this.order)
      return;
    this.rend.sortingOrder = this.order;
  }

  public void OnValidate()
  {
    this.rend = this.GetComponent<MeshRenderer>();
    this.rend.sortingLayerName = this.layerName;
    this.rend.sortingOrder = this.order;
  }
}
