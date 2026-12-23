// Decompiled with JetBrains decompiler
// Type: Corpse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class Corpse : MonoBehaviour
{
  protected MeshRenderer meshRenderer;
  protected tk2dSprite sprite;
  protected tk2dSpriteAnimator spriteAnimator;
  protected SpriteFlash spriteFlash;
  protected Rigidbody2D body;
  protected Collider2D bodyCollider;
  [SerializeField]
  protected ParticleSystem corpseFlame;
  [SerializeField]
  protected ParticleSystem corpseSteam;
  [SerializeField]
  protected GameObject landEffects;
  [SerializeField]
  protected AudioSource audioPlayerPrefab;
  [SerializeField]
  protected GameObject deathWaveInfectedPrefab;
  [SerializeField]
  protected GameObject spatterOrangePrefab;
  [SerializeField]
  protected RandomAudioClipTable splatAudioClipTable;
  [SerializeField]
  private int smashBounces;
  [SerializeField]
  private bool breaker;
  [SerializeField]
  private bool bigBreaker;
  [SerializeField]
  private bool chunker;
  [SerializeField]
  private bool deathStun;
  [SerializeField]
  private bool fungusExplode;
  [SerializeField]
  private bool goopExplode;
  [SerializeField]
  private bool hatcher;
  [SerializeField]
  private bool instantChunker;
  [SerializeField]
  private bool massless;
  [SerializeField]
  private bool resetRotation;
  [SerializeField]
  private AudioEvent startAudio;
  [SerializeField]
  private bool spineBurst;
  [SerializeField]
  private bool zomHive;
  private bool noSteam;
  protected bool spellBurn;
  protected bool hitAcid;
  private Corpse.States state;
  private bool bouncedThisFrame;
  private int bounceCount;
  private float landEffectsDelayRemaining;

  private void Awake()
  {
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.sprite = this.GetComponent<tk2dSprite>();
    this.spriteAnimator = this.GetComponent<tk2dSpriteAnimator>();
    this.spriteFlash = this.GetComponent<SpriteFlash>();
    this.body = this.GetComponent<Rigidbody2D>();
    this.bodyCollider = this.GetComponent<Collider2D>();
  }

  public void Setup(bool noSteam, bool spellBurn)
  {
    this.noSteam = noSteam;
    this.spellBurn = spellBurn;
  }

  protected virtual void Start()
  {
    this.startAudio.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    if (this.resetRotation)
      this.transform.SetRotation2D(0.0f);
    if (this.noSteam && (Object) this.corpseSteam != (Object) null)
      this.corpseSteam.gameObject.SetActive(false);
    if (this.spellBurn)
    {
      if ((Object) this.sprite != (Object) null)
        this.sprite.color = new Color(0.196078435f, 0.196078435f, 0.196078435f, 1f);
      if ((Object) this.corpseFlame != (Object) null)
        this.corpseFlame.Play();
    }
    if (this.massless)
    {
      this.state = Corpse.States.DeathAnimation;
    }
    else
    {
      this.state = Corpse.States.InAir;
      if ((Object) this.spriteAnimator != (Object) null)
      {
        tk2dSpriteAnimationClip clipByName = this.spriteAnimator.GetClipByName("Death Air");
        if (clipByName != null)
          this.spriteAnimator.Play(clipByName);
      }
    }
    if (this.instantChunker && !this.breaker)
      this.Land();
    if (GameManager.instance.GetCurrentMapZone() == "COLOSSEUM")
      this.StartCoroutine((IEnumerator) this.DropThroughFloor());
    this.StartCoroutine((IEnumerator) this.DisableFlame());
  }

  protected void Update()
  {
    if (this.state == Corpse.States.DeathAnimation)
    {
      if (!((Object) this.spriteAnimator == (Object) null) && this.spriteAnimator.Playing)
        return;
      this.Complete(true, true);
    }
    else if (this.state == Corpse.States.InAir)
    {
      this.bouncedThisFrame = false;
      if ((double) this.transform.position.y >= -10.0)
        return;
      this.Complete(true, true);
    }
    else
    {
      if (this.state != Corpse.States.PendingLandEffects)
        return;
      this.landEffectsDelayRemaining -= Time.deltaTime;
      if ((double) this.landEffectsDelayRemaining > 0.0)
        return;
      this.Complete(false, false);
    }
  }

  private void Complete(bool detachChildren, bool destroyMe)
  {
    this.state = Corpse.States.Complete;
    this.enabled = false;
    if ((Object) this.corpseSteam != (Object) null)
      this.corpseSteam.Stop();
    if ((Object) this.corpseFlame != (Object) null)
      this.corpseFlame.Stop();
    if (detachChildren)
      this.transform.DetachChildren();
    if (!destroyMe)
      return;
    Object.Destroy((Object) this.gameObject);
  }

  protected void OnCollisionEnter2D(Collision2D collision) => this.OnCollision(collision);

  protected void OnCollisionStay2D(Collision2D collision) => this.OnCollision(collision);

  private void OnCollision(Collision2D collision)
  {
    if (this.state != Corpse.States.InAir || !new Sweep(this.bodyCollider, 3, 3).Check((Vector2) this.transform.position, 0.08f, 256 /*0x0100*/, out float _))
      return;
    this.Land();
  }

  private void Land()
  {
    if (this.breaker)
    {
      if (this.bouncedThisFrame)
        return;
      ++this.bounceCount;
      this.bouncedThisFrame = true;
      if (this.bounceCount < this.smashBounces)
        return;
      this.Smash();
    }
    else
    {
      if ((Object) this.spriteAnimator != (Object) null && !this.hitAcid)
      {
        tk2dSpriteAnimationClip clipByName = this.spriteAnimator.GetClipByName("Death Land");
        if (clipByName != null)
          this.spriteAnimator.Play(clipByName);
      }
      this.landEffectsDelayRemaining = 1f;
      if ((Object) this.landEffects != (Object) null)
        this.landEffects.SetActive(true);
      this.state = Corpse.States.PendingLandEffects;
      if (this.hitAcid)
        return;
      this.LandEffects();
    }
  }

  protected virtual void LandEffects()
  {
  }

  protected virtual void Smash()
  {
    if (!this.hitAcid)
      GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position, (short) 6, (short) 8, 10f, 20f, 75f, 105f);
    this.splatAudioClipTable.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    if ((Object) this.corpseFlame != (Object) null)
      this.corpseFlame.Stop();
    if ((Object) this.corpseSteam != (Object) null)
      this.corpseSteam.Stop();
    if ((Object) this.spriteAnimator != (Object) null)
      this.spriteAnimator.Play("Death Land");
    this.body.velocity = Vector2.zero;
    this.state = Corpse.States.DeathAnimation;
    if (!this.bigBreaker)
      return;
    if (!this.hitAcid)
      GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position, (short) 30, (short) 30, 20f, 30f, 80f, 100f);
    GameCameras instance = GameCameras.instance;
    if (!(bool) (Object) instance)
      return;
    instance.cameraShakeFSM.SendEvent("EnemyKillShake");
  }

  public void Acid()
  {
    this.hitAcid = true;
    if ((bool) (Object) this.corpseFlame)
      this.corpseFlame.Stop();
    if ((bool) (Object) this.corpseSteam)
      this.corpseSteam.Stop();
    this.Land();
  }

  private IEnumerator DropThroughFloor()
  {
    yield return (object) new WaitForSeconds(Random.Range(3f, 6f));
    foreach (Behaviour componentsInChild in this.GetComponentsInChildren<Collider2D>())
      componentsInChild.enabled = false;
    if ((bool) (Object) this.body)
      this.body.isKinematic = false;
    yield return (object) new WaitForSeconds(1f);
    this.gameObject.SetActive(false);
  }

  private IEnumerator DisableFlame()
  {
    yield return (object) new WaitForSeconds(5f);
    if ((bool) (Object) this.corpseFlame)
      this.corpseFlame.Stop();
  }

  private enum States
  {
    NotStarted,
    InAir,
    DeathAnimation,
    Complete,
    PendingLandEffects,
  }
}
