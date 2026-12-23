// Decompiled with JetBrains decompiler
// Type: TouchShake
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class TouchShake : MonoBehaviour
{
  [Header("If using SpriteRenderer")]
  public SpriteRenderer spriteRenderer;
  public BasicSpriteAnimator anim;
  [Header("If using tk2D")]
  public tk2dSpriteAnimator tk2dAnim;
  private Coroutine animateRoutine;
  [Header("General")]
  public ParticleSystem particles;
  public int emitParticles = 20;
  public AudioSource audioSourcePrefab;
  public RandomAudioClipTable audioTable;

  private void Start()
  {
    if (!(bool) (Object) this.anim)
      return;
    this.anim.enabled = false;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!(collision.tag == "HeroBox") && !(collision.tag == "Player"))
      return;
    if ((bool) (Object) this.anim)
    {
      if (!this.anim.gameObject.activeInHierarchy || !(bool) (Object) this.anim || this.animateRoutine != null)
        return;
      this.animateRoutine = this.StartCoroutine((IEnumerator) this.DoAnimation());
    }
    else
    {
      if (!(bool) (Object) this.tk2dAnim || !this.tk2dAnim.gameObject.activeInHierarchy || !(bool) (Object) this.tk2dAnim || this.animateRoutine != null)
        return;
      this.animateRoutine = this.StartCoroutine((IEnumerator) this.DoAnimation());
    }
  }

  private IEnumerator DoAnimation()
  {
    if ((bool) (Object) this.particles)
      this.particles.Emit(this.emitParticles);
    if ((bool) (Object) this.audioTable)
      this.audioTable.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    if ((bool) (Object) this.spriteRenderer && (bool) (Object) this.anim)
      yield return (object) this.StartCoroutine((IEnumerator) this.SpriteAnimation());
    else if ((bool) (Object) this.tk2dAnim)
      yield return (object) this.StartCoroutine((IEnumerator) this.tk2dAnimation());
    this.animateRoutine = (Coroutine) null;
  }

  private IEnumerator SpriteAnimation()
  {
    Sprite sprite = this.spriteRenderer.sprite;
    this.anim.enabled = true;
    yield return (object) null;
    yield return (object) new WaitForSeconds(this.anim.Length);
    this.anim.enabled = false;
    this.spriteRenderer.sprite = sprite;
  }

  private IEnumerator tk2dAnimation()
  {
    this.tk2dAnim.PlayFromFrame(0);
    yield return (object) new WaitForSeconds(this.tk2dAnim.CurrentClip.Duration);
  }
}
