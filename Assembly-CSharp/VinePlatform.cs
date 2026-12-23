// Decompiled with JetBrains decompiler
// Type: VinePlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class VinePlatform : MonoBehaviour
{
  public GameObject platformSprite;
  public GameObject activatedSprite;
  public Collider2D collider;
  [Space]
  public AudioClip playerLandSound;
  public ParticleSystem playerLandParticles;
  public AnimationCurve playerLandAnimCurve = new AnimationCurve(new Keyframe[3]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(0.5f, 1f),
    new Keyframe(1f, 0.0f)
  });
  public float playerLandAnimLength = 0.5f;
  [HideInInspector]
  public Coroutine landRoutine;
  [HideInInspector]
  public bool respondOnLand = true;
  private Action landReturnAction;
  [Space]
  public TriggerEnterEvent landingDetector;
  public AudioClip landSound;
  public ParticleSystem[] landParticles;
  public GameObject slamEffect;
  [Space]
  public TriggerEnterEvent enemyDetector;
  [Space]
  public bool acidLander;
  public float acidTargetY;
  public AudioClip acidSplashSound;
  public GameObject acidSplashPrefab;
  private AudioSource audioSource;
  private Rigidbody2D body;
  private bool activated;

  private void Awake()
  {
    this.audioSource = this.GetComponent<AudioSource>();
    this.body = this.GetComponent<Rigidbody2D>();
  }

  private void Start()
  {
    PersistentBoolItem component1 = this.GetComponent<PersistentBoolItem>();
    if ((bool) (UnityEngine.Object) component1)
    {
      component1.OnGetSaveState += (PersistentBoolItem.BoolRefEvent) ((ref bool value) => value = this.activated);
      component1.OnSetSaveState += (PersistentBoolItem.BoolEvent) (value =>
      {
        this.activated = value;
        if (!this.activated)
          return;
        this.platformSprite.SetActive(false);
        this.activatedSprite.SetActive(true);
        if ((bool) (UnityEngine.Object) this.landingDetector)
          this.landingDetector.gameObject.SetActive(false);
        if (!(bool) (UnityEngine.Object) this.collider)
          return;
        this.collider.enabled = false;
      });
    }
    if ((bool) (UnityEngine.Object) this.landingDetector && !this.acidLander)
      this.landingDetector.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collider, sender) => this.Land());
    if (!(bool) (UnityEngine.Object) this.enemyDetector)
      return;
    this.enemyDetector.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collider, sender) =>
    {
      HealthManager component2 = collider.GetComponent<HealthManager>();
      if (!(bool) (UnityEngine.Object) component2)
        return;
      component2.Die(new float?(0.0f), AttackTypes.Splatter, false);
    });
    this.enemyDetector.gameObject.SetActive(false);
  }

  private void Update()
  {
    if (!this.acidLander || this.activated || (double) this.collider.bounds.min.y > (double) this.acidTargetY)
      return;
    this.Land();
  }

  private void Land()
  {
    this.PlaySound(this.landSound);
    if (!this.acidLander)
    {
      GameCameras objectOfType = UnityEngine.Object.FindObjectOfType<GameCameras>();
      if ((bool) (UnityEngine.Object) objectOfType)
        objectOfType.cameraShakeFSM.SendEvent("AverageShake");
      foreach (ParticleSystem landParticle in this.landParticles)
      {
        if (landParticle.gameObject.activeInHierarchy)
          landParticle.Play();
      }
      if ((bool) (UnityEngine.Object) this.slamEffect)
        this.slamEffect.SetActive(true);
    }
    else
    {
      this.PlaySound(this.acidSplashSound);
      if ((bool) (UnityEngine.Object) this.acidSplashPrefab)
        UnityEngine.Object.Instantiate<GameObject>(this.acidSplashPrefab, new Vector3(this.transform.position.x, this.collider.bounds.min.y, this.transform.position.z), Quaternion.identity);
      this.transform.SetPositionY(this.acidTargetY + (this.transform.position.y - this.collider.bounds.min.y));
    }
    if ((bool) (UnityEngine.Object) this.body)
    {
      this.body.isKinematic = true;
      this.body.velocity = Vector2.zero;
    }
    if ((bool) (UnityEngine.Object) this.enemyDetector)
      this.enemyDetector.gameObject.SetActive(false);
    this.activated = true;
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (this.respondOnLand && collision.gameObject.layer == 9 && (double) collision.collider.bounds.min.y >= (double) this.collider.bounds.max.y)
    {
      if (this.landRoutine != null)
        this.StopCoroutine(this.landRoutine);
      if (this.landReturnAction != null)
        this.landReturnAction();
      this.landRoutine = this.StartCoroutine((IEnumerator) this.PlayerLand());
    }
    else
    {
      if (this.body.isKinematic || collision.gameObject.layer == 8 || collision.gameObject.layer == 9)
        return;
      Physics2D.IgnoreCollision(collision.collider, collision.otherCollider);
    }
  }

  private void PlaySound(AudioClip clip)
  {
    if (!(bool) (UnityEngine.Object) this.audioSource || !(bool) (UnityEngine.Object) clip)
      return;
    this.audioSource.PlayOneShot(clip);
  }

  private IEnumerator PlayerLand()
  {
    this.PlaySound(this.playerLandSound);
    if ((bool) (UnityEngine.Object) this.playerLandParticles)
      this.playerLandParticles.Play();
    if ((bool) (UnityEngine.Object) this.platformSprite)
    {
      Vector3 initialPos = this.platformSprite.transform.position;
      this.landReturnAction = (Action) (() => this.platformSprite.transform.position = initialPos);
      for (float elapsed = 0.0f; (double) elapsed < (double) this.playerLandAnimLength; elapsed += Time.deltaTime)
      {
        Vector3 vector3 = initialPos;
        vector3.y += this.playerLandAnimCurve.Evaluate(elapsed / this.playerLandAnimLength);
        this.platformSprite.transform.position = vector3;
        yield return (object) null;
      }
    }
    if (this.landReturnAction != null)
      this.landReturnAction();
    this.landRoutine = (Coroutine) null;
  }

  private void OnDrawGizmosSelected()
  {
    if (!this.acidLander)
      return;
    Gizmos.DrawWireSphere(this.transform.position with
    {
      y = this.acidTargetY
    }, 0.5f);
  }
}
