// Decompiled with JetBrains decompiler
// Type: GrimmballControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class GrimmballControl : MonoBehaviour
{
  public ParticleSystem ptFlame;
  public ParticleSystem ptSmoke;
  public float maxLifeTime = 10f;
  private Collider2D col;
  private Rigidbody2D body;
  private Coroutine fireRoutine;
  private Coroutine shrinkRoutine;
  private float force;
  private float tweenY;
  private bool hit;
  private bool addForce;

  public float Force
  {
    get => this.force;
    set => this.force = value;
  }

  public float TweenY
  {
    get => this.tweenY;
    set => this.tweenY = value;
  }

  private void Awake()
  {
    this.col = this.GetComponent<Collider2D>();
    this.body = this.GetComponent<Rigidbody2D>();
  }

  private void OnEnable()
  {
    this.force = 0.0f;
    this.tweenY = 0.0f;
    this.col.enabled = true;
    this.hit = false;
    this.ptFlame.Play();
    this.ptSmoke.Play();
    this.transform.localScale = Vector3.one;
  }

  private void OnDisable()
  {
    iTween.Stop(this.gameObject);
    if (this.fireRoutine == null)
      return;
    this.StopCoroutine(this.fireRoutine);
    this.fireRoutine = (Coroutine) null;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.layer != 8 || this.shrinkRoutine != null || this.hit)
      return;
    this.DoHit();
  }

  public void DoHit()
  {
    this.hit = true;
    if (this.fireRoutine != null)
    {
      this.StopCoroutine(this.fireRoutine);
      this.fireRoutine = (Coroutine) null;
    }
    this.shrinkRoutine = this.StartCoroutine((IEnumerator) this.Shrink());
  }

  public void Fire()
  {
    if (this.fireRoutine != null)
      return;
    this.fireRoutine = this.StartCoroutine((IEnumerator) this.DoFire());
  }

  private IEnumerator DoFire()
  {
    iTween.MoveBy(this.gameObject, iTween.Hash((object) "amount", (object) new Vector3(0.0f, this.tweenY + Random.Range(-0.2f, 0.2f), 0.0f), (object) "time", (object) 0.7f, (object) "easetype", (object) iTween.EaseType.easeOutSine, (object) "space", (object) Space.World));
    for (float elapsed = 0.0f; (double) elapsed < (double) this.maxLifeTime; elapsed += Time.fixedDeltaTime)
    {
      this.body.AddForce(new Vector2(this.force, 0.0f), ForceMode2D.Force);
      yield return (object) new WaitForFixedUpdate();
    }
    this.DoHit();
  }

  private IEnumerator Shrink()
  {
    this.ptFlame.Stop();
    this.ptSmoke.Stop();
    this.col.enabled = false;
    float time = 0.5f;
    iTween.ScaleTo(this.gameObject, iTween.Hash((object) "scale", (object) Vector3.zero, (object) "time", (object) time, (object) "easetype", (object) iTween.EaseType.linear));
    for (float elapsed = 0.0f; (double) elapsed < (double) time; elapsed += Time.deltaTime)
    {
      this.body.velocity *= 0.85f;
      yield return (object) null;
    }
    this.shrinkRoutine = (Coroutine) null;
    this.gameObject.Recycle();
  }
}
