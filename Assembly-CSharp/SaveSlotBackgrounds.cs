// Decompiled with JetBrains decompiler
// Type: SaveSlotBackgrounds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine;

#nullable disable
public class SaveSlotBackgrounds : MonoBehaviour
{
  [SerializeField]
  public AreaBackground[] areaBackgrounds;

  public AreaBackground GetBackground(string areaName)
  {
    if (this.areaBackgrounds != null && this.areaBackgrounds.Length != 0)
    {
      for (int index = 0; index < this.areaBackgrounds.Length; ++index)
      {
        if (this.areaBackgrounds[index].areaName.ToString() == areaName)
          return this.areaBackgrounds[index];
      }
      return (AreaBackground) null;
    }
    Debug.LogError((object) "No background images have been created in this prefab.");
    return (AreaBackground) null;
  }

  public AreaBackground GetBackground(MapZone mapZone)
  {
    if (this.areaBackgrounds != null && this.areaBackgrounds.Length != 0)
    {
      for (int index = 0; index < this.areaBackgrounds.Length; ++index)
      {
        if (this.areaBackgrounds[index].areaName == mapZone)
          return this.areaBackgrounds[index];
      }
      return (AreaBackground) null;
    }
    Debug.LogError((object) "No background images have been created in this prefab.");
    return (AreaBackground) null;
  }
}
