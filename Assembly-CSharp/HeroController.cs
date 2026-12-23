// Decompiled with JetBrains decompiler
// Type: HeroController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using HutongGames.PlayMaker;
using Modding;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class HeroController : MonoBehaviour
{
  private bool verboseMode;
  public HeroType heroType;
  public float RUN_SPEED;
  public float RUN_SPEED_CH;
  public float RUN_SPEED_CH_COMBO;
  public float WALK_SPEED;
  public float UNDERWATER_SPEED;
  public float JUMP_SPEED;
  public float JUMP_SPEED_UNDERWATER;
  public float MIN_JUMP_SPEED;
  public int JUMP_STEPS;
  public int JUMP_STEPS_MIN;
  public int JUMP_TIME;
  public int DOUBLE_JUMP_STEPS;
  public int WJLOCK_STEPS_SHORT;
  public int WJLOCK_STEPS_LONG;
  public float WJ_KICKOFF_SPEED;
  public int WALL_STICKY_STEPS;
  public float DASH_SPEED;
  public float DASH_SPEED_SHARP;
  public float DASH_TIME;
  public int DASH_QUEUE_STEPS;
  public float BACK_DASH_SPEED;
  public float BACK_DASH_TIME;
  public float SHADOW_DASH_SPEED;
  public float SHADOW_DASH_TIME;
  public float SHADOW_DASH_COOLDOWN;
  public float SUPER_DASH_SPEED;
  public float DASH_COOLDOWN;
  public float DASH_COOLDOWN_CH;
  public float BACKDASH_COOLDOWN;
  public float WALLSLIDE_SPEED;
  public float WALLSLIDE_DECEL;
  public float NAIL_CHARGE_TIME_DEFAULT;
  public float NAIL_CHARGE_TIME_CHARM;
  public float CYCLONE_HORIZONTAL_SPEED;
  public float SWIM_ACCEL;
  public float SWIM_MAX_SPEED;
  public float TIME_TO_ENTER_SCENE_BOT;
  public float TIME_TO_ENTER_SCENE_HOR;
  public float SPEED_TO_ENTER_SCENE_HOR;
  public float SPEED_TO_ENTER_SCENE_UP;
  public float SPEED_TO_ENTER_SCENE_DOWN;
  public float DEFAULT_GRAVITY;
  public float UNDERWATER_GRAVITY;
  public float ATTACK_DURATION;
  public float ATTACK_DURATION_CH;
  public float ALT_ATTACK_RESET;
  public float ATTACK_RECOVERY_TIME;
  public float ATTACK_COOLDOWN_TIME;
  public float ATTACK_COOLDOWN_TIME_CH;
  public float BOUNCE_TIME;
  public float BOUNCE_SHROOM_TIME;
  public float BOUNCE_VELOCITY;
  public float SHROOM_BOUNCE_VELOCITY;
  public float RECOIL_HOR_TIME;
  public float RECOIL_HOR_VELOCITY;
  public float RECOIL_HOR_VELOCITY_LONG;
  public float RECOIL_HOR_STEPS;
  public float RECOIL_DOWN_VELOCITY;
  public float RUN_PUFF_TIME;
  public float BIG_FALL_TIME;
  public float HARD_LANDING_TIME;
  public float DOWN_DASH_TIME;
  public float MAX_FALL_VELOCITY;
  public float MAX_FALL_VELOCITY_UNDERWATER;
  public float RECOIL_DURATION;
  public float RECOIL_DURATION_STAL;
  public float RECOIL_VELOCITY;
  public float DAMAGE_FREEZE_DOWN;
  public float DAMAGE_FREEZE_WAIT;
  public float DAMAGE_FREEZE_UP;
  public float INVUL_TIME;
  public float INVUL_TIME_STAL;
  public float INVUL_TIME_PARRY;
  public float INVUL_TIME_QUAKE;
  public float INVUL_TIME_CYCLONE;
  public float CAST_TIME;
  public float CAST_RECOIL_TIME;
  public float CAST_RECOIL_VELOCITY;
  public float WALLSLIDE_CLIP_DELAY;
  public int GRUB_SOUL_MP;
  public int GRUB_SOUL_MP_COMBO;
  private int JUMP_QUEUE_STEPS = 2;
  private int JUMP_RELEASE_QUEUE_STEPS = 2;
  private int DOUBLE_JUMP_QUEUE_STEPS = 10;
  private int ATTACK_QUEUE_STEPS = 5;
  private float DELAY_BEFORE_ENTER = 0.1f;
  private float LOOK_DELAY = 0.85f;
  private float LOOK_ANIM_DELAY = 0.25f;
  private float DEATH_WAIT = 2.85f;
  private float HAZARD_DEATH_CHECK_TIME = 3f;
  private float FLOATING_CHECK_TIME = 0.18f;
  private float NAIL_TERRAIN_CHECK_TIME = 0.12f;
  private float BUMP_VELOCITY = 4f;
  private float BUMP_VELOCITY_DASH = 5f;
  private int LANDING_BUFFER_STEPS = 5;
  private int LEDGE_BUFFER_STEPS = 2;
  private int HEAD_BUMP_STEPS = 3;
  private float MANTIS_CHARM_SCALE = 1.35f;
  private float FIND_GROUND_POINT_DISTANCE = 10f;
  private float FIND_GROUND_POINT_DISTANCE_EXT = 50f;
  public ActorStates hero_state;
  public ActorStates prev_hero_state;
  public HeroTransitionState transitionState;
  public DamageMode damageMode;
  public float move_input;
  public float vertical_input;
  public float controller_deadzone = 0.2f;
  public Vector2 current_velocity;
  private bool isGameplayScene;
  public bool isEnteringFirstLevel;
  public Vector2 slashOffset;
  public Vector2 upSlashOffset;
  public Vector2 downwardSlashOffset;
  public Vector2 spell1Offset;
  private int jump_steps;
  private int jumped_steps;
  private int doubleJump_steps;
  private float dash_timer;
  private float back_dash_timer;
  private float shadow_dash_timer;
  private float attack_time;
  private float attack_cooldown;
  private Vector2 transition_vel;
  private float altAttackTime;
  private float lookDelayTimer;
  private float bounceTimer;
  private float recoilHorizontalTimer;
  private float runPuffTimer;
  private float hardLandingTimer;
  private float dashLandingTimer;
  private float recoilTimer;
  private int recoilSteps;
  private int landingBufferSteps;
  private int dashQueueSteps;
  private bool dashQueuing;
  private float shadowDashTimer;
  private float dashCooldownTimer;
  private float nailChargeTimer;
  private int wallLockSteps;
  private float wallslideClipTimer;
  private float hardLandFailSafeTimer;
  private float hazardDeathTimer;
  private float floatingBufferTimer;
  private float attackDuration;
  public float parryInvulnTimer;
  [Space(6f)]
  [Header("Slash Prefabs")]
  public GameObject slashPrefab;
  public GameObject slashAltPrefab;
  public GameObject upSlashPrefab;
  public GameObject downSlashPrefab;
  public GameObject wallSlashPrefab;
  public NailSlash normalSlash;
  public NailSlash alternateSlash;
  public NailSlash upSlash;
  public NailSlash downSlash;
  public NailSlash wallSlash;
  public PlayMakerFSM normalSlashFsm;
  public PlayMakerFSM alternateSlashFsm;
  public PlayMakerFSM upSlashFsm;
  public PlayMakerFSM downSlashFsm;
  public PlayMakerFSM wallSlashFsm;
  [Space(6f)]
  [Header("Effect Prefabs")]
  public GameObject nailTerrainImpactEffectPrefab;
  public GameObject spell1Prefab;
  public GameObject takeHitPrefab;
  public GameObject takeHitDoublePrefab;
  public GameObject softLandingEffectPrefab;
  public GameObject hardLandingEffectPrefab;
  public GameObject runEffectPrefab;
  public GameObject backDashPrefab;
  public GameObject jumpEffectPrefab;
  public GameObject jumpTrailPrefab;
  public GameObject fallEffectPrefab;
  public ParticleSystem wallslideDustPrefab;
  public GameObject artChargeEffect;
  public GameObject artChargedEffect;
  public GameObject artChargedFlash;
  public tk2dSpriteAnimator artChargedEffectAnim;
  public GameObject shadowdashBurstPrefab;
  public GameObject shadowdashDownBurstPrefab;
  public GameObject dashParticlesPrefab;
  public GameObject shadowdashParticlesPrefab;
  public GameObject shadowRingPrefab;
  public GameObject shadowRechargePrefab;
  public GameObject dJumpWingsPrefab;
  public GameObject dJumpFlashPrefab;
  public ParticleSystem dJumpFeathers;
  public GameObject wallPuffPrefab;
  public GameObject sharpShadowPrefab;
  public GameObject grubberFlyBeamPrefabL;
  public GameObject grubberFlyBeamPrefabR;
  public GameObject grubberFlyBeamPrefabU;
  public GameObject grubberFlyBeamPrefabD;
  public GameObject grubberFlyBeamPrefabL_fury;
  public GameObject grubberFlyBeamPrefabR_fury;
  public GameObject grubberFlyBeamPrefabU_fury;
  public GameObject grubberFlyBeamPrefabD_fury;
  public GameObject carefreeShield;
  [Space(6f)]
  [Header("Hero Death")]
  public GameObject corpsePrefab;
  public GameObject spikeDeathPrefab;
  public GameObject acidDeathPrefab;
  public GameObject lavaDeathPrefab;
  public GameObject heroDeathPrefab;
  [Space(6f)]
  [Header("Hero Other")]
  public GameObject cutscenePrefab;
  private GameManager gm;
  private Rigidbody2D rb2d;
  private Collider2D col2d;
  private MeshRenderer renderer;
  private Transform transform;
  private HeroAnimationController animCtrl;
  public HeroControllerStates cState;
  public PlayerData playerData;
  private HeroAudioController audioCtrl;
  private AudioSource audioSource;
  [HideInInspector]
  public UIManager ui;
  private InputHandler inputHandler;
  public PlayMakerFSM damageEffectFSM;
  private ParticleSystem dashParticleSystem;
  private InvulnerablePulse invPulse;
  private SpriteFlash spriteFlash;
  public AudioSource footStepsRunAudioSource;
  public AudioSource footStepsWalkAudioSource;
  private float prevGravityScale;
  private Vector2 recoilVector;
  private Vector2 lastInputState;
  public GatePosition gatePosition;
  private bool runMsgSent;
  private bool hardLanded;
  private bool fallRumble;
  public bool acceptingInput;
  private bool fallTrailGenerated;
  private bool drainMP;
  private float drainMP_timer;
  private float drainMP_time;
  private float MP_drained;
  private float drainMP_seconds;
  private float focusMP_amount;
  private float dashBumpCorrection;
  public bool controlReqlinquished;
  public bool enterWithoutInput;
  public bool lookingUpAnim;
  public bool lookingDownAnim;
  public bool carefreeShieldEquipped;
  private int hitsSinceShielded;
  private EndBeta endBeta;
  private int jumpQueueSteps;
  private bool jumpQueuing;
  private int doubleJumpQueueSteps;
  private bool doubleJumpQueuing;
  private int jumpReleaseQueueSteps;
  private bool jumpReleaseQueuing;
  private int attackQueueSteps;
  private bool attackQueuing;
  public bool touchingWallL;
  public bool touchingWallR;
  public bool wallSlidingL;
  public bool wallSlidingR;
  private bool airDashed;
  public bool dashingDown;
  public bool wieldingLantern;
  private bool startWithWallslide;
  private bool startWithJump;
  private bool startWithFullJump;
  private bool startWithDash;
  private bool startWithAttack;
  private bool nailArt_cyclone;
  private bool wallSlashing;
  private bool doubleJumped;
  public bool inAcid;
  private bool wallJumpedR;
  private bool wallJumpedL;
  public bool wallLocked;
  private float currentWalljumpSpeed;
  private float walljumpSpeedDecel;
  private int wallUnstickSteps;
  private bool recoilLarge;
  public float conveyorSpeed;
  public float conveyorSpeedV;
  private bool enteringVertically;
  private bool playingWallslideClip;
  private bool playedMantisClawClip;
  public bool exitedSuperDashing;
  public bool exitedQuake;
  private bool fallCheckFlagged;
  private int ledgeBufferSteps;
  private int headBumpSteps;
  private float nailChargeTime;
  public bool takeNoDamage;
  private bool joniBeam;
  public bool fadedSceneIn;
  private bool stopWalkingOut;
  private bool boundsChecking;
  private bool blockerFix;
  [SerializeField]
  private Vector2[] positionHistory;
  private bool tilemapTestActive;
  private Vector2 groundRayOriginC;
  private Vector2 groundRayOriginL;
  private Vector2 groundRayOriginR;
  private Coroutine takeDamageCoroutine;
  private Coroutine tilemapTestCoroutine;
  public AudioClip footstepsRunDust;
  public AudioClip footstepsRunGrass;
  public AudioClip footstepsRunBone;
  public AudioClip footstepsRunSpa;
  public AudioClip footstepsRunMetal;
  public AudioClip footstepsRunWater;
  public AudioClip footstepsWalkDust;
  public AudioClip footstepsWalkGrass;
  public AudioClip footstepsWalkBone;
  public AudioClip footstepsWalkSpa;
  public AudioClip footstepsWalkMetal;
  public AudioClip nailArtCharge;
  public AudioClip nailArtChargeComplete;
  public AudioClip blockerImpact;
  public AudioClip shadowDashClip;
  public AudioClip sharpShadowClip;
  public AudioClip doubleJumpClip;
  public AudioClip mantisClawClip;
  private GameObject slash;
  private NailSlash slashComponent;
  private PlayMakerFSM slashFsm;
  private GameObject runEffect;
  private GameObject backDash;
  private GameObject jumpEffect;
  private GameObject fallEffect;
  private GameObject dashEffect;
  private GameObject grubberFlyBeam;
  private GameObject hazardCorpe;
  public PlayMakerFSM vignetteFSM;
  public SpriteRenderer heroLight;
  public SpriteRenderer vignette;
  public PlayMakerFSM dashBurst;
  public PlayMakerFSM superDash;
  public PlayMakerFSM fsm_thornCounter;
  public PlayMakerFSM spellControl;
  public PlayMakerFSM fsm_fallTrail;
  public PlayMakerFSM fsm_orbitShield;
  public VibrationData softLandVibration;
  public VibrationData wallJumpVibration;
  public VibrationPlayer wallSlideVibrationPlayer;
  public VibrationData dashVibration;
  public VibrationData shadowDashVibration;
  public VibrationData doubleJumpVibration;
  public bool isHeroInPosition = true;
  private bool jumpReleaseQueueingEnabled;
  private static HeroController _instance;
  private const float PreventCastByDialogueEndDuration = 0.3f;
  private float preventCastByDialogueEndTimer;
  private Vector2 oldPos = Vector2.zero;

  public float fallTimer { get; private set; }

  public GeoCounter geoCounter { get; private set; }

  public PlayMakerFSM proxyFSM { get; private set; }

  public TransitionPoint sceneEntryGate { get; private set; }

  public event HeroController.HeroInPosition heroInPosition;

  public event HeroController.TakeDamageEvent OnTakenDamage;

  public event HeroController.HeroDeathEvent OnDeath;

  public bool IsDreamReturning
  {
    get
    {
      PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(this.gameObject, "Dream Return");
      if ((bool) (UnityEngine.Object) fsmOnGameObject)
      {
        FsmBool fsmBool = fsmOnGameObject.FsmVariables.FindFsmBool("Dream Returning");
        if (fsmBool != null)
          return fsmBool.Value;
      }
      return false;
    }
  }

  public static HeroController instance
  {
    get
    {
      HeroController silentInstance = HeroController.SilentInstance;
      if ((bool) (UnityEngine.Object) silentInstance)
        return silentInstance;
      Debug.LogError((object) "Couldn't find a Hero, make sure one exists in the scene.");
      return silentInstance;
    }
  }

  public static HeroController SilentInstance
  {
    get
    {
      if ((UnityEngine.Object) HeroController._instance == (UnityEngine.Object) null)
      {
        HeroController._instance = UnityEngine.Object.FindObjectOfType<HeroController>();
        if ((bool) (UnityEngine.Object) HeroController._instance && Application.isPlaying)
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) HeroController._instance.gameObject);
      }
      return HeroController._instance;
    }
  }

  public static HeroController UnsafeInstance => HeroController._instance;

  private void Awake()
  {
    if ((UnityEngine.Object) HeroController._instance == (UnityEngine.Object) null)
    {
      HeroController._instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else if ((UnityEngine.Object) this != (UnityEngine.Object) HeroController._instance)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
      return;
    }
    this.SetupGameRefs();
    this.SetupPools();
  }

  private void Start()
  {
    this.heroInPosition += (HeroController.HeroInPosition) (_param1 => this.isHeroInPosition = true);
    this.playerData = PlayerData.instance;
    this.ui = UIManager.instance;
    this.geoCounter = GameCameras.instance.geoCounter;
    if ((UnityEngine.Object) this.superDash == (UnityEngine.Object) null)
    {
      Debug.Log((object) "SuperDash came up null, locating manually");
      this.superDash = FSMUtility.LocateFSM(this.gameObject, "Superdash");
    }
    if ((UnityEngine.Object) this.fsm_thornCounter == (UnityEngine.Object) null)
    {
      Debug.Log((object) "Thorn Counter came up null, locating manually");
      this.fsm_thornCounter = FSMUtility.LocateFSM(this.transform.Find("Charm Effects").gameObject, "Thorn Counter");
    }
    if ((UnityEngine.Object) this.dashBurst == (UnityEngine.Object) null)
    {
      Debug.Log((object) "DashBurst came up null, locating manually");
      this.dashBurst = FSMUtility.GetFSM(this.transform.Find("Effects").Find("Dash Burst").gameObject);
    }
    if ((UnityEngine.Object) this.spellControl == (UnityEngine.Object) null)
    {
      Debug.Log((object) "SpellControl came up null, locating manually");
      this.spellControl = FSMUtility.LocateFSM(this.gameObject, "Spell Control");
    }
    this.nailChargeTime = !this.playerData.GetBool("equippedCharm_26") ? this.NAIL_CHARGE_TIME_DEFAULT : this.NAIL_CHARGE_TIME_CHARM;
    if (this.gm.IsGameplayScene())
    {
      this.isGameplayScene = true;
      this.vignette.enabled = true;
      if (this.heroInPosition != null)
        this.heroInPosition(false);
      this.FinishedEnteringScene();
    }
    else
    {
      this.isGameplayScene = false;
      this.transform.SetPositionY(-2000f);
      this.vignette.enabled = false;
      this.AffectedByGravity(false);
    }
    this.CharmUpdate();
    if ((bool) (UnityEngine.Object) this.acidDeathPrefab)
      ObjectPool.CreatePool(this.acidDeathPrefab, 1);
    if (!(bool) (UnityEngine.Object) this.spikeDeathPrefab)
      return;
    ObjectPool.CreatePool(this.spikeDeathPrefab, 1);
  }

  public void SceneInit()
  {
    if (!((UnityEngine.Object) this == (UnityEngine.Object) HeroController._instance))
      return;
    if (!(bool) (UnityEngine.Object) this.gm)
      this.gm = GameManager.instance;
    if (this.gm.IsGameplayScene())
    {
      this.isGameplayScene = true;
      HeroBox.inactive = false;
    }
    else
    {
      this.isGameplayScene = false;
      this.acceptingInput = false;
      this.SetState(ActorStates.no_input);
      this.transform.SetPositionY(-2000f);
      this.vignette.enabled = false;
      this.AffectedByGravity(false);
    }
    this.transform.SetPositionZ(0.004f);
    if (!this.blockerFix)
    {
      if (this.playerData.GetBool("killedBlocker"))
        this.gm.SetPlayerDataInt("killsBlocker", 0);
      this.blockerFix = true;
    }
    this.SetWalkZone(false);
  }

  private void Update()
  {
    ModHooks.OnHeroUpdate();
    this.orig_Update();
  }

  private void FixedUpdate()
  {
    if (this.cState.recoilingLeft || this.cState.recoilingRight)
    {
      if ((double) this.recoilSteps <= (double) this.RECOIL_HOR_STEPS)
        ++this.recoilSteps;
      else
        this.CancelRecoilHorizontal();
    }
    if (this.cState.dead)
      this.rb2d.velocity = new Vector2(0.0f, 0.0f);
    if (this.hero_state == ActorStates.hard_landing && !this.cState.onConveyor || this.hero_state == ActorStates.dash_landing)
      this.ResetMotion();
    else if (this.hero_state == ActorStates.no_input)
    {
      if (this.cState.transitioning)
      {
        if (this.transitionState == HeroTransitionState.EXITING_SCENE)
        {
          this.AffectedByGravity(false);
          if (!this.stopWalkingOut)
            this.rb2d.velocity = new Vector2(this.transition_vel.x, this.transition_vel.y + this.rb2d.velocity.y);
        }
        else if (this.transitionState == HeroTransitionState.ENTERING_SCENE)
          this.rb2d.velocity = this.transition_vel;
        else if (this.transitionState == HeroTransitionState.DROPPING_DOWN)
          this.rb2d.velocity = new Vector2(this.transition_vel.x, this.rb2d.velocity.y);
      }
      else if (this.cState.recoiling)
      {
        this.AffectedByGravity(false);
        this.rb2d.velocity = this.recoilVector;
      }
    }
    else if (this.hero_state != ActorStates.no_input)
    {
      if (this.hero_state == ActorStates.running)
      {
        if ((double) this.move_input > 0.0)
        {
          if (this.CheckForBump(CollisionSide.right))
            this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, this.BUMP_VELOCITY);
        }
        else if ((double) this.move_input < 0.0 && this.CheckForBump(CollisionSide.left))
          this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, this.BUMP_VELOCITY);
      }
      if (!this.cState.backDashing && !this.cState.dashing)
      {
        this.Move(this.move_input);
        if ((!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.cState.wallSliding && !this.wallLocked)
        {
          if ((double) this.move_input > 0.0 && !this.cState.facingRight)
          {
            this.FlipSprite();
            this.CancelAttack();
          }
          else if ((double) this.move_input < 0.0 && this.cState.facingRight)
          {
            this.FlipSprite();
            this.CancelAttack();
          }
        }
        if (this.cState.recoilingLeft)
        {
          float num = !this.recoilLarge ? this.RECOIL_HOR_VELOCITY : this.RECOIL_HOR_VELOCITY_LONG;
          this.rb2d.velocity = (double) this.rb2d.velocity.x <= -(double) num ? new Vector2(this.rb2d.velocity.x - num, this.rb2d.velocity.y) : new Vector2(-num, this.rb2d.velocity.y);
        }
        if (this.cState.recoilingRight)
        {
          float x = !this.recoilLarge ? this.RECOIL_HOR_VELOCITY : this.RECOIL_HOR_VELOCITY_LONG;
          this.rb2d.velocity = (double) this.rb2d.velocity.x >= (double) x ? new Vector2(this.rb2d.velocity.x + x, this.rb2d.velocity.y) : new Vector2(x, this.rb2d.velocity.y);
        }
      }
      if ((this.cState.lookingUp || this.cState.lookingDown) && (double) Mathf.Abs(this.move_input) > 0.60000002384185791)
        this.ResetLook();
      if (this.cState.jumping)
        this.Jump();
      if (this.cState.doubleJumping)
        this.DoubleJump();
      if (this.cState.dashing)
        this.Dash();
      if (this.cState.casting)
        this.rb2d.velocity = !this.cState.castRecoiling ? Vector2.zero : (!this.cState.facingRight ? new Vector2(this.CAST_RECOIL_VELOCITY, 0.0f) : new Vector2(-this.CAST_RECOIL_VELOCITY, 0.0f));
      if (this.cState.bouncing)
        this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, this.BOUNCE_VELOCITY);
      int num1 = this.cState.shroomBouncing ? 1 : 0;
      if (this.wallLocked)
      {
        if (this.wallJumpedR)
          this.rb2d.velocity = new Vector2(this.currentWalljumpSpeed, this.rb2d.velocity.y);
        else if (this.wallJumpedL)
          this.rb2d.velocity = new Vector2(-this.currentWalljumpSpeed, this.rb2d.velocity.y);
        ++this.wallLockSteps;
        if (this.wallLockSteps > this.WJLOCK_STEPS_LONG)
          this.wallLocked = false;
        this.currentWalljumpSpeed -= this.walljumpSpeedDecel;
      }
      if (this.cState.wallSliding)
      {
        if (this.wallSlidingL && this.inputHandler.inputActions.right.IsPressed)
          ++this.wallUnstickSteps;
        else if (this.wallSlidingR && this.inputHandler.inputActions.left.IsPressed)
          ++this.wallUnstickSteps;
        else
          this.wallUnstickSteps = 0;
        if (this.wallUnstickSteps >= this.WALL_STICKY_STEPS)
          this.CancelWallsliding();
        if (this.wallSlidingL)
        {
          if (!this.CheckStillTouchingWall(CollisionSide.left))
          {
            this.FlipSprite();
            this.CancelWallsliding();
          }
        }
        else if (this.wallSlidingR && !this.CheckStillTouchingWall(CollisionSide.right))
        {
          this.FlipSprite();
          this.CancelWallsliding();
        }
      }
    }
    if ((double) this.rb2d.velocity.y < -(double) this.MAX_FALL_VELOCITY && !this.inAcid && !this.controlReqlinquished && !this.cState.shadowDashing && !this.cState.spellQuake)
      this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, -this.MAX_FALL_VELOCITY);
    if (this.jumpQueuing)
      ++this.jumpQueueSteps;
    if (this.doubleJumpQueuing)
      ++this.doubleJumpQueueSteps;
    if (this.dashQueuing)
      ++this.dashQueueSteps;
    if (this.attackQueuing)
      ++this.attackQueueSteps;
    if (this.cState.wallSliding && !this.cState.onConveyorV)
    {
      if ((double) this.rb2d.velocity.y > (double) this.WALLSLIDE_SPEED)
      {
        this.rb2d.velocity = (Vector2) new Vector3(this.rb2d.velocity.x, this.rb2d.velocity.y - this.WALLSLIDE_DECEL);
        if ((double) this.rb2d.velocity.y < (double) this.WALLSLIDE_SPEED)
          this.rb2d.velocity = (Vector2) new Vector3(this.rb2d.velocity.x, this.WALLSLIDE_SPEED);
      }
      if ((double) this.rb2d.velocity.y < (double) this.WALLSLIDE_SPEED)
      {
        this.rb2d.velocity = (Vector2) new Vector3(this.rb2d.velocity.x, this.rb2d.velocity.y + this.WALLSLIDE_DECEL);
        if ((double) this.rb2d.velocity.y < (double) this.WALLSLIDE_SPEED)
          this.rb2d.velocity = (Vector2) new Vector3(this.rb2d.velocity.x, this.WALLSLIDE_SPEED);
      }
    }
    if (this.nailArt_cyclone)
      this.rb2d.velocity = !this.inputHandler.inputActions.right.IsPressed || this.inputHandler.inputActions.left.IsPressed ? (!this.inputHandler.inputActions.left.IsPressed || this.inputHandler.inputActions.right.IsPressed ? (Vector2) new Vector3(0.0f, this.rb2d.velocity.y) : (Vector2) new Vector3(-this.CYCLONE_HORIZONTAL_SPEED, this.rb2d.velocity.y)) : (Vector2) new Vector3(this.CYCLONE_HORIZONTAL_SPEED, this.rb2d.velocity.y);
    if (this.cState.swimming)
    {
      this.rb2d.velocity = (Vector2) new Vector3(this.rb2d.velocity.x, this.rb2d.velocity.y + this.SWIM_ACCEL);
      if ((double) this.rb2d.velocity.y > (double) this.SWIM_MAX_SPEED)
        this.rb2d.velocity = (Vector2) new Vector3(this.rb2d.velocity.x, this.SWIM_MAX_SPEED);
    }
    if (this.cState.superDashOnWall && !this.cState.onConveyorV)
      this.rb2d.velocity = (Vector2) new Vector3(0.0f, 0.0f);
    if (this.cState.onConveyor && (this.cState.onGround && !this.cState.superDashing || this.hero_state == ActorStates.hard_landing))
    {
      if (this.cState.freezeCharge || this.hero_state == ActorStates.hard_landing || this.controlReqlinquished)
        this.rb2d.velocity = (Vector2) new Vector3(0.0f, 0.0f);
      this.rb2d.velocity = new Vector2(this.rb2d.velocity.x + this.conveyorSpeed, this.rb2d.velocity.y);
    }
    if (this.cState.inConveyorZone)
    {
      if (this.cState.freezeCharge || this.hero_state == ActorStates.hard_landing)
        this.rb2d.velocity = (Vector2) new Vector3(0.0f, 0.0f);
      this.rb2d.velocity = new Vector2(this.rb2d.velocity.x + this.conveyorSpeed, this.rb2d.velocity.y);
      this.superDash.SendEvent("SLOPE CANCEL");
    }
    if (this.cState.slidingLeft && (double) this.rb2d.velocity.x > -5.0)
      this.rb2d.velocity = new Vector2(-5f, this.rb2d.velocity.y);
    if (this.landingBufferSteps > 0)
      --this.landingBufferSteps;
    if (this.ledgeBufferSteps > 0)
      --this.ledgeBufferSteps;
    if (this.headBumpSteps > 0)
      --this.headBumpSteps;
    if (this.jumpReleaseQueueSteps > 0)
      --this.jumpReleaseQueueSteps;
    this.positionHistory[1] = this.positionHistory[0];
    this.positionHistory[0] = (Vector2) this.transform.position;
    this.cState.wasOnGround = this.cState.onGround;
  }

  private void Update10()
  {
    if (this.isGameplayScene)
      this.OutOfBoundsCheck();
    double scaleX = (double) this.transform.GetScaleX();
    if (scaleX < -1.0)
      this.transform.SetScaleX(-1f);
    if (scaleX > 1.0)
      this.transform.SetScaleX(1f);
    if ((double) this.transform.position.z == 0.0040000001899898052)
      return;
    this.transform.SetPositionZ(0.004f);
  }

  private void OnLevelUnload()
  {
    if (!((UnityEngine.Object) this.transform.parent != (UnityEngine.Object) null))
      return;
    this.SetHeroParent((Transform) null);
  }

  private void OnDisable()
  {
    if (!((UnityEngine.Object) this.gm != (UnityEngine.Object) null))
      return;
    this.gm.UnloadingLevel -= new GameManager.UnloadLevel(this.OnLevelUnload);
  }

  private void Move(float move_direction)
  {
    if (this.cState.onGround)
      this.SetState(ActorStates.grounded);
    if (!this.acceptingInput || this.cState.wallSliding)
      return;
    if (this.cState.inWalkZone)
      this.rb2d.velocity = new Vector2(move_direction * this.WALK_SPEED, this.rb2d.velocity.y);
    else if (this.inAcid)
      this.rb2d.velocity = new Vector2(move_direction * this.UNDERWATER_SPEED, this.rb2d.velocity.y);
    else if (this.playerData.GetBool("equippedCharm_37") && this.cState.onGround && this.playerData.GetBool("equippedCharm_31"))
      this.rb2d.velocity = new Vector2(move_direction * this.RUN_SPEED_CH_COMBO, this.rb2d.velocity.y);
    else if (this.playerData.GetBool("equippedCharm_37") && this.cState.onGround)
      this.rb2d.velocity = new Vector2(move_direction * this.RUN_SPEED_CH, this.rb2d.velocity.y);
    else
      this.rb2d.velocity = new Vector2(move_direction * this.RUN_SPEED, this.rb2d.velocity.y);
  }

  private void Jump()
  {
    if (this.jump_steps <= this.JUMP_STEPS)
    {
      this.rb2d.velocity = !this.inAcid ? new Vector2(this.rb2d.velocity.x, this.JUMP_SPEED) : new Vector2(this.rb2d.velocity.x, this.JUMP_SPEED_UNDERWATER);
      ++this.jump_steps;
      ++this.jumped_steps;
      this.ledgeBufferSteps = 0;
    }
    else
      this.CancelJump();
  }

  private void DoubleJump()
  {
    if (this.doubleJump_steps <= this.DOUBLE_JUMP_STEPS)
    {
      if (this.doubleJump_steps > 3)
        this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, this.JUMP_SPEED * 1.1f);
      ++this.doubleJump_steps;
    }
    else
      this.CancelDoubleJump();
    if (!this.cState.onGround)
      return;
    this.CancelDoubleJump();
  }

  public void Attack(AttackDirection attackDir)
  {
    ModHooks.OnAttack(attackDir);
    if ((double) Time.timeSinceLevelLoad - (double) this.altAttackTime > (double) this.ALT_ATTACK_RESET)
      this.cState.altAttack = false;
    this.cState.attacking = true;
    this.attackDuration = !this.playerData.GetBool("equippedCharm_32") ? this.ATTACK_DURATION : this.ATTACK_DURATION_CH;
    if (this.cState.wallSliding)
    {
      this.wallSlashing = true;
      this.slashComponent = this.wallSlash;
      this.slashFsm = this.wallSlashFsm;
    }
    else
    {
      this.wallSlashing = false;
      switch (attackDir)
      {
        case AttackDirection.normal:
          if (!this.cState.altAttack)
          {
            this.slashComponent = this.normalSlash;
            this.slashFsm = this.normalSlashFsm;
            this.cState.altAttack = true;
          }
          else
          {
            this.slashComponent = this.alternateSlash;
            this.slashFsm = this.alternateSlashFsm;
            this.cState.altAttack = false;
          }
          if (this.playerData.GetBool("equippedCharm_35"))
          {
            if (this.playerData.GetInt("health") == this.playerData.GetInt("maxHealth") && !this.playerData.GetBool("equippedCharm_27") || this.joniBeam && this.playerData.GetBool("equippedCharm_27"))
            {
              this.grubberFlyBeam = (double) this.transform.localScale.x >= 0.0 ? this.grubberFlyBeamPrefabL.Spawn(this.transform.position) : this.grubberFlyBeamPrefabR.Spawn(this.transform.position);
              if (this.playerData.GetBool("equippedCharm_13"))
                this.grubberFlyBeam.transform.SetScaleY(this.MANTIS_CHARM_SCALE);
              else
                this.grubberFlyBeam.transform.SetScaleY(1f);
            }
            if (this.playerData.GetInt("health") == 1 && this.playerData.GetBool("equippedCharm_6") && this.playerData.GetInt("healthBlue") < 1)
            {
              this.grubberFlyBeam = (double) this.transform.localScale.x >= 0.0 ? this.grubberFlyBeamPrefabL_fury.Spawn(this.transform.position) : this.grubberFlyBeamPrefabR_fury.Spawn(this.transform.position);
              if (this.playerData.GetBool("equippedCharm_13"))
              {
                this.grubberFlyBeam.transform.SetScaleY(this.MANTIS_CHARM_SCALE);
                break;
              }
              this.grubberFlyBeam.transform.SetScaleY(1f);
              break;
            }
            break;
          }
          break;
        case AttackDirection.upward:
          this.slashComponent = this.upSlash;
          this.slashFsm = this.upSlashFsm;
          this.cState.upAttacking = true;
          if (this.playerData.GetBool("equippedCharm_35"))
          {
            if (this.playerData.GetInt("health") == this.playerData.GetInt("maxHealth") && !this.playerData.GetBool("equippedCharm_27") || this.joniBeam && this.playerData.GetBool("equippedCharm_27"))
            {
              this.grubberFlyBeam = this.grubberFlyBeamPrefabU.Spawn(this.transform.position);
              this.grubberFlyBeam.transform.SetScaleY(this.transform.localScale.x);
              this.grubberFlyBeam.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 270f);
              if (this.playerData.GetBool("equippedCharm_13"))
                this.grubberFlyBeam.transform.SetScaleY(this.grubberFlyBeam.transform.localScale.y * this.MANTIS_CHARM_SCALE);
            }
            if (this.playerData.GetInt("health") == 1 && this.playerData.GetBool("equippedCharm_6") && this.playerData.GetInt("healthBlue") < 1)
            {
              this.grubberFlyBeam = this.grubberFlyBeamPrefabU_fury.Spawn(this.transform.position);
              this.grubberFlyBeam.transform.SetScaleY(this.transform.localScale.x);
              this.grubberFlyBeam.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 270f);
              if (this.playerData.GetBool("equippedCharm_13"))
              {
                this.grubberFlyBeam.transform.SetScaleY(this.grubberFlyBeam.transform.localScale.y * this.MANTIS_CHARM_SCALE);
                break;
              }
              break;
            }
            break;
          }
          break;
        case AttackDirection.downward:
          this.slashComponent = this.downSlash;
          this.slashFsm = this.downSlashFsm;
          this.cState.downAttacking = true;
          if (this.playerData.GetBool("equippedCharm_35"))
          {
            if (this.playerData.GetInt("health") == this.playerData.GetInt("maxHealth") && !this.playerData.GetBool("equippedCharm_27") || this.joniBeam && this.playerData.GetBool("equippedCharm_27"))
            {
              this.grubberFlyBeam = this.grubberFlyBeamPrefabD.Spawn(this.transform.position);
              this.grubberFlyBeam.transform.SetScaleY(this.transform.localScale.x);
              this.grubberFlyBeam.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 90f);
              if (this.playerData.GetBool("equippedCharm_13"))
                this.grubberFlyBeam.transform.SetScaleY(this.grubberFlyBeam.transform.localScale.y * this.MANTIS_CHARM_SCALE);
            }
            if (this.playerData.GetInt("health") == 1 && this.playerData.GetBool("equippedCharm_6") && this.playerData.GetInt("healthBlue") < 1)
            {
              this.grubberFlyBeam = this.grubberFlyBeamPrefabD_fury.Spawn(this.transform.position);
              this.grubberFlyBeam.transform.SetScaleY(this.transform.localScale.x);
              this.grubberFlyBeam.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 90f);
              if (this.playerData.GetBool("equippedCharm_13"))
              {
                this.grubberFlyBeam.transform.SetScaleY(this.grubberFlyBeam.transform.localScale.y * this.MANTIS_CHARM_SCALE);
                break;
              }
              break;
            }
            break;
          }
          break;
      }
    }
    if (this.cState.wallSliding)
      this.slashFsm.FsmVariables.GetFsmFloat("direction").Value = !this.cState.facingRight ? 0.0f : 180f;
    else if (attackDir == AttackDirection.normal && this.cState.facingRight)
      this.slashFsm.FsmVariables.GetFsmFloat("direction").Value = 0.0f;
    else if (attackDir == AttackDirection.normal && !this.cState.facingRight)
    {
      this.slashFsm.FsmVariables.GetFsmFloat("direction").Value = 180f;
    }
    else
    {
      switch (attackDir)
      {
        case AttackDirection.upward:
          this.slashFsm.FsmVariables.GetFsmFloat("direction").Value = 90f;
          break;
        case AttackDirection.downward:
          this.slashFsm.FsmVariables.GetFsmFloat("direction").Value = 270f;
          break;
      }
    }
    this.altAttackTime = Time.timeSinceLevelLoad;
    ModHooks.AfterAttack(attackDir);
    if (!this.cState.attacking)
      return;
    this.slashComponent.StartSlash();
    if (!this.playerData.GetBool("equippedCharm_38"))
      return;
    this.fsm_orbitShield.SendEvent("SLASH");
  }

  private void Dash()
  {
    this.AffectedByGravity(false);
    this.ResetHardLandingTimer();
    if ((double) this.dash_timer > (double) this.DASH_TIME)
    {
      this.FinishedDashing();
    }
    else
    {
      this.rb2d.velocity = ModHooks.DashVelocityChange(this.OrigDashVector());
      this.dash_timer += Time.deltaTime;
    }
  }

  private void BackDash()
  {
  }

  private void ShadowDash()
  {
  }

  private void SuperDash()
  {
  }

  public void FaceRight()
  {
    this.cState.facingRight = true;
    this.transform.localScale = this.transform.localScale with
    {
      x = -1f
    };
  }

  public void FaceLeft()
  {
    this.cState.facingRight = false;
    this.transform.localScale = this.transform.localScale with
    {
      x = 1f
    };
  }

  public void StartMPDrain(float time)
  {
    this.orig_StartMPDrain(time);
    this.focusMP_amount *= ModHooks.OnFocusCost();
  }

  public void StopMPDrain() => this.drainMP = false;

  public void SetBackOnGround() => this.cState.onGround = true;

  public void SetStartWithWallslide() => this.startWithWallslide = true;

  public void SetStartWithJump() => this.startWithJump = true;

  public void SetStartWithFullJump() => this.startWithFullJump = true;

  public void SetStartWithDash() => this.startWithDash = true;

  public void SetStartWithAttack() => this.startWithAttack = true;

  public void SetSuperDashExit() => this.exitedSuperDashing = true;

  public void SetQuakeExit() => this.exitedQuake = true;

  public void SetTakeNoDamage() => this.takeNoDamage = true;

  public void EndTakeNoDamage() => this.takeNoDamage = false;

  public void SetHeroParent(Transform newParent)
  {
    this.transform.parent = newParent;
    if (!((UnityEngine.Object) newParent == (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
  }

  public void IsSwimming() => this.cState.swimming = true;

  public void NotSwimming() => this.cState.swimming = false;

  public void EnableRenderer() => this.renderer.enabled = true;

  public void ResetAirMoves()
  {
    this.doubleJumped = false;
    this.airDashed = false;
  }

  public void SetConveyorSpeed(float speed) => this.conveyorSpeed = speed;

  public void SetConveyorSpeedV(float speed) => this.conveyorSpeedV = speed;

  public void EnterWithoutInput(bool flag) => this.enterWithoutInput = flag;

  public void SetDarkness(int darkness)
  {
    if (darkness > 0 && this.playerData.GetBool("hasLantern"))
      this.wieldingLantern = true;
    else
      this.wieldingLantern = false;
  }

  public void CancelHeroJump()
  {
    if (!this.cState.jumping)
      return;
    this.CancelJump();
    this.CancelDoubleJump();
    if ((double) this.rb2d.velocity.y <= 0.0)
      return;
    this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, 0.0f);
  }

  public void CharmUpdate()
  {
    this.orig_CharmUpdate();
    ModHooks.OnCharmUpdate(this.playerData, this);
    this.playerData.UpdateBlueHealth();
  }

  public void checkEnvironment()
  {
    if (this.playerData.GetInt("environmentType") == 0)
    {
      this.footStepsRunAudioSource.clip = this.footstepsRunDust;
      this.footStepsWalkAudioSource.clip = this.footstepsWalkDust;
    }
    else if (this.playerData.GetInt("environmentType") == 1)
    {
      this.footStepsRunAudioSource.clip = this.footstepsRunGrass;
      this.footStepsWalkAudioSource.clip = this.footstepsWalkGrass;
    }
    else if (this.playerData.GetInt("environmentType") == 2)
    {
      this.footStepsRunAudioSource.clip = this.footstepsRunBone;
      this.footStepsWalkAudioSource.clip = this.footstepsWalkBone;
    }
    else if (this.playerData.GetInt("environmentType") == 3)
    {
      this.footStepsRunAudioSource.clip = this.footstepsRunSpa;
      this.footStepsWalkAudioSource.clip = this.footstepsWalkSpa;
    }
    else if (this.playerData.GetInt("environmentType") == 4)
    {
      this.footStepsRunAudioSource.clip = this.footstepsRunMetal;
      this.footStepsWalkAudioSource.clip = this.footstepsWalkMetal;
    }
    else if (this.playerData.GetInt("environmentType") == 6)
    {
      this.footStepsRunAudioSource.clip = this.footstepsRunWater;
      this.footStepsWalkAudioSource.clip = this.footstepsRunWater;
    }
    else
    {
      if (this.playerData.GetInt("environmentType") != 7)
        return;
      this.footStepsRunAudioSource.clip = this.footstepsRunGrass;
      this.footStepsWalkAudioSource.clip = this.footstepsWalkGrass;
    }
  }

  public void SetBenchRespawn(
    string spawnMarker,
    string sceneName,
    int spawnType,
    bool facingRight)
  {
    this.playerData.SetBenchRespawn(spawnMarker, sceneName, spawnType, facingRight);
  }

  public void SetHazardRespawn(Vector3 position, bool facingRight)
  {
    this.playerData.SetHazardRespawn(position, facingRight);
  }

  public void AddGeo(int amount)
  {
    this.playerData.AddGeo(amount);
    this.geoCounter.AddGeo(amount);
  }

  public void ToZero() => this.geoCounter.ToZero();

  public void AddGeoQuietly(int amount) => this.playerData.AddGeo(amount);

  public void AddGeoToCounter(int amount) => this.geoCounter.AddGeo(amount);

  public void TakeGeo(int amount)
  {
    this.playerData.TakeGeo(amount);
    this.geoCounter.TakeGeo(amount);
  }

  public void UpdateGeo() => this.geoCounter.UpdateGeo();

  public bool CanInput() => this.acceptingInput;

  public bool CanTalk()
  {
    bool flag = false;
    if (this.CanInput() && this.hero_state != ActorStates.no_input && !this.controlReqlinquished && this.cState.onGround && !this.cState.attacking && !this.cState.dashing)
      flag = true;
    return flag;
  }

  public void FlipSprite()
  {
    this.cState.facingRight = !this.cState.facingRight;
    Vector3 localScale = this.transform.localScale;
    localScale.x *= -1f;
    this.transform.localScale = localScale;
  }

  public void NailParry() => this.parryInvulnTimer = this.INVUL_TIME_PARRY;

  public void NailParryRecover()
  {
    this.attackDuration = 0.0f;
    this.attack_cooldown = 0.0f;
    this.CancelAttack();
  }

  public void QuakeInvuln() => this.parryInvulnTimer = this.INVUL_TIME_QUAKE;

  public void CancelParryInvuln() => this.parryInvulnTimer = 0.0f;

  public void CycloneInvuln() => this.parryInvulnTimer = this.INVUL_TIME_CYCLONE;

  public void SetWieldingLantern(bool set) => this.wieldingLantern = set;

  public void TakeDamage(
    GameObject go,
    CollisionSide damageSide,
    int damageAmount,
    int hazardType)
  {
    damageAmount = ModHooks.OnTakeDamage(ref hazardType, damageAmount);
    bool spawnDamageEffect = true;
    if (damageAmount <= 0)
      return;
    if (BossSceneController.IsBossScene)
    {
      switch (BossSceneController.Instance.BossLevel)
      {
        case 1:
          damageAmount *= 2;
          break;
        case 2:
          damageAmount = 9999;
          break;
      }
    }
    if (this.CanTakeDamage())
    {
      if (this.damageMode == DamageMode.HAZARD_ONLY && hazardType == 1 || this.cState.shadowDashing && hazardType == 1 || (double) this.parryInvulnTimer > 0.0 && hazardType == 1)
        return;
      VibrationManager.GetMixer()?.StopAllEmissionsWithTag("heroAction");
      bool flag = false;
      if (this.carefreeShieldEquipped && hazardType == 1)
      {
        if (this.hitsSinceShielded > 7)
          this.hitsSinceShielded = 7;
        switch (this.hitsSinceShielded)
        {
          case 1:
            if ((double) UnityEngine.Random.Range(1, 100) <= 10.0)
            {
              flag = true;
              break;
            }
            break;
          case 2:
            if ((double) UnityEngine.Random.Range(1, 100) <= 20.0)
            {
              flag = true;
              break;
            }
            break;
          case 3:
            if ((double) UnityEngine.Random.Range(1, 100) <= 30.0)
            {
              flag = true;
              break;
            }
            break;
          case 4:
            if ((double) UnityEngine.Random.Range(1, 100) <= 50.0)
            {
              flag = true;
              break;
            }
            break;
          case 5:
            if ((double) UnityEngine.Random.Range(1, 100) <= 70.0)
            {
              flag = true;
              break;
            }
            break;
          case 6:
            if ((double) UnityEngine.Random.Range(1, 100) <= 80.0)
            {
              flag = true;
              break;
            }
            break;
          case 7:
            if ((double) UnityEngine.Random.Range(1, 100) <= 90.0)
            {
              flag = true;
              break;
            }
            break;
          default:
            flag = false;
            break;
        }
        if (flag)
        {
          this.hitsSinceShielded = 0;
          this.carefreeShield.SetActive(true);
          damageAmount = 0;
          spawnDamageEffect = false;
        }
        else
          ++this.hitsSinceShielded;
      }
      if (this.playerData.GetBool("equippedCharm_5") && this.playerData.GetInt("blockerHits") > 0 && hazardType == 1 && this.cState.focusing && !flag)
      {
        this.proxyFSM.SendEvent("HeroCtrl-TookBlockerHit");
        this.audioSource.PlayOneShot(this.blockerImpact, 1f);
        spawnDamageEffect = false;
        damageAmount = 0;
      }
      else
        this.proxyFSM.SendEvent("HeroCtrl-HeroDamaged");
      this.CancelAttack();
      if (this.cState.wallSliding)
      {
        this.cState.wallSliding = false;
        this.wallSlideVibrationPlayer.Stop();
      }
      if (this.cState.touchingWall)
        this.cState.touchingWall = false;
      if (this.cState.recoilingLeft || this.cState.recoilingRight)
        this.CancelRecoilHorizontal();
      if (this.cState.bouncing)
      {
        this.CancelBounce();
        this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, 0.0f);
      }
      if (this.cState.shroomBouncing)
      {
        this.CancelBounce();
        this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, 0.0f);
      }
      if (!flag)
        this.audioCtrl.PlaySound(HeroSounds.TAKE_HIT);
      damageAmount = ModHooks.AfterTakeDamage(hazardType, damageAmount);
      if (!this.takeNoDamage && !this.playerData.GetBool("invinciTest"))
      {
        if (this.playerData.GetBool("overcharmed"))
          this.playerData.TakeHealth(damageAmount * 2);
        else
          this.playerData.TakeHealth(damageAmount);
      }
      if (this.playerData.GetBool("equippedCharm_3") && damageAmount > 0)
      {
        if (this.playerData.GetBool("equippedCharm_35"))
          this.AddMPCharge(this.GRUB_SOUL_MP_COMBO);
        else
          this.AddMPCharge(this.GRUB_SOUL_MP);
      }
      if (this.joniBeam && damageAmount > 0)
        this.joniBeam = false;
      if (this.cState.nailCharging || (double) this.nailChargeTimer != 0.0)
      {
        this.cState.nailCharging = false;
        this.nailChargeTimer = 0.0f;
      }
      if (damageAmount > 0 && this.OnTakenDamage != null)
        this.OnTakenDamage();
      if (this.playerData.GetInt("health") == 0)
      {
        this.StartCoroutine((IEnumerator) this.Die());
      }
      else
      {
        switch (hazardType)
        {
          case 2:
            this.StartCoroutine((IEnumerator) this.DieFromHazard(HazardType.SPIKES, !((UnityEngine.Object) go != (UnityEngine.Object) null) ? 0.0f : go.transform.rotation.z));
            break;
          case 3:
            this.StartCoroutine((IEnumerator) this.DieFromHazard(HazardType.ACID, 0.0f));
            break;
          case 4:
            Debug.Log((object) "Lava death");
            break;
          case 5:
            this.StartCoroutine((IEnumerator) this.DieFromHazard(HazardType.PIT, 0.0f));
            break;
          default:
            this.StartCoroutine((IEnumerator) this.StartRecoil(damageSide, spawnDamageEffect, damageAmount));
            break;
        }
      }
    }
    else
    {
      if (!this.cState.invulnerable || this.cState.hazardDeath || this.playerData.GetBool("isInvincible"))
        return;
      switch (hazardType)
      {
        case 2:
          if (!this.takeNoDamage)
          {
            damageAmount = ModHooks.AfterTakeDamage(hazardType, damageAmount);
            this.playerData.TakeHealth(damageAmount);
          }
          this.proxyFSM.SendEvent("HeroCtrl-HeroDamaged");
          if (this.playerData.GetInt("health") == 0)
          {
            this.StartCoroutine((IEnumerator) this.Die());
            break;
          }
          this.audioCtrl.PlaySound(HeroSounds.TAKE_HIT);
          this.StartCoroutine((IEnumerator) this.DieFromHazard(HazardType.SPIKES, !((UnityEngine.Object) go != (UnityEngine.Object) null) ? 0.0f : go.transform.rotation.z));
          break;
        case 3:
          damageAmount = ModHooks.AfterTakeDamage(hazardType, damageAmount);
          this.playerData.TakeHealth(damageAmount);
          this.proxyFSM.SendEvent("HeroCtrl-HeroDamaged");
          if (this.playerData.GetInt("health") == 0)
          {
            this.StartCoroutine((IEnumerator) this.Die());
            break;
          }
          this.StartCoroutine((IEnumerator) this.DieFromHazard(HazardType.ACID, 0.0f));
          break;
        case 4:
          Debug.Log((object) "Lava damage");
          break;
      }
    }
  }

  public string GetEntryGateName()
  {
    return (UnityEngine.Object) this.sceneEntryGate != (UnityEngine.Object) null ? this.sceneEntryGate.name : "";
  }

  public void AddMPCharge(int amount)
  {
    int num = this.playerData.GetInt("MPReserve");
    this.playerData.AddMPCharge(amount);
    GameCameras.instance.soulOrbFSM.SendEvent("MP GAIN");
    if (this.playerData.GetInt("MPReserve") == num || !(bool) (UnityEngine.Object) this.gm || !(bool) (UnityEngine.Object) this.gm.soulVessel_fsm)
      return;
    this.gm.soulVessel_fsm.SendEvent("MP RESERVE UP");
  }

  public void SoulGain()
  {
    int num1;
    if (this.playerData.GetInt("MPCharge") < this.playerData.GetInt("maxMP"))
    {
      num1 = 11;
      if (this.playerData.GetBool("equippedCharm_20"))
        num1 += 3;
      if (this.playerData.GetBool("equippedCharm_21"))
        num1 += 8;
    }
    else
    {
      num1 = 6;
      if (this.playerData.GetBool("equippedCharm_20"))
        num1 += 2;
      if (this.playerData.GetBool("equippedCharm_21"))
        num1 += 6;
    }
    int num2 = this.playerData.GetInt("MPReserve");
    this.playerData.AddMPCharge(ModHooks.OnSoulGain(num1));
    GameCameras.instance.soulOrbFSM.SendEvent("MP GAIN");
    if (this.playerData.GetInt("MPReserve") == num2)
      return;
    this.gm.soulVessel_fsm.SendEvent("MP RESERVE UP");
  }

  public void AddMPChargeSpa(int amount) => this.TryAddMPChargeSpa(amount);

  public bool TryAddMPChargeSpa(int amount)
  {
    int num1 = this.playerData.GetInt("MPReserve");
    int num2 = this.playerData.AddMPCharge(amount) ? 1 : 0;
    this.gm.soulOrb_fsm.SendEvent("MP GAIN SPA");
    if (this.playerData.GetInt("MPReserve") == num1)
      return num2 != 0;
    this.gm.soulVessel_fsm.SendEvent("MP RESERVE UP");
    return num2 != 0;
  }

  public void SetMPCharge(int amount)
  {
    this.playerData.SetIntSwappedArgs(amount, "MPCharge");
    GameCameras.instance.soulOrbFSM.SendEvent("MP SET");
  }

  public void TakeMP(int amount)
  {
    if (this.playerData.GetInt("MPCharge") <= 0)
      return;
    this.playerData.TakeMP(amount);
    if (amount <= 1)
      return;
    GameCameras.instance.soulOrbFSM.SendEvent("MP LOSE");
  }

  public void TakeMPQuick(int amount)
  {
    if (this.playerData.GetInt("MPCharge") <= 0)
      return;
    this.playerData.TakeMP(amount);
    if (amount <= 1)
      return;
    GameCameras.instance.soulOrbFSM.SendEvent("MP DRAIN");
  }

  public void TakeReserveMP(int amount)
  {
    this.playerData.TakeReserveMP(amount);
    this.gm.soulVessel_fsm.SendEvent("MP RESERVE DOWN");
  }

  public void AddHealth(int amount)
  {
    this.playerData.AddHealth(amount);
    this.proxyFSM.SendEvent("HeroCtrl-Healed");
  }

  public void TakeHealth(int amount)
  {
    this.playerData.TakeHealth(amount);
    this.proxyFSM.SendEvent("HeroCtrl-HeroDamaged");
  }

  public void MaxHealth()
  {
    this.proxyFSM.SendEvent("HeroCtrl-MaxHealth");
    this.playerData.MaxHealth();
  }

  public void MaxHealthKeepBlue()
  {
    int num = this.playerData.GetInt("healthBlue");
    this.playerData.MaxHealth();
    this.playerData.SetIntSwappedArgs(num, "healthBlue");
    this.proxyFSM.SendEvent("HeroCtrl-Healed");
  }

  public void AddToMaxHealth(int amount)
  {
    this.playerData.AddToMaxHealth(amount);
    this.gm.AwardAchievement("PROTECTED");
    if (this.playerData.GetInt("maxHealthBase") != this.playerData.GetInt("maxHealthCap"))
      return;
    this.gm.AwardAchievement("MASKED");
  }

  public void ClearMP() => this.playerData.ClearMP();

  public void ClearMPSendEvents()
  {
    this.ClearMP();
    GameManager.instance.soulOrb_fsm.SendEvent("MP LOSE");
    GameManager.instance.soulVessel_fsm.SendEvent("MP RESERVE DOWN");
  }

  public void AddToMaxMPReserve(int amount)
  {
    this.playerData.AddToMaxMPReserve(amount);
    this.gm.AwardAchievement("SOULFUL");
    if (this.playerData.GetInt("MPReserveMax") != this.playerData.GetInt("MPReserveCap"))
      return;
    this.gm.AwardAchievement("WORLDSOUL");
  }

  public void Bounce()
  {
    if (this.cState.bouncing || this.cState.shroomBouncing || this.controlReqlinquished)
      return;
    this.doubleJumped = false;
    this.airDashed = false;
    this.cState.bouncing = true;
  }

  public void BounceHigh()
  {
    if (this.cState.bouncing || this.controlReqlinquished)
      return;
    this.doubleJumped = false;
    this.airDashed = false;
    this.cState.bouncing = true;
    this.bounceTimer = -0.03f;
    this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, this.BOUNCE_VELOCITY);
  }

  public void ShroomBounce()
  {
    this.doubleJumped = false;
    this.airDashed = false;
    this.cState.bouncing = false;
    this.cState.shroomBouncing = true;
    this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, this.SHROOM_BOUNCE_VELOCITY);
  }

  public void RecoilLeft()
  {
    if (this.cState.recoilingLeft || this.cState.recoilingRight || this.playerData.GetBool("equippedCharm_14") || this.controlReqlinquished)
      return;
    this.CancelDash();
    this.recoilSteps = 0;
    this.cState.recoilingLeft = true;
    this.cState.recoilingRight = false;
    this.recoilLarge = false;
    this.rb2d.velocity = new Vector2(-this.RECOIL_HOR_VELOCITY, this.rb2d.velocity.y);
  }

  public void RecoilRight()
  {
    if (this.cState.recoilingLeft || this.cState.recoilingRight || this.playerData.GetBool("equippedCharm_14") || this.controlReqlinquished)
      return;
    this.CancelDash();
    this.recoilSteps = 0;
    this.cState.recoilingRight = true;
    this.cState.recoilingLeft = false;
    this.recoilLarge = false;
    this.rb2d.velocity = new Vector2(this.RECOIL_HOR_VELOCITY, this.rb2d.velocity.y);
  }

  public void RecoilRightLong()
  {
    if (this.cState.recoilingLeft || this.cState.recoilingRight || this.controlReqlinquished)
      return;
    this.CancelDash();
    this.ResetAttacks();
    this.recoilSteps = 0;
    this.cState.recoilingRight = true;
    this.cState.recoilingLeft = false;
    this.recoilLarge = true;
    this.rb2d.velocity = new Vector2(this.RECOIL_HOR_VELOCITY_LONG, this.rb2d.velocity.y);
  }

  public void RecoilLeftLong()
  {
    if (this.cState.recoilingLeft || this.cState.recoilingRight || this.controlReqlinquished)
      return;
    this.CancelDash();
    this.ResetAttacks();
    this.recoilSteps = 0;
    this.cState.recoilingRight = false;
    this.cState.recoilingLeft = true;
    this.recoilLarge = true;
    this.rb2d.velocity = new Vector2(-this.RECOIL_HOR_VELOCITY_LONG, this.rb2d.velocity.y);
  }

  public void RecoilDown()
  {
    this.CancelJump();
    if ((double) this.rb2d.velocity.y <= (double) this.RECOIL_DOWN_VELOCITY || this.controlReqlinquished)
      return;
    this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, this.RECOIL_DOWN_VELOCITY);
  }

  public void ForceHardLanding()
  {
    if (this.cState.onGround)
      return;
    this.cState.willHardLand = true;
  }

  public void EnterSceneDreamGate()
  {
    this.IgnoreInputWithoutReset();
    this.ResetMotion();
    this.airDashed = false;
    this.doubleJumped = false;
    this.ResetHardLandingTimer();
    this.ResetAttacksDash();
    this.AffectedByGravity(false);
    this.sceneEntryGate = (TransitionPoint) null;
    this.SetState(ActorStates.no_input);
    this.transitionState = HeroTransitionState.WAITING_TO_ENTER_LEVEL;
    this.vignetteFSM.SendEvent("RESET");
    if (this.heroInPosition != null)
      this.heroInPosition(false);
    this.FinishedEnteringScene();
  }

  public IEnumerator EnterScene(TransitionPoint enterGate, float delayBeforeEnter)
  {
    this.IgnoreInputWithoutReset();
    this.ResetMotion();
    this.airDashed = false;
    this.doubleJumped = false;
    this.ResetHardLandingTimer();
    this.ResetAttacksDash();
    this.AffectedByGravity(false);
    this.sceneEntryGate = enterGate;
    this.SetState(ActorStates.no_input);
    this.transitionState = HeroTransitionState.WAITING_TO_ENTER_LEVEL;
    this.vignetteFSM.SendEvent("RESET");
    if (!this.cState.transitioning)
      this.cState.transitioning = true;
    this.gatePosition = enterGate.GetGatePosition();
    if (this.gatePosition == GatePosition.top)
    {
      this.cState.onGround = false;
      this.enteringVertically = true;
      this.exitedSuperDashing = false;
      this.renderer.enabled = false;
      this.transform.SetPosition2D(enterGate.transform.position.x + enterGate.entryOffset.x, enterGate.transform.position.y + enterGate.entryOffset.y);
      if (this.heroInPosition != null)
        this.heroInPosition(false);
      yield return (object) new WaitForSeconds(0.165f);
      if (!enterGate.customFade)
        this.gm.FadeSceneIn();
      if ((double) delayBeforeEnter > 0.0)
        yield return (object) new WaitForSeconds(delayBeforeEnter);
      if ((double) enterGate.entryDelay > 0.0)
        yield return (object) new WaitForSeconds(enterGate.entryDelay);
      yield return (object) new WaitForSeconds(0.4f);
      this.renderer.enabled = true;
      if (this.exitedQuake)
      {
        this.IgnoreInput();
        this.proxyFSM.SendEvent("HeroCtrl-EnterQuake");
        yield return (object) new WaitForSeconds(0.25f);
        this.FinishedEnteringScene();
      }
      else
      {
        this.rb2d.velocity = new Vector2(0.0f, this.SPEED_TO_ENTER_SCENE_DOWN);
        this.transitionState = HeroTransitionState.ENTERING_SCENE;
        this.transitionState = HeroTransitionState.DROPPING_DOWN;
        this.AffectedByGravity(true);
        if (enterGate.hardLandOnExit)
          this.cState.willHardLand = true;
        yield return (object) new WaitForSeconds(0.33f);
        this.transitionState = HeroTransitionState.ENTERING_SCENE;
        if (this.transitionState != HeroTransitionState.WAITING_TO_TRANSITION)
          this.FinishedEnteringScene();
      }
    }
    else if (this.gatePosition == GatePosition.bottom)
    {
      this.cState.onGround = false;
      this.enteringVertically = true;
      this.exitedSuperDashing = false;
      if (enterGate.alwaysEnterRight)
        this.FaceRight();
      if (enterGate.alwaysEnterLeft)
        this.FaceLeft();
      float x = enterGate.transform.position.x + enterGate.entryOffset.x;
      float y = (float) ((double) enterGate.transform.position.y + (double) enterGate.entryOffset.y + 3.0);
      this.transform.SetPosition2D(x, y);
      if (this.heroInPosition != null)
        this.heroInPosition(false);
      yield return (object) new WaitForSeconds(0.165f);
      if ((double) delayBeforeEnter > 0.0)
        yield return (object) new WaitForSeconds(delayBeforeEnter);
      if ((double) enterGate.entryDelay > 0.0)
        yield return (object) new WaitForSeconds(enterGate.entryDelay);
      yield return (object) new WaitForSeconds(0.4f);
      if (!enterGate.customFade)
        this.gm.FadeSceneIn();
      this.transition_vel = !this.cState.facingRight ? new Vector2(-this.SPEED_TO_ENTER_SCENE_HOR, this.SPEED_TO_ENTER_SCENE_UP) : new Vector2(this.SPEED_TO_ENTER_SCENE_HOR, this.SPEED_TO_ENTER_SCENE_UP);
      this.transitionState = HeroTransitionState.ENTERING_SCENE;
      this.transform.SetPosition2D(x, y);
      yield return (object) new WaitForSeconds(this.TIME_TO_ENTER_SCENE_BOT);
      this.transition_vel = new Vector2(this.rb2d.velocity.x, 0.0f);
      this.AffectedByGravity(true);
      this.transitionState = HeroTransitionState.DROPPING_DOWN;
    }
    else if (this.gatePosition == GatePosition.left)
    {
      this.cState.onGround = true;
      this.enteringVertically = false;
      this.SetState(ActorStates.no_input);
      float x = enterGate.transform.position.x + enterGate.entryOffset.x;
      float groundPointY = this.FindGroundPointY(x + 2f, enterGate.transform.position.y);
      this.transform.SetPosition2D(x, groundPointY);
      if (this.heroInPosition != null)
        this.heroInPosition(true);
      this.FaceRight();
      yield return (object) new WaitForSeconds(0.165f);
      if (!enterGate.customFade)
        this.gm.FadeSceneIn();
      if ((double) delayBeforeEnter > 0.0)
        yield return (object) new WaitForSeconds(delayBeforeEnter);
      if ((double) enterGate.entryDelay > 0.0)
        yield return (object) new WaitForSeconds(enterGate.entryDelay);
      yield return (object) new WaitForSeconds(0.4f);
      if (this.exitedSuperDashing)
      {
        this.IgnoreInput();
        this.proxyFSM.SendEvent("HeroCtrl-EnterSuperDash");
        yield return (object) new WaitForSeconds(0.25f);
        this.FinishedEnteringScene();
      }
      else
      {
        this.transition_vel = new Vector2(this.RUN_SPEED, 0.0f);
        this.transitionState = HeroTransitionState.ENTERING_SCENE;
        yield return (object) new WaitForSeconds(0.33f);
        this.FinishedEnteringScene(preventRunBob: true);
      }
    }
    else if (this.gatePosition == GatePosition.right)
    {
      this.cState.onGround = true;
      this.enteringVertically = false;
      this.SetState(ActorStates.no_input);
      float x = enterGate.transform.position.x + enterGate.entryOffset.x;
      float groundPointY = this.FindGroundPointY(x - 2f, enterGate.transform.position.y);
      this.transform.SetPosition2D(x, groundPointY);
      if (this.heroInPosition != null)
        this.heroInPosition(true);
      this.FaceLeft();
      yield return (object) new WaitForSeconds(0.165f);
      if (!enterGate.customFade)
        this.gm.FadeSceneIn();
      if ((double) delayBeforeEnter > 0.0)
        yield return (object) new WaitForSeconds(delayBeforeEnter);
      if ((double) enterGate.entryDelay > 0.0)
        yield return (object) new WaitForSeconds(enterGate.entryDelay);
      yield return (object) new WaitForSeconds(0.4f);
      if (this.exitedSuperDashing)
      {
        this.IgnoreInput();
        this.proxyFSM.SendEvent("HeroCtrl-EnterSuperDash");
        yield return (object) new WaitForSeconds(0.25f);
        this.FinishedEnteringScene();
      }
      else
      {
        this.transition_vel = new Vector2(-this.RUN_SPEED, 0.0f);
        this.transitionState = HeroTransitionState.ENTERING_SCENE;
        yield return (object) new WaitForSeconds(0.33f);
        this.FinishedEnteringScene(preventRunBob: true);
      }
    }
    else if (this.gatePosition == GatePosition.door)
    {
      if (enterGate.alwaysEnterRight)
        this.FaceRight();
      if (enterGate.alwaysEnterLeft)
        this.FaceLeft();
      this.cState.onGround = true;
      this.enteringVertically = false;
      this.SetState(ActorStates.idle);
      this.SetState(ActorStates.no_input);
      this.exitedSuperDashing = false;
      this.animCtrl.PlayClip("Idle");
      this.transform.SetPosition2D((Vector2) this.FindGroundPoint((Vector2) enterGate.transform.position));
      if (this.heroInPosition != null)
        this.heroInPosition(false);
      yield return (object) new WaitForEndOfFrame();
      if ((double) delayBeforeEnter > 0.0)
        yield return (object) new WaitForSeconds(delayBeforeEnter);
      if ((double) enterGate.entryDelay > 0.0)
        yield return (object) new WaitForSeconds(enterGate.entryDelay);
      yield return (object) new WaitForSeconds(0.4f);
      if (!enterGate.customFade)
        this.gm.FadeSceneIn();
      double realtimeSinceStartup = (double) Time.realtimeSinceStartup;
      if (enterGate.dontWalkOutOfDoor)
      {
        yield return (object) new WaitForSeconds(0.33f);
      }
      else
      {
        float clipDuration = this.animCtrl.GetClipDuration("Exit Door To Idle");
        this.animCtrl.PlayClip("Exit Door To Idle");
        if ((double) clipDuration > 0.0)
          yield return (object) new WaitForSeconds(clipDuration);
        else
          yield return (object) new WaitForSeconds(0.33f);
      }
      this.FinishedEnteringScene();
    }
  }

  public void LeaveScene(GatePosition? gate = null)
  {
    this.isHeroInPosition = false;
    this.IgnoreInputWithoutReset();
    this.ResetHardLandingTimer();
    this.SetState(ActorStates.no_input);
    this.SetDamageMode(DamageMode.NO_DAMAGE);
    this.transitionState = HeroTransitionState.EXITING_SCENE;
    this.CancelFallEffects();
    this.tilemapTestActive = false;
    this.SetHeroParent((Transform) null);
    this.StopTilemapTest();
    if (gate.HasValue)
    {
      switch (gate.Value)
      {
        case GatePosition.top:
          this.transition_vel = new Vector2(0.0f, this.MIN_JUMP_SPEED);
          this.cState.onGround = false;
          break;
        case GatePosition.right:
          this.transition_vel = new Vector2(this.RUN_SPEED, 0.0f);
          break;
        case GatePosition.left:
          this.transition_vel = new Vector2(-this.RUN_SPEED, 0.0f);
          break;
        case GatePosition.bottom:
          this.transition_vel = Vector2.zero;
          this.cState.onGround = false;
          break;
      }
    }
    this.cState.transitioning = true;
  }

  public IEnumerator BetaLeave(EndBeta betaEndTrigger)
  {
    if (!this.playerData.GetBool("betaEnd"))
    {
      this.endBeta = betaEndTrigger;
      this.IgnoreInput();
      this.playerData.SetBoolSwappedArgs(true, "disablePause");
      this.SetState(ActorStates.no_input);
      this.ResetInput();
      this.tilemapTestActive = false;
      yield return (object) new WaitForSeconds(0.66f);
      GameObject.Find("Beta Ender").GetComponent<SimpleSpriteFade>().FadeIn();
      this.ResetMotion();
      yield return (object) new WaitForSeconds(1.25f);
      this.playerData.SetBoolSwappedArgs(true, "betaEnd");
    }
  }

  public IEnumerator BetaReturn()
  {
    this.rb2d.velocity = new Vector2(this.RUN_SPEED, 0.0f);
    if (!this.cState.facingRight)
      this.FlipSprite();
    GameObject.Find("Beta Ender").GetComponent<SimpleSpriteFade>().FadeOut();
    this.animCtrl.PlayClip("Run");
    yield return (object) new WaitForSeconds(1.4f);
    this.SetState(ActorStates.grounded);
    this.SetStartingMotionState();
    this.AcceptInput();
    this.playerData.SetBoolSwappedArgs(false, "betaEnd");
    this.playerData.SetBoolSwappedArgs(false, "disablePause");
    this.tilemapTestActive = true;
    if ((UnityEngine.Object) this.endBeta != (UnityEngine.Object) null)
      this.endBeta.Reactivate();
  }

  public IEnumerator Respawn()
  {
    this.playerData = PlayerData.instance;
    this.playerData.SetBoolSwappedArgs(true, "disablePause");
    this.gameObject.layer = 9;
    this.renderer.enabled = true;
    this.rb2d.isKinematic = false;
    this.cState.dead = false;
    this.cState.onGround = true;
    this.cState.hazardDeath = false;
    this.cState.recoiling = false;
    this.enteringVertically = false;
    this.airDashed = false;
    this.doubleJumped = false;
    this.CharmUpdate();
    this.MaxHealth();
    this.ClearMP();
    this.ResetMotion();
    this.ResetHardLandingTimer();
    this.ResetAttacks();
    this.ResetInput();
    this.CharmUpdate();
    Transform spawnPoint = this.LocateSpawnPoint();
    if ((UnityEngine.Object) spawnPoint != (UnityEngine.Object) null)
    {
      this.transform.SetPosition2D((Vector2) this.FindGroundPoint((Vector2) spawnPoint.transform.position));
      PlayMakerFSM component = spawnPoint.GetComponent<PlayMakerFSM>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        FSMUtility.GetVector3(component, "Adjust Vector");
      else if (this.verboseMode)
        Debug.Log((object) "Could not find Bench Control FSM on respawn point. Ignoring Adjustment offset.");
    }
    else
      Debug.LogError((object) $"Couldn't find the respawn point named {this.playerData.GetString("respawnMarkerName")} within objects tagged with RespawnPoint");
    if (this.verboseMode)
      Debug.Log((object) ("HC Respawn Type: " + this.playerData.respawnType.ToString()));
    GameCameras.instance.cameraFadeFSM.SendEvent("RESPAWN");
    if (this.playerData.GetInt("respawnType") == 1)
    {
      this.AffectedByGravity(false);
      PlayMakerFSM benchFSM = FSMUtility.LocateFSM(spawnPoint.gameObject, "Bench Control");
      if ((UnityEngine.Object) benchFSM == (UnityEngine.Object) null)
      {
        Debug.LogError((object) "HeroCtrl: Could not find Bench Control FSM on this spawn point, respawn type is set to Bench");
        yield break;
      }
      benchFSM.FsmVariables.GetFsmBool("RespawnResting").Value = true;
      yield return (object) new WaitForEndOfFrame();
      if (this.heroInPosition != null)
        this.heroInPosition(false);
      this.proxyFSM.SendEvent("HeroCtrl-Respawned");
      this.FinishedEnteringScene();
      benchFSM.SendEvent("RESPAWN");
      benchFSM = (PlayMakerFSM) null;
    }
    else
    {
      yield return (object) new WaitForEndOfFrame();
      this.IgnoreInput();
      RespawnMarker component = spawnPoint.GetComponent<RespawnMarker>();
      if ((bool) (UnityEngine.Object) component)
      {
        if (component.respawnFacingRight)
          this.FaceRight();
        else
          this.FaceLeft();
      }
      else
        Debug.LogError((object) "Spawn point does not contain a RespawnMarker");
      if (this.heroInPosition != null)
        this.heroInPosition(false);
      if (this.gm.GetSceneNameString() != "GG_Atrium")
      {
        float clipDuration = this.animCtrl.GetClipDuration("Wake Up Ground");
        this.animCtrl.PlayClip("Wake Up Ground");
        this.StopAnimationControl();
        this.controlReqlinquished = true;
        yield return (object) new WaitForSeconds(clipDuration);
        this.StartAnimationControl();
        this.controlReqlinquished = false;
      }
      this.proxyFSM.SendEvent("HeroCtrl-Respawned");
      this.FinishedEnteringScene();
    }
    this.playerData.SetBoolSwappedArgs(false, "disablePause");
    this.playerData.SetBoolSwappedArgs(false, "isInvincible");
  }

  public IEnumerator HazardRespawn()
  {
    this.cState.hazardDeath = false;
    this.cState.onGround = true;
    this.cState.hazardRespawning = true;
    this.ResetMotion();
    this.ResetHardLandingTimer();
    this.ResetAttacks();
    this.ResetInput();
    this.cState.recoiling = false;
    this.enteringVertically = false;
    this.airDashed = false;
    this.doubleJumped = false;
    this.transform.SetPosition2D((Vector2) this.FindGroundPoint((Vector2) this.playerData.GetVector3("hazardRespawnLocation"), true));
    this.gameObject.layer = 9;
    this.renderer.enabled = true;
    yield return (object) new WaitForEndOfFrame();
    if (this.playerData.GetBool("hazardRespawnFacingRight"))
      this.FaceRight();
    else
      this.FaceLeft();
    if (this.heroInPosition != null)
      this.heroInPosition(false);
    this.StartCoroutine((IEnumerator) this.Invulnerable(this.INVUL_TIME * 2f));
    GameCameras.instance.cameraFadeFSM.SendEvent("RESPAWN");
    float clipDuration = this.animCtrl.GetClipDuration("Hazard Respawn");
    this.animCtrl.PlayClip("Hazard Respawn");
    yield return (object) new WaitForSeconds(clipDuration);
    this.cState.hazardRespawning = false;
    this.rb2d.interpolation = RigidbodyInterpolation2D.Interpolate;
    this.FinishedEnteringScene(false);
  }

  public void StartCyclone() => this.nailArt_cyclone = true;

  public void EndCyclone() => this.nailArt_cyclone = false;

  public bool GetState(string stateName) => this.cState.GetState(stateName);

  public bool GetCState(string stateName) => this.cState.GetState(stateName);

  public void SetCState(string stateName, bool value) => this.cState.SetState(stateName, value);

  public void ResetHardLandingTimer()
  {
    this.cState.willHardLand = false;
    this.hardLandingTimer = 0.0f;
    this.fallTimer = 0.0f;
    this.hardLanded = false;
  }

  public void CancelSuperDash() => this.superDash.SendEvent("SLOPE CANCEL");

  public void RelinquishControlNotVelocity()
  {
    if (this.controlReqlinquished)
      return;
    this.prev_hero_state = ActorStates.idle;
    this.ResetInput();
    this.ResetMotionNotVelocity();
    this.SetState(ActorStates.no_input);
    this.IgnoreInput();
    this.controlReqlinquished = true;
    this.ResetLook();
    this.ResetAttacks();
    this.touchingWallL = false;
    this.touchingWallR = false;
  }

  public void RelinquishControl()
  {
    if (this.controlReqlinquished || this.cState.dead)
      return;
    this.ResetInput();
    this.ResetMotion();
    this.IgnoreInput();
    this.controlReqlinquished = true;
    this.ResetLook();
    this.ResetAttacks();
    this.touchingWallL = false;
    this.touchingWallR = false;
  }

  public void RegainControl()
  {
    this.enteringVertically = false;
    this.doubleJumpQueuing = false;
    this.AcceptInput();
    this.hero_state = ActorStates.idle;
    if (!this.controlReqlinquished || this.cState.dead)
      return;
    this.AffectedByGravity(true);
    this.SetStartingMotionState();
    this.controlReqlinquished = false;
    if (this.startWithWallslide)
    {
      this.wallSlideVibrationPlayer.Play();
      this.cState.wallSliding = true;
      this.cState.willHardLand = false;
      this.cState.touchingWall = true;
      this.airDashed = false;
      this.wallslideDustPrefab.enableEmission = true;
      this.startWithWallslide = false;
      if ((double) this.transform.localScale.x < 0.0)
      {
        this.wallSlidingR = true;
        this.touchingWallR = true;
      }
      else
      {
        this.wallSlidingL = true;
        this.touchingWallL = true;
      }
    }
    else if (this.startWithJump)
    {
      this.HeroJumpNoEffect();
      this.doubleJumpQueuing = false;
      this.startWithJump = false;
    }
    else if (this.startWithFullJump)
    {
      this.HeroJump();
      this.doubleJumpQueuing = false;
      this.startWithFullJump = false;
    }
    else if (this.startWithDash)
    {
      this.HeroDash();
      this.doubleJumpQueuing = false;
      this.startWithDash = false;
    }
    else if (this.startWithAttack)
    {
      this.DoAttack();
      this.doubleJumpQueuing = false;
      this.startWithAttack = false;
    }
    else
    {
      this.cState.touchingWall = false;
      this.touchingWallL = false;
      this.touchingWallR = false;
    }
  }

  public void PreventCastByDialogueEnd() => this.preventCastByDialogueEndTimer = 0.3f;

  public bool CanCast()
  {
    return !this.gm.isPaused && !this.cState.dashing && this.hero_state != ActorStates.no_input && !this.cState.backDashing && (!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.cState.recoiling && !this.cState.recoilFrozen && !this.cState.transitioning && !this.cState.hazardDeath && !this.cState.hazardRespawning && this.CanInput() && (double) this.preventCastByDialogueEndTimer <= 0.0;
  }

  public bool CanFocus()
  {
    return !this.gm.isPaused && this.hero_state != ActorStates.no_input && !this.cState.dashing && !this.cState.backDashing && (!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.cState.recoiling && this.cState.onGround && !this.cState.transitioning && !this.cState.recoilFrozen && !this.cState.hazardDeath && !this.cState.hazardRespawning && this.CanInput();
  }

  public bool CanNailArt()
  {
    if (!this.cState.transitioning && this.hero_state != ActorStates.no_input && !this.cState.attacking && !this.cState.hazardDeath && !this.cState.hazardRespawning && (double) this.nailChargeTimer >= (double) this.nailChargeTime)
    {
      this.nailChargeTimer = 0.0f;
      return true;
    }
    this.nailChargeTimer = 0.0f;
    return false;
  }

  public bool CanQuickMap()
  {
    return !this.gm.isPaused && !this.controlReqlinquished && this.hero_state != ActorStates.no_input && !this.cState.onConveyor && !this.cState.dashing && !this.cState.backDashing && (!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.cState.recoiling && !this.cState.transitioning && !this.cState.hazardDeath && !this.cState.hazardRespawning && !this.cState.recoilFrozen && this.cState.onGround && this.CanInput();
  }

  public bool CanInspect()
  {
    return !this.gm.isPaused && !this.cState.dashing && this.hero_state != ActorStates.no_input && !this.cState.backDashing && (!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.cState.recoiling && !this.cState.transitioning && !this.cState.hazardDeath && !this.cState.hazardRespawning && !this.cState.recoilFrozen && this.cState.onGround && this.CanInput();
  }

  public bool CanBackDash()
  {
    return !this.gm.isPaused && !this.cState.dashing && this.hero_state != ActorStates.no_input && !this.cState.backDashing && (!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.cState.preventBackDash && !this.cState.backDashCooldown && !this.controlReqlinquished && !this.cState.recoilFrozen && !this.cState.recoiling && !this.cState.transitioning && this.cState.onGround && this.playerData.GetBool("canBackDash");
  }

  public bool CanSuperDash()
  {
    return !this.gm.isPaused && this.hero_state != ActorStates.no_input && !this.cState.dashing && !this.cState.hazardDeath && !this.cState.hazardRespawning && !this.cState.backDashing && (!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.cState.slidingLeft && !this.cState.slidingRight && !this.controlReqlinquished && !this.cState.recoilFrozen && !this.cState.recoiling && !this.cState.transitioning && this.playerData.GetBool("hasSuperDash") && (this.cState.onGround || this.cState.wallSliding);
  }

  public bool CanDreamNail()
  {
    return !this.gm.isPaused && this.hero_state != ActorStates.no_input && !this.cState.dashing && !this.cState.backDashing && (!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.controlReqlinquished && !this.cState.hazardDeath && (double) this.rb2d.velocity.y > -0.10000000149011612 && !this.cState.hazardRespawning && !this.cState.recoilFrozen && !this.cState.recoiling && !this.cState.transitioning && this.playerData.GetBool("hasDreamNail") && this.cState.onGround;
  }

  public bool CanDreamGate()
  {
    return !this.gm.isPaused && this.hero_state != ActorStates.no_input && !this.cState.dashing && !this.cState.backDashing && (!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.controlReqlinquished && !this.cState.hazardDeath && !this.cState.hazardRespawning && !this.cState.recoilFrozen && !this.cState.recoiling && !this.cState.transitioning && this.playerData.GetBool("hasDreamGate") && this.cState.onGround;
  }

  public bool CanInteract()
  {
    return this.CanInput() && this.hero_state != ActorStates.no_input && !this.gm.isPaused && !this.cState.dashing && !this.cState.backDashing && !this.cState.attacking && !this.controlReqlinquished && !this.cState.hazardDeath && !this.cState.hazardRespawning && !this.cState.recoilFrozen && !this.cState.recoiling && !this.cState.transitioning && this.cState.onGround;
  }

  public bool CanOpenInventory()
  {
    return !this.gm.isPaused && this.hero_state != ActorStates.airborne && !this.controlReqlinquished && !this.cState.recoiling && !this.cState.transitioning && !this.cState.hazardDeath && !this.cState.hazardRespawning && this.cState.onGround && !this.playerData.GetBool("disablePause") && !this.cState.dashing && this.CanInput() || this.playerData.GetBool("atBench");
  }

  public void SetDamageMode(int invincibilityType)
  {
    switch (invincibilityType)
    {
      case 0:
        this.damageMode = DamageMode.FULL_DAMAGE;
        break;
      case 1:
        this.damageMode = DamageMode.HAZARD_ONLY;
        break;
      case 2:
        this.damageMode = DamageMode.NO_DAMAGE;
        break;
    }
  }

  public void SetDamageModeFSM(int invincibilityType)
  {
    switch (invincibilityType)
    {
      case 0:
        this.damageMode = DamageMode.FULL_DAMAGE;
        break;
      case 1:
        this.damageMode = DamageMode.HAZARD_ONLY;
        break;
      case 2:
        this.damageMode = DamageMode.NO_DAMAGE;
        break;
    }
  }

  public void ResetQuakeDamage()
  {
    if (this.damageMode != DamageMode.HAZARD_ONLY)
      return;
    this.damageMode = DamageMode.FULL_DAMAGE;
  }

  public void SetDamageMode(DamageMode newDamageMode)
  {
    this.damageMode = newDamageMode;
    if (newDamageMode == DamageMode.NO_DAMAGE)
      this.playerData.SetBoolSwappedArgs(true, "isInvincible");
    else
      this.playerData.SetBoolSwappedArgs(false, "isInvincible");
  }

  public void StopAnimationControl() => this.animCtrl.StopControl();

  public void StartAnimationControl() => this.animCtrl.StartControl();

  public void IgnoreInput()
  {
    if (!this.acceptingInput)
      return;
    this.acceptingInput = false;
    this.ResetInput();
  }

  public void IgnoreInputWithoutReset()
  {
    if (!this.acceptingInput)
      return;
    this.acceptingInput = false;
  }

  public void AcceptInput() => this.acceptingInput = true;

  public void Pause()
  {
    this.PauseInput();
    this.PauseAudio();
    this.JumpReleased();
    this.cState.isPaused = true;
  }

  public void UnPause()
  {
    this.cState.isPaused = false;
    this.UnPauseAudio();
    this.UnPauseInput();
  }

  public void NearBench(bool isNearBench) => this.cState.nearBench = isNearBench;

  public void SetWalkZone(bool inWalkZone) => this.cState.inWalkZone = inWalkZone;

  public void ResetState() => this.cState.Reset();

  public void StopPlayingAudio() => this.audioCtrl.StopAllSounds();

  public void PauseAudio() => this.audioCtrl.PauseAllSounds();

  public void UnPauseAudio() => this.audioCtrl.UnPauseAllSounds();

  private void PauseInput()
  {
    if (this.acceptingInput)
      this.acceptingInput = false;
    this.lastInputState = new Vector2(this.move_input, this.vertical_input);
  }

  private void UnPauseInput()
  {
    if (this.controlReqlinquished)
      return;
    Vector2 lastInputState = this.lastInputState;
    if (this.inputHandler.inputActions.right.IsPressed)
      this.move_input = this.lastInputState.x;
    else if (this.inputHandler.inputActions.left.IsPressed)
    {
      this.move_input = this.lastInputState.x;
    }
    else
    {
      this.rb2d.velocity = new Vector2(0.0f, this.rb2d.velocity.y);
      this.move_input = 0.0f;
    }
    this.vertical_input = this.lastInputState.y;
    this.acceptingInput = true;
  }

  public void SpawnSoftLandingPrefab()
  {
    this.softLandingEffectPrefab.Spawn(this.transform.position);
  }

  public void AffectedByGravity(bool gravityApplies)
  {
    double gravityScale = (double) this.rb2d.gravityScale;
    if ((double) this.rb2d.gravityScale > (double) Mathf.Epsilon && !gravityApplies)
    {
      this.prevGravityScale = this.rb2d.gravityScale;
      this.rb2d.gravityScale = 0.0f;
    }
    else
    {
      if (!((double) this.rb2d.gravityScale <= (double) Mathf.Epsilon & gravityApplies))
        return;
      this.rb2d.gravityScale = this.prevGravityScale;
      this.prevGravityScale = 0.0f;
    }
  }

  private void LookForInput()
  {
    if (!this.acceptingInput || this.gm.isPaused || !this.isGameplayScene)
      return;
    this.move_input = this.inputHandler.inputActions.moveVector.Vector.x;
    this.vertical_input = this.inputHandler.inputActions.moveVector.Vector.y;
    this.FilterInput();
    if (this.playerData.GetBool("hasWalljump") && this.CanWallSlide() && !this.cState.attacking)
    {
      if (this.touchingWallL && this.inputHandler.inputActions.left.IsPressed && !this.cState.wallSliding)
      {
        this.airDashed = false;
        this.doubleJumped = false;
        this.wallSlideVibrationPlayer.Play();
        this.cState.wallSliding = true;
        this.cState.willHardLand = false;
        this.wallslideDustPrefab.enableEmission = true;
        this.wallSlidingL = true;
        this.wallSlidingR = false;
        this.FaceLeft();
        this.CancelFallEffects();
      }
      if (this.touchingWallR && this.inputHandler.inputActions.right.IsPressed && !this.cState.wallSliding)
      {
        this.airDashed = false;
        this.doubleJumped = false;
        this.wallSlideVibrationPlayer.Play();
        this.cState.wallSliding = true;
        this.cState.willHardLand = false;
        this.wallslideDustPrefab.enableEmission = true;
        this.wallSlidingL = false;
        this.wallSlidingR = true;
        this.FaceRight();
        this.CancelFallEffects();
      }
    }
    if (this.cState.wallSliding && this.inputHandler.inputActions.down.WasPressed)
    {
      this.CancelWallsliding();
      this.FlipSprite();
    }
    if (this.wallLocked && this.wallJumpedL && this.inputHandler.inputActions.right.IsPressed && this.wallLockSteps >= this.WJLOCK_STEPS_SHORT)
      this.wallLocked = false;
    if (this.wallLocked && this.wallJumpedR && this.inputHandler.inputActions.left.IsPressed && this.wallLockSteps >= this.WJLOCK_STEPS_SHORT)
      this.wallLocked = false;
    if (this.inputHandler.inputActions.jump.WasReleased && this.jumpReleaseQueueingEnabled)
    {
      this.jumpReleaseQueueSteps = this.JUMP_RELEASE_QUEUE_STEPS;
      this.jumpReleaseQueuing = true;
    }
    if (!this.inputHandler.inputActions.jump.IsPressed)
      this.JumpReleased();
    if (!this.inputHandler.inputActions.dash.IsPressed)
    {
      if (this.cState.preventDash && !this.cState.dashCooldown)
        this.cState.preventDash = false;
      this.dashQueuing = false;
    }
    if (this.inputHandler.inputActions.attack.IsPressed)
      return;
    this.attackQueuing = false;
  }

  private void LookForQueueInput()
  {
    if (!this.acceptingInput || this.gm.isPaused || !this.isGameplayScene)
      return;
    if (this.inputHandler.inputActions.jump.WasPressed)
    {
      if (this.CanWallJump())
        this.DoWallJump();
      else if (this.CanJump())
        this.HeroJump();
      else if (this.CanDoubleJump())
        this.DoDoubleJump();
      else if (this.CanInfiniteAirJump())
      {
        this.CancelJump();
        this.audioCtrl.PlaySound(HeroSounds.JUMP);
        this.ResetLook();
        this.cState.jumping = true;
      }
      else
      {
        this.jumpQueueSteps = 0;
        this.jumpQueuing = true;
        this.doubleJumpQueueSteps = 0;
        this.doubleJumpQueuing = true;
      }
    }
    if (this.inputHandler.inputActions.dash.WasPressed && !ModHooks.OnDashPressed())
    {
      if (this.CanDash())
      {
        this.HeroDash();
      }
      else
      {
        this.dashQueueSteps = 0;
        this.dashQueuing = true;
      }
    }
    if (this.inputHandler.inputActions.attack.WasPressed)
    {
      if (this.CanAttack())
      {
        this.DoAttack();
      }
      else
      {
        this.attackQueueSteps = 0;
        this.attackQueuing = true;
      }
    }
    if (this.inputHandler.inputActions.jump.IsPressed)
    {
      if (this.jumpQueueSteps <= this.JUMP_QUEUE_STEPS && this.CanJump() && this.jumpQueuing)
        this.HeroJump();
      else if (this.doubleJumpQueueSteps <= this.DOUBLE_JUMP_QUEUE_STEPS && this.CanDoubleJump() && this.doubleJumpQueuing)
      {
        if (this.cState.onGround)
          this.HeroJump();
        else
          this.DoDoubleJump();
      }
      if (this.CanSwim())
      {
        if (this.hero_state != ActorStates.airborne)
          this.SetState(ActorStates.airborne);
        this.cState.swimming = true;
      }
    }
    if (this.inputHandler.inputActions.dash.IsPressed && this.dashQueueSteps <= this.DASH_QUEUE_STEPS && this.CanDash() && this.dashQueuing && !ModHooks.OnDashPressed() && this.CanDash())
      this.HeroDash();
    if (!this.inputHandler.inputActions.attack.IsPressed || this.attackQueueSteps > this.ATTACK_QUEUE_STEPS || !this.CanAttack() || !this.attackQueuing)
      return;
    this.DoAttack();
  }

  private void HeroJump()
  {
    this.jumpEffectPrefab.Spawn(this.transform.position);
    this.audioCtrl.PlaySound(HeroSounds.JUMP);
    this.ResetLook();
    this.cState.recoiling = false;
    this.cState.jumping = true;
    this.jumpQueueSteps = 0;
    this.jumped_steps = 0;
    this.doubleJumpQueuing = false;
  }

  private void HeroJumpNoEffect()
  {
    this.ResetLook();
    this.jump_steps = 5;
    this.cState.jumping = true;
    this.jumpQueueSteps = 0;
    this.jumped_steps = 0;
    this.jump_steps = 5;
  }

  private void DoWallJump()
  {
    this.wallPuffPrefab.SetActive(true);
    this.audioCtrl.PlaySound(HeroSounds.WALLJUMP);
    VibrationManager.PlayVibrationClipOneShot(this.wallJumpVibration);
    if (this.touchingWallL)
    {
      this.FaceRight();
      this.wallJumpedR = true;
      this.wallJumpedL = false;
    }
    else if (this.touchingWallR)
    {
      this.FaceLeft();
      this.wallJumpedR = false;
      this.wallJumpedL = true;
    }
    this.CancelWallsliding();
    this.cState.touchingWall = false;
    this.touchingWallL = false;
    this.touchingWallR = false;
    this.airDashed = false;
    this.doubleJumped = false;
    this.currentWalljumpSpeed = this.WJ_KICKOFF_SPEED;
    this.walljumpSpeedDecel = (this.WJ_KICKOFF_SPEED - this.RUN_SPEED) / (float) this.WJLOCK_STEPS_LONG;
    this.dashBurst.SendEvent("CANCEL");
    this.cState.jumping = true;
    this.wallLockSteps = 0;
    this.wallLocked = true;
    this.jumpQueueSteps = 0;
    this.jumped_steps = 0;
  }

  private void DoDoubleJump()
  {
    this.dJumpWingsPrefab.SetActive(true);
    this.dJumpFlashPrefab.SetActive(true);
    this.dJumpFeathers.Play();
    VibrationManager.PlayVibrationClipOneShot(this.doubleJumpVibration);
    this.audioSource.PlayOneShot(this.doubleJumpClip, 1f);
    this.ResetLook();
    this.cState.jumping = false;
    this.cState.doubleJumping = true;
    this.doubleJump_steps = 0;
    this.doubleJumped = true;
  }

  private void DoHardLanding()
  {
    this.AffectedByGravity(true);
    this.ResetInput();
    this.SetState(ActorStates.hard_landing);
    this.CancelAttack();
    this.hardLanded = true;
    this.audioCtrl.PlaySound(HeroSounds.HARD_LANDING);
    this.hardLandingEffectPrefab.Spawn(this.transform.position);
  }

  private void DoAttack()
  {
    ModHooks.OnDoAttack();
    this.orig_DoAttack();
  }

  private void HeroDash()
  {
    if (!this.cState.onGround && !this.inAcid)
      this.airDashed = true;
    this.ResetAttacksDash();
    this.CancelBounce();
    this.audioCtrl.StopSound(HeroSounds.FOOTSTEPS_RUN);
    this.audioCtrl.StopSound(HeroSounds.FOOTSTEPS_WALK);
    this.audioCtrl.PlaySound(HeroSounds.DASH);
    this.ResetLook();
    this.cState.recoiling = false;
    if (this.cState.wallSliding)
      this.FlipSprite();
    else if (this.inputHandler.inputActions.right.IsPressed)
      this.FaceRight();
    else if (this.inputHandler.inputActions.left.IsPressed)
      this.FaceLeft();
    this.cState.dashing = true;
    this.dashQueueSteps = 0;
    HeroActions inputActions = this.inputHandler.inputActions;
    if (inputActions.down.IsPressed && !this.cState.onGround && this.playerData.GetBool("equippedCharm_31") && !inputActions.left.IsPressed && !inputActions.right.IsPressed)
    {
      this.dashBurst.transform.localPosition = new Vector3(-0.07f, 3.74f, 0.01f);
      this.dashBurst.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 90f);
      this.dashingDown = true;
    }
    else
    {
      this.dashBurst.transform.localPosition = new Vector3(4.11f, -0.55f, 1f / 1000f);
      this.dashBurst.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
      this.dashingDown = false;
    }
    this.dashCooldownTimer = !this.playerData.GetBool("equippedCharm_31") ? this.DASH_COOLDOWN : this.DASH_COOLDOWN_CH;
    if (this.playerData.GetBool("hasShadowDash") && (double) this.shadowDashTimer <= 0.0)
    {
      this.shadowDashTimer = this.SHADOW_DASH_COOLDOWN;
      this.cState.shadowDashing = true;
      if (this.playerData.GetBool("equippedCharm_16"))
      {
        this.audioSource.PlayOneShot(this.sharpShadowClip, 1f);
        this.sharpShadowPrefab.SetActive(true);
      }
      else
        this.audioSource.PlayOneShot(this.shadowDashClip, 1f);
    }
    if (this.cState.shadowDashing)
    {
      if (this.dashingDown)
      {
        this.dashEffect = this.shadowdashDownBurstPrefab.Spawn(new Vector3(this.transform.position.x, this.transform.position.y + 3.5f, this.transform.position.z + 0.00101f));
        this.dashEffect.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 90f);
      }
      else if ((double) this.transform.localScale.x > 0.0)
      {
        this.dashEffect = this.shadowdashBurstPrefab.Spawn(new Vector3(this.transform.position.x + 5.21f, this.transform.position.y - 0.58f, this.transform.position.z + 0.00101f));
        this.dashEffect.transform.localScale = new Vector3(1.919591f, this.dashEffect.transform.localScale.y, this.dashEffect.transform.localScale.z);
      }
      else
      {
        this.dashEffect = this.shadowdashBurstPrefab.Spawn(new Vector3(this.transform.position.x - 5.21f, this.transform.position.y - 0.58f, this.transform.position.z + 0.00101f));
        this.dashEffect.transform.localScale = new Vector3(-1.919591f, this.dashEffect.transform.localScale.y, this.dashEffect.transform.localScale.z);
      }
      this.shadowRechargePrefab.SetActive(true);
      FSMUtility.LocateFSM(this.shadowRechargePrefab, "Recharge Effect").SendEvent("RESET");
      this.shadowdashParticlesPrefab.GetComponent<ParticleSystem>().enableEmission = true;
      VibrationManager.PlayVibrationClipOneShot(this.shadowDashVibration);
      this.shadowRingPrefab.Spawn(this.transform.position);
    }
    else
    {
      this.dashBurst.SendEvent("PLAY");
      this.dashParticlesPrefab.GetComponent<ParticleSystem>().enableEmission = true;
      VibrationManager.PlayVibrationClipOneShot(this.dashVibration);
    }
    if (!this.cState.onGround || this.cState.shadowDashing)
      return;
    this.dashEffect = this.backDashPrefab.Spawn(this.transform.position);
    this.dashEffect.transform.localScale = new Vector3(this.transform.localScale.x * -1f, this.transform.localScale.y, this.transform.localScale.z);
  }

  private void StartFallRumble()
  {
    this.fallRumble = true;
    this.audioCtrl.PlaySound(HeroSounds.FALLING);
    GameCameras.instance.cameraShakeFSM.Fsm.Variables.FindFsmBool("RumblingFall").Value = true;
  }

  private void SetState(ActorStates newState)
  {
    switch (newState)
    {
      case ActorStates.grounded:
        newState = (double) Mathf.Abs(this.move_input) <= (double) Mathf.Epsilon ? ActorStates.idle : ActorStates.running;
        break;
      case ActorStates.previous:
        newState = this.prev_hero_state;
        break;
    }
    if (newState == this.hero_state)
      return;
    this.prev_hero_state = this.hero_state;
    this.hero_state = newState;
    this.animCtrl.UpdateState(newState);
  }

  private void FinishedEnteringScene(bool setHazardMarker = true, bool preventRunBob = false)
  {
    if (this.isEnteringFirstLevel)
      this.isEnteringFirstLevel = false;
    else
      this.playerData.SetBoolSwappedArgs(false, "disablePause");
    this.cState.transitioning = false;
    this.transitionState = HeroTransitionState.WAITING_TO_TRANSITION;
    this.stopWalkingOut = false;
    if (this.exitedSuperDashing || this.exitedQuake)
    {
      this.controlReqlinquished = true;
      this.IgnoreInput();
    }
    else
    {
      this.SetStartingMotionState(preventRunBob);
      this.AffectedByGravity(true);
    }
    if (setHazardMarker)
    {
      if (this.gm.startedOnThisScene || (UnityEngine.Object) this.sceneEntryGate == (UnityEngine.Object) null)
        this.playerData.SetHazardRespawn(this.transform.position, this.cState.facingRight);
      else if (!this.sceneEntryGate.nonHazardGate)
        this.playerData.SetHazardRespawn(this.sceneEntryGate.respawnMarker);
    }
    if (this.exitedQuake)
      this.SetDamageMode(DamageMode.HAZARD_ONLY);
    else
      this.SetDamageMode(DamageMode.FULL_DAMAGE);
    if (this.enterWithoutInput || this.exitedSuperDashing || this.exitedQuake)
      this.enterWithoutInput = false;
    else
      this.AcceptInput();
    this.gm.FinishedEnteringScene();
    if (this.exitedSuperDashing)
      this.exitedSuperDashing = false;
    if (this.exitedQuake)
      this.exitedQuake = false;
    this.positionHistory[0] = (Vector2) this.transform.position;
    this.positionHistory[1] = (Vector2) this.transform.position;
    this.tilemapTestActive = true;
  }

  private IEnumerator Die()
  {
    if (this.OnDeath != null)
      this.OnDeath();
    if (!this.cState.dead)
    {
      this.playerData.SetBoolSwappedArgs(true, "disablePause");
      this.boundsChecking = false;
      this.StopTilemapTest();
      this.cState.onConveyor = false;
      this.cState.onConveyorV = false;
      this.rb2d.velocity = new Vector2(0.0f, 0.0f);
      this.CancelRecoilHorizontal();
      string currentMapZone = this.gm.GetCurrentMapZone();
      if (currentMapZone == "DREAM_WORLD" || currentMapZone == "GODS_GLORY")
      {
        this.RelinquishControl();
        this.StopAnimationControl();
        this.AffectedByGravity(false);
        this.playerData.SetBoolSwappedArgs(true, "isInvincible");
        this.ResetHardLandingTimer();
        this.renderer.enabled = false;
        this.heroDeathPrefab.SetActive(true);
      }
      else
      {
        if (this.playerData.GetInt("permadeathMode") == 1)
          this.playerData.SetIntSwappedArgs(2, "permadeathMode");
        this.AffectedByGravity(false);
        HeroBox.inactive = true;
        this.rb2d.isKinematic = true;
        this.SetState(ActorStates.no_input);
        this.cState.dead = true;
        this.ResetMotion();
        this.ResetHardLandingTimer();
        this.renderer.enabled = false;
        this.gameObject.layer = 2;
        this.heroDeathPrefab.SetActive(true);
        yield return (object) null;
        this.StartCoroutine((IEnumerator) this.gm.PlayerDead(this.DEATH_WAIT));
      }
    }
  }

  private IEnumerator DieFromHazard(HazardType hazardType, float angle)
  {
    if (!this.cState.hazardDeath)
    {
      this.playerData.SetBoolSwappedArgs(true, "disablePause");
      this.SetHeroParent((Transform) null);
      this.StopTilemapTest();
      this.SetState(ActorStates.no_input);
      this.cState.hazardDeath = true;
      this.ResetMotion();
      this.ResetHardLandingTimer();
      this.AffectedByGravity(false);
      this.renderer.enabled = false;
      this.gameObject.layer = 2;
      switch (hazardType)
      {
        case HazardType.SPIKES:
          GameObject gameObject1 = this.spikeDeathPrefab.Spawn();
          gameObject1.transform.position = this.transform.position;
          FSMUtility.SetFloat(gameObject1.GetComponent<PlayMakerFSM>(), "Spike Direction", angle * 57.29578f);
          break;
        case HazardType.ACID:
          GameObject gameObject2 = this.acidDeathPrefab.Spawn();
          gameObject2.transform.position = this.transform.position;
          gameObject2.transform.localScale = this.transform.localScale;
          break;
      }
      yield return (object) null;
      this.StartCoroutine((IEnumerator) this.gm.PlayerDeadFromHazard(0.0f));
    }
  }

  private IEnumerator StartRecoil(
    CollisionSide impactSide,
    bool spawnDamageEffect,
    int damageAmount)
  {
    if (!this.cState.recoiling)
    {
      this.playerData.SetBoolSwappedArgs(true, "disablePause");
      this.ResetMotion();
      this.AffectedByGravity(false);
      switch (impactSide)
      {
        case CollisionSide.left:
          this.recoilVector = new Vector2(this.RECOIL_VELOCITY, this.RECOIL_VELOCITY * 0.5f);
          if (this.cState.facingRight)
          {
            this.FlipSprite();
            break;
          }
          break;
        case CollisionSide.right:
          this.recoilVector = new Vector2(-this.RECOIL_VELOCITY, this.RECOIL_VELOCITY * 0.5f);
          if (!this.cState.facingRight)
          {
            this.FlipSprite();
            break;
          }
          break;
        default:
          this.recoilVector = Vector2.zero;
          break;
      }
      this.SetState(ActorStates.no_input);
      this.cState.recoilFrozen = true;
      if (spawnDamageEffect)
      {
        this.damageEffectFSM.SendEvent("DAMAGE");
        if (damageAmount > 1)
          UnityEngine.Object.Instantiate<GameObject>(this.takeHitDoublePrefab, this.transform.position, this.transform.rotation);
      }
      if (this.playerData.GetBool("equippedCharm_4"))
        this.StartCoroutine((IEnumerator) this.Invulnerable(this.INVUL_TIME_STAL));
      else
        this.StartCoroutine((IEnumerator) this.Invulnerable(this.INVUL_TIME));
      yield return (object) (this.takeDamageCoroutine = this.StartCoroutine((IEnumerator) this.gm.FreezeMoment(this.DAMAGE_FREEZE_DOWN, this.DAMAGE_FREEZE_WAIT, this.DAMAGE_FREEZE_UP, 0.0001f)));
      this.cState.recoilFrozen = false;
      this.cState.recoiling = true;
      this.playerData.SetBoolSwappedArgs(false, "disablePause");
    }
  }

  private IEnumerator Invulnerable(float duration)
  {
    this.cState.invulnerable = true;
    yield return (object) new WaitForSeconds(this.DAMAGE_FREEZE_DOWN);
    this.invPulse.startInvulnerablePulse();
    yield return (object) new WaitForSeconds(duration);
    this.invPulse.stopInvulnerablePulse();
    this.cState.invulnerable = false;
    this.cState.recoiling = false;
  }

  private IEnumerator FirstFadeIn()
  {
    yield return (object) new WaitForSeconds(0.25f);
    this.gm.FadeSceneIn();
    this.fadedSceneIn = true;
  }

  private void FallCheck()
  {
    if ((double) this.rb2d.velocity.y <= -9.9999999747524271E-07)
    {
      if (this.CheckTouchingGround())
        return;
      this.cState.falling = true;
      this.cState.onGround = false;
      this.cState.wallJumping = false;
      this.proxyFSM.SendEvent("HeroCtrl-LeftGround");
      if (this.hero_state != ActorStates.no_input)
        this.SetState(ActorStates.airborne);
      if (this.cState.wallSliding)
        this.fallTimer = 0.0f;
      else
        this.fallTimer += Time.deltaTime;
      if ((double) this.fallTimer > (double) this.BIG_FALL_TIME)
      {
        if (!this.cState.willHardLand)
          this.cState.willHardLand = true;
        if (!this.fallRumble)
          this.StartFallRumble();
      }
      if (!this.fallCheckFlagged)
        return;
      this.fallCheckFlagged = false;
    }
    else
    {
      this.cState.falling = false;
      this.fallTimer = 0.0f;
      if (this.transitionState != HeroTransitionState.ENTERING_SCENE)
        this.cState.willHardLand = false;
      if (this.fallCheckFlagged)
        this.fallCheckFlagged = false;
      if (!this.fallRumble)
        return;
      this.CancelFallEffects();
    }
  }

  private void OutOfBoundsCheck()
  {
    if (!this.isGameplayScene)
      return;
    Vector2 position = (Vector2) this.transform.position;
    if ((double) position.y >= -60.0 && (double) position.y <= (double) this.gm.sceneHeight + 60.0 && (double) position.x >= -60.0 && (double) position.x <= (double) this.gm.sceneWidth + 60.0 || this.cState.dead)
      return;
    int num = this.boundsChecking ? 1 : 0;
  }

  private void ConfirmOutOfBounds()
  {
    if (!this.boundsChecking)
      return;
    Debug.Log((object) "Confirming out of bounds");
    Vector2 position = (Vector2) this.transform.position;
    if ((double) position.y < -60.0 || (double) position.y > (double) this.gm.sceneHeight + 60.0 || (double) position.x < -60.0 || (double) position.x > (double) this.gm.sceneWidth + 60.0)
    {
      if (this.cState.dead)
        return;
      this.rb2d.velocity = Vector2.zero;
      Debug.LogFormat("Pos: {0} Transition State: {1}", (object) this.transform.position, (object) this.transitionState);
    }
    else
      this.boundsChecking = false;
  }

  private void FailSafeChecks()
  {
    if (this.hero_state == ActorStates.hard_landing)
    {
      this.hardLandFailSafeTimer += Time.deltaTime;
      if ((double) this.hardLandFailSafeTimer > (double) this.HARD_LANDING_TIME + 0.30000001192092896)
      {
        this.SetState(ActorStates.grounded);
        this.BackOnGround();
        this.hardLandFailSafeTimer = 0.0f;
      }
    }
    else
      this.hardLandFailSafeTimer = 0.0f;
    if (this.cState.hazardDeath)
    {
      this.hazardDeathTimer += Time.deltaTime;
      if ((double) this.hazardDeathTimer > (double) this.HAZARD_DEATH_CHECK_TIME && this.hero_state != ActorStates.no_input)
      {
        this.ResetMotion();
        this.AffectedByGravity(false);
        this.SetState(ActorStates.no_input);
        this.hazardDeathTimer = 0.0f;
      }
    }
    else
      this.hazardDeathTimer = 0.0f;
    if ((double) this.rb2d.velocity.y != 0.0 || this.cState.onGround || this.cState.falling || this.cState.jumping || this.cState.dashing || this.hero_state == ActorStates.hard_landing || this.hero_state == ActorStates.no_input)
      return;
    if (this.CheckTouchingGround())
    {
      this.floatingBufferTimer += Time.deltaTime;
      if ((double) this.floatingBufferTimer <= (double) this.FLOATING_CHECK_TIME)
        return;
      if (this.cState.recoiling)
        this.CancelDamageRecoil();
      this.BackOnGround();
      this.floatingBufferTimer = 0.0f;
    }
    else
      this.floatingBufferTimer = 0.0f;
  }

  public Transform LocateSpawnPoint()
  {
    GameObject[] gameObjectsWithTag = GameObject.FindGameObjectsWithTag("RespawnPoint");
    for (int index = 0; index < gameObjectsWithTag.Length; ++index)
    {
      if (gameObjectsWithTag[index].name == this.playerData.GetString("respawnMarkerName"))
        return gameObjectsWithTag[index].transform;
    }
    return (Transform) null;
  }

  private void CancelJump()
  {
    this.cState.jumping = false;
    this.jumpReleaseQueuing = false;
    this.jump_steps = 0;
  }

  private void CancelDoubleJump()
  {
    this.cState.doubleJumping = false;
    this.doubleJump_steps = 0;
  }

  private void CancelDash()
  {
    if (this.cState.shadowDashing)
      this.cState.shadowDashing = false;
    this.cState.dashing = false;
    this.dash_timer = 0.0f;
    this.AffectedByGravity(true);
    this.sharpShadowPrefab.SetActive(false);
    if (this.dashParticlesPrefab.GetComponent<ParticleSystem>().enableEmission)
      this.dashParticlesPrefab.GetComponent<ParticleSystem>().enableEmission = false;
    if (!this.shadowdashParticlesPrefab.GetComponent<ParticleSystem>().enableEmission)
      return;
    this.shadowdashParticlesPrefab.GetComponent<ParticleSystem>().enableEmission = false;
  }

  private void CancelWallsliding()
  {
    this.wallslideDustPrefab.enableEmission = false;
    this.wallSlideVibrationPlayer.Stop();
    this.cState.wallSliding = false;
    this.wallSlidingL = false;
    this.wallSlidingR = false;
    this.touchingWallL = false;
    this.touchingWallR = false;
  }

  private void CancelBackDash()
  {
    this.cState.backDashing = false;
    this.back_dash_timer = 0.0f;
  }

  private void CancelDownAttack()
  {
    if (!this.cState.downAttacking)
      return;
    this.slashComponent.CancelAttack();
    this.ResetAttacks();
  }

  private void CancelAttack()
  {
    if (!this.cState.attacking)
      return;
    this.slashComponent.CancelAttack();
    this.ResetAttacks();
  }

  private void CancelBounce()
  {
    this.cState.bouncing = false;
    this.cState.shroomBouncing = false;
    this.bounceTimer = 0.0f;
  }

  private void CancelRecoilHorizontal()
  {
    this.cState.recoilingLeft = false;
    this.cState.recoilingRight = false;
    this.recoilSteps = 0;
  }

  private void CancelDamageRecoil()
  {
    this.cState.recoiling = false;
    this.recoilTimer = 0.0f;
    this.ResetMotion();
    this.AffectedByGravity(true);
    this.SetDamageMode(DamageMode.FULL_DAMAGE);
  }

  private void CancelFallEffects()
  {
    this.fallRumble = false;
    this.audioCtrl.StopSound(HeroSounds.FALLING);
    GameCameras.instance.cameraShakeFSM.Fsm.Variables.FindFsmBool("RumblingFall").Value = false;
  }

  private void ResetAttacks()
  {
    this.cState.nailCharging = false;
    this.nailChargeTimer = 0.0f;
    this.cState.attacking = false;
    this.cState.upAttacking = false;
    this.cState.downAttacking = false;
    this.attack_time = 0.0f;
  }

  private void ResetAttacksDash()
  {
    this.cState.attacking = false;
    this.cState.upAttacking = false;
    this.cState.downAttacking = false;
    this.attack_time = 0.0f;
  }

  private void ResetMotion()
  {
    this.CancelJump();
    this.CancelDoubleJump();
    this.CancelDash();
    this.CancelBackDash();
    this.CancelBounce();
    this.CancelRecoilHorizontal();
    this.CancelWallsliding();
    this.rb2d.velocity = Vector2.zero;
    this.transition_vel = Vector2.zero;
    this.wallLocked = false;
    this.nailChargeTimer = 0.0f;
  }

  private void ResetMotionNotVelocity()
  {
    this.CancelJump();
    this.CancelDoubleJump();
    this.CancelDash();
    this.CancelBackDash();
    this.CancelBounce();
    this.CancelRecoilHorizontal();
    this.CancelWallsliding();
    this.transition_vel = Vector2.zero;
    this.wallLocked = false;
  }

  private void ResetLook()
  {
    this.cState.lookingUp = false;
    this.cState.lookingDown = false;
    this.cState.lookingUpAnim = false;
    this.cState.lookingDownAnim = false;
    this.lookDelayTimer = 0.0f;
  }

  private void ResetInput()
  {
    this.move_input = 0.0f;
    this.vertical_input = 0.0f;
  }

  private void BackOnGround()
  {
    if (this.landingBufferSteps <= 0)
    {
      this.landingBufferSteps = this.LANDING_BUFFER_STEPS;
      if (!this.cState.onGround && !this.hardLanded && !this.cState.superDashing)
      {
        this.softLandingEffectPrefab.Spawn(this.transform.position);
        VibrationManager.PlayVibrationClipOneShot(this.softLandVibration);
      }
    }
    this.cState.falling = false;
    this.fallTimer = 0.0f;
    this.dashLandingTimer = 0.0f;
    this.cState.willHardLand = false;
    this.hardLandingTimer = 0.0f;
    this.hardLanded = false;
    this.jump_steps = 0;
    if (this.cState.doubleJumping)
      this.HeroJump();
    this.SetState(ActorStates.grounded);
    this.cState.onGround = true;
    this.airDashed = false;
    this.doubleJumped = false;
    if (!this.dJumpWingsPrefab.activeSelf)
      return;
    this.dJumpWingsPrefab.SetActive(false);
  }

  private void JumpReleased()
  {
    if ((double) this.rb2d.velocity.y > 0.0 && this.jumped_steps >= this.JUMP_STEPS_MIN && !this.inAcid && !this.cState.shroomBouncing)
    {
      if (this.jumpReleaseQueueingEnabled)
      {
        if (this.jumpReleaseQueuing && this.jumpReleaseQueueSteps <= 0)
        {
          this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, 0.0f);
          this.CancelJump();
        }
      }
      else
      {
        this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, 0.0f);
        this.CancelJump();
      }
    }
    this.jumpQueuing = false;
    this.doubleJumpQueuing = false;
    if (!this.cState.swimming)
      return;
    this.cState.swimming = false;
  }

  private void FinishedDashing()
  {
    this.CancelDash();
    this.AffectedByGravity(true);
    this.animCtrl.FinishedDash();
    this.proxyFSM.SendEvent("HeroCtrl-DashEnd");
    if (!this.cState.touchingWall || this.cState.onGround || ((this.playerData.GetBool("hasWalljump") ? 1 : 0) & (this.touchingWallL ? 1 : (this.touchingWallR ? 1 : 0))) == 0)
      return;
    this.wallslideDustPrefab.enableEmission = true;
    this.wallSlideVibrationPlayer.Play();
    this.cState.wallSliding = true;
    this.cState.willHardLand = false;
    if (this.touchingWallL)
      this.wallSlidingL = true;
    if (this.touchingWallR)
      this.wallSlidingR = true;
    if (!this.dashingDown)
      return;
    this.FlipSprite();
  }

  private void SetStartingMotionState() => this.SetStartingMotionState(false);

  private void SetStartingMotionState(bool preventRunDip)
  {
    this.move_input = this.acceptingInput | preventRunDip ? this.inputHandler.inputActions.moveVector.X : 0.0f;
    this.cState.touchingWall = false;
    if (this.CheckTouchingGround())
    {
      this.cState.onGround = true;
      this.SetState(ActorStates.grounded);
      this.ResetAirMoves();
      if (this.enteringVertically)
      {
        this.SpawnSoftLandingPrefab();
        this.animCtrl.playLanding = true;
        this.enteringVertically = false;
      }
    }
    else
    {
      this.cState.onGround = false;
      this.SetState(ActorStates.airborne);
    }
    this.animCtrl.UpdateState(this.hero_state);
  }

  [Obsolete("This was used specifically for underwater swimming in acid but is no longer in use.")]
  private void EnterAcid()
  {
    this.rb2d.gravityScale = this.UNDERWATER_GRAVITY;
    this.inAcid = true;
    this.cState.inAcid = true;
  }

  [Obsolete("This was used specifically for underwater swimming in acid but is no longer in use.")]
  private void ExitAcid()
  {
    this.rb2d.gravityScale = this.DEFAULT_GRAVITY;
    this.inAcid = false;
    this.cState.inAcid = false;
    this.airDashed = false;
    this.doubleJumped = false;
    if (!this.inputHandler.inputActions.jump.IsPressed)
      return;
    this.HeroJump();
  }

  private void TileMapTest()
  {
    if (!this.tilemapTestActive || this.cState.jumping)
      return;
    Vector2 position = (Vector2) this.transform.position;
    Vector2 direction = new Vector2(this.positionHistory[0].x - position.x, this.positionHistory[0].y - position.y);
    float magnitude = direction.magnitude;
    RaycastHit2D raycastHit2D = Physics2D.Raycast(position, direction, magnitude, 256 /*0x0100*/);
    if (!((UnityEngine.Object) raycastHit2D.collider != (UnityEngine.Object) null))
      return;
    Debug.LogFormat("TERRAIN INGRESS {0} at {1} Jumping: {2}", (object) this.gm.GetSceneNameString(), (object) position, (object) this.cState.jumping);
    this.ResetMotion();
    this.rb2d.velocity = Vector2.zero;
    if (this.cState.dashing)
    {
      this.FinishedDashing();
      this.transform.SetPosition2D(this.positionHistory[1]);
    }
    if (this.cState.superDashing)
    {
      this.transform.SetPosition2D(raycastHit2D.point);
      this.superDash.SendEvent("HIT WALL");
    }
    if (this.cState.spellQuake)
    {
      this.spellControl.SendEvent("Hero Landed");
      this.transform.SetPosition2D(this.positionHistory[1]);
    }
    this.tilemapTestActive = false;
    this.tilemapTestCoroutine = this.StartCoroutine((IEnumerator) this.TilemapTestPause());
  }

  private IEnumerator TilemapTestPause()
  {
    yield return (object) new WaitForSeconds(0.1f);
    this.tilemapTestActive = true;
  }

  private void StopTilemapTest()
  {
    if (this.tilemapTestCoroutine == null)
      return;
    this.StopCoroutine(this.tilemapTestCoroutine);
    this.tilemapTestActive = false;
  }

  public IEnumerator CheckForTerrainThunk(AttackDirection attackDir)
  {
    bool terrainHit = false;
    float thunkTimer = this.NAIL_TERRAIN_CHECK_TIME;
    while ((double) thunkTimer > 0.0)
    {
      if (!terrainHit)
      {
        float num1 = 0.25f;
        float num2 = attackDir != AttackDirection.normal ? 1.5f : 2f;
        float num3 = 1f;
        if (this.playerData.GetBool("equippedCharm_18"))
          num3 += 0.2f;
        if (this.playerData.GetBool("equippedCharm_13"))
          num3 += 0.3f;
        float distance = num2 * num3;
        Vector2 size = new Vector2(0.45f, 0.45f);
        Vector2 origin1 = new Vector2(this.col2d.bounds.center.x, this.col2d.bounds.center.y + num1);
        Vector2 origin2;
        ref Vector2 local1 = ref origin2;
        Bounds bounds = this.col2d.bounds;
        double x1 = (double) bounds.center.x;
        bounds = this.col2d.bounds;
        double y1 = (double) bounds.max.y;
        local1 = new Vector2((float) x1, (float) y1);
        Vector2 origin3;
        ref Vector2 local2 = ref origin3;
        bounds = this.col2d.bounds;
        double x2 = (double) bounds.center.x;
        bounds = this.col2d.bounds;
        double y2 = (double) bounds.min.y;
        local2 = new Vector2((float) x2, (float) y2);
        int layerMask = 33554688 /*0x02000100*/;
        RaycastHit2D raycastHit2D = new RaycastHit2D();
        switch (attackDir)
        {
          case AttackDirection.normal:
            raycastHit2D = this.cState.facingRight && !this.cState.wallSliding || !this.cState.facingRight && this.cState.wallSliding ? Physics2D.BoxCast(origin1, size, 0.0f, Vector2.right, distance, layerMask) : Physics2D.BoxCast(origin1, size, 0.0f, Vector2.left, distance, layerMask);
            break;
          case AttackDirection.upward:
            raycastHit2D = Physics2D.BoxCast(origin2, size, 0.0f, Vector2.up, distance, layerMask);
            break;
          case AttackDirection.downward:
            raycastHit2D = Physics2D.BoxCast(origin3, size, 0.0f, Vector2.down, distance, layerMask);
            break;
        }
        if ((UnityEngine.Object) raycastHit2D.collider != (UnityEngine.Object) null && !raycastHit2D.collider.isTrigger)
        {
          NonThunker component = raycastHit2D.collider.gameObject.GetComponent<NonThunker>();
          if (!((UnityEngine.Object) component != (UnityEngine.Object) null) || !component.active)
          {
            terrainHit = true;
            this.nailTerrainImpactEffectPrefab.Spawn((Vector3) raycastHit2D.point, Quaternion.Euler(0.0f, 0.0f, UnityEngine.Random.Range(0.0f, 360f)));
            switch (attackDir)
            {
              case AttackDirection.normal:
                if (this.cState.facingRight)
                {
                  this.RecoilLeft();
                  break;
                }
                this.RecoilRight();
                break;
              case AttackDirection.upward:
                this.RecoilDown();
                break;
            }
          }
        }
        thunkTimer -= Time.deltaTime;
      }
      yield return (object) null;
    }
  }

  private bool CheckStillTouchingWall(CollisionSide side, bool checkTop = false)
  {
    Vector2 origin1;
    ref Vector2 local1 = ref origin1;
    Bounds bounds1 = this.col2d.bounds;
    double x1 = (double) bounds1.min.x;
    bounds1 = this.col2d.bounds;
    double y1 = (double) bounds1.max.y;
    local1 = new Vector2((float) x1, (float) y1);
    Vector2 origin2;
    ref Vector2 local2 = ref origin2;
    Bounds bounds2 = this.col2d.bounds;
    double x2 = (double) bounds2.min.x;
    bounds2 = this.col2d.bounds;
    double y2 = (double) bounds2.center.y;
    local2 = new Vector2((float) x2, (float) y2);
    Vector2 origin3;
    ref Vector2 local3 = ref origin3;
    Bounds bounds3 = this.col2d.bounds;
    double x3 = (double) bounds3.min.x;
    bounds3 = this.col2d.bounds;
    double y3 = (double) bounds3.min.y;
    local3 = new Vector2((float) x3, (float) y3);
    Vector2 origin4;
    ref Vector2 local4 = ref origin4;
    Bounds bounds4 = this.col2d.bounds;
    double x4 = (double) bounds4.max.x;
    bounds4 = this.col2d.bounds;
    double y4 = (double) bounds4.max.y;
    local4 = new Vector2((float) x4, (float) y4);
    Vector2 origin5;
    ref Vector2 local5 = ref origin5;
    Bounds bounds5 = this.col2d.bounds;
    double x5 = (double) bounds5.max.x;
    bounds5 = this.col2d.bounds;
    double y5 = (double) bounds5.center.y;
    local5 = new Vector2((float) x5, (float) y5);
    Vector2 origin6;
    ref Vector2 local6 = ref origin6;
    Bounds bounds6 = this.col2d.bounds;
    double x6 = (double) bounds6.max.x;
    bounds6 = this.col2d.bounds;
    double y6 = (double) bounds6.min.y;
    local6 = new Vector2((float) x6, (float) y6);
    float distance = 0.1f;
    RaycastHit2D raycastHit2D1 = new RaycastHit2D();
    RaycastHit2D raycastHit2D2 = new RaycastHit2D();
    RaycastHit2D raycastHit2D3 = new RaycastHit2D();
    RaycastHit2D raycastHit2D4;
    RaycastHit2D raycastHit2D5;
    switch (side)
    {
      case CollisionSide.left:
        if (checkTop)
          raycastHit2D1 = Physics2D.Raycast(origin1, Vector2.left, distance, 256 /*0x0100*/);
        raycastHit2D4 = Physics2D.Raycast(origin2, Vector2.left, distance, 256 /*0x0100*/);
        raycastHit2D5 = Physics2D.Raycast(origin3, Vector2.left, distance, 256 /*0x0100*/);
        break;
      case CollisionSide.right:
        if (checkTop)
          raycastHit2D1 = Physics2D.Raycast(origin4, Vector2.right, distance, 256 /*0x0100*/);
        raycastHit2D4 = Physics2D.Raycast(origin5, Vector2.right, distance, 256 /*0x0100*/);
        raycastHit2D5 = Physics2D.Raycast(origin6, Vector2.right, distance, 256 /*0x0100*/);
        break;
      default:
        Debug.LogError((object) "Invalid CollisionSide specified.");
        return false;
    }
    if ((UnityEngine.Object) raycastHit2D4.collider != (UnityEngine.Object) null)
    {
      bool flag = true;
      if (raycastHit2D4.collider.isTrigger)
        flag = false;
      if ((UnityEngine.Object) raycastHit2D4.collider.GetComponent<SteepSlope>() != (UnityEngine.Object) null)
        flag = false;
      if ((UnityEngine.Object) raycastHit2D4.collider.GetComponent<NonSlider>() != (UnityEngine.Object) null)
        flag = false;
      if (flag)
        return true;
    }
    if ((UnityEngine.Object) raycastHit2D5.collider != (UnityEngine.Object) null)
    {
      bool flag = true;
      if (raycastHit2D5.collider.isTrigger)
        flag = false;
      if ((UnityEngine.Object) raycastHit2D5.collider.GetComponent<SteepSlope>() != (UnityEngine.Object) null)
        flag = false;
      if ((UnityEngine.Object) raycastHit2D5.collider.GetComponent<NonSlider>() != (UnityEngine.Object) null)
        flag = false;
      if (flag)
        return true;
    }
    if (checkTop && (UnityEngine.Object) raycastHit2D1.collider != (UnityEngine.Object) null)
    {
      bool flag = true;
      if (raycastHit2D1.collider.isTrigger)
        flag = false;
      if ((UnityEngine.Object) raycastHit2D1.collider.GetComponent<SteepSlope>() != (UnityEngine.Object) null)
        flag = false;
      if ((UnityEngine.Object) raycastHit2D1.collider.GetComponent<NonSlider>() != (UnityEngine.Object) null)
        flag = false;
      if (flag)
        return true;
    }
    return false;
  }

  public bool CheckForBump(CollisionSide side)
  {
    float num1 = 0.025f;
    float num2 = 0.2f;
    Vector2 vector2_1;
    ref Vector2 local1 = ref vector2_1;
    Bounds bounds1 = this.col2d.bounds;
    double x1 = (double) bounds1.min.x + (double) num2;
    bounds1 = this.col2d.bounds;
    double y1 = (double) bounds1.min.y + 0.20000000298023224;
    local1 = new Vector2((float) x1, (float) y1);
    Vector2 vector2_2;
    ref Vector2 local2 = ref vector2_2;
    Bounds bounds2 = this.col2d.bounds;
    double x2 = (double) bounds2.min.x + (double) num2;
    bounds2 = this.col2d.bounds;
    double y2 = (double) bounds2.min.y - (double) num1;
    local2 = new Vector2((float) x2, (float) y2);
    Vector2 vector2_3;
    ref Vector2 local3 = ref vector2_3;
    Bounds bounds3 = this.col2d.bounds;
    double x3 = (double) bounds3.max.x - (double) num2;
    bounds3 = this.col2d.bounds;
    double y3 = (double) bounds3.min.y + 0.20000000298023224;
    local3 = new Vector2((float) x3, (float) y3);
    Vector2 vector2_4;
    ref Vector2 local4 = ref vector2_4;
    Bounds bounds4 = this.col2d.bounds;
    double x4 = (double) bounds4.max.x - (double) num2;
    bounds4 = this.col2d.bounds;
    double y4 = (double) bounds4.min.y - (double) num1;
    local4 = new Vector2((float) x4, (float) y4);
    float distance = 0.32f + num2;
    RaycastHit2D raycastHit2D1 = new RaycastHit2D();
    RaycastHit2D raycastHit2D2 = new RaycastHit2D();
    switch (side)
    {
      case CollisionSide.left:
        Debug.DrawLine((Vector3) vector2_2, (Vector3) (vector2_2 + Vector2.left * distance), Color.cyan, 0.15f);
        Debug.DrawLine((Vector3) vector2_1, (Vector3) (vector2_1 + Vector2.left * distance), Color.cyan, 0.15f);
        raycastHit2D2 = Physics2D.Raycast(vector2_2, Vector2.left, distance, 256 /*0x0100*/);
        raycastHit2D1 = Physics2D.Raycast(vector2_1, Vector2.left, distance, 256 /*0x0100*/);
        break;
      case CollisionSide.right:
        Debug.DrawLine((Vector3) vector2_4, (Vector3) (vector2_4 + Vector2.right * distance), Color.cyan, 0.15f);
        Debug.DrawLine((Vector3) vector2_3, (Vector3) (vector2_3 + Vector2.right * distance), Color.cyan, 0.15f);
        raycastHit2D2 = Physics2D.Raycast(vector2_4, Vector2.right, distance, 256 /*0x0100*/);
        raycastHit2D1 = Physics2D.Raycast(vector2_3, Vector2.right, distance, 256 /*0x0100*/);
        break;
      default:
        Debug.LogError((object) "Invalid CollisionSide specified.");
        break;
    }
    if ((UnityEngine.Object) raycastHit2D2.collider != (UnityEngine.Object) null && (UnityEngine.Object) raycastHit2D1.collider == (UnityEngine.Object) null)
    {
      Vector2 vector2_5 = raycastHit2D2.point + new Vector2(side == CollisionSide.right ? 0.1f : -0.1f, 1f);
      RaycastHit2D raycastHit2D3 = Physics2D.Raycast(vector2_5, Vector2.down, 1.5f, 256 /*0x0100*/);
      Vector2 vector2_6 = raycastHit2D2.point + new Vector2(side == CollisionSide.right ? -0.1f : 0.1f, 1f);
      RaycastHit2D raycastHit2D4 = Physics2D.Raycast(vector2_6, Vector2.down, 1.5f, 256 /*0x0100*/);
      if ((UnityEngine.Object) raycastHit2D3.collider != (UnityEngine.Object) null)
      {
        Debug.DrawLine((Vector3) vector2_5, (Vector3) raycastHit2D3.point, Color.cyan, 0.15f);
        if (!((UnityEngine.Object) raycastHit2D4.collider != (UnityEngine.Object) null))
          return true;
        Debug.DrawLine((Vector3) vector2_6, (Vector3) raycastHit2D4.point, Color.cyan, 0.15f);
        float num3 = raycastHit2D3.point.y - raycastHit2D4.point.y;
        if ((double) num3 > 0.0)
        {
          Debug.Log((object) ("Bump Height: " + num3.ToString()));
          return true;
        }
      }
    }
    return false;
  }

  public bool CheckNearRoof()
  {
    Vector2 max = (Vector2) this.col2d.bounds.max;
    Vector2 origin1;
    ref Vector2 local1 = ref origin1;
    Bounds bounds1 = this.col2d.bounds;
    double x1 = (double) bounds1.min.x;
    bounds1 = this.col2d.bounds;
    double y1 = (double) bounds1.max.y;
    local1 = new Vector2((float) x1, (float) y1);
    Bounds bounds2 = this.col2d.bounds;
    double x2 = (double) bounds2.center.x;
    bounds2 = this.col2d.bounds;
    double y2 = (double) bounds2.max.y;
    Vector2 vector2 = new Vector2((float) x2, (float) y2);
    Vector2 origin2;
    ref Vector2 local2 = ref origin2;
    Bounds bounds3 = this.col2d.bounds;
    double x3 = (double) bounds3.center.x;
    bounds3 = this.col2d.bounds;
    double num1 = (double) bounds3.size.x / 4.0;
    double x4 = x3 + num1;
    bounds3 = this.col2d.bounds;
    double y3 = (double) bounds3.max.y;
    local2 = new Vector2((float) x4, (float) y3);
    Bounds bounds4 = this.col2d.bounds;
    double x5 = (double) bounds4.center.x;
    bounds4 = this.col2d.bounds;
    double num2 = (double) bounds4.size.x / 4.0;
    double x6 = x5 - num2;
    bounds4 = this.col2d.bounds;
    double y4 = (double) bounds4.max.y;
    Vector2 origin3 = new Vector2((float) x6, (float) y4);
    Vector2 direction1 = new Vector2(-0.5f, 1f);
    Vector2 direction2 = new Vector2(0.5f, 1f);
    Vector2 up = Vector2.up;
    RaycastHit2D raycastHit2D1 = Physics2D.Raycast(origin1, direction1, 2f, 256 /*0x0100*/);
    RaycastHit2D raycastHit2D2 = Physics2D.Raycast(max, direction2, 2f, 256 /*0x0100*/);
    RaycastHit2D raycastHit2D3 = Physics2D.Raycast(origin2, up, 1f, 256 /*0x0100*/);
    Vector2 direction3 = up;
    RaycastHit2D raycastHit2D4 = Physics2D.Raycast(origin3, direction3, 1f, 256 /*0x0100*/);
    return (UnityEngine.Object) raycastHit2D1.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D2.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D3.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D4.collider != (UnityEngine.Object) null;
  }

  public bool CheckTouchingGround()
  {
    Vector2 vector2_1;
    ref Vector2 local = ref vector2_1;
    Bounds bounds1 = this.col2d.bounds;
    double x1 = (double) bounds1.min.x;
    bounds1 = this.col2d.bounds;
    double y1 = (double) bounds1.center.y;
    local = new Vector2((float) x1, (float) y1);
    Vector2 center = (Vector2) this.col2d.bounds.center;
    Bounds bounds2 = this.col2d.bounds;
    double x2 = (double) bounds2.max.x;
    bounds2 = this.col2d.bounds;
    double y2 = (double) bounds2.center.y;
    Vector2 vector2_2 = new Vector2((float) x2, (float) y2);
    bounds2 = this.col2d.bounds;
    float distance = bounds2.extents.y + 0.16f;
    Debug.DrawRay((Vector3) vector2_1, (Vector3) Vector2.down, Color.yellow);
    Debug.DrawRay((Vector3) center, (Vector3) Vector2.down, Color.yellow);
    Debug.DrawRay((Vector3) vector2_2, (Vector3) Vector2.down, Color.yellow);
    RaycastHit2D raycastHit2D1 = Physics2D.Raycast(vector2_1, Vector2.down, distance, 256 /*0x0100*/);
    RaycastHit2D raycastHit2D2 = Physics2D.Raycast(center, Vector2.down, distance, 256 /*0x0100*/);
    RaycastHit2D raycastHit2D3 = Physics2D.Raycast(vector2_2, Vector2.down, distance, 256 /*0x0100*/);
    return (UnityEngine.Object) raycastHit2D1.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D2.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D3.collider != (UnityEngine.Object) null;
  }

  private List<CollisionSide> CheckTouching(PhysLayers layer)
  {
    List<CollisionSide> collisionSideList = new List<CollisionSide>(4);
    Bounds bounds = this.col2d.bounds;
    Vector3 center = bounds.center;
    bounds = this.col2d.bounds;
    float distance1 = bounds.extents.x + 0.16f;
    bounds = this.col2d.bounds;
    float distance2 = bounds.extents.y + 0.16f;
    RaycastHit2D raycastHit2D1 = Physics2D.Raycast((Vector2) center, Vector2.up, distance2, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D2 = Physics2D.Raycast((Vector2) center, Vector2.right, distance1, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D3 = Physics2D.Raycast((Vector2) center, Vector2.down, distance2, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D4 = Physics2D.Raycast((Vector2) center, Vector2.left, distance1, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    if ((UnityEngine.Object) raycastHit2D1.collider != (UnityEngine.Object) null)
      collisionSideList.Add(CollisionSide.top);
    if ((UnityEngine.Object) raycastHit2D2.collider != (UnityEngine.Object) null)
      collisionSideList.Add(CollisionSide.right);
    if ((UnityEngine.Object) raycastHit2D3.collider != (UnityEngine.Object) null)
      collisionSideList.Add(CollisionSide.bottom);
    if ((UnityEngine.Object) raycastHit2D4.collider != (UnityEngine.Object) null)
      collisionSideList.Add(CollisionSide.left);
    return collisionSideList;
  }

  private List<CollisionSide> CheckTouchingAdvanced(PhysLayers layer)
  {
    List<CollisionSide> collisionSideList = new List<CollisionSide>();
    Vector2 origin1;
    ref Vector2 local1 = ref origin1;
    Bounds bounds1 = this.col2d.bounds;
    double x1 = (double) bounds1.min.x;
    bounds1 = this.col2d.bounds;
    double y1 = (double) bounds1.max.y;
    local1 = new Vector2((float) x1, (float) y1);
    Vector2 origin2;
    ref Vector2 local2 = ref origin2;
    Bounds bounds2 = this.col2d.bounds;
    double x2 = (double) bounds2.center.x;
    bounds2 = this.col2d.bounds;
    double y2 = (double) bounds2.max.y;
    local2 = new Vector2((float) x2, (float) y2);
    Vector2 origin3;
    ref Vector2 local3 = ref origin3;
    Bounds bounds3 = this.col2d.bounds;
    double x3 = (double) bounds3.max.x;
    bounds3 = this.col2d.bounds;
    double y3 = (double) bounds3.max.y;
    local3 = new Vector2((float) x3, (float) y3);
    Bounds bounds4 = this.col2d.bounds;
    double x4 = (double) bounds4.min.x;
    bounds4 = this.col2d.bounds;
    double y4 = (double) bounds4.center.y;
    Vector2 origin4 = new Vector2((float) x4, (float) y4);
    Vector2 origin5;
    ref Vector2 local4 = ref origin5;
    bounds4 = this.col2d.bounds;
    double x5 = (double) bounds4.max.x;
    bounds4 = this.col2d.bounds;
    double y5 = (double) bounds4.center.y;
    local4 = new Vector2((float) x5, (float) y5);
    bounds4 = this.col2d.bounds;
    double x6 = (double) bounds4.min.x;
    bounds4 = this.col2d.bounds;
    double y6 = (double) bounds4.min.y;
    Vector2 origin6 = new Vector2((float) x6, (float) y6);
    bounds4 = this.col2d.bounds;
    double x7 = (double) bounds4.center.x;
    bounds4 = this.col2d.bounds;
    double y7 = (double) bounds4.min.y;
    Vector2 origin7 = new Vector2((float) x7, (float) y7);
    bounds4 = this.col2d.bounds;
    double x8 = (double) bounds4.max.x;
    bounds4 = this.col2d.bounds;
    double y8 = (double) bounds4.min.y;
    Vector2 origin8 = new Vector2((float) x8, (float) y8);
    RaycastHit2D raycastHit2D1 = Physics2D.Raycast(origin1, Vector2.up, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D2 = Physics2D.Raycast(origin2, Vector2.up, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D3 = Physics2D.Raycast(origin3, Vector2.up, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D4 = Physics2D.Raycast(origin3, Vector2.right, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D5 = Physics2D.Raycast(origin5, Vector2.right, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D6 = Physics2D.Raycast(origin8, Vector2.right, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D7 = Physics2D.Raycast(origin8, Vector2.down, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    Vector2 down = Vector2.down;
    int layerMask1 = 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM));
    RaycastHit2D raycastHit2D8 = Physics2D.Raycast(origin7, down, 0.16f, layerMask1);
    RaycastHit2D raycastHit2D9 = Physics2D.Raycast(origin6, Vector2.down, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    RaycastHit2D raycastHit2D10 = Physics2D.Raycast(origin6, Vector2.left, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    Vector2 left = Vector2.left;
    int layerMask2 = 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM));
    RaycastHit2D raycastHit2D11 = Physics2D.Raycast(origin4, left, 0.16f, layerMask2);
    RaycastHit2D raycastHit2D12 = Physics2D.Raycast(origin1, Vector2.left, 0.16f, 1 << (int) (layer & (PhysLayers.ENEMY_DETECTOR | PhysLayers.ITEM)));
    if ((UnityEngine.Object) raycastHit2D1.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D2.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D3.collider != (UnityEngine.Object) null)
      collisionSideList.Add(CollisionSide.top);
    if ((UnityEngine.Object) raycastHit2D4.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D5.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D6.collider != (UnityEngine.Object) null)
      collisionSideList.Add(CollisionSide.right);
    if ((UnityEngine.Object) raycastHit2D7.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D8.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D9.collider != (UnityEngine.Object) null)
      collisionSideList.Add(CollisionSide.bottom);
    if ((UnityEngine.Object) raycastHit2D10.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D11.collider != (UnityEngine.Object) null || (UnityEngine.Object) raycastHit2D12.collider != (UnityEngine.Object) null)
      collisionSideList.Add(CollisionSide.left);
    return collisionSideList;
  }

  private CollisionSide FindCollisionDirection(Collision2D collision)
  {
    Vector2 normal = collision.GetSafeContact().Normal;
    float x = normal.x;
    float y = normal.y;
    if ((double) y >= 0.5)
      return CollisionSide.bottom;
    if ((double) y <= -0.5)
      return CollisionSide.top;
    if ((double) x < 0.0)
      return CollisionSide.right;
    if ((double) x > 0.0)
      return CollisionSide.left;
    Debug.LogError((object) $"ERROR: unable to determine direction of collision - contact points at ({normal.x.ToString()},{normal.y.ToString()})");
    return CollisionSide.bottom;
  }

  private bool CanJump()
  {
    if (this.hero_state == ActorStates.no_input || this.hero_state == ActorStates.hard_landing || this.hero_state == ActorStates.dash_landing || this.cState.wallSliding || this.cState.dashing || this.cState.backDashing || this.cState.jumping || this.cState.bouncing || this.cState.shroomBouncing)
      return false;
    if (this.cState.onGround)
      return true;
    if (this.ledgeBufferSteps <= 0 || this.cState.dead || this.cState.hazardDeath || this.controlReqlinquished || this.headBumpSteps > 0 || this.CheckNearRoof())
      return false;
    this.ledgeBufferSteps = 0;
    return true;
  }

  private bool CanDoubleJump()
  {
    return this.playerData.GetBool("hasDoubleJump") && !this.controlReqlinquished && !this.doubleJumped && !this.inAcid && this.hero_state != ActorStates.no_input && this.hero_state != ActorStates.hard_landing && this.hero_state != ActorStates.dash_landing && !this.cState.dashing && !this.cState.wallSliding && !this.cState.backDashing && !this.cState.attacking && !this.cState.bouncing && !this.cState.shroomBouncing && !this.cState.onGround;
  }

  private bool CanInfiniteAirJump()
  {
    return this.playerData.GetBool("infiniteAirJump") && this.hero_state != ActorStates.hard_landing && !this.cState.onGround;
  }

  private bool CanSwim()
  {
    return this.hero_state != ActorStates.no_input && this.hero_state != ActorStates.hard_landing && this.hero_state != ActorStates.dash_landing && !this.cState.attacking && !this.cState.dashing && !this.cState.jumping && !this.cState.bouncing && !this.cState.shroomBouncing && !this.cState.onGround && this.inAcid;
  }

  private bool CanDash()
  {
    return this.hero_state != ActorStates.no_input && this.hero_state != ActorStates.hard_landing && this.hero_state != ActorStates.dash_landing && (double) this.dashCooldownTimer <= 0.0 && !this.cState.dashing && !this.cState.backDashing && (!this.cState.attacking || (double) this.attack_time >= (double) this.ATTACK_RECOVERY_TIME) && !this.cState.preventDash && (this.cState.onGround || !this.airDashed || this.cState.wallSliding) && !this.cState.hazardDeath && this.playerData.GetBool("canDash");
  }

  private bool CanAttack()
  {
    return (double) this.attack_cooldown <= 0.0 && !this.cState.attacking && !this.cState.dashing && !this.cState.dead && !this.cState.hazardDeath && !this.cState.hazardRespawning && !this.controlReqlinquished && this.hero_state != ActorStates.no_input && this.hero_state != ActorStates.hard_landing && this.hero_state != ActorStates.dash_landing;
  }

  private bool CanNailCharge()
  {
    return !this.cState.attacking && !this.controlReqlinquished && !this.cState.recoiling && !this.cState.recoilingLeft && !this.cState.recoilingRight && this.playerData.GetBool("hasNailArt");
  }

  private bool CanWallSlide()
  {
    return this.cState.wallSliding && this.gm.isPaused || !this.cState.touchingNonSlider && !this.inAcid && !this.cState.dashing && this.playerData.GetBool("hasWalljump") && !this.cState.onGround && !this.cState.recoiling && !this.gm.isPaused && !this.controlReqlinquished && !this.cState.transitioning && (this.cState.falling || this.cState.wallSliding) && !this.cState.doubleJumping && this.CanInput();
  }

  private bool CanTakeDamage()
  {
    return this.damageMode != DamageMode.NO_DAMAGE && this.transitionState == HeroTransitionState.WAITING_TO_TRANSITION && !this.cState.invulnerable && !this.cState.recoiling && !this.playerData.GetBool("isInvincible") && !this.cState.dead && !this.cState.hazardDeath && !BossSceneController.IsTransitioning;
  }

  private bool CanWallJump()
  {
    return this.playerData.GetBool("hasWalljump") && !this.cState.touchingNonSlider && (this.cState.wallSliding || this.cState.touchingWall && !this.cState.onGround);
  }

  private bool ShouldHardLand(Collision2D collision)
  {
    return !(bool) (UnityEngine.Object) collision.gameObject.GetComponent<NoHardLanding>() && this.cState.willHardLand && !this.inAcid && this.hero_state != ActorStates.hard_landing;
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (this.cState.superDashing && (this.CheckStillTouchingWall(CollisionSide.left) || this.CheckStillTouchingWall(CollisionSide.right)))
      this.superDash.SendEvent("HIT WALL");
    if ((collision.gameObject.layer == 8 || collision.gameObject.CompareTag("HeroWalkable")) && this.CheckTouchingGround())
      this.proxyFSM.SendEvent("HeroCtrl-Landed");
    if (this.hero_state != ActorStates.no_input)
    {
      CollisionSide collisionDirection = this.FindCollisionDirection(collision);
      if (collision.gameObject.layer != 8 && !collision.gameObject.CompareTag("HeroWalkable"))
        return;
      this.fallTrailGenerated = false;
      if (collisionDirection == CollisionSide.top)
      {
        this.headBumpSteps = this.HEAD_BUMP_STEPS;
        if (this.cState.jumping)
        {
          this.CancelJump();
          this.CancelDoubleJump();
        }
        if (this.cState.bouncing)
        {
          this.CancelBounce();
          this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, 0.0f);
        }
        if (this.cState.shroomBouncing)
        {
          this.CancelBounce();
          this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, 0.0f);
        }
      }
      if (collisionDirection != CollisionSide.bottom)
        return;
      if (this.cState.attacking)
        this.CancelDownAttack();
      if (this.ShouldHardLand(collision))
        this.DoHardLanding();
      else if ((UnityEngine.Object) collision.gameObject.GetComponent<SteepSlope>() == (UnityEngine.Object) null && this.hero_state != ActorStates.hard_landing)
        this.BackOnGround();
      if (!this.cState.dashing || !this.dashingDown)
        return;
      this.AffectedByGravity(true);
      this.SetState(ActorStates.dash_landing);
      this.hardLanded = true;
    }
    else
    {
      if (this.hero_state != ActorStates.no_input || this.transitionState != HeroTransitionState.DROPPING_DOWN || this.gatePosition != GatePosition.bottom && this.gatePosition != GatePosition.top)
        return;
      this.FinishedEnteringScene();
    }
  }

  private void OnCollisionStay2D(Collision2D collision)
  {
    if (this.cState.superDashing && (this.CheckStillTouchingWall(CollisionSide.left) || this.CheckStillTouchingWall(CollisionSide.right)))
      this.superDash.SendEvent("HIT WALL");
    if (this.hero_state == ActorStates.no_input || collision.gameObject.layer != 8)
      return;
    if ((UnityEngine.Object) collision.gameObject.GetComponent<NonSlider>() == (UnityEngine.Object) null)
    {
      this.cState.touchingNonSlider = false;
      if (this.CheckStillTouchingWall(CollisionSide.left))
      {
        this.cState.touchingWall = true;
        this.touchingWallL = true;
        this.touchingWallR = false;
      }
      else if (this.CheckStillTouchingWall(CollisionSide.right))
      {
        this.cState.touchingWall = true;
        this.touchingWallL = false;
        this.touchingWallR = true;
      }
      else
      {
        this.cState.touchingWall = false;
        this.touchingWallL = false;
        this.touchingWallR = false;
      }
      if (this.CheckTouchingGround())
      {
        if (this.ShouldHardLand(collision))
        {
          this.DoHardLanding();
        }
        else
        {
          if (this.hero_state == ActorStates.hard_landing || this.hero_state == ActorStates.dash_landing || !this.cState.falling)
            return;
          this.BackOnGround();
        }
      }
      else
      {
        if (!this.cState.jumping && !this.cState.falling)
          return;
        this.cState.onGround = false;
        this.proxyFSM.SendEvent("HeroCtrl-LeftGround");
        this.SetState(ActorStates.airborne);
      }
    }
    else
      this.cState.touchingNonSlider = true;
  }

  private void OnCollisionExit2D(Collision2D collision)
  {
    if (this.cState.recoilingLeft || this.cState.recoilingRight)
    {
      this.cState.touchingWall = false;
      this.touchingWallL = false;
      this.touchingWallR = false;
      this.cState.touchingNonSlider = false;
    }
    if (this.touchingWallL && !this.CheckStillTouchingWall(CollisionSide.left))
    {
      this.cState.touchingWall = false;
      this.touchingWallL = false;
    }
    if (this.touchingWallR && !this.CheckStillTouchingWall(CollisionSide.right))
    {
      this.cState.touchingWall = false;
      this.touchingWallR = false;
    }
    if (this.hero_state == ActorStates.no_input || this.cState.recoiling || collision.gameObject.layer != 8 || this.CheckTouchingGround())
      return;
    if (!this.cState.jumping && !this.fallTrailGenerated && this.cState.onGround)
    {
      if (this.playerData.GetInt("environmentType") != 6)
        this.fsm_fallTrail.SendEvent("PLAY");
      this.fallTrailGenerated = true;
    }
    this.cState.onGround = false;
    this.proxyFSM.SendEvent("HeroCtrl-LeftGround");
    this.SetState(ActorStates.airborne);
    if (!this.cState.wasOnGround)
      return;
    this.ledgeBufferSteps = this.LEDGE_BUFFER_STEPS;
  }

  private void SetupGameRefs()
  {
    if (this.cState == null)
      this.cState = new HeroControllerStates();
    this.gm = GameManager.instance;
    this.animCtrl = this.GetComponent<HeroAnimationController>();
    this.rb2d = this.GetComponent<Rigidbody2D>();
    this.col2d = this.GetComponent<Collider2D>();
    this.transform = this.GetComponent<Transform>();
    this.renderer = this.GetComponent<MeshRenderer>();
    this.audioCtrl = this.GetComponent<HeroAudioController>();
    this.inputHandler = this.gm.GetComponent<InputHandler>();
    this.proxyFSM = FSMUtility.LocateFSM(this.gameObject, "ProxyFSM");
    this.audioSource = this.GetComponent<AudioSource>();
    if (!(bool) (UnityEngine.Object) this.footStepsRunAudioSource)
      this.footStepsRunAudioSource = this.transform.Find("Sounds/FootstepsRun").GetComponent<AudioSource>();
    if (!(bool) (UnityEngine.Object) this.footStepsWalkAudioSource)
      this.footStepsWalkAudioSource = this.transform.Find("Sounds/FootstepsWalk").GetComponent<AudioSource>();
    this.invPulse = this.GetComponent<InvulnerablePulse>();
    this.spriteFlash = this.GetComponent<SpriteFlash>();
    this.gm.UnloadingLevel += new GameManager.UnloadLevel(this.OnLevelUnload);
    this.prevGravityScale = this.DEFAULT_GRAVITY;
    this.transition_vel = Vector2.zero;
    this.current_velocity = Vector2.zero;
    this.acceptingInput = true;
    this.positionHistory = new Vector2[2];
  }

  private void SetupPools()
  {
  }

  private void FilterInput()
  {
    this.move_input = (double) this.move_input <= 0.30000001192092896 ? ((double) this.move_input >= -0.30000001192092896 ? 0.0f : -1f) : 1f;
    if ((double) this.vertical_input > 0.5)
      this.vertical_input = 1f;
    else if ((double) this.vertical_input < -0.5)
      this.vertical_input = -1f;
    else
      this.vertical_input = 0.0f;
  }

  public Vector3 FindGroundPoint(Vector2 startPoint, bool useExtended = false)
  {
    float distance = this.FIND_GROUND_POINT_DISTANCE;
    if (useExtended)
      distance = this.FIND_GROUND_POINT_DISTANCE_EXT;
    RaycastHit2D raycastHit2D = Physics2D.Raycast(startPoint, Vector2.down, distance, 256 /*0x0100*/);
    if ((UnityEngine.Object) raycastHit2D.collider == (UnityEngine.Object) null)
      Debug.LogErrorFormat("FindGroundPoint: Could not find ground point below {0}, check reference position is not too high (more than {1} tiles).", (object) startPoint.ToString(), (object) distance);
    return new Vector3(raycastHit2D.point.x, (float) ((double) raycastHit2D.point.y + (double) this.col2d.bounds.extents.y - (double) this.col2d.offset.y + 0.0099999997764825821), this.transform.position.z);
  }

  private float FindGroundPointY(float x, float y, bool useExtended = false)
  {
    float distance = this.FIND_GROUND_POINT_DISTANCE;
    if (useExtended)
      distance = this.FIND_GROUND_POINT_DISTANCE_EXT;
    RaycastHit2D raycastHit2D = Physics2D.Raycast(new Vector2(x, y), Vector2.down, distance, 256 /*0x0100*/);
    if ((UnityEngine.Object) raycastHit2D.collider == (UnityEngine.Object) null)
      Debug.LogErrorFormat("FindGroundPoint: Could not find ground point below ({0},{1}), check reference position is not too high (more than {2} tiles).", (object) x, (object) y, (object) distance);
    return (float) ((double) raycastHit2D.point.y + (double) this.col2d.bounds.extents.y - (double) this.col2d.offset.y + 0.0099999997764825821);
  }

  public void orig_StartMPDrain(float time)
  {
    this.drainMP = true;
    this.drainMP_timer = 0.0f;
    this.MP_drained = 0.0f;
    this.drainMP_time = time;
    this.focusMP_amount = (float) this.playerData.GetInt("focusMP_amount");
  }

  private void orig_Update()
  {
    if (Time.frameCount % 10 == 0)
      this.Update10();
    this.current_velocity = this.rb2d.velocity;
    this.FallCheck();
    this.FailSafeChecks();
    if (this.hero_state == ActorStates.running && !this.cState.dashing && !this.cState.backDashing && !this.controlReqlinquished)
    {
      if (this.cState.inWalkZone)
      {
        this.audioCtrl.StopSound(HeroSounds.FOOTSTEPS_RUN);
        this.audioCtrl.PlaySound(HeroSounds.FOOTSTEPS_WALK);
      }
      else
      {
        this.audioCtrl.StopSound(HeroSounds.FOOTSTEPS_WALK);
        this.audioCtrl.PlaySound(HeroSounds.FOOTSTEPS_RUN);
      }
      if (this.runMsgSent && (double) this.rb2d.velocity.x > -0.10000000149011612 && (double) this.rb2d.velocity.x < 0.10000000149011612)
      {
        this.runEffect.GetComponent<PlayMakerFSM>().SendEvent("RUN STOP");
        this.runEffect.transform.SetParent((Transform) null, true);
        this.runMsgSent = false;
      }
      if (!this.runMsgSent && ((double) this.rb2d.velocity.x < -0.10000000149011612 || (double) this.rb2d.velocity.x > 0.10000000149011612))
      {
        this.runEffect = this.runEffectPrefab.Spawn();
        this.runEffect.transform.SetParent(this.gameObject.transform, false);
        this.runMsgSent = true;
      }
    }
    else
    {
      this.audioCtrl.StopSound(HeroSounds.FOOTSTEPS_RUN);
      this.audioCtrl.StopSound(HeroSounds.FOOTSTEPS_WALK);
      if (this.runMsgSent)
      {
        this.runEffect.GetComponent<PlayMakerFSM>().SendEvent("RUN STOP");
        this.runEffect.transform.SetParent((Transform) null, true);
        this.runMsgSent = false;
      }
    }
    if (this.hero_state == ActorStates.dash_landing)
    {
      this.dashLandingTimer += Time.deltaTime;
      if ((double) this.dashLandingTimer > (double) this.DOWN_DASH_TIME)
        this.BackOnGround();
    }
    if (this.hero_state == ActorStates.hard_landing)
    {
      this.hardLandingTimer += Time.deltaTime;
      if ((double) this.hardLandingTimer > (double) this.HARD_LANDING_TIME)
      {
        this.SetState(ActorStates.grounded);
        this.BackOnGround();
      }
    }
    else if (this.hero_state == ActorStates.no_input)
    {
      if (this.cState.recoiling)
      {
        if (!this.playerData.GetBool("equippedCharm_4") && (double) this.recoilTimer < (double) this.RECOIL_DURATION || this.playerData.GetBool("equippedCharm_4") && (double) this.recoilTimer < (double) this.RECOIL_DURATION_STAL)
        {
          this.recoilTimer += Time.deltaTime;
        }
        else
        {
          this.CancelDamageRecoil();
          if ((this.prev_hero_state == ActorStates.idle || this.prev_hero_state == ActorStates.running) && !this.CheckTouchingGround())
          {
            this.cState.onGround = false;
            this.SetState(ActorStates.airborne);
          }
          else
            this.SetState(ActorStates.previous);
          this.fsm_thornCounter.SendEvent("THORN COUNTER");
        }
      }
    }
    else if (this.hero_state != ActorStates.no_input)
    {
      this.LookForInput();
      if (this.cState.recoiling)
      {
        this.cState.recoiling = false;
        this.AffectedByGravity(true);
      }
      if (this.cState.attacking && !this.cState.dashing)
      {
        this.attack_time += Time.deltaTime;
        if ((double) this.attack_time >= (double) this.attackDuration)
        {
          this.ResetAttacks();
          this.animCtrl.StopAttack();
        }
      }
      if (this.cState.bouncing)
      {
        if ((double) this.bounceTimer < (double) this.BOUNCE_TIME)
        {
          this.bounceTimer += Time.deltaTime;
        }
        else
        {
          this.CancelBounce();
          this.rb2d.velocity = new Vector2(this.rb2d.velocity.x, 0.0f);
        }
      }
      if (this.cState.shroomBouncing && (double) this.current_velocity.y <= 0.0)
        this.cState.shroomBouncing = false;
      if (this.hero_state == ActorStates.idle)
      {
        if (!this.controlReqlinquished && !this.gm.isPaused)
        {
          if (this.inputHandler.inputActions.up.IsPressed || this.inputHandler.inputActions.rs_up.IsPressed)
          {
            this.cState.lookingDown = false;
            this.cState.lookingDownAnim = false;
            if ((double) this.lookDelayTimer >= (double) this.LOOK_DELAY || this.inputHandler.inputActions.rs_up.IsPressed && !this.cState.jumping && !this.cState.dashing)
              this.cState.lookingUp = true;
            else
              this.lookDelayTimer += Time.deltaTime;
            this.cState.lookingUpAnim = (double) this.lookDelayTimer >= (double) this.LOOK_ANIM_DELAY || this.inputHandler.inputActions.rs_up.IsPressed;
          }
          else if (this.inputHandler.inputActions.down.IsPressed || this.inputHandler.inputActions.rs_down.IsPressed)
          {
            this.cState.lookingUp = false;
            this.cState.lookingUpAnim = false;
            if ((double) this.lookDelayTimer >= (double) this.LOOK_DELAY || this.inputHandler.inputActions.rs_down.IsPressed && !this.cState.jumping && !this.cState.dashing)
              this.cState.lookingDown = true;
            else
              this.lookDelayTimer += Time.deltaTime;
            this.cState.lookingDownAnim = (double) this.lookDelayTimer >= (double) this.LOOK_ANIM_DELAY || this.inputHandler.inputActions.rs_down.IsPressed;
          }
          else
            this.ResetLook();
        }
        this.runPuffTimer = 0.0f;
      }
    }
    this.LookForQueueInput();
    if (this.drainMP)
    {
      this.drainMP_timer += Time.deltaTime;
      this.drainMP_seconds += Time.deltaTime;
      while ((double) this.drainMP_timer >= (double) this.drainMP_time)
      {
        ++this.MP_drained;
        this.drainMP_timer -= this.drainMP_time;
        this.TakeMP(1);
        this.gm.soulOrb_fsm.SendEvent("MP DRAIN");
        if ((double) this.MP_drained == (double) this.focusMP_amount)
        {
          this.MP_drained -= this.drainMP_time;
          this.proxyFSM.SendEvent("HeroCtrl-FocusCompleted");
        }
      }
    }
    if (this.cState.wallSliding)
    {
      if (this.airDashed)
        this.airDashed = false;
      if (this.doubleJumped)
        this.doubleJumped = false;
      if (this.cState.onGround)
      {
        this.FlipSprite();
        this.CancelWallsliding();
      }
      if (!this.cState.touchingWall)
      {
        this.FlipSprite();
        this.CancelWallsliding();
      }
      if (!this.CanWallSlide())
        this.CancelWallsliding();
      if (!this.playedMantisClawClip)
      {
        this.audioSource.PlayOneShot(this.mantisClawClip, 1f);
        this.playedMantisClawClip = true;
      }
      if (!this.playingWallslideClip)
      {
        if ((double) this.wallslideClipTimer <= (double) this.WALLSLIDE_CLIP_DELAY)
        {
          this.wallslideClipTimer += Time.deltaTime;
        }
        else
        {
          this.wallslideClipTimer = 0.0f;
          this.audioCtrl.PlaySound(HeroSounds.WALLSLIDE);
          this.playingWallslideClip = true;
        }
      }
    }
    else if (this.playedMantisClawClip)
      this.playedMantisClawClip = false;
    if (!this.cState.wallSliding && this.playingWallslideClip)
    {
      this.audioCtrl.StopSound(HeroSounds.WALLSLIDE);
      this.playingWallslideClip = false;
    }
    if (!this.cState.wallSliding && (double) this.wallslideClipTimer > 0.0)
      this.wallslideClipTimer = 0.0f;
    if (this.wallSlashing && !this.cState.wallSliding)
      this.CancelAttack();
    if ((double) this.attack_cooldown > 0.0)
      this.attack_cooldown -= Time.deltaTime;
    if ((double) this.dashCooldownTimer > 0.0)
      this.dashCooldownTimer -= Time.deltaTime;
    if ((double) this.shadowDashTimer > 0.0)
    {
      this.shadowDashTimer -= Time.deltaTime;
      if ((double) this.shadowDashTimer <= 0.0)
        this.spriteFlash.FlashShadowRecharge();
    }
    this.preventCastByDialogueEndTimer -= Time.deltaTime;
    if (!this.gm.isPaused)
    {
      if (this.inputHandler.inputActions.attack.IsPressed && this.CanNailCharge())
      {
        this.cState.nailCharging = true;
        this.nailChargeTimer += Time.deltaTime;
      }
      else if (this.cState.nailCharging || (double) this.nailChargeTimer != 0.0)
      {
        this.artChargeEffect.SetActive(false);
        this.cState.nailCharging = false;
        this.audioCtrl.StopSound(HeroSounds.NAIL_ART_CHARGE);
      }
      if (this.cState.nailCharging && (double) this.nailChargeTimer > 0.5 && !this.artChargeEffect.activeSelf && (double) this.nailChargeTimer < (double) this.nailChargeTime)
      {
        this.artChargeEffect.SetActive(true);
        this.audioCtrl.PlaySound(HeroSounds.NAIL_ART_CHARGE);
      }
      if (this.artChargeEffect.activeSelf && (!this.cState.nailCharging || (double) this.nailChargeTimer > (double) this.nailChargeTime))
      {
        this.artChargeEffect.SetActive(false);
        this.audioCtrl.StopSound(HeroSounds.NAIL_ART_CHARGE);
      }
      if (!this.artChargedEffect.activeSelf && (double) this.nailChargeTimer >= (double) this.nailChargeTime)
      {
        this.artChargedEffect.SetActive(true);
        this.artChargedFlash.SetActive(true);
        this.artChargedEffectAnim.PlayFromFrame(0);
        GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
        this.audioSource.PlayOneShot(this.nailArtChargeComplete, 1f);
        this.audioCtrl.PlaySound(HeroSounds.NAIL_ART_READY);
        this.cState.nailCharging = true;
      }
      if (this.artChargedEffect.activeSelf && ((double) this.nailChargeTimer < (double) this.nailChargeTime || !this.cState.nailCharging))
      {
        this.artChargedEffect.SetActive(false);
        this.audioCtrl.StopSound(HeroSounds.NAIL_ART_READY);
      }
    }
    if (this.gm.isPaused && !this.inputHandler.inputActions.attack.IsPressed)
    {
      this.cState.nailCharging = false;
      this.nailChargeTimer = 0.0f;
    }
    if (this.cState.swimming && !this.CanSwim())
      this.cState.swimming = false;
    if ((double) this.parryInvulnTimer <= 0.0)
      return;
    this.parryInvulnTimer -= Time.deltaTime;
  }

  private Vector2 OrigDashVector()
  {
    float x = !this.playerData.GetBool("equippedCharm_16") || !this.cState.shadowDashing ? this.DASH_SPEED : this.DASH_SPEED_SHARP;
    return !this.dashingDown ? (!this.cState.facingRight ? (!this.CheckForBump(CollisionSide.left) ? new Vector2(-x, 0.0f) : new Vector2(-x, !this.cState.onGround ? 5f : 4f)) : (!this.CheckForBump(CollisionSide.right) ? new Vector2(x, 0.0f) : new Vector2(x, !this.cState.onGround ? 5f : 4f))) : new Vector2(0.0f, -x);
  }

  private void orig_Dash()
  {
    this.AffectedByGravity(false);
    this.ResetHardLandingTimer();
    if ((double) this.dash_timer > (double) this.DASH_TIME)
    {
      this.FinishedDashing();
    }
    else
    {
      float x = !this.playerData.GetBool("equippedCharm_16") || !this.cState.shadowDashing ? this.DASH_SPEED : this.DASH_SPEED_SHARP;
      this.rb2d.velocity = !this.dashingDown ? (!this.cState.facingRight ? (!this.CheckForBump(CollisionSide.left) ? new Vector2(-x, 0.0f) : new Vector2(-x, this.cState.onGround ? this.BUMP_VELOCITY : this.BUMP_VELOCITY_DASH)) : (!this.CheckForBump(CollisionSide.right) ? new Vector2(x, 0.0f) : new Vector2(x, this.cState.onGround ? this.BUMP_VELOCITY : this.BUMP_VELOCITY_DASH))) : new Vector2(0.0f, -x);
      this.dash_timer += Time.deltaTime;
    }
  }

  public void orig_CharmUpdate()
  {
    this.nailChargeTime = !this.playerData.GetBool("equippedCharm_26") ? this.NAIL_CHARGE_TIME_DEFAULT : this.NAIL_CHARGE_TIME_CHARM;
    if (this.playerData.GetBool("equippedCharm_23") && !this.playerData.GetBool("brokenCharm_23"))
    {
      this.playerData.SetIntSwappedArgs(this.playerData.GetInt("maxHealthBase") + 2, "maxHealth");
      this.MaxHealth();
    }
    else
    {
      this.playerData.SetIntSwappedArgs(this.playerData.GetInt("maxHealthBase"), "maxHealth");
      this.MaxHealth();
    }
    if (this.playerData.GetBool("equippedCharm_27"))
    {
      this.playerData.SetIntSwappedArgs((int) ((double) this.playerData.GetInt("maxHealth") * 1.3999999761581421), "joniHealthBlue");
      this.playerData.SetIntSwappedArgs(1, "maxHealth");
      this.MaxHealth();
      this.joniBeam = true;
    }
    else
      this.playerData.SetIntSwappedArgs(0, "joniHealthBlue");
    this.carefreeShieldEquipped = this.playerData.GetBool("equippedCharm_40") && this.playerData.GetInt("grimmChildLevel") == 5;
    this.playerData.UpdateBlueHealth();
  }

  private void orig_DoAttack()
  {
    this.ResetLook();
    this.cState.recoiling = false;
    this.attack_cooldown = !this.playerData.GetBool("equippedCharm_32") ? this.ATTACK_COOLDOWN_TIME : this.ATTACK_COOLDOWN_TIME_CH;
    if ((double) this.vertical_input > (double) Mathf.Epsilon)
    {
      this.Attack(AttackDirection.upward);
      this.StartCoroutine((IEnumerator) this.CheckForTerrainThunk(AttackDirection.upward));
    }
    else if ((double) this.vertical_input < -(double) Mathf.Epsilon)
    {
      if (this.hero_state != ActorStates.idle && this.hero_state != ActorStates.running)
      {
        this.Attack(AttackDirection.downward);
        this.StartCoroutine((IEnumerator) this.CheckForTerrainThunk(AttackDirection.downward));
      }
      else
      {
        this.Attack(AttackDirection.normal);
        this.StartCoroutine((IEnumerator) this.CheckForTerrainThunk(AttackDirection.normal));
      }
    }
    else
    {
      this.Attack(AttackDirection.normal);
      this.StartCoroutine((IEnumerator) this.CheckForTerrainThunk(AttackDirection.normal));
    }
  }

  public delegate void HeroInPosition(bool forceDirect);

  public delegate void TakeDamageEvent();

  public delegate void HeroDeathEvent();
}
