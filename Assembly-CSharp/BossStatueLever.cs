// Decompiled with JetBrains decompiler
// Type: BossStatueLever
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BossStatueLever : MonoBehaviour, IBossStatueToggle
{
  public Transform hitOrigin;
  public AudioSource audioPlayerPrefab;
  public AudioEvent switchSound;
  public GameObject strikeNailPrefab;
  private bool canToggle = true;
  public Animator leverAnimator;
  private BossStatue bossStatue;

  private void Enable() => this.gameObject.SetActive(true);

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.gameObject.activeInHierarchy || !this.canToggle || !(collision.tag == "Nail Attack"))
      return;
    this.bossStatue.SetDreamVersion(!this.bossStatue.UsingDreamVersion, true);
    this.canToggle = false;
    this.switchSound.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    GameManager.instance.FreezeMoment(1);
    GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
    if ((bool) (Object) this.strikeNailPrefab && (bool) (Object) this.hitOrigin)
      this.strikeNailPrefab.Spawn(this.hitOrigin.transform.position);
    if (!(bool) (Object) this.leverAnimator)
      return;
    this.leverAnimator.Play("Hit");
  }

  public void SetOwner(BossStatue statue)
  {
    this.bossStatue = statue;
    if (this.bossStatue.UsingDreamVersion)
      this.bossStatue.SetDreamVersion(true, true, false);
    this.bossStatue.OnStatueSwapFinished += (BossStatue.StatueSwapEndEvent) (() =>
    {
      this.canToggle = true;
      if (!(bool) (Object) this.leverAnimator)
        return;
      this.leverAnimator.Play("Shine");
    });
  }

  public void SetState(bool value)
  {
    this.canToggle = value;
    if (value)
      return;
    this.gameObject.SetActive(false);
  }
}
