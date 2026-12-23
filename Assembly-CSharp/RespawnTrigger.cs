// Decompiled with JetBrains decompiler
// Type: RespawnTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class RespawnTrigger : MonoBehaviour
{
  public RespawnMarker respawnMarker;
  [Tooltip("If true, trigger deactivates itself after the first instance the hero uses it.")]
  public bool singleUse;
  [Tooltip("0 = face down, 1 = on bench")]
  public int respawnType;
  private GameManager gm;
  private PlayerData playerData;
  private PlayMakerFSM myFsm;

  private void Awake()
  {
    this.gm = GameManager.instance;
    this.playerData = PlayerData.instance;
    if (this.playerData == null)
      Debug.LogError((object) (this.name + "- Player Data reference is null, please check this is being set correctly."));
    if (!this.singleUse)
      return;
    this.myFsm = this.GetComponent<PlayMakerFSM>();
    if (!((Object) this.myFsm == (Object) null))
      return;
    Debug.LogError((object) (this.name + " - Respawn Trigger set to Single Use but has no PlayMakerFSM attached."));
  }

  private void Start()
  {
    if (!((Object) this.respawnMarker == (Object) null))
      return;
    Debug.LogWarning((object) (this.name + " does not have a Death Respawn Marker Set"));
  }

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (otherCollider.gameObject.layer != 9)
      return;
    if (this.singleUse)
    {
      if (this.myFsm.FsmVariables.GetFsmBool("Activated").Value)
        return;
      this.playerData.SetBenchRespawn(this.respawnMarker, this.gm.sceneName, this.respawnType);
      this.myFsm.FsmVariables.GetFsmBool("Activated").Value = true;
      GameManager.instance.SetCurrentMapZoneAsRespawn();
    }
    else
    {
      this.playerData.SetBenchRespawn(this.respawnMarker, this.gm.sceneName, this.respawnType);
      GameManager.instance.SetCurrentMapZoneAsRespawn();
    }
  }
}
