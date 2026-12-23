// Decompiled with JetBrains decompiler
// Type: PositionShadeMarkerPerDoor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class PositionShadeMarkerPerDoor : MonoBehaviour
{
  public GameObject shadeMarker;
  public PositionShadeMarkerPerDoor.DoorShadePosition[] shadePositions;

  public void Start()
  {
    if (!(bool) (UnityEngine.Object) this.shadeMarker)
      return;
    foreach (PositionShadeMarkerPerDoor.DoorShadePosition shadePosition in this.shadePositions)
    {
      if (shadePosition.door.name == GameManager.instance.entryGateName)
      {
        this.shadeMarker.transform.SetPosition2D(shadePosition.position);
        break;
      }
    }
  }

  [Serializable]
  public struct DoorShadePosition
  {
    public GameObject door;
    public Vector2 position;
  }
}
