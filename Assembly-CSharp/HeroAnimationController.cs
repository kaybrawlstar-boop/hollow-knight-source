// Decompiled with JetBrains decompiler
// Type: HeroAnimationController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using UnityEngine;

#nullable disable
public class HeroAnimationController : MonoBehaviour
{
  public tk2dSpriteAnimator animator;
  private HeroController heroCtrl;
  private HeroControllerStates cState;
  private PlayerData pd;
  [HideInInspector]
  public bool playLanding;
  private bool playRunToIdle;
  private bool playDashToIdle;
  private bool playBackDashToIdleEnd;
  public bool wasAttacking;
  private bool wasFacingRight;
  [HideInInspector]
  public bool setEntryAnim;
  private bool changedClipFromLastFrame;
  private bool attackComplete;

  public ActorStates actorState { get; private set; }

  public ActorStates prevActorState { get; private set; }

  public ActorStates stateBeforeControl { get; private set; }

  public bool controlEnabled { get; private set; }

  private void Awake()
  {
    this.animator = this.GetComponent<tk2dSpriteAnimator>();
    this.heroCtrl = this.GetComponent<HeroController>();
    this.cState = this.heroCtrl.cState;
  }

  private void Start()
  {
    this.pd = PlayerData.instance;
    this.ResetAll();
    this.actorState = this.heroCtrl.hero_state;
    if (this.controlEnabled)
    {
      if (this.heroCtrl.hero_state == ActorStates.airborne)
        this.PlayFromFrame("Airborne", 7);
      else
        this.PlayIdle();
    }
    else
      this.animator.Stop();
  }

  private void Update()
  {
    if (this.controlEnabled)
      this.UpdateAnimation();
    else if (this.cState.facingRight)
      this.wasFacingRight = true;
    else
      this.wasFacingRight = false;
  }

  private void ResetAll()
  {
    this.playLanding = false;
    this.playRunToIdle = false;
    this.playDashToIdle = false;
    this.wasFacingRight = false;
    this.controlEnabled = true;
  }

  private void ResetPlays()
  {
    this.playLanding = false;
    this.playRunToIdle = false;
    this.playDashToIdle = false;
  }

  public void UpdateState(ActorStates newState)
  {
    if (!this.controlEnabled || newState == this.actorState)
      return;
    if (this.actorState == ActorStates.airborne && newState == ActorStates.idle && !this.playLanding)
      this.playLanding = true;
    if (this.actorState == ActorStates.running && newState == ActorStates.idle && !this.playRunToIdle && !this.cState.inWalkZone && !this.cState.attacking)
      this.playRunToIdle = true;
    this.prevActorState = this.actorState;
    this.actorState = newState;
  }

  public void PlayClip(string clipName)
  {
    if (!this.controlEnabled)
      return;
    if (clipName == "Exit Door To Idle")
      this.animator.AnimationCompleted = new Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip>(this.AnimationCompleteDelegate);
    this.Play(clipName);
  }

  private void UpdateAnimation()
  {
    this.changedClipFromLastFrame = false;
    if (this.playLanding)
    {
      this.Play("Land");
      this.animator.AnimationCompleted = new Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip>(this.AnimationCompleteDelegate);
      this.playLanding = false;
    }
    if (this.playRunToIdle)
    {
      this.Play("Run To Idle");
      this.animator.AnimationCompleted = new Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip>(this.AnimationCompleteDelegate);
      this.playRunToIdle = false;
    }
    if (this.playBackDashToIdleEnd)
    {
      this.Play("Backdash Land 2");
      this.animator.AnimationCompleted = new Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip>(this.AnimationCompleteDelegate);
      this.playBackDashToIdleEnd = false;
    }
    if (this.playDashToIdle)
    {
      this.Play("Dash To Idle");
      this.animator.AnimationCompleted = new Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip>(this.AnimationCompleteDelegate);
      this.playDashToIdle = false;
    }
    if (this.actorState == ActorStates.no_input)
    {
      if (this.cState.recoilFrozen)
        this.Play("Stun");
      else if (this.cState.recoiling)
        this.Play("Recoil");
      else if (this.cState.transitioning)
      {
        if (this.cState.onGround)
        {
          if (this.heroCtrl.transitionState == HeroTransitionState.EXITING_SCENE)
          {
            if (!this.animator.IsPlaying("Run"))
            {
              if (!this.pd.GetBool("equippedCharm_37"))
                this.Play("Run");
              else
                this.Play("Sprint");
            }
          }
          else if (this.heroCtrl.transitionState == HeroTransitionState.ENTERING_SCENE)
          {
            if (!this.pd.GetBool("equippedCharm_37"))
            {
              if (!this.animator.IsPlaying("Run"))
                this.PlayFromFrame("Run", 3);
            }
            else
              this.Play("Sprint");
          }
        }
        else if (this.heroCtrl.transitionState == HeroTransitionState.EXITING_SCENE)
        {
          if (!this.animator.IsPlaying("Airborne"))
            this.PlayFromFrame("Airborne", 7);
        }
        else if (this.heroCtrl.transitionState == HeroTransitionState.WAITING_TO_ENTER_LEVEL)
        {
          if (!this.animator.IsPlaying("Airborne"))
            this.PlayFromFrame("Airborne", 7);
        }
        else if (this.heroCtrl.transitionState == HeroTransitionState.ENTERING_SCENE && !this.setEntryAnim)
        {
          if (this.heroCtrl.gatePosition == GatePosition.top)
            this.PlayFromFrame("Airborne", 7);
          else if (this.heroCtrl.gatePosition == GatePosition.bottom)
            this.PlayFromFrame("Airborne", 3);
          this.setEntryAnim = true;
        }
      }
    }
    else if (this.setEntryAnim)
      this.setEntryAnim = false;
    else if (this.cState.dashing)
    {
      if (this.heroCtrl.dashingDown)
      {
        if (this.cState.shadowDashing)
        {
          if (this.pd.GetBool("equippedCharm_16"))
            this.Play("Shadow Dash Down Sharp");
          else
            this.Play("Shadow Dash Down");
        }
        else
          this.Play("Dash Down");
      }
      else if (this.cState.shadowDashing)
      {
        if (this.pd.GetBool("equippedCharm_16"))
          this.Play("Shadow Dash Sharp");
        else
          this.Play("Shadow Dash");
      }
      else
        this.Play("Dash");
    }
    else if (this.cState.backDashing)
      this.Play("Back Dash");
    else if (this.cState.attacking)
    {
      if (this.cState.upAttacking)
        this.Play("UpSlash");
      else if (this.cState.downAttacking)
        this.Play("DownSlash");
      else if (this.cState.wallSliding)
        this.Play("Wall Slash");
      else if (!this.cState.altAttack)
        this.Play("Slash");
      else
        this.Play("SlashAlt");
    }
    else if (this.cState.casting)
      this.Play("Fireball");
    else if (this.cState.wallSliding)
      this.Play("Wall Slide");
    else if (this.actorState == ActorStates.idle)
    {
      if (this.cState.lookingUpAnim && !this.animator.IsPlaying("LookUp"))
        this.Play("LookUp");
      else if (this.CanPlayLookDown())
        this.Play("LookDown");
      else if (!this.cState.lookingUpAnim && !this.cState.lookingDownAnim && this.CanPlayIdle())
        this.PlayIdle();
    }
    else if (this.actorState == ActorStates.running)
    {
      if (!this.animator.IsPlaying("Turn"))
      {
        if (this.cState.inWalkZone)
        {
          if (!this.animator.IsPlaying("Walk"))
            this.Play("Walk");
        }
        else
          this.PlayRun();
      }
    }
    else if (this.actorState == ActorStates.airborne)
    {
      if (this.cState.swimming)
        this.Play("Swim");
      else if (this.heroCtrl.wallLocked)
        this.Play("Walljump");
      else if (this.cState.doubleJumping)
        this.Play("Double Jump");
      else if (this.cState.jumping)
      {
        if (!this.animator.IsPlaying("Airborne"))
          this.PlayFromFrame("Airborne", 0);
      }
      else if (this.cState.falling)
      {
        if (!this.animator.IsPlaying("Airborne"))
          this.PlayFromFrame("Airborne", 5);
      }
      else if (!this.animator.IsPlaying("Airborne"))
        this.PlayFromFrame("Airborne", 3);
    }
    else if (this.actorState == ActorStates.dash_landing)
      this.Play("Dash Down Land");
    else if (this.actorState == ActorStates.hard_landing)
      this.Play("HardLand");
    if (this.cState.facingRight)
    {
      if (!this.wasFacingRight && this.cState.onGround && this.canPlayTurn())
        this.Play("Turn");
      this.wasFacingRight = true;
    }
    else
    {
      if (this.wasFacingRight && this.cState.onGround && this.canPlayTurn())
        this.Play("Turn");
      this.wasFacingRight = false;
    }
    this.wasAttacking = this.cState.attacking;
    this.ResetPlays();
  }

  private bool CanPlayIdle()
  {
    return !this.animator.IsPlaying("Land") && !this.animator.IsPlaying("Run To Idle") && !this.animator.IsPlaying("Dash To Idle") && !this.animator.IsPlaying("Backdash Land") && !this.animator.IsPlaying("Backdash Land 2") && !this.animator.IsPlaying("LookUpEnd") && !this.animator.IsPlaying("LookDownEnd") && !this.animator.IsPlaying("Exit Door To Idle") && !this.animator.IsPlaying("Wake Up Ground") && !this.animator.IsPlaying("Hazard Respawn");
  }

  private bool CanPlayLookDown()
  {
    return this.cState.lookingDownAnim && !this.animator.IsPlaying("Lookup");
  }

  private bool canPlayTurn()
  {
    return !this.animator.IsPlaying("Wake Up Ground") && !this.animator.IsPlaying("Hazard Respawn");
  }

  private void AnimationCompleteDelegate(tk2dSpriteAnimator sprite, tk2dSpriteAnimationClip clip)
  {
    if (clip.name == "Land")
      this.PlayIdle();
    if (clip.name == "Run To Idle")
      this.PlayIdle();
    if (clip.name == "Backdash To Idle")
      this.PlayIdle();
    if (clip.name == "Dash To Idle")
      this.PlayIdle();
    if (!(clip.name == "Exit Door To Idle"))
      return;
    this.PlayIdle();
  }

  public void PlayIdle()
  {
    if (this.pd.GetInt("health") == 1 && this.pd.GetInt("healthBlue") < 1)
    {
      if (this.pd.GetBool("equippedCharm_6"))
        this.animator.Play("Idle");
      else
        this.animator.Play("Idle Hurt");
    }
    else if (this.animator.IsPlaying("LookUp"))
      this.animator.Play("LookUpEnd");
    else if (this.animator.IsPlaying("LookDown"))
      this.animator.Play("LookDownEnd");
    else if (this.heroCtrl.wieldingLantern)
      this.animator.Play("Lantern Idle");
    else
      this.animator.Play("Idle");
  }

  private void PlayRun()
  {
    if (this.heroCtrl.wieldingLantern)
      this.animator.Play("Lantern Run");
    else if (this.pd.GetBool("equippedCharm_37"))
      this.Play("Sprint");
    else if (this.wasAttacking)
      this.animator.PlayFromFrame("Run", 3);
    else
      this.animator.Play("Run");
  }

  private void Play(string clipName)
  {
    if (clipName != this.animator.CurrentClip.name)
      this.changedClipFromLastFrame = true;
    this.animator.Play(clipName);
  }

  private void PlayFromFrame(string clipName, int frame)
  {
    if (clipName != this.animator.CurrentClip.name)
      this.changedClipFromLastFrame = true;
    this.animator.PlayFromFrame(clipName, frame);
  }

  public void StopControl()
  {
    if (!this.controlEnabled)
      return;
    this.controlEnabled = false;
    this.stateBeforeControl = this.actorState;
  }

  public void StartControl()
  {
    this.actorState = this.heroCtrl.hero_state;
    this.controlEnabled = true;
    this.PlayIdle();
  }

  public void StartControlWithoutSettingState()
  {
    this.controlEnabled = true;
    if (this.stateBeforeControl != ActorStates.running || this.actorState != ActorStates.running)
      return;
    this.actorState = ActorStates.idle;
  }

  public void FinishedDash() => this.playDashToIdle = true;

  public void StopAttack()
  {
    if (!this.animator.IsPlaying("UpSlash") && !this.animator.IsPlaying("DownSlash"))
      return;
    this.animator.Stop();
  }

  public float GetCurrentClipDuration()
  {
    return (float) this.animator.CurrentClip.frames.Length / this.animator.CurrentClip.fps;
  }

  public float GetClipDuration(string clipName)
  {
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
      this.animator = this.GetComponent<tk2dSpriteAnimator>();
    tk2dSpriteAnimationClip clipByName = this.animator.GetClipByName(clipName);
    if (clipByName != null)
      return (float) clipByName.frames.Length / clipByName.fps;
    Debug.LogError((object) ("HeroAnim: Could not find animation clip with the name " + clipName));
    return -1f;
  }
}
