// Decompiled with JetBrains decompiler
// Type: SoulOrb
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class SoulOrb : MonoBehaviour
{
  public RandomAudioClipTable soulOrbCollectSounds;
  public ParticleSystem getParticles;
  public bool awardSoul = true;
  public bool dontRecycle;
  private Transform target;
  private float speed;
  private float acceleration;
  private SpriteRenderer sprite;
  private TrailRenderer trail;
  private Rigidbody2D body;
  private AudioSource source;
  private Coroutine zoomRoutine;
  public float stretchFactor = 2f;
  public float stretchMinY = 1f;
  public float stretchMaxX = 2f;
  public float scaleModifier;
  public float scaleModifierMin = 1f;
  public float scaleModifierMax = 2f;

  private void Awake()
  {
    this.sprite = this.GetComponent<SpriteRenderer>();
    this.trail = this.GetComponent<TrailRenderer>();
    this.body = this.GetComponent<Rigidbody2D>();
    this.source = this.GetComponent<AudioSource>();
  }

  private void Start()
  {
    this.transform.SetPositionZ(UnityEngine.Random.Range(-1f / 1000f, -0.1f));
    this.target = HeroController.instance.transform;
  }

  private void OnDisable()
  {
    if ((bool) (UnityEngine.Object) this.sprite)
      this.sprite.enabled = false;
    if ((bool) (UnityEngine.Object) this.trail)
      this.trail.enabled = false;
    if ((bool) (UnityEngine.Object) this.body)
      this.body.isKinematic = true;
    GameManager.instance.UnloadingLevel -= new GameManager.UnloadLevel(this.SceneLoading);
  }

  private void OnEnable()
  {
    if ((bool) (UnityEngine.Object) this.sprite)
      this.sprite.enabled = true;
    if ((bool) (UnityEngine.Object) this.trail)
      this.trail.enabled = true;
    if ((bool) (UnityEngine.Object) this.body)
      this.body.isKinematic = false;
    if (this.zoomRoutine != null)
      this.StopCoroutine(this.zoomRoutine);
    this.zoomRoutine = (Coroutine) null;
    GameManager.instance.UnloadingLevel += new GameManager.UnloadLevel(this.SceneLoading);
    this.scaleModifier = UnityEngine.Random.Range(this.scaleModifierMin, this.scaleModifierMax);
  }

  private void Update()
  {
    if ((bool) (UnityEngine.Object) this.body && (double) this.body.velocity.magnitude < 2.5 && this.zoomRoutine == null)
      this.zoomRoutine = this.StartCoroutine((IEnumerator) this.Zoom());
    this.FaceAngle();
    this.ProjectileSquash();
  }

  private void SceneLoading()
  {
    if (this.zoomRoutine != null)
      this.StopCoroutine(this.zoomRoutine);
    this.zoomRoutine = this.StartCoroutine((IEnumerator) this.Zoom(false));
  }

  private IEnumerator Zoom(bool doZoom = true)
  {
    if (doZoom)
    {
      this.speed = 0.0f;
      while ((bool) (UnityEngine.Object) this.target)
      {
        this.speed += this.acceleration;
        this.speed = Mathf.Clamp(this.speed, 0.0f, 30f);
        this.acceleration += 0.07f;
        this.FireAtTarget();
        if ((double) Vector2.Distance((Vector2) this.target.position, (Vector2) this.transform.position) >= 0.800000011920929)
          yield return (object) null;
        else
          goto label_6;
      }
      Debug.LogError((object) "Soul orb could not get player target!");
    }
label_6:
    this.body.velocity = Vector2.zero;
    if ((bool) (UnityEngine.Object) this.soulOrbCollectSounds)
      this.soulOrbCollectSounds.PlayOneShot(this.source);
    if ((bool) (UnityEngine.Object) this.getParticles)
      this.getParticles.Play();
    if ((bool) (UnityEngine.Object) this.sprite)
      this.sprite.enabled = false;
    if (this.awardSoul)
      HeroController.instance.AddMPCharge(2);
    SpriteFlash component = HeroController.instance.gameObject.GetComponent<SpriteFlash>();
    if ((bool) (UnityEngine.Object) component)
      component.flashSoulGet();
    yield return (object) new WaitForSeconds(0.4f);
    if (this.dontRecycle)
      this.gameObject.SetActive(false);
    else
      this.gameObject.Recycle();
  }

  private void FireAtTarget()
  {
    float num = Mathf.Atan2(this.target.position.y - this.transform.position.y, this.target.position.x - this.transform.position.x) * 57.2957764f;
    Vector2 vector2;
    vector2.x = this.speed * Mathf.Cos(num * ((float) Math.PI / 180f));
    vector2.y = this.speed * Mathf.Sin(num * ((float) Math.PI / 180f));
    this.body.velocity = vector2;
  }

  private void FaceAngle()
  {
    Vector2 velocity = this.body.velocity;
    this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, Mathf.Atan2(velocity.y, velocity.x) * 57.2957764f);
  }

  private void ProjectileSquash()
  {
    float num1 = (float) (1.0 - (double) this.body.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    float num2 = (float) (1.0 + (double) this.body.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    if ((double) num2 > (double) this.stretchMaxX)
      num2 = this.stretchMaxX;
    if ((double) num1 < (double) this.stretchMinY)
      num1 = this.stretchMinY;
    float y = num1 * this.scaleModifier;
    this.transform.localScale = new Vector3(num2 * this.scaleModifier, y, this.transform.localScale.z);
  }
}
