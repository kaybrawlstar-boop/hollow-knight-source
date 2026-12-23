// Decompiled with JetBrains decompiler
// Type: MegaJellyZap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class MegaJellyZap : MonoBehaviour
{
  public MegaJellyZap.Type type;
  public ParticleSystem ptAttack;
  public ParticleSystem ptAntic;
  public AudioSource audioSourcePrefab;
  public AudioEvent zapBugPt1;
  public AudioEvent zapBugPt2;
  public tk2dSpriteAnimator anim;
  private MeshRenderer animMesh;
  private CircleCollider2D col;
  private ColorFader fade;
  private Coroutine routine;

  private void Awake()
  {
    this.col = this.GetComponent<CircleCollider2D>();
    this.fade = this.GetComponentInChildren<ColorFader>();
    if (!(bool) (Object) this.anim)
      return;
    this.animMesh = this.anim.GetComponent<MeshRenderer>();
  }

  private void OnEnable()
  {
    this.routine = this.StartCoroutine(this.type == MegaJellyZap.Type.Zap ? (IEnumerator) this.ZapSequence() : (IEnumerator) this.MultiZapSequence());
  }

  private void OnDisable()
  {
    if (this.routine == null)
      return;
    this.StopCoroutine(this.routine);
  }

  private IEnumerator ZapSequence()
  {
    this.col.enabled = false;
    this.ptAttack.Stop();
    this.ptAntic.Play();
    if ((bool) (Object) this.fade)
      this.fade.Fade(true);
    yield return (object) new WaitForSeconds(0.5f);
    this.zapBugPt1.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    this.col.enabled = true;
    this.ptAttack.Play();
    yield return (object) new WaitForSeconds(1f);
    this.zapBugPt2.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    if ((bool) (Object) this.fade)
      this.fade.Fade(false);
    this.ptAttack.Stop();
    this.ptAntic.Stop();
    this.col.enabled = false;
    yield return (object) new WaitForSeconds(1f);
    this.gameObject.Recycle();
  }

  private IEnumerator MultiZapSequence()
  {
    this.animMesh.enabled = false;
    this.col.enabled = false;
    this.ptAttack.Stop();
    this.transform.SetScaleX(Random.Range(0, 2) == 0 ? 1f : -1f);
    this.transform.SetRotation2D(Random.Range(0.0f, 360f));
    yield return (object) new WaitForSeconds(Random.Range(0.0f, 0.5f));
    this.anim.Play("Zap Antic");
    this.animMesh.enabled = true;
    yield return (object) new WaitForSeconds(0.8f);
    this.col.enabled = true;
    this.ptAttack.Play();
    this.anim.Play("Zap");
    yield return (object) new WaitForSeconds(1f);
    this.ptAttack.Stop();
    this.col.enabled = false;
    yield return (object) this.StartCoroutine((IEnumerator) this.anim.PlayAnimWait("Zap End"));
    this.animMesh.enabled = false;
    yield return (object) new WaitForSeconds(0.5f);
    this.gameObject.SetActive(false);
  }

  public enum Type
  {
    Zap,
    MultiZap,
  }
}
