// Decompiled with JetBrains decompiler
// Type: InvMarkerCollide
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InvMarkerCollide : MonoBehaviour
{
  public MapMarkerMenu markerMenu;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject gameObject = collision.gameObject;
    InvMarker component = gameObject.GetComponent<InvMarker>();
    if (!(bool) (Object) component)
      return;
    component.markerMenu = this.markerMenu;
    this.markerMenu.AddToCollidingList(gameObject);
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    GameObject gameObject = collision.gameObject;
    if (!(bool) (Object) gameObject.GetComponent<InvMarker>())
      return;
    this.markerMenu.RemoveFromCollidingList(gameObject);
  }
}
