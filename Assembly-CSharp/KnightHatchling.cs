// Decompiled with JetBrains decompiler
// Type: KnightHatchling
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class KnightHatchling : MonoBehaviour
{
  public TriggerEnterEvent enemyRange;
  public TriggerEnterEvent groundRange;
  public Collider2D terrainCollider;
  private List<Collider2D> groundColliders = new List<Collider2D>();
  private GameObject target;
  public KnightHatchling.TypeDetails normalDetails = new KnightHatchling.TypeDetails()
  {
    damage = 9,
    dung = false,
    attackAnim = "Attack",
    flyAnim = "Fly",
    hatchAnim = "Hatch",
    teleEndAnim = "Tele End",
    teleStartAnim = "Tele Start",
    turnAttackAnim = "TurnToAttack",
    turnFlyAnim = "TurnToFly",
    restStartAnim = "Rest Start",
    restEndAnim = "Rest End",
    spatterColor = Color.black
  };
  public KnightHatchling.TypeDetails dungDetails = new KnightHatchling.TypeDetails()
  {
    damage = 4,
    dung = true,
    attackAnim = "D Attack",
    flyAnim = "D Fly",
    hatchAnim = "D Hatch",
    teleEndAnim = "D Tele End",
    teleStartAnim = "D Tele Start",
    turnAttackAnim = "D TurnToAttack",
    turnFlyAnim = "D TurnToFly",
    restStartAnim = "D Rest Start",
    restEndAnim = "D Rest End",
    spatterColor = new Color(0.749f, 0.522f, 0.353f)
  };
  private KnightHatchling.TypeDetails details;
  public ParticleSystem dungPt;
  public AudioClip[] loopClips;
  public AudioClip attackChargeClip;
  public AudioSource audioSourcePrefab;
  public AudioEvent explodeSound = new AudioEvent()
  {
    PitchMin = 0.85f,
    PitchMax = 1.15f,
    Volume = 1f
  };
  public AudioEvent dungExplodeSound = new AudioEvent()
  {
    PitchMin = 0.9f,
    PitchMax = 1.1f,
    Volume = 1f
  };
  public AudioEventRandom dungSleepPlopSound = new AudioEventRandom()
  {
    PitchMin = 0.9f,
    PitchMax = 1.1f,
    Volume = 1f
  };
  public GameObject dungExplosionPrefab;
  private KnightHatchling.State currentState;
  private float targetRadius;
  private Vector3 offset;
  private float awayTimer;
  private float attackFinishTime;
  private float benchRestWaitTime;
  private bool quickSpawn;
  private bool dreamSpawn;
  private float startZ;
  private float sleepZ;
  public DamageEnemies damageEnemies;
  private AudioSource audioSource;
  private MeshRenderer meshRenderer;
  private tk2dSpriteAnimator animator;
  private Rigidbody2D body;
  private Collider2D col;
  private SpriteFlash spriteFlash;
  private float pauseTimer;
  private float xScale;
  private float startX;
  private float startY;
  private float accelY;
  private float accelX;
  private float waitTime;

  public bool IsGrounded => this.groundColliders.Count > 0;

  public KnightHatchling.State CurrentState
  {
    get => this.currentState;
    private set
    {
      if (this.currentState != value)
        this.PreviousState = this.currentState;
      this.currentState = value;
    }
  }

  public KnightHatchling.State LastFrameState { get; private set; }

  public KnightHatchling.State PreviousState { get; private set; }

  private void Awake()
  {
    this.audioSource = this.GetComponent<AudioSource>();
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.animator = this.GetComponent<tk2dSpriteAnimator>();
    this.body = this.GetComponent<Rigidbody2D>();
    this.col = this.GetComponent<Collider2D>();
    this.spriteFlash = this.GetComponent<SpriteFlash>();
  }

  private void Start()
  {
    if ((bool) (UnityEngine.Object) this.enemyRange)
    {
      this.enemyRange.OnTriggerStayed += (TriggerEnterEvent.CollisionEvent) ((collision, obj) =>
      {
        if (!(bool) (UnityEngine.Object) this.target)
        {
          if (collision.tag == "Hatchling Magnet")
            this.target = collision.gameObject;
          else if (collision.tag != "Ignore Hatchling")
          {
            if ((UnityEngine.Object) Physics2D.Linecast((Vector2) this.transform.position, (Vector2) collision.transform.position, LayerMask.GetMask("Terrain", "Soft Terrain")).collider == (UnityEngine.Object) null)
              this.target = collision.gameObject;
          }
        }
        if (this.CurrentState != KnightHatchling.State.Follow || !(bool) (UnityEngine.Object) this.target)
          return;
        this.CurrentState = KnightHatchling.State.Attack;
      });
      this.enemyRange.OnTriggerExited += (TriggerEnterEvent.CollisionEvent) ((collision, obj) =>
      {
        if (this.CurrentState == KnightHatchling.State.Attack || !(bool) (UnityEngine.Object) this.target || !((UnityEngine.Object) this.target == (UnityEngine.Object) collision.gameObject))
          return;
        this.target = (GameObject) null;
      });
    }
    if ((bool) (UnityEngine.Object) this.groundRange)
    {
      this.groundRange.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collision, obj) =>
      {
        if (this.groundColliders.Contains(collision))
          return;
        this.groundColliders.Add(collision);
      });
      this.groundRange.OnTriggerExited += (TriggerEnterEvent.CollisionEvent) ((collision, obj) =>
      {
        if (!this.groundColliders.Contains(collision))
          return;
        this.groundColliders.Remove(collision);
      });
    }
    this.startZ = UnityEngine.Random.Range(0.0041f, 0.0049f);
    this.sleepZ = UnityEngine.Random.Range(3f / 1000f, 0.0035f);
    this.transform.SetPositionZ(this.startZ);
  }

  private void OnEnable()
  {
    if (GameManager.instance.entryGateName == "dreamGate")
      this.dreamSpawn = true;
    PlayerData playerData = GameManager.instance.playerData;
    this.details = playerData.GetBool("equippedCharm_10") ? this.dungDetails : this.normalDetails;
    if ((bool) (UnityEngine.Object) this.audioSource)
    {
      this.audioSource.pitch = UnityEngine.Random.Range(0.85f, 1.15f);
      if (this.loopClips.Length != 0)
        this.audioSource.clip = this.loopClips[UnityEngine.Random.Range(0, this.loopClips.Length)];
    }
    if (playerData.GetBool("equippedCharm_6") && playerData.GetInt("health") == 1 && (!playerData.GetBool("equippedCharm_27") || playerData.GetInt("healthBlue") <= 0))
    {
      if ((bool) (UnityEngine.Object) this.spriteFlash)
        this.spriteFlash.FlashingFury();
      this.details.damage += 5;
    }
    if ((bool) (UnityEngine.Object) this.dungPt)
    {
      if (this.details.dung && !this.dreamSpawn)
        this.dungPt.Play();
      else
        this.dungPt.Stop();
    }
    if ((bool) (UnityEngine.Object) this.enemyRange)
      this.enemyRange.gameObject.SetActive(false);
    if ((bool) (UnityEngine.Object) this.groundRange)
      this.groundRange.gameObject.SetActive(true);
    if ((bool) (UnityEngine.Object) this.col)
      this.col.enabled = false;
    this.groundColliders.Clear();
    this.target = (GameObject) null;
    this.LastFrameState = KnightHatchling.State.None;
    this.CurrentState = KnightHatchling.State.None;
    if ((bool) (UnityEngine.Object) this.terrainCollider)
      this.terrainCollider.enabled = true;
    if ((bool) (UnityEngine.Object) this.meshRenderer)
      this.meshRenderer.enabled = false;
    this.StartCoroutine((IEnumerator) this.Spawn());
  }

  private void OnDisable()
  {
    this.quickSpawn = false;
    this.dreamSpawn = false;
  }

  private void FixedUpdate()
  {
    KnightHatchling.State state = this.CurrentState;
    switch (this.CurrentState)
    {
      case KnightHatchling.State.Follow:
        if (this.LastFrameState != KnightHatchling.State.Follow)
        {
          if ((bool) (UnityEngine.Object) this.damageEnemies)
            this.damageEnemies.damageDealt = 0;
          if ((bool) (UnityEngine.Object) this.col)
            this.col.enabled = true;
          if ((bool) (UnityEngine.Object) this.enemyRange)
            this.enemyRange.gameObject.SetActive(true);
          if ((bool) (UnityEngine.Object) this.animator)
            this.animator.Play(this.details.flyAnim);
          if ((bool) (UnityEngine.Object) this.audioSource)
            this.audioSource.Play();
          this.body.isKinematic = false;
          this.targetRadius = UnityEngine.Random.Range(0.1f, 0.75f);
          this.offset = new Vector3(UnityEngine.Random.Range(-3.5f, 3.5f), UnityEngine.Random.Range(0.25f, 2f));
          this.awayTimer = 0.0f;
          this.transform.SetPositionZ(this.startZ);
        }
        double heroDistance = (double) this.GetHeroDistance();
        float speedMax = Mathf.Clamp((float) (heroDistance + 4.0), 4f, 18f);
        this.DoFace(false, true, this.details.turnFlyAnim, true, 0.5f);
        this.DoChase(HeroController.instance.transform, 2f, speedMax, 40f, this.targetRadius, 0.9f, (Vector2) this.offset);
        this.DoBuzz(0.75f, 1f, 18f, 80f, 110f, new Vector2(50f, 50f));
        if (heroDistance * 1.1499999761581421 > 10.0)
        {
          this.awayTimer += Time.fixedDeltaTime;
          if ((double) this.awayTimer >= 4.0)
          {
            state = KnightHatchling.State.Tele;
            break;
          }
          break;
        }
        this.awayTimer = 0.0f;
        break;
      case KnightHatchling.State.Tele:
        if (this.LastFrameState != KnightHatchling.State.Tele)
        {
          if ((bool) (UnityEngine.Object) this.audioSource)
            this.audioSource.Stop();
          if ((bool) (UnityEngine.Object) this.animator)
            this.animator.Play(this.details.teleStartAnim);
          if ((bool) (UnityEngine.Object) this.enemyRange)
            this.enemyRange.gameObject.SetActive(false);
          if ((bool) (UnityEngine.Object) this.groundRange)
            this.groundRange.gameObject.SetActive(false);
          if ((bool) (UnityEngine.Object) this.terrainCollider)
            this.terrainCollider.enabled = false;
        }
        this.DoChase(HeroController.instance.transform, 2f, 25f, 150f, 0.0f, 0.0f, new Vector2(0.0f, -0.5f));
        if ((double) this.GetHeroDistance() < 1.0)
        {
          state = KnightHatchling.State.None;
          this.StartCoroutine((IEnumerator) this.TeleEnd());
          break;
        }
        break;
      case KnightHatchling.State.Attack:
        if (this.LastFrameState != KnightHatchling.State.Attack)
        {
          if ((bool) (UnityEngine.Object) this.audioSource)
          {
            this.audioSource.Stop();
            if ((bool) (UnityEngine.Object) this.attackChargeClip)
              this.audioSource.PlayOneShot(this.attackChargeClip);
          }
          if ((bool) (UnityEngine.Object) this.animator)
            this.animator.Play(this.details.attackAnim);
          if ((bool) (UnityEngine.Object) this.enemyRange)
            this.enemyRange.gameObject.SetActive(false);
          if ((bool) (UnityEngine.Object) this.damageEnemies)
            this.damageEnemies.damageDealt = this.details.damage;
          this.attackFinishTime = Time.time + 2f;
        }
        if ((double) Time.time > (double) this.attackFinishTime || (UnityEngine.Object) this.target == (UnityEngine.Object) null)
        {
          this.target = (GameObject) null;
          state = KnightHatchling.State.Follow;
          break;
        }
        this.DoFace(false, true, this.details.turnAttackAnim, true, 0.1f);
        this.DoChaseSimple(this.target.transform, 25f, 100f, 0.0f, 0.0f);
        break;
      case KnightHatchling.State.BenchRestStart:
        if (this.LastFrameState != KnightHatchling.State.BenchRestStart)
        {
          this.body.velocity = Vector2.zero;
          if ((bool) (UnityEngine.Object) this.animator)
            this.animator.Play(this.details.flyAnim);
          this.benchRestWaitTime = Time.time + UnityEngine.Random.Range(2f, 5f);
        }
        if ((double) Time.time < (double) this.benchRestWaitTime)
        {
          this.DoBuzz(0.75f, 1f, 2f, 30f, 50f, new Vector2(1f, 1f));
          this.DoFace(false, true, this.details.turnFlyAnim, true, 0.5f);
          break;
        }
        state = KnightHatchling.State.BenchRestLower;
        break;
      case KnightHatchling.State.BenchRestLower:
        if (this.LastFrameState != KnightHatchling.State.BenchRestLower)
        {
          if ((bool) (UnityEngine.Object) this.animator)
            this.animator.Play(this.details.flyAnim);
          this.transform.SetPositionZ(this.sleepZ);
          this.body.isKinematic = false;
        }
        this.body.AddForce(new Vector2(0.0f, -5f));
        Vector2 velocity = this.body.velocity;
        velocity.x *= 0.85f;
        this.body.velocity = velocity;
        this.DoFace(false, true, this.details.turnFlyAnim, true, 0.5f);
        if (this.IsGrounded)
        {
          state = KnightHatchling.State.BenchResting;
          if (this.details.dung)
            this.dungSleepPlopSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
          if ((bool) (UnityEngine.Object) this.audioSource)
            this.audioSource.Stop();
          this.body.isKinematic = true;
          this.body.velocity = Vector2.zero;
          if ((bool) (UnityEngine.Object) this.animator)
            this.animator.Play(this.details.restStartAnim);
          if ((bool) (UnityEngine.Object) this.details.groundPoint)
          {
            RaycastHit2D raycastHit2D = Physics2D.Raycast((Vector2) this.transform.position, Vector2.down, 2f, 256 /*0x0100*/);
            if ((UnityEngine.Object) raycastHit2D.collider != (UnityEngine.Object) null)
            {
              this.transform.position -= (Vector3) (((Vector2) this.details.groundPoint.position - raycastHit2D.point) with
              {
                x = 0.0f
              });
              break;
            }
            break;
          }
          break;
        }
        break;
    }
    this.LastFrameState = this.CurrentState;
    this.CurrentState = state;
  }

  private IEnumerator Spawn()
  {
    yield return (object) null;
    if (this.dreamSpawn)
      yield return (object) new WaitForSeconds(UnityEngine.Random.Range(1.5f, 2f));
    if ((bool) (UnityEngine.Object) this.audioSource)
      this.audioSource.Play();
    if ((bool) (UnityEngine.Object) this.meshRenderer && !this.dreamSpawn)
      this.meshRenderer.enabled = true;
    if (!this.quickSpawn)
    {
      float finishDelay = 0.0f;
      if ((bool) (UnityEngine.Object) this.animator)
      {
        tk2dSpriteAnimationClip clipByName = this.animator.GetClipByName(this.details.hatchAnim);
        if (clipByName != null)
        {
          this.animator.Play(clipByName);
          finishDelay = clipByName.Duration;
        }
      }
      if ((bool) (UnityEngine.Object) this.body)
      {
        float num1 = 45f;
        float num2 = UnityEngine.Random.Range(40f, 140f);
        this.body.velocity = new Vector2()
        {
          x = num1 * Mathf.Cos(num2 * ((float) Math.PI / 180f)),
          y = num1 * Mathf.Sin(num2 * ((float) Math.PI / 180f))
        };
      }
      if (!this.dreamSpawn)
      {
        GlobalPrefabDefaults.Instance.SpawnBlood(HeroController.instance.transform.position + new Vector3(0.2f, -0.7f, 0.0f), (short) 2, (short) 4, 7f, 15f, 20f, 160f, new Color?(this.details.spatterColor));
        this.details.birthSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
      }
      for (float elapsed = 0.0f; (double) elapsed < (double) finishDelay; elapsed += Time.fixedDeltaTime)
      {
        if ((bool) (UnityEngine.Object) this.body)
          this.body.velocity *= 0.8f;
        yield return (object) new WaitForFixedUpdate();
      }
      if (this.dreamSpawn)
      {
        this.meshRenderer.enabled = true;
        yield return (object) this.StartCoroutine((IEnumerator) this.animator.PlayAnimWait("Dreamgate In"));
        if ((bool) (UnityEngine.Object) this.dungPt && this.details.dung)
          this.dungPt.Play();
      }
    }
    this.CurrentState = !GameManager.instance.playerData.GetBool("atBench") ? KnightHatchling.State.Follow : KnightHatchling.State.BenchRestStart;
  }

  private float GetHeroDistance()
  {
    return Vector2.Distance((Vector2) this.transform.position, (Vector2) HeroController.instance.transform.position);
  }

  private IEnumerator TeleEnd()
  {
    if ((bool) (UnityEngine.Object) this.groundRange)
      this.groundRange.gameObject.SetActive(true);
    if ((bool) (UnityEngine.Object) this.terrainCollider)
      this.terrainCollider.enabled = true;
    if ((bool) (UnityEngine.Object) this.audioSource)
      this.audioSource.Play();
    if ((bool) (UnityEngine.Object) this.animator)
    {
      tk2dSpriteAnimationClip clip = this.animator.GetClipByName(this.details.teleEndAnim);
      this.animator.Play(clip);
      for (float elapsed = 0.0f; (double) elapsed < (double) clip.Duration; elapsed += Time.fixedDeltaTime)
      {
        if ((bool) (UnityEngine.Object) this.body)
          this.body.velocity *= 0.7f;
        yield return (object) new WaitForFixedUpdate();
      }
      clip = (tk2dSpriteAnimationClip) null;
    }
    this.CurrentState = KnightHatchling.State.Follow;
  }

  public void FsmHitLanded()
  {
    this.CurrentState = KnightHatchling.State.None;
    if ((bool) (UnityEngine.Object) this.damageEnemies)
      this.damageEnemies.damageDealt = 0;
    this.StartCoroutine((IEnumerator) this.Explode());
  }

  private IEnumerator Explode()
  {
    yield return (object) new WaitForFixedUpdate();
    if ((bool) (UnityEngine.Object) this.col)
      this.col.enabled = false;
    this.explodeSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    this.body.velocity = Vector2.zero;
    if ((bool) (UnityEngine.Object) this.spriteFlash)
      this.spriteFlash.CancelFlash();
    float seconds = 2f;
    if (this.details.dung)
    {
      if ((bool) (UnityEngine.Object) this.dungPt)
        this.dungPt.Stop();
      this.dungExplodeSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
      if ((bool) (UnityEngine.Object) this.dungExplosionPrefab)
        this.dungExplosionPrefab.Spawn(this.transform.position);
      if ((bool) (UnityEngine.Object) this.meshRenderer)
        this.meshRenderer.enabled = false;
      GlobalPrefabDefaults.Instance.SpawnBlood(HeroController.instance.transform.position, (short) 8, (short) 8, 10f, 20f, colorOverride: new Color?(this.details.spatterColor));
    }
    else if ((bool) (UnityEngine.Object) this.animator)
    {
      tk2dSpriteAnimationClip clipByName = this.animator.GetClipByName("Burst");
      if (clipByName != null)
      {
        this.animator.Play(clipByName);
        seconds = clipByName.Duration;
      }
    }
    yield return (object) new WaitForSeconds(seconds);
    this.gameObject.Recycle();
  }

  public void FsmCharmsEnd()
  {
    this.CurrentState = KnightHatchling.State.None;
    this.StartCoroutine((IEnumerator) this.CharmsEnd());
  }

  private IEnumerator CharmsEnd()
  {
    float finishDelay = 0.0f;
    if ((bool) (UnityEngine.Object) this.animator)
    {
      tk2dSpriteAnimationClip clipByName = this.animator.GetClipByName("Tele Start");
      if (clipByName != null)
      {
        this.animator.Play(clipByName);
        finishDelay = clipByName.Duration;
      }
    }
    for (float elapsed = 0.0f; (double) elapsed < (double) finishDelay; elapsed += Time.fixedDeltaTime)
    {
      if ((bool) (UnityEngine.Object) this.body)
        this.body.velocity *= 0.8f;
      yield return (object) new WaitForFixedUpdate();
    }
    this.meshRenderer.enabled = false;
    if (this.details.dung && (bool) (UnityEngine.Object) this.dungPt)
    {
      this.dungPt.Stop(true, ParticleSystemStopBehavior.StopEmitting);
      while (this.dungPt.IsAlive(true))
        yield return (object) null;
    }
    this.gameObject.Recycle();
  }

  public void FsmHazardReload() => this.gameObject.Recycle();

  public void FsmBenchRestStart() => this.CurrentState = KnightHatchling.State.BenchRestStart;

  public void FsmBenchRestEnd()
  {
    if (this.CurrentState == KnightHatchling.State.BenchResting)
      this.StartCoroutine((IEnumerator) this.WakeUp());
    else
      this.CurrentState = KnightHatchling.State.Follow;
  }

  private IEnumerator WakeUp()
  {
    float seconds = 0.0f;
    if ((bool) (UnityEngine.Object) this.animator)
    {
      tk2dSpriteAnimationClip clipByName = this.animator.GetClipByName(this.details.restEndAnim);
      if (clipByName != null)
      {
        this.animator.Play(clipByName);
        seconds = clipByName.Duration;
      }
    }
    yield return (object) new WaitForSeconds(seconds);
    this.CurrentState = KnightHatchling.State.Follow;
  }

  public void FsmQuickSpawn() => this.quickSpawn = true;

  public void FsmDreamGateOut()
  {
    this.CurrentState = KnightHatchling.State.None;
    this.StartCoroutine((IEnumerator) this.DreamGateOut());
  }

  private IEnumerator DreamGateOut()
  {
    float seconds = 0.0f;
    if ((bool) (UnityEngine.Object) this.animator)
    {
      tk2dSpriteAnimationClip clipByName = this.animator.GetClipByName("Dreamgate Out");
      if (clipByName != null)
      {
        this.animator.Play(clipByName);
        seconds = clipByName.Duration;
      }
    }
    yield return (object) new WaitForSeconds(seconds);
    this.meshRenderer.enabled = false;
    if (this.details.dung && (bool) (UnityEngine.Object) this.dungPt)
      this.dungPt.Stop(true, ParticleSystemStopBehavior.StopEmitting);
  }

  private void DoFace(
    bool spriteFacesRight,
    bool playNewAnimation,
    string newAnimationClip,
    bool pauseBetweenTurns,
    float pauseTime)
  {
    if ((UnityEngine.Object) this.body == (UnityEngine.Object) null)
      return;
    Vector2 velocity = this.body.velocity;
    Vector3 localScale = this.transform.localScale;
    float x = velocity.x;
    if (this.CurrentState != this.LastFrameState)
    {
      this.xScale = this.transform.localScale.x;
      this.pauseTimer = 0.0f;
    }
    if ((double) this.xScale < 0.0)
      this.xScale *= -1f;
    if ((double) this.pauseTimer <= 0.0 || !pauseBetweenTurns)
    {
      if ((double) x > 0.0)
      {
        if (spriteFacesRight)
        {
          if ((double) localScale.x != (double) this.xScale)
          {
            this.pauseTimer = pauseTime;
            localScale.x = this.xScale;
            if (playNewAnimation)
            {
              this.animator.Play(newAnimationClip);
              this.animator.PlayFromFrame(0);
            }
          }
        }
        else if ((double) localScale.x != -(double) this.xScale)
        {
          this.pauseTimer = pauseTime;
          localScale.x = -this.xScale;
          if (playNewAnimation)
          {
            this.animator.Play(newAnimationClip);
            this.animator.PlayFromFrame(0);
          }
        }
      }
      else if ((double) x <= 0.0)
      {
        if (spriteFacesRight)
        {
          if ((double) localScale.x != -(double) this.xScale)
          {
            this.pauseTimer = pauseTime;
            localScale.x = -this.xScale;
            if (playNewAnimation)
            {
              this.animator.Play(newAnimationClip);
              this.animator.PlayFromFrame(0);
            }
          }
        }
        else if ((double) localScale.x != (double) this.xScale)
        {
          this.pauseTimer = pauseTime;
          localScale.x = this.xScale;
          if (playNewAnimation)
          {
            this.animator.Play(newAnimationClip);
            this.animator.PlayFromFrame(0);
          }
        }
      }
    }
    else
      this.pauseTimer -= Time.deltaTime;
    this.transform.localScale = new Vector3(localScale.x, this.transform.localScale.y, this.transform.localScale.z);
  }

  private void DoChase(
    Transform target,
    float distance,
    float speedMax,
    float accelerationForce,
    float targetRadius,
    float deceleration,
    Vector2 offset)
  {
    if ((UnityEngine.Object) this.body == (UnityEngine.Object) null)
      return;
    float num = Mathf.Sqrt(Mathf.Pow(this.transform.position.x - (target.position.x + offset.x), 2f) + Mathf.Pow(this.transform.position.y - (target.position.y + offset.y), 2f));
    Vector2 velocity1 = this.body.velocity;
    if ((double) num <= (double) distance - (double) targetRadius || (double) num >= (double) distance + (double) targetRadius)
    {
      Vector2 force = Vector2.ClampMagnitude(new Vector2(target.position.x + offset.x - this.transform.position.x, target.position.y + offset.y - this.transform.position.y), 1f);
      force = new Vector2(force.x * accelerationForce, force.y * accelerationForce);
      if ((double) num < (double) distance)
        force = new Vector2(-force.x, -force.y);
      this.body.AddForce(force);
      this.body.velocity = Vector2.ClampMagnitude(velocity1, speedMax);
    }
    else
    {
      Vector2 velocity2 = this.body.velocity;
      if ((double) velocity2.x < 0.0)
      {
        velocity2.x *= deceleration;
        if ((double) velocity2.x > 0.0)
          velocity2.x = 0.0f;
      }
      else if ((double) velocity2.x > 0.0)
      {
        velocity2.x *= deceleration;
        if ((double) velocity2.x < 0.0)
          velocity2.x = 0.0f;
      }
      if ((double) velocity2.y < 0.0)
      {
        velocity2.y *= deceleration;
        if ((double) velocity2.y > 0.0)
          velocity2.y = 0.0f;
      }
      else if ((double) velocity2.y > 0.0)
      {
        velocity2.y *= deceleration;
        if ((double) velocity2.y < 0.0)
          velocity2.y = 0.0f;
      }
      this.body.velocity = velocity2;
    }
  }

  private void DoBuzz(
    float waitMin,
    float waitMax,
    float speedMax,
    float accelerationMin,
    float accelerationMax,
    Vector2 roamingRange)
  {
    if ((UnityEngine.Object) this.body == (UnityEngine.Object) null)
      return;
    float num = 1.125f;
    if (this.CurrentState != this.LastFrameState)
    {
      this.startX = this.transform.position.x;
      this.startY = this.transform.position.y;
    }
    Vector2 velocity = this.body.velocity;
    if ((double) this.transform.position.y < (double) this.startY - (double) roamingRange.y)
    {
      if ((double) velocity.y < 0.0)
      {
        this.accelY = accelerationMax;
        this.accelY /= 2000f;
        velocity.y /= num;
        this.waitTime = UnityEngine.Random.Range(waitMin, waitMax);
      }
    }
    else if ((double) this.transform.position.y > (double) this.startY + (double) roamingRange.y && (double) velocity.y > 0.0)
    {
      this.accelY = -accelerationMax;
      this.accelY /= 2000f;
      velocity.y /= num;
      this.waitTime = UnityEngine.Random.Range(waitMin, waitMax);
    }
    if ((double) this.transform.position.x < (double) this.startX - (double) roamingRange.x)
    {
      if ((double) velocity.x < 0.0)
      {
        this.accelX = accelerationMax;
        this.accelX /= 2000f;
        velocity.x /= num;
        this.waitTime = UnityEngine.Random.Range(waitMin, waitMax);
      }
    }
    else if ((double) this.transform.position.x > (double) this.startX + (double) roamingRange.x && (double) velocity.x > 0.0)
    {
      this.accelX = -accelerationMax;
      this.accelX /= 2000f;
      velocity.x /= num;
      this.waitTime = UnityEngine.Random.Range(waitMin, waitMax);
    }
    if ((double) this.waitTime <= (double) Mathf.Epsilon)
    {
      this.accelY = (double) this.transform.position.y >= (double) this.startY - (double) roamingRange.y ? ((double) this.transform.position.y <= (double) this.startY + (double) roamingRange.y ? UnityEngine.Random.Range(-accelerationMax, accelerationMax) : UnityEngine.Random.Range(-accelerationMax, accelerationMin)) : UnityEngine.Random.Range(accelerationMin, accelerationMax);
      this.accelX = (double) this.transform.position.x >= (double) this.startX - (double) roamingRange.x ? ((double) this.transform.position.x <= (double) this.startX + (double) roamingRange.x ? UnityEngine.Random.Range(-accelerationMax, accelerationMax) : UnityEngine.Random.Range(-accelerationMax, accelerationMin)) : UnityEngine.Random.Range(accelerationMin, accelerationMax);
      this.accelY /= 2000f;
      this.accelX /= 2000f;
      this.waitTime = UnityEngine.Random.Range(waitMin, waitMax);
    }
    if ((double) this.waitTime > (double) Mathf.Epsilon)
      this.waitTime -= Time.deltaTime;
    velocity.x += this.accelX;
    velocity.y += this.accelY;
    if ((double) velocity.x > (double) speedMax)
      velocity.x = speedMax;
    if ((double) velocity.x < -(double) speedMax)
      velocity.x = -speedMax;
    if ((double) velocity.y > (double) speedMax)
      velocity.y = speedMax;
    if ((double) velocity.y < -(double) speedMax)
      velocity.y = -speedMax;
    this.body.velocity = velocity;
  }

  private void DoChaseSimple(
    Transform target,
    float speedMax,
    float accelerationForce,
    float offsetX,
    float offsetY)
  {
    if ((UnityEngine.Object) this.body == (UnityEngine.Object) null)
      return;
    Vector2 force = Vector2.ClampMagnitude(new Vector2(target.position.x + offsetX - this.transform.position.x, target.position.y + offsetY - this.transform.position.y), 1f);
    force = new Vector2(force.x * accelerationForce, force.y * accelerationForce);
    this.body.AddForce(force);
    this.body.velocity = Vector2.ClampMagnitude(this.body.velocity, speedMax);
  }

  [Serializable]
  public struct TypeDetails
  {
    public int damage;
    public AudioEvent birthSound;
    public Color spatterColor;
    public bool dung;
    public Transform groundPoint;
    public string attackAnim;
    public string flyAnim;
    public string hatchAnim;
    public string teleEndAnim;
    public string teleStartAnim;
    public string turnAttackAnim;
    public string turnFlyAnim;
    public string restStartAnim;
    public string restEndAnim;
  }

  public enum State
  {
    None,
    Follow,
    Tele,
    Attack,
    BenchRestStart,
    BenchRestLower,
    BenchResting,
  }
}
