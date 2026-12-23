// Decompiled with JetBrains decompiler
// Type: Walker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class Walker : MonoBehaviour
{
  [Header("Structure")]
  [SerializeField]
  private LineOfSightDetector lineOfSightDetector;
  [SerializeField]
  private AlertRange alertRange;
  private Rigidbody2D body;
  private Collider2D bodyCollider;
  private tk2dSpriteAnimator animator;
  private AudioSource audioSource;
  private Camera mainCamera;
  private HeroController hero;
  private const float CameraDistanceForActivation = 60f;
  private const float WaitHeroXThreshold = 1f;
  [Header("Configuration")]
  [SerializeField]
  private bool ambush;
  [SerializeField]
  private string idleClip;
  [SerializeField]
  private string turnClip;
  [SerializeField]
  private string walkClip;
  [SerializeField]
  private float edgeXAdjuster;
  [SerializeField]
  private bool preventScaleChange;
  [SerializeField]
  private bool preventTurn;
  [SerializeField]
  private float pauseTimeMin;
  [SerializeField]
  private float pauseTimeMax;
  [SerializeField]
  private float pauseWaitMin;
  [SerializeField]
  private float pauseWaitMax;
  [SerializeField]
  private bool pauses;
  [SerializeField]
  private float rightScale;
  [SerializeField]
  public bool startInactive;
  [SerializeField]
  private int turnAfterIdlePercentage;
  [SerializeField]
  private float turnPause;
  [SerializeField]
  private bool waitForHeroX;
  [SerializeField]
  private float waitHeroX;
  [SerializeField]
  public float walkSpeedL;
  [SerializeField]
  public float walkSpeedR;
  [SerializeField]
  public bool ignoreHoles;
  [SerializeField]
  private bool preventTurningToFaceHero;
  private Walker.States state;
  private bool didFulfilCameraDistanceCondition;
  private bool didFulfilHeroXCondition;
  private int currentFacing;
  private int turningFacing;
  private float walkTimeRemaining;
  private float pauseTimeRemaining;
  private float turnCooldownRemaining;
  private Walker.StopReasons stopReason;

  protected void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.bodyCollider = this.GetComponent<Collider2D>();
    this.animator = this.GetComponent<tk2dSpriteAnimator>();
    this.audioSource = this.GetComponent<AudioSource>();
  }

  protected void Start()
  {
    this.mainCamera = GameCameras.instance.mainCamera;
    this.hero = HeroController.instance;
    if (this.currentFacing == 0)
      this.currentFacing = (double) this.transform.localScale.x * (double) this.rightScale >= 0.0 ? 1 : -1;
    if (this.state != Walker.States.NotReady)
      return;
    this.turnCooldownRemaining = -Mathf.Epsilon;
    this.BeginWaitingForConditions();
  }

  protected void Update()
  {
    this.turnCooldownRemaining -= Time.deltaTime;
    switch (this.state)
    {
      case Walker.States.WaitingForConditions:
        this.UpdateWaitingForConditions();
        break;
      case Walker.States.Stopped:
        this.UpdateStopping();
        break;
      case Walker.States.Walking:
        this.UpdateWalking();
        break;
      case Walker.States.Turning:
        this.UpdateTurning();
        break;
    }
  }

  public void StartMoving()
  {
    if (this.state == Walker.States.Stopped || this.state == Walker.States.WaitingForConditions)
    {
      this.startInactive = false;
      this.BeginWalkingOrTurning(this.currentFacing != 0 ? this.currentFacing : (Random.Range(0, 2) == 0 ? -1 : 1));
    }
    this.Update();
  }

  public void CancelTurn()
  {
    if (this.state != Walker.States.Turning)
      return;
    this.BeginWalking(this.currentFacing);
  }

  public void Go(int facing)
  {
    this.turnCooldownRemaining = -Mathf.Epsilon;
    if (this.state == Walker.States.Stopped || this.state == Walker.States.Walking)
      this.BeginWalkingOrTurning(facing);
    else if (this.state == Walker.States.Turning && this.currentFacing == facing)
      this.CancelTurn();
    this.Update();
  }

  public void RecieveGoMessage(int facing)
  {
    if (this.state == Walker.States.Stopped && this.stopReason == Walker.StopReasons.Controlled)
      return;
    this.Go(facing);
  }

  public void Stop(Walker.StopReasons reason) => this.BeginStopped(reason);

  public void ChangeFacing(int facing)
  {
    if (this.state == Walker.States.Turning)
    {
      this.turningFacing = facing;
      this.currentFacing = -facing;
    }
    else
      this.currentFacing = facing;
  }

  private void BeginWaitingForConditions()
  {
    this.state = Walker.States.WaitingForConditions;
    this.didFulfilCameraDistanceCondition = false;
    this.didFulfilHeroXCondition = false;
    this.UpdateWaitingForConditions();
  }

  private void UpdateWaitingForConditions()
  {
    if (!this.didFulfilCameraDistanceCondition && (double) (this.mainCamera.transform.position - this.transform.position).sqrMagnitude < 3600.0)
      this.didFulfilCameraDistanceCondition = true;
    if (this.didFulfilCameraDistanceCondition && !this.didFulfilHeroXCondition && (Object) this.hero != (Object) null && (double) Mathf.Abs(this.hero.transform.GetPositionX() - this.waitHeroX) < 1.0)
      this.didFulfilHeroXCondition = true;
    if (!this.didFulfilCameraDistanceCondition || this.waitForHeroX && !this.didFulfilHeroXCondition || this.startInactive || this.ambush)
      return;
    this.BeginStopped(Walker.StopReasons.Bored);
    this.StartMoving();
  }

  private void BeginStopped(Walker.StopReasons reason)
  {
    this.state = Walker.States.Stopped;
    this.stopReason = reason;
    if ((bool) (Object) this.audioSource)
      this.audioSource.Stop();
    if (reason != Walker.StopReasons.Bored)
      return;
    tk2dSpriteAnimationClip clipByName = this.animator.GetClipByName(this.idleClip);
    if (clipByName != null)
      this.animator.Play(clipByName);
    this.body.velocity = Vector2.Scale(this.body.velocity, new Vector2(0.0f, 1f));
    if (this.pauses)
      this.pauseTimeRemaining = Random.Range(this.pauseTimeMin, this.pauseTimeMax);
    else
      this.EndStopping();
  }

  private void UpdateStopping()
  {
    if (this.stopReason != Walker.StopReasons.Bored)
      return;
    this.pauseTimeRemaining -= Time.deltaTime;
    if ((double) this.pauseTimeRemaining > 0.0)
      return;
    this.EndStopping();
  }

  private void EndStopping()
  {
    if (this.currentFacing == 0)
      this.BeginWalkingOrTurning(Random.Range(0, 2) == 0 ? 1 : -1);
    else if (Random.Range(0, 100) < this.turnAfterIdlePercentage)
      this.BeginTurning(-this.currentFacing);
    else
      this.BeginWalking(this.currentFacing);
  }

  private void BeginWalkingOrTurning(int facing)
  {
    if (this.currentFacing == facing)
      this.BeginWalking(facing);
    else
      this.BeginTurning(facing);
  }

  private void BeginWalking(int facing)
  {
    this.state = Walker.States.Walking;
    this.animator.Play(this.walkClip);
    if (!this.preventScaleChange)
      this.transform.SetScaleX((float) facing * this.rightScale);
    this.walkTimeRemaining = Random.Range(this.pauseWaitMin, this.pauseWaitMax);
    if ((bool) (Object) this.audioSource)
      this.audioSource.Play();
    this.body.velocity = new Vector2(facing > 0 ? this.walkSpeedR : this.walkSpeedL, this.body.velocity.y);
  }

  private void UpdateWalking()
  {
    if ((double) this.turnCooldownRemaining <= 0.0)
    {
      Sweep sweep1 = new Sweep(this.bodyCollider, 1 - this.currentFacing, 3);
      ref Sweep local1 = ref sweep1;
      Vector2 position1 = (Vector2) this.transform.position;
      Bounds bounds = this.bodyCollider.bounds;
      double distance = (double) bounds.extents.x + 0.5;
      if (local1.Check(position1, (float) distance, 256 /*0x0100*/))
      {
        this.BeginTurning(-this.currentFacing);
        return;
      }
      if (!this.preventTurningToFaceHero && (!((Object) this.hero != (Object) null) ? 0 : ((double) this.hero.transform.GetPositionX() > (double) this.transform.GetPositionX() != this.currentFacing > 0 ? 1 : 0)) != 0 && (Object) this.lineOfSightDetector != (Object) null && this.lineOfSightDetector.CanSeeHero && (Object) this.alertRange != (Object) null && this.alertRange.IsHeroInRange)
      {
        this.BeginTurning(-this.currentFacing);
        return;
      }
      if (!this.ignoreHoles)
      {
        Sweep sweep2 = new Sweep(this.bodyCollider, 3, 3);
        ref Sweep local2 = ref sweep2;
        Vector2 position2 = (Vector2) this.transform.position;
        bounds = this.bodyCollider.bounds;
        Vector2 vector2 = new Vector2((bounds.extents.x + 0.5f + this.edgeXAdjuster) * (float) this.currentFacing, 0.0f);
        Vector2 offset = position2 + vector2;
        if (!local2.Check(offset, 0.25f, 256 /*0x0100*/))
        {
          this.BeginTurning(-this.currentFacing);
          return;
        }
      }
    }
    if (this.pauses)
    {
      this.walkTimeRemaining -= Time.deltaTime;
      if ((double) this.walkTimeRemaining <= 0.0)
      {
        this.BeginStopped(Walker.StopReasons.Bored);
        return;
      }
    }
    this.body.velocity = new Vector2(this.currentFacing > 0 ? this.walkSpeedR : this.walkSpeedL, this.body.velocity.y);
  }

  private void BeginTurning(int facing)
  {
    this.state = Walker.States.Turning;
    this.turningFacing = facing;
    if (this.preventTurn)
    {
      this.EndTurning();
    }
    else
    {
      this.turnCooldownRemaining = this.turnPause;
      this.body.velocity = Vector2.Scale(this.body.velocity, new Vector2(0.0f, 1f));
      this.animator.Play(this.turnClip);
      FSMUtility.SendEventToGameObject(this.gameObject, facing > 0 ? "TURN RIGHT" : "TURN LEFT");
    }
  }

  private void UpdateTurning()
  {
    this.body.velocity = Vector2.Scale(this.body.velocity, new Vector2(0.0f, 1f));
    if (this.animator.Playing)
      return;
    this.EndTurning();
  }

  private void EndTurning()
  {
    this.currentFacing = this.turningFacing;
    this.BeginWalking(this.currentFacing);
  }

  public void ClearTurnCooldown() => this.turnCooldownRemaining = -Mathf.Epsilon;

  private enum States
  {
    NotReady,
    WaitingForConditions,
    Stopped,
    Walking,
    Turning,
  }

  public enum StopReasons
  {
    Bored,
    Controlled,
  }
}
