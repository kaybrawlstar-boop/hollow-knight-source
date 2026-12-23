// Decompiled with JetBrains decompiler
// Type: PaintBullet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Rigidbody2D))]
public class PaintBullet : MonoBehaviour
{
  public float scaleMin = 1.15f;
  public float scaleMax = 1.45f;
  private float scale;
  [Space]
  public float stretchFactor = 1.2f;
  public float stretchMinX = 0.75f;
  public float stretchMaxY = 1.75f;
  [Space]
  public AudioSource audioSourcePrefab;
  public List<AudioClip> splatClips;
  [Space]
  public ParticleSystem impactParticle;
  public ParticleSystem trailParticle;
  public GameObject splatEffect;
  public tk2dSprite splatEffectSprite;
  [Space]
  public Color colourBlue;
  public Color colourRed;
  public Color colourPink;
  private bool active;
  public int colour;
  [Space]
  private List<SpriteRenderer> splatList;
  private int chance;
  private bool painting;
  private Rigidbody2D body;
  private Collider2D col;
  private SpriteRenderer sprite;

  private void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.col = this.GetComponent<Collider2D>();
    this.sprite = this.GetComponent<SpriteRenderer>();
  }

  private void OnEnable()
  {
    this.active = true;
    this.scale = Random.Range(this.scaleMin, this.scaleMax);
    this.sprite.enabled = true;
    this.col.enabled = true;
    this.trailParticle.Play();
    this.body.isKinematic = false;
    this.body.velocity = Vector2.zero;
    this.body.angularVelocity = 0.0f;
    this.splatList = new List<SpriteRenderer>();
    if (this.colour == 0)
      this.SetBlue();
    else if (this.colour == 1)
    {
      this.SetRed();
    }
    else
    {
      if (this.colour != 2)
        return;
      this.SetPink();
    }
  }

  private void Update()
  {
    if (!this.active)
      return;
    this.transform.SetRotation2D(Mathf.Atan2(this.body.velocity.y, this.body.velocity.x) * 57.2957764f);
    float num1 = (float) (1.0 - (double) this.body.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    float num2 = (float) (1.0 + (double) this.body.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    if ((double) num2 < (double) this.stretchMinX)
      num2 = this.stretchMinX;
    if ((double) num1 > (double) this.stretchMaxY)
      num1 = this.stretchMaxY;
    float y = num1 * this.scale;
    this.transform.localScale = new Vector3(num2 * this.scale, y, this.transform.localScale.z);
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.active && collision.tag == "HeroBox")
    {
      this.active = false;
      this.StartCoroutine((IEnumerator) this.Collision(Vector2.zero, false));
    }
    if (!this.active || !(collision.tag == "Extra Tag"))
      return;
    this.splatList.Add(collision.gameObject.GetComponent<SpriteRenderer>());
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (!this.active || !(collision.tag == "Extra Tag"))
      return;
    this.splatList.Remove(collision.gameObject.GetComponent<SpriteRenderer>());
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (!this.active)
      return;
    this.active = false;
    this.StartCoroutine((IEnumerator) this.Collision(collision.GetSafeContact().Normal, true));
  }

  public void OrbitShieldHit(Transform shield)
  {
    if (!this.active)
      return;
    this.active = false;
    Vector2 normal = (Vector2) (this.transform.position - shield.position);
    normal.Normalize();
    this.StartCoroutine((IEnumerator) this.Collision(normal, true));
  }

  private IEnumerator Collision(Vector2 normal, bool doRotation)
  {
    this.transform.localScale = new Vector3(this.scale, this.scale, this.transform.localScale.z);
    this.body.isKinematic = true;
    this.body.velocity = Vector2.zero;
    this.body.angularVelocity = 0.0f;
    this.sprite.enabled = false;
    this.impactParticle.Play();
    this.trailParticle.Stop();
    this.splatEffect.SetActive(true);
    if (!doRotation || (double) normal.y >= 0.75 && (double) Mathf.Abs(normal.x) < 0.5)
      this.transform.SetRotation2D(0.0f);
    else if ((double) normal.y <= 0.75 && (double) Mathf.Abs(normal.x) < 0.5)
      this.transform.SetRotation2D(180f);
    else if ((double) normal.x >= 0.75 && (double) Mathf.Abs(normal.y) < 0.5)
      this.transform.SetRotation2D(270f);
    else if ((double) normal.x <= 0.75 && (double) Mathf.Abs(normal.y) < 0.5)
      this.transform.SetRotation2D(90f);
    AudioClip splatClip = this.splatClips[Random.Range(0, this.splatClips.Count - 1)];
    double num = (double) Random.Range(0.9f, 1.1f);
    this.audioSourcePrefab.PlayOneShot(splatClip);
    this.chance = 100;
    this.painting = true;
    foreach (SpriteRenderer splat in this.splatList)
    {
      if (this.painting)
      {
        if (Random.Range(1, 100) <= this.chance)
        {
          splat.color = this.sprite.color;
          this.chance /= 2;
        }
        else
          this.painting = false;
      }
    }
    yield return (object) null;
    this.col.enabled = false;
    yield return (object) new WaitForSeconds(1f);
    this.gameObject.Recycle();
  }

  public void SetColourBlue()
  {
    this.colour = 0;
    this.SetBlue();
  }

  public void SetColourRed()
  {
    this.colour = 1;
    this.SetRed();
  }

  public void SetBlue()
  {
    this.sprite.color = this.colourBlue;
    this.splatEffectSprite.color = this.colourBlue;
    this.impactParticle.startColor = this.colourBlue;
    this.trailParticle.startColor = this.colourBlue;
  }

  public void SetRed()
  {
    this.sprite.color = this.colourRed;
    this.splatEffectSprite.color = this.colourRed;
    this.impactParticle.startColor = this.colourRed;
    this.trailParticle.startColor = this.colourRed;
  }

  public void SetPink()
  {
    this.sprite.color = this.colourPink;
    this.splatEffectSprite.color = this.colourPink;
    this.impactParticle.startColor = this.colourPink;
    this.trailParticle.startColor = this.colourPink;
  }
}
