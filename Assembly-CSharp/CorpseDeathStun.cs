// Decompiled with JetBrains decompiler
// Type: CorpseDeathStun
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class CorpseDeathStun : Corpse
{
  protected override void Start() => this.StartCoroutine((IEnumerator) this.DeathStun());

  private IEnumerator DeathStun()
  {
    SpriteFlash spriteFlash = this.GetComponent<SpriteFlash>();
    if ((bool) (Object) spriteFlash)
      spriteFlash.flashInfectedLoop();
    Vector2 velocity = this.body.velocity;
    this.body.isKinematic = true;
    this.body.velocity = Vector2.zero;
    yield return (object) this.StartCoroutine((IEnumerator) this.Jitter(0.75f));
    if ((bool) (Object) spriteFlash)
      spriteFlash.CancelFlash();
    Object.Instantiate<GameObject>(this.deathWaveInfectedPrefab, this.transform.position, Quaternion.identity).transform.localScale = new Vector3(2f, 2f, 2f);
    this.body.isKinematic = false;
    this.body.velocity = velocity;
    base.Start();
  }

  private IEnumerator Jitter(float duration)
  {
    Transform sprite = this.spriteAnimator.transform;
    Vector3 initialPos = sprite.position;
    for (float elapsed = 0.0f; (double) elapsed < (double) duration; elapsed += Time.deltaTime)
    {
      sprite.position = initialPos + new Vector3(Random.Range(-0.15f, 0.15f), 0.0f, 0.0f);
      yield return (object) null;
    }
    sprite.position = initialPos;
  }
}
