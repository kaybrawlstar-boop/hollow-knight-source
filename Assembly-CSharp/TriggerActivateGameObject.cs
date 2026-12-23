// Decompiled with JetBrains decompiler
// Type: TriggerActivateGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (BoxCollider2D))]
public class TriggerActivateGameObject : MonoBehaviour
{
  public bool deactivateObjectOnLoad;
  private bool active;
  public GameObject gameObjectToSet;

  private void Start()
  {
    if (!this.deactivateObjectOnLoad || !((Object) this.gameObjectToSet != (Object) null))
      return;
    this.gameObjectToSet.SetActive(false);
  }

  public void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (otherCollider.gameObject.layer != 9)
      return;
    this.gameObjectToSet.SetActive(true);
    this.active = true;
  }

  public void OnTriggerStay2D(Collider2D otherCollider)
  {
    if (this.active || otherCollider.gameObject.layer != 9)
      return;
    this.OnTriggerEnter2D(otherCollider);
  }

  public void OnTriggerExit2D(Collider2D otherCollider)
  {
    if (otherCollider.gameObject.layer != 9)
      return;
    this.gameObjectToSet.SetActive(false);
    this.active = false;
  }
}
