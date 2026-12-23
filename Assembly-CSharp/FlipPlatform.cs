// Decompiled with JetBrains decompiler
// Type: FlipPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class FlipPlatform : MonoBehaviour
{
  public tk2dSpriteAnimator spriteAnimator;
  [Space]
  public AudioClip flipSound;
  public AudioClip flipBackSound;
  public AudioClip hitSound;
  [Space]
  public GameObject strikeEffect;
  public GameObject nailStrikePrefab;
  [Space]
  public ParticleSystem crystalParticles;
  public ParticleSystem crystalHitParticles;
  [Space]
  public GameObject topSpikes;
  public GameObject bottomSpikes;
  private Coroutine idleRoutine;
  private Coroutine flipRoutine;
  private bool hitCancel;
  private TriggerEnterEvent triggerEnter;
  private AudioSource audioSource;

  private void Awake() => this.audioSource = this.GetComponent<AudioSource>();

  private void Start()
  {
    this.idleRoutine = this.StartCoroutine((IEnumerator) this.Idle());
    if ((bool) (Object) this.topSpikes)
      this.triggerEnter = this.topSpikes.GetComponent<TriggerEnterEvent>();
    if (!(bool) (Object) this.triggerEnter)
      return;
    this.triggerEnter.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collider, sender) =>
    {
      if (!(collider.tag == "Nail Attack"))
        return;
      this.hitCancel = true;
    });
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (!(collision.gameObject.tag == "Player"))
      return;
    if (this.idleRoutine != null)
      this.StopCoroutine(this.idleRoutine);
    if (this.flipRoutine != null)
      return;
    this.flipRoutine = this.StartCoroutine((IEnumerator) this.Flip());
  }

  private void PlaySound(AudioClip clip)
  {
    if (!(bool) (Object) this.audioSource || !(bool) (Object) clip)
      return;
    this.audioSource.PlayOneShot(clip);
  }

  private IEnumerator Idle()
  {
    while (true)
    {
      this.spriteAnimator.Play("Idle Up");
      yield return (object) new WaitForSeconds(Random.Range(2f, 5f));
      tk2dSpriteAnimationClip clipByName = this.spriteAnimator.GetClipByName("Glimmer Up");
      this.spriteAnimator.Play(clipByName);
      yield return (object) new WaitForSeconds(clipByName.Duration);
    }
  }

  private IEnumerator Flip()
  {
    this.PlaySound(this.flipSound);
    this.spriteAnimator.Play("Shake Up");
    if ((bool) (Object) this.strikeEffect)
      this.strikeEffect.SetActive(true);
    this.StartCoroutine((IEnumerator) this.Jitter(0.5f));
    yield return (object) new WaitForSeconds(0.5f);
    if ((bool) (Object) this.crystalParticles)
      this.crystalParticles.Play();
    yield return (object) this.StartCoroutine((IEnumerator) this.spriteAnimator.PlayAnimWait("Flip Down 1"));
    if ((bool) (Object) this.crystalParticles)
      this.crystalParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    yield return (object) this.StartCoroutine((IEnumerator) this.spriteAnimator.PlayAnimWait("Flip Down 2"));
    if ((bool) (Object) this.topSpikes)
      this.topSpikes.SetActive(true);
    if ((bool) (Object) this.bottomSpikes)
      this.bottomSpikes.SetActive(false);
    this.spriteAnimator.Play("Idle Down");
    this.hitCancel = false;
    bool skipped = false;
    for (float elapsed = 0.0f; (double) elapsed < 4.0; elapsed += Time.deltaTime)
    {
      if (this.hitCancel)
      {
        skipped = true;
        if ((bool) (Object) this.nailStrikePrefab)
          this.nailStrikePrefab.Spawn(this.transform.position);
        if ((bool) (Object) this.crystalHitParticles)
          this.crystalHitParticles.Play();
        this.PlaySound(this.hitSound);
        GameCameras objectOfType = Object.FindObjectOfType<GameCameras>();
        if ((bool) (Object) objectOfType)
        {
          objectOfType.cameraShakeFSM.SendEvent("EnemyKillShake");
          break;
        }
        break;
      }
      yield return (object) null;
    }
    this.PlaySound(this.flipBackSound);
    yield return (object) this.StartCoroutine((IEnumerator) this.spriteAnimator.PlayAnimWait(skipped ? "Flip Up 1N" : "Flip Up 1"));
    yield return (object) this.StartCoroutine((IEnumerator) this.spriteAnimator.PlayAnimWait("Flip Up 2"));
    if ((bool) (Object) this.topSpikes)
      this.topSpikes.SetActive(false);
    if ((bool) (Object) this.bottomSpikes)
      this.bottomSpikes.SetActive(true);
    this.flipRoutine = (Coroutine) null;
    this.idleRoutine = this.StartCoroutine((IEnumerator) this.Idle());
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
