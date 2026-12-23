// Decompiled with JetBrains decompiler
// Type: HazardRespawnTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class HazardRespawnTrigger : MonoBehaviour
{
  public HazardRespawnMarker respawnMarker;
  private PlayerData playerData;
  public bool fireOnce;
  private bool inactive;

  private void Awake()
  {
    this.playerData = PlayerData.instance;
    if (this.playerData != null)
      return;
    Debug.LogError((object) (this.name + "- Player Data reference is null, please check this is being set correctly."));
  }

  private void Start()
  {
    if (!((Object) this.respawnMarker == (Object) null))
      return;
    Debug.LogWarning((object) (this.name + " does not have a Hazard Respawn Marker Set"));
  }

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (this.inactive || otherCollider.gameObject.layer != 9)
      return;
    this.playerData.SetHazardRespawn(this.respawnMarker);
    if (!this.fireOnce)
      return;
    this.inactive = true;
  }
}
