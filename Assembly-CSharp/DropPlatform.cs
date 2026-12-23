// Decompiled with JetBrains decompiler
// Type: DropPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class DropPlatform : MonoBehaviour
{
  public tk2dSpriteAnimator spriteAnimator;
  [Space]
  public string idleAnim = "Idle Small";
  public string dropAnim = "Drop Small";
  public string raiseAnim = "Raise Small";
  [Space]
  public AudioClip landSound;
  public AudioClip dropSound;
  public AudioClip flipUpSound;
  [Space]
  public GameObject strikeEffect;
  [Space]
  public Collider2D collider;
  private Coroutine flipRoutine;
  private AudioSource audioSource;

  private void Awake() => this.audioSource = this.GetComponent<AudioSource>();

  private void Start() => this.Idle();

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (this.flipRoutine != null || collision.gameObject.layer != 9 || (double) collision.collider.bounds.min.y <= (double) this.collider.bounds.max.y)
      return;
    this.flipRoutine = this.StartCoroutine((IEnumerator) this.Flip());
  }

  private void PlaySound(AudioClip clip)
  {
    if (!(bool) (Object) this.audioSource || !(bool) (Object) clip)
      return;
    this.audioSource.PlayOneShot(clip);
  }

  private void Idle()
  {
    this.transform.SetPositionZ(3f / 1000f);
    this.spriteAnimator.Play(this.idleAnim);
    if (!(bool) (Object) this.collider)
      return;
    this.collider.enabled = true;
  }

  private IEnumerator Flip()
  {
    this.PlaySound(this.landSound);
    if ((bool) (Object) this.strikeEffect)
      this.strikeEffect.SetActive(true);
    yield return (object) new WaitForSeconds(0.7f);
    if ((bool) (Object) this.collider)
      this.collider.enabled = false;
    this.PlaySound(this.dropSound);
    yield return (object) this.StartCoroutine((IEnumerator) this.spriteAnimator.PlayAnimWait(this.dropAnim));
    this.transform.SetPositionZ(0.007f);
    yield return (object) new WaitForSeconds(1.5f);
    this.PlaySound(this.flipUpSound);
    yield return (object) this.StartCoroutine((IEnumerator) this.spriteAnimator.PlayAnimWait(this.raiseAnim));
    this.flipRoutine = (Coroutine) null;
    this.Idle();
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
