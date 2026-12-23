// Decompiled with JetBrains decompiler
// Type: ScuttlerControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class ScuttlerControl : MonoBehaviour, IHitResponder
{
  [Header("Instance Variables")]
  public bool startIdle;
  public bool startRunning;
  [Header("Other Variables")]
  public string killedPDBool = "killedOrangeScuttler";
  public string killsPDBool = "killsOrangeScuttler";
  public string newDataPDBool = "newDataOrangeScuttler";
  [Space]
  public string runAnim = "Run";
  public string landAnim = "Land";
  [Space]
  public GameObject corpsePrefab;
  public GameObject splatEffectChild;
  public GameObject journalUpdateMsgPrefab;
  [Space]
  public AudioSource audioSourcePrefab;
  public AudioEvent bounceSound;
  public TriggerEnterEvent heroAlert;
  [Space]
  public bool healthScuttler;
  [Header("Health Scuttler Variables")]
  public GameObject strikeNailPrefab;
  public GameObject slashImpactPrefab;
  public GameObject fireballHitPrefab;
  public AudioEvent deathSound1;
  public AudioEvent deathSound2;
  public GameObject pool;
  public GameObject screenFlash;
  public Color bloodColor;
  private Transform hero;
  private float maxSpeed;
  private float acceleration = 0.3f;
  private bool landed;
  private Coroutine runRoutine;
  private Coroutine bounceRoutine;
  private float rayLength;
  private Vector2 rayOrigin;
  private tk2dSpriteAnimator anim;
  private Rigidbody2D body;
  private AudioSource source;
  private bool alive = true;
  private bool reverseRun;
  private float activateDelay = 0.25f;
  private float activateTime;

  private void Awake()
  {
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
    this.body = this.GetComponent<Rigidbody2D>();
    this.source = this.GetComponent<AudioSource>();
  }

  private void Start()
  {
    this.transform.SetScaleMatching(UnityEngine.Random.Range(1.35f, 1.5f));
    this.maxSpeed = UnityEngine.Random.Range(6f, 9f);
    this.hero = HeroController.instance.transform;
    this.activateTime = Time.time + this.activateDelay;
    Collider2D component = this.GetComponent<Collider2D>();
    if ((bool) (UnityEngine.Object) component)
    {
      this.rayLength = (float) ((double) component.bounds.size.x / 2.0 + 0.10000000149011612);
      this.rayOrigin = (Vector2) (component.bounds.center - this.transform.position);
    }
    this.source.enabled = false;
    if (this.healthScuttler)
      this.reverseRun = GameManager.instance.playerData.GetBool("equippedCharm_27");
    if (!this.startRunning && !this.startIdle)
    {
      CollisionEnterEvent componentInChildren = this.GetComponentInChildren<CollisionEnterEvent>();
      if (!(bool) (UnityEngine.Object) componentInChildren)
        return;
      componentInChildren.OnCollisionEnteredDirectional += (CollisionEnterEvent.DirectionalCollisionEvent) ((direction, collision) =>
      {
        if (this.landed || direction != CollisionEnterEvent.Direction.Bottom)
          return;
        this.landed = true;
        this.StartCoroutine((IEnumerator) this.Land());
      });
    }
    else if (this.startIdle && (bool) (UnityEngine.Object) this.heroAlert)
    {
      this.heroAlert.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collider, sender) =>
      {
        if (this.landed || !(collider.tag == "Player"))
          return;
        this.landed = true;
        this.StartCoroutine((IEnumerator) this.Land());
      });
    }
    else
    {
      if (!this.startRunning)
        return;
      this.runRoutine = this.StartCoroutine((IEnumerator) this.Run());
    }
  }

  private void Update()
  {
    if (!this.alive || !((UnityEngine.Object) Physics2D.Raycast((Vector2) this.transform.position + this.rayOrigin, new Vector2(Mathf.Sign(this.body.velocity.x), 0.0f), this.rayLength, 256 /*0x0100*/).collider != (UnityEngine.Object) null) || this.bounceRoutine != null || this.runRoutine == null)
      return;
    this.StopCoroutine(this.runRoutine);
    this.bounceRoutine = this.StartCoroutine((double) this.body.velocity.x > 0.0 ? (IEnumerator) this.Bounce(110f, 130f) : (IEnumerator) this.Bounce(50f, 70f));
  }

  private IEnumerator Land()
  {
    yield return (object) this.StartCoroutine((IEnumerator) this.anim.PlayAnimWait(this.landAnim));
    this.source.enabled = true;
    this.runRoutine = this.StartCoroutine((IEnumerator) this.Run());
  }

  private IEnumerator Run()
  {
    this.anim.Play(this.runAnim);
    this.source.enabled = true;
    Vector3 velocity = (Vector3) this.body.velocity;
    while (true)
    {
      float num = Mathf.Sign(this.hero.position.x - this.transform.position.x) * (this.reverseRun ? -1f : 1f);
      float currentDirection = num;
      this.transform.SetScaleX(Mathf.Abs(this.transform.localScale.x) * num);
      for (; (double) currentDirection == (double) num; num = Mathf.Sign(this.hero.position.x - this.transform.position.x) * (this.reverseRun ? -1f : 1f))
      {
        velocity.x += this.acceleration * -num;
        velocity.x = Mathf.Clamp(velocity.x, -this.maxSpeed, this.maxSpeed);
        velocity.y = this.body.velocity.y;
        this.body.velocity = (Vector2) velocity;
        yield return (object) null;
      }
      yield return (object) null;
    }
  }

  private IEnumerator Bounce(float angleMin, float angleMax)
  {
    this.source.enabled = false;
    this.bounceSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    Vector2 zero = Vector2.zero;
    float num = UnityEngine.Random.Range(angleMin, angleMax);
    zero.x = 5f * Mathf.Cos(num * ((float) Math.PI / 180f));
    zero.y = 5f * Mathf.Sin(num * ((float) Math.PI / 180f));
    this.body.velocity = zero;
    yield return (object) new WaitForSeconds(0.5f);
    this.source.enabled = true;
    this.bounceRoutine = (Coroutine) null;
    this.runRoutine = this.StartCoroutine((IEnumerator) this.Run());
  }

  private IEnumerator Heal()
  {
    GameManager.UnloadLevel doHeal = (GameManager.UnloadLevel) null;
    doHeal = (GameManager.UnloadLevel) (() =>
    {
      EventRegister.SendEvent("ADD BLUE HEALTH");
      GameManager.instance.UnloadingLevel -= doHeal;
      doHeal = (GameManager.UnloadLevel) null;
    });
    GameManager.instance.UnloadingLevel += doHeal;
    if ((bool) (UnityEngine.Object) HeroController.instance && (double) Vector2.Distance((Vector2) this.transform.position, (Vector2) HeroController.instance.transform.position) > 40.0)
      this.gameObject.SetActive(false);
    yield return (object) new WaitForSeconds(1.2f);
    if ((bool) (UnityEngine.Object) this.screenFlash)
    {
      GameObject go = this.screenFlash.Spawn();
      go.GetComponent<Renderer>().material.SetColor("_Color", new Color(0.0f, 0.7f, 1f));
      PlayMakerFSM fsm = FSMUtility.LocateFSM(go, "Fade Away");
      if ((bool) (UnityEngine.Object) fsm)
        FSMUtility.SetFloat(fsm, "Alpha", 0.75f);
    }
    if (doHeal != null)
      doHeal();
    this.gameObject.SetActive(false);
  }

  public void Hit(HitInstance damageInstance)
  {
    if ((double) Time.time < (double) this.activateTime || !this.alive)
      return;
    this.alive = false;
    if (this.runRoutine != null)
      this.StopCoroutine(this.runRoutine);
    if (this.bounceRoutine != null)
      this.StopCoroutine(this.bounceRoutine);
    if ((bool) (UnityEngine.Object) this.corpsePrefab)
      UnityEngine.Object.Instantiate<GameObject>(this.corpsePrefab, this.transform.position, this.transform.rotation);
    if ((bool) (UnityEngine.Object) this.splatEffectChild)
      this.splatEffectChild.SetActive(true);
    PlayerData playerData = GameManager.instance.playerData;
    if (playerData.GetBool("hasJournal"))
    {
      if (!playerData.GetBool(this.killedPDBool))
      {
        playerData.SetBool(this.killedPDBool, true);
        if ((bool) (UnityEngine.Object) this.journalUpdateMsgPrefab)
          UnityEngine.Object.Instantiate<GameObject>(this.journalUpdateMsgPrefab);
      }
      int num1 = playerData.GetInt(this.killsPDBool);
      if (num1 > 0)
      {
        int num2 = num1 - 1;
        playerData.SetInt(this.killsPDBool, num2);
        if (num2 <= 0 && (bool) (UnityEngine.Object) this.journalUpdateMsgPrefab)
        {
          PlayMakerFSM fsm = FSMUtility.LocateFSM(UnityEngine.Object.Instantiate<GameObject>(this.journalUpdateMsgPrefab), "Journal Msg");
          if ((bool) (UnityEngine.Object) fsm)
            FSMUtility.SetBool(fsm, "Full", true);
        }
      }
      playerData.SetBool(this.newDataPDBool, true);
    }
    bool flag = false;
    if (!this.healthScuttler)
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      if (damageInstance.AttackType == AttackTypes.Nail)
      {
        flag = true;
        if ((bool) (UnityEngine.Object) this.strikeNailPrefab)
          this.strikeNailPrefab.Spawn(this.transform.position);
        if ((bool) (UnityEngine.Object) this.slashImpactPrefab)
        {
          GameObject gameObject = this.slashImpactPrefab.Spawn(this.transform.position);
          float direction = damageInstance.Direction;
          if ((double) direction < 45.0)
          {
            gameObject.transform.SetRotation2D(UnityEngine.Random.Range(340f, 380f));
            gameObject.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
          }
          else if ((double) direction < 135.0)
          {
            gameObject.transform.SetRotation2D(UnityEngine.Random.Range(70f, 110f));
            gameObject.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
          }
          else if ((double) direction < 225.0)
          {
            gameObject.transform.SetRotation2D(UnityEngine.Random.Range(340f, 380f));
            gameObject.transform.localScale = new Vector3(-0.9f, 0.9f, 1f);
          }
          else if ((double) direction < 360.0)
          {
            gameObject.transform.SetRotation2D(UnityEngine.Random.Range(250f, 290f));
            gameObject.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
          }
        }
      }
      else if (damageInstance.AttackType == AttackTypes.Spell || damageInstance.AttackType == AttackTypes.NailBeam)
      {
        flag = true;
        if ((bool) (UnityEngine.Object) this.fireballHitPrefab)
        {
          GameObject gameObject = this.fireballHitPrefab.Spawn(this.transform.position);
          gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
          gameObject.transform.SetPositionZ(0.0031f);
        }
      }
      else if (damageInstance.AttackType == AttackTypes.Generic)
        flag = true;
      this.deathSound1.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
      this.deathSound2.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
      GameCameras objectOfType = UnityEngine.Object.FindObjectOfType<GameCameras>();
      if ((bool) (UnityEngine.Object) objectOfType)
        objectOfType.cameraShakeFSM.SendEvent("EnemyKillShake");
      GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position, (short) 12, (short) 18, 4f, 22f, 30f, 150f, new Color?(this.bloodColor));
      Renderer component = this.GetComponent<Renderer>();
      if ((bool) (UnityEngine.Object) component)
        component.enabled = false;
      if (flag)
      {
        if ((bool) (UnityEngine.Object) this.pool)
        {
          this.pool.transform.SetPositionZ(-0.2f);
          FlingUtils.FlingChildren(new FlingUtils.ChildrenConfig()
          {
            Parent = this.pool,
            AmountMin = 8,
            AmountMax = 10,
            SpeedMin = 15f,
            SpeedMax = 20f,
            AngleMin = 30f,
            AngleMax = 150f,
            OriginVariationX = 0.0f,
            OriginVariationY = 0.0f
          }, this.transform, Vector3.zero);
        }
        this.StartCoroutine((IEnumerator) this.Heal());
      }
      else
        this.gameObject.SetActive(false);
    }
  }
}
