// Decompiled with JetBrains decompiler
// Type: CorpseGoopExplode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class CorpseGoopExplode : Corpse
{
  [Header("Goop Explode Variables")]
  public GameObject gasExplosion;
  public AudioEvent gushSound;

  protected override void Start()
  {
    this.spellBurn = false;
    base.Start();
  }

  protected override void LandEffects() => this.StartCoroutine((IEnumerator) this.DoLandEffects());

  private IEnumerator DoLandEffects()
  {
    this.body.isKinematic = true;
    this.body.velocity = (Vector2) Vector3.zero;
    yield return (object) new WaitForSeconds(1f);
    if ((bool) (Object) this.corpseFlame)
      this.corpseFlame.Stop();
    if ((bool) (Object) this.corpseSteam)
      this.corpseSteam.Play();
    this.body.velocity = Vector2.zero;
    this.gushSound.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    yield return (object) this.StartCoroutine((IEnumerator) this.Jitter(0.7f));
    if ((bool) (Object) this.corpseSteam)
      this.corpseSteam.Stop();
    GameCameras objectOfType = Object.FindObjectOfType<GameCameras>();
    if ((bool) (Object) objectOfType)
      objectOfType.cameraShakeFSM.SendEvent("EnemyKillShake");
    if ((bool) (Object) this.gasExplosion)
      Object.Instantiate<GameObject>(this.gasExplosion, this.transform.position, Quaternion.identity);
    this.meshRenderer.enabled = false;
  }

  private IEnumerator Jitter(float duration)
  {
    Transform sprite = this.spriteAnimator.transform;
    Vector3 initialPos = sprite.position;
    for (float elapsed = 0.0f; (double) elapsed < (double) duration; elapsed += Time.deltaTime)
    {
      sprite.position = initialPos + new Vector3(Random.Range(-0.1f, 0.1f), 0.0f, 0.0f);
      yield return (object) null;
    }
    sprite.position = initialPos;
  }
}
