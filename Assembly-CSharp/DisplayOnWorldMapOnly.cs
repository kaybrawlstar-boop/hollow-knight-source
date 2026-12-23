// Decompiled with JetBrains decompiler
// Type: DisplayOnWorldMapOnly
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DisplayOnWorldMapOnly : MonoBehaviour
{
  public GameMap gameMap;
  private MeshRenderer meshRenderer;

  private void OnEnable()
  {
    if ((Object) this.meshRenderer == (Object) null)
      this.meshRenderer = this.GetComponent<MeshRenderer>();
    if (this.gameMap.displayNextArea)
      this.meshRenderer.enabled = false;
    else
      this.meshRenderer.enabled = true;
  }
}
