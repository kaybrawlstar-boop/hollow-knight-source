// Decompiled with JetBrains decompiler
// Type: CorpseSpineBurst
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class CorpseSpineBurst : Corpse
{
  [Header("Spine Burst Variables")]
  public AudioEvent shakerExplode;
  public AudioEvent zombiePrep;
  public AudioEvent zombieShoot;
  [Space]
  public GameObject spineHit;
  public GameObject lines;

  protected override void LandEffects()
  {
    if (this.spellBurn)
    {
      this.transform.SetPositionZ(0.009f);
      this.StartCoroutine((IEnumerator) this.DoLandEffects(false));
    }
    else
      this.StartCoroutine((IEnumerator) this.DoLandEffects());
  }

  private IEnumerator DoLandEffects(bool burst = true)
  {
    this.body.isKinematic = true;
    this.body.velocity = (Vector2) Vector3.zero;
    if (burst)
    {
      yield return (object) new WaitForSeconds(1f);
      this.spriteAnimator.Play("Burst Antic");
      this.shakerExplode.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
      yield return (object) new WaitForSeconds(0.9f);
      this.spriteAnimator.Play("Burst");
      this.zombiePrep.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
      this.zombieShoot.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
      if ((bool) (Object) this.spineHit)
        this.spineHit.SetActive(true);
      if ((bool) (Object) this.lines)
        this.lines.SetActive(true);
      if ((double) Vector2.Distance((Vector2) HeroController.instance.transform.position, (Vector2) this.transform.position) <= 44.0)
      {
        GameCameras objectOfType = Object.FindObjectOfType<GameCameras>();
        if ((bool) (Object) objectOfType)
          objectOfType.cameraShakeFSM.SendEvent("EnemyKillShake");
      }
    }
    HealthManager component = this.GetComponent<HealthManager>();
    if ((bool) (Object) component)
      component.IsInvincible = false;
  }
}
