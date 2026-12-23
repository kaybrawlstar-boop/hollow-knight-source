// Decompiled with JetBrains decompiler
// Type: SpellGetOrb
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class SpellGetOrb : MonoBehaviour
{
  public SpriteRenderer spriteRenderer;
  public Rigidbody2D rb2d;
  public GameObject trailObject;
  public TrailRenderer trailRenderer;
  public GameObject orbGetObject;
  public ParticleSystem ptIdle;
  public ParticleSystem ptZoom;
  public bool trackToHero;
  private float accel = 0.5f;
  private float accelMultiplier = 12f;
  private float stretchFactor = 2f;
  private float stretchMinX = 0.5f;
  private float stretchMaxY = 2f;
  private float scaleModifier;
  private float timer;
  private float idleTime;
  private float lerpTimer;
  private Vector3 startPosition;
  private Vector3 zoomPosition;
  private GameObject hero;
  private int state;

  private void Start()
  {
    this.transform.position = new Vector3(this.transform.position.x + UnityEngine.Random.Range(-0.1f, 0.1f), this.transform.position.y + UnityEngine.Random.Range(-0.2f, 0.2f), UnityEngine.Random.Range(-6f, 6f));
    this.idleTime = UnityEngine.Random.Range(2.5f, 4.5f);
    float num = UnityEngine.Random.Range(0.3f, 0.7f);
    this.transform.localScale = new Vector3(num, num);
  }

  private void OnEnable()
  {
    if (this.trackToHero)
    {
      this.hero = GameManager.instance.hero_ctrl.gameObject;
      if ((UnityEngine.Object) this.hero == (UnityEngine.Object) null)
        this.hero = GameObject.FindWithTag("Player");
    }
    this.startPosition = this.transform.position;
    double num1 = (double) UnityEngine.Random.Range(3f, 20f);
    float num2 = UnityEngine.Random.Range(0.0f, 360f);
    this.rb2d.velocity = new Vector2((float) (num1 * (double) Mathf.Cos(num2 * ((float) Math.PI / 180f)) * 1.25), (float) num1 * Mathf.Sin(num2 * ((float) Math.PI / 180f)));
  }

  private void Update()
  {
    if (this.state == 0)
    {
      if ((double) this.timer >= (double) this.idleTime)
      {
        this.rb2d.velocity = (Vector2) new Vector3(0.0f, 0.0f, 0.0f);
        this.trailObject.SetActive(true);
        this.zoomPosition = this.transform.position;
        this.state = 1;
        this.ptIdle.Stop();
        this.ptZoom.Play();
        if (!((UnityEngine.Object) this.hero != (UnityEngine.Object) null) || !this.trackToHero)
          return;
        this.startPosition = new Vector3(this.hero.transform.position.x, this.hero.transform.position.y - 0.5f, this.hero.transform.position.z);
      }
      else
        this.timer += Time.deltaTime;
    }
    else
    {
      if (this.state != 1)
        return;
      this.trailRenderer.startWidth = this.transform.localScale.x;
      this.transform.position = Vector3.Lerp(this.zoomPosition, this.startPosition, this.lerpTimer);
      this.lerpTimer += Time.deltaTime * this.accel;
      this.accel += Time.deltaTime * this.accelMultiplier;
      if ((double) this.lerpTimer < 1.0)
        return;
      this.Collect();
    }
  }

  private void FaceAngle()
  {
    Vector2 velocity = this.rb2d.velocity;
    this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, Mathf.Atan2(velocity.y, velocity.x) * 57.2957764f);
  }

  private void ProjectileSquash()
  {
    float num1 = (float) (1.0 - (double) this.rb2d.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    float num2 = (float) (1.0 + (double) this.rb2d.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    if ((double) num2 < (double) this.stretchMinX)
      num2 = this.stretchMinX;
    if ((double) num1 > (double) this.stretchMaxY)
      num1 = this.stretchMaxY;
    float y = num1 * this.scaleModifier;
    this.transform.localScale = new Vector3(num2 * this.scaleModifier, y, this.transform.localScale.z);
  }

  private void Collect()
  {
    this.state = 2;
    this.rb2d.velocity = (Vector2) new Vector3(0.0f, 0.0f, 0.0f);
    this.spriteRenderer.enabled = false;
    this.trailObject.SetActive(false);
    this.orbGetObject.SetActive(true);
    this.ptZoom.Stop();
  }
}
