// Decompiled with JetBrains decompiler
// Type: ParallaxSorter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ParallaxSorter : MonoBehaviour
{
  public string[] sortingLayers;
  public int[] sortingLayerIDs;
  public float[] layerDepths;
  public bool stripSortingLayers;

  private void Awake() => this.stripSortingLayers = true;
}
