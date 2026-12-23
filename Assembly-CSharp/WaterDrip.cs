// Decompiled with JetBrains decompiler
// Type: WaterDrip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Collider2D))]
[RequireComponent(typeof (Rigidbody2D))]
[RequireComponent(typeof (tk2dSpriteAnimator))]
[RequireComponent(typeof (AudioSource))]
public class WaterDrip : MonoBehaviour
{
  public float idleTimeMin = 2f;
  public float idleTimeMax = 8f;
  public float fallVelocity = -7f;
  public RandomAudioClipTable impactAudioClipTable;
  public float impactTranslation = -0.5f;
  private bool impacted;
  private Vector2 startPos;
  private Collider2D col;
  private Rigidbody2D body;
  private tk2dSpriteAnimator anim;
  private AudioSource source;

  private void Awake()
  {
    this.col = this.GetComponent<Collider2D>();
    this.body = this.GetComponent<Rigidbody2D>();
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
    this.source = this.GetComponent<AudioSource>();
  }

  private void Start()
  {
    this.startPos = (Vector2) this.transform.position;
    this.StartCoroutine((IEnumerator) this.Drip());
  }

  private IEnumerator Drip()
  {
    while (true)
    {
      this.anim.Play("Idle");
      this.body.gravityScale = 0.0f;
      this.body.velocity = Vector2.zero;
      this.col.enabled = false;
      yield return (object) new WaitForSeconds(Random.Range(this.idleTimeMin, this.idleTimeMax));
      this.col.enabled = true;
      yield return (object) this.StartCoroutine((IEnumerator) this.anim.PlayAnimWait(nameof (Drip)));
      this.anim.Play("Fall");
      this.body.gravityScale = 1f;
      this.body.velocity = new Vector2(0.0f, this.fallVelocity);
      this.impacted = false;
      while (!this.impacted)
        yield return (object) null;
      this.body.gravityScale = 0.0f;
      this.body.velocity = Vector2.zero;
      this.col.enabled = false;
      this.impactAudioClipTable.PlayOneShot(this.source);
      this.transform.position += new Vector3(0.0f, this.impactTranslation, 0.0f);
      yield return (object) this.StartCoroutine((IEnumerator) this.anim.PlayAnimWait("Impact"));
      this.transform.position = (Vector3) this.startPos;
    }
  }

  private void OnCollisionEnter2D(Collision2D collision) => this.impacted = true;
}
