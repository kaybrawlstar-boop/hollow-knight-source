// Decompiled with JetBrains decompiler
// Type: AcidCorpseSplash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class AcidCorpseSplash : MonoBehaviour
{
  public TriggerEnterEvent corpseDetector;
  [Space]
  public GameObject acidSplashPrefab;
  public GameObject acidSteamPrefab;
  public ParticleSystem sporeCloudPrefab;
  public ParticleSystem bubCloudPrefab;
  [Space]
  public AudioSource audioPlayerPefab;
  public AudioEvent splashSound;

  private void Start()
  {
    if (!(bool) (Object) this.corpseDetector)
      return;
    this.corpseDetector.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((col, sender) => this.StartCoroutine((IEnumerator) this.CorpseSplash(col.gameObject)));
  }

  private IEnumerator CorpseSplash(GameObject corpseObject)
  {
    Corpse component1 = corpseObject.GetComponent<Corpse>();
    if ((bool) (Object) component1)
    {
      component1.Acid();
      Rigidbody2D body = corpseObject.GetComponent<Rigidbody2D>();
      this.splashSound.SpawnAndPlayOneShot(this.audioPlayerPefab, corpseObject.transform.position);
      Vector3 position = corpseObject.transform.position;
      if ((bool) (Object) this.corpseDetector)
      {
        BoxCollider2D component2 = this.corpseDetector.GetComponent<BoxCollider2D>();
        if ((bool) (Object) component2)
          position.y = component2.bounds.max.y;
      }
      if ((bool) (Object) this.acidSplashPrefab)
        Object.Instantiate<GameObject>(this.acidSplashPrefab, position + new Vector3(0.0f, 0.0f, -0.1f), this.acidSplashPrefab.transform.rotation);
      if ((bool) (Object) this.acidSteamPrefab)
        Object.Instantiate<GameObject>(this.acidSteamPrefab, position, this.acidSteamPrefab.transform.rotation);
      ParticleSystem acidBubble = (ParticleSystem) null;
      if ((bool) (Object) this.bubCloudPrefab)
      {
        acidBubble = Object.Instantiate<ParticleSystem>(this.bubCloudPrefab, position, this.bubCloudPrefab.transform.rotation);
        if ((bool) (Object) acidBubble)
          acidBubble.Play();
      }
      ParticleSystem acidSpore = (ParticleSystem) null;
      if ((bool) (Object) this.sporeCloudPrefab)
      {
        acidSpore = Object.Instantiate<ParticleSystem>(this.sporeCloudPrefab, position, this.sporeCloudPrefab.transform.rotation);
        if ((bool) (Object) acidSpore)
          acidSpore.Play();
      }
      float elapsed;
      for (elapsed = 0.0f; (double) elapsed <= 0.5; elapsed += Time.fixedDeltaTime)
      {
        if ((bool) (Object) body)
          body.velocity *= 0.1f;
        yield return (object) new WaitForFixedUpdate();
      }
      if ((bool) (Object) body)
        body.isKinematic = true;
      if ((bool) (Object) corpseObject)
      {
        tk2dSprite rend = corpseObject.GetComponent<tk2dSprite>();
        if ((bool) (Object) rend)
        {
          elapsed = 0.0f;
          for (float fadeTime = 1f; (double) elapsed <= (double) fadeTime; elapsed += Time.deltaTime)
          {
            rend.color = Color.Lerp(Color.white, Color.clear, elapsed / fadeTime);
            yield return (object) null;
          }
        }
        rend = (tk2dSprite) null;
      }
      if ((bool) (Object) acidBubble)
        acidBubble.Stop();
      if ((bool) (Object) acidSpore)
        acidSpore.Stop();
      body = (Rigidbody2D) null;
      acidBubble = (ParticleSystem) null;
      acidSpore = (ParticleSystem) null;
    }
  }
}
