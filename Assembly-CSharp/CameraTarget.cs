// Decompiled with JetBrains decompiler
// Type: CameraTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine;

#nullable disable
public class CameraTarget : MonoBehaviour
{
  private bool verboseMode;
  [HideInInspector]
  public GameManager gm;
  [HideInInspector]
  public HeroController hero_ctrl;
  private Transform heroTransform;
  public CameraController cameraCtrl;
  public CameraTarget.TargetMode mode;
  public Vector3 destination;
  private Vector3 velocityX;
  private Vector3 velocityY;
  public float xOffset;
  public float dashOffset;
  public float fallOffset;
  public float fallOffset_multiplier;
  public float xLockMin;
  public float xLockMax;
  public float yLockMin;
  public float yLockMax;
  public bool enteredLeft;
  public bool enteredRight;
  public bool enteredTop;
  public bool enteredBot;
  public bool exitedLeft;
  public bool exitedRight;
  public bool exitedTop;
  public bool exitedBot;
  public bool superDashing;
  public bool quaking;
  public float slowTime = 0.5f;
  public float dampTimeNormal;
  public float dampTimeSlow;
  public float xLookAhead;
  public float dashLookAhead;
  public float superDashLookAhead;
  private Vector3 heroPrevPosition;
  private float dampTime;
  private float dampTimeX;
  private float dampTimeY;
  private float slowTimer;
  private float snapDistance = 0.15f;
  public float fallCatcher;
  public bool stickToHeroX;
  public bool stickToHeroY;
  public bool enteredFromLockZone;
  private float prevTarget_y;
  private float prevCam_y;
  public bool fallStick;
  private bool isGameplayScene;

  public void GameInit()
  {
    this.gm = GameManager.instance;
    if (!((Object) this.cameraCtrl == (Object) null))
      return;
    this.cameraCtrl = this.transform.parent.GetComponent<CameraController>();
  }

  public void SceneInit()
  {
    if ((Object) this.gm == (Object) null)
      this.gm = GameManager.instance;
    if (this.gm.IsGameplayScene())
    {
      this.isGameplayScene = true;
      this.hero_ctrl = HeroController.instance;
      this.heroTransform = this.hero_ctrl.transform;
      this.mode = CameraTarget.TargetMode.FOLLOW_HERO;
      this.stickToHeroX = true;
      this.stickToHeroY = true;
      this.fallCatcher = 0.0f;
      this.xLockMin = 0.0f;
      this.xLockMax = this.cameraCtrl.xLimit;
      this.yLockMin = 0.0f;
      this.yLockMax = this.cameraCtrl.yLimit;
    }
    else
    {
      this.isGameplayScene = false;
      this.mode = CameraTarget.TargetMode.FREE;
    }
  }

  public void Update()
  {
    if ((Object) this.hero_ctrl == (Object) null || !this.isGameplayScene)
    {
      this.mode = CameraTarget.TargetMode.FREE;
    }
    else
    {
      if (!this.isGameplayScene)
        return;
      float x1 = this.transform.position.x;
      float y1 = this.transform.position.y;
      float z1 = this.transform.position.z;
      float x2 = this.heroTransform.position.x;
      float y2 = this.heroTransform.position.y;
      Vector3 position = this.heroTransform.position;
      if (this.mode == CameraTarget.TargetMode.FOLLOW_HERO)
      {
        this.SetDampTime();
        this.destination = this.heroTransform.position;
        if (!this.fallStick && (double) this.fallCatcher <= 0.0)
          this.transform.position = new Vector3(Vector3.SmoothDamp(this.transform.position, new Vector3(this.destination.x, this.transform.position.y, z1), ref this.velocityX, this.dampTimeX).x, Vector3.SmoothDamp(this.transform.position, new Vector3(this.transform.position.x, this.destination.y, z1), ref this.velocityY, this.dampTimeY).y, z1);
        else
          this.transform.position = new Vector3(Vector3.SmoothDamp(this.transform.position, new Vector3(this.destination.x, this.transform.position.y, z1), ref this.velocityX, this.dampTimeX).x, this.transform.position.y, z1);
        x1 = this.transform.position.x;
        y1 = this.transform.position.y;
        z1 = this.transform.position.z;
        if ((double) this.heroPrevPosition.x < (double) x1 && (double) x2 > (double) x1 || (double) this.heroPrevPosition.x > (double) x1 && (double) x2 < (double) x1 || (double) x1 >= (double) x2 - (double) this.snapDistance && (double) x1 <= (double) x2 + (double) this.snapDistance)
          this.stickToHeroX = true;
        if ((double) this.heroPrevPosition.y < (double) y1 && (double) y2 > (double) y1 || (double) this.heroPrevPosition.y > (double) y1 && (double) y2 < (double) y1 || (double) y1 >= (double) y2 - (double) this.snapDistance && (double) y1 <= (double) y2 + (double) this.snapDistance)
          this.stickToHeroY = true;
        if (this.stickToHeroX)
        {
          this.transform.SetPositionX(x2);
          x1 = x2;
        }
        if (this.stickToHeroY)
        {
          this.transform.SetPositionY(y2);
          y1 = y2;
        }
      }
      float num;
      if (this.mode == CameraTarget.TargetMode.LOCK_ZONE)
      {
        this.SetDampTime();
        this.destination = this.heroTransform.position;
        if ((double) this.destination.x < (double) this.xLockMin)
          this.destination.x = this.xLockMin;
        if ((double) this.destination.x > (double) this.xLockMax)
          this.destination.x = this.xLockMax;
        if ((double) this.destination.y < (double) this.yLockMin)
          this.destination.y = this.yLockMin;
        if ((double) this.destination.y > (double) this.yLockMax)
          this.destination.y = this.yLockMax;
        if (!this.fallStick && (double) this.fallCatcher <= 0.0)
          this.transform.position = new Vector3(Vector3.SmoothDamp(this.transform.position, new Vector3(this.destination.x, y1, z1), ref this.velocityX, this.dampTimeX).x, Vector3.SmoothDamp(this.transform.position, new Vector3(x1, this.destination.y, z1), ref this.velocityY, this.dampTimeY).y, z1);
        else
          this.transform.position = new Vector3(Vector3.SmoothDamp(this.transform.position, new Vector3(this.destination.x, y1, z1), ref this.velocityX, this.dampTimeX).x, y1, z1);
        x1 = this.transform.position.x;
        float y3 = this.transform.position.y;
        float z2 = this.transform.position.z;
        if ((double) this.heroPrevPosition.x < (double) x1 && (double) x2 > (double) x1 || (double) this.heroPrevPosition.x > (double) x1 && (double) x2 < (double) x1 || (double) x1 >= (double) x2 - (double) this.snapDistance && (double) x1 <= (double) x2 + (double) this.snapDistance)
          this.stickToHeroX = true;
        if ((double) this.heroPrevPosition.y < (double) y3 && (double) y2 > (double) y3 || (double) this.heroPrevPosition.y > (double) y3 && (double) y2 < (double) y3 || (double) y3 >= (double) y2 - (double) this.snapDistance && (double) y3 <= (double) y2 + (double) this.snapDistance)
          this.stickToHeroY = true;
        if (this.stickToHeroX)
        {
          bool flag = false;
          if ((double) x2 >= (double) this.xLockMin && (double) x2 <= (double) this.xLockMax)
            flag = true;
          if ((double) x2 <= (double) this.xLockMax && (double) x2 >= (double) x1)
            flag = true;
          if ((double) x2 >= (double) this.xLockMin && (double) x2 <= (double) x1)
            flag = true;
          if (flag)
          {
            this.transform.SetPositionX(x2);
            x1 = x2;
          }
        }
        if (this.stickToHeroY)
        {
          bool flag = false;
          if ((double) y2 >= (double) this.yLockMin && (double) y2 <= (double) this.yLockMax)
            flag = true;
          if ((double) y2 <= (double) this.yLockMax && (double) y2 >= (double) y3)
            flag = true;
          if ((double) y2 >= (double) this.yLockMin && (double) y2 <= (double) y3)
            flag = true;
          if (flag)
          {
            this.transform.SetPositionY(y2);
            num = y2;
          }
        }
      }
      if ((Object) this.hero_ctrl != (Object) null)
      {
        if (this.hero_ctrl.cState.facingRight)
        {
          if ((double) this.xOffset < (double) this.xLookAhead)
            this.xOffset += Time.deltaTime * 6f;
        }
        else if ((double) this.xOffset > -(double) this.xLookAhead)
          this.xOffset -= Time.deltaTime * 6f;
        if ((double) this.xOffset < -(double) this.xLookAhead)
          this.xOffset = -this.xLookAhead;
        if ((double) this.xOffset > (double) this.xLookAhead)
          this.xOffset = this.xLookAhead;
        if (this.mode == CameraTarget.TargetMode.LOCK_ZONE)
        {
          if ((double) x2 < (double) this.xLockMin && this.hero_ctrl.cState.facingRight)
            this.xOffset = (float) ((double) x2 - (double) x1 + 1.0);
          if ((double) x2 > (double) this.xLockMax && !this.hero_ctrl.cState.facingRight)
            this.xOffset = (float) ((double) x2 - (double) x1 - 1.0);
          if ((double) x1 + (double) this.xOffset > (double) this.xLockMax)
            this.xOffset = this.xLockMax - x1;
          if ((double) x1 + (double) this.xOffset < (double) this.xLockMin)
            this.xOffset = this.xLockMin - x1;
        }
        if ((double) this.xOffset < -(double) this.xLookAhead)
          this.xOffset = -this.xLookAhead;
        if ((double) this.xOffset > (double) this.xLookAhead)
          this.xOffset = this.xLookAhead;
        if (this.hero_ctrl.cState.dashing && ((double) this.hero_ctrl.current_velocity.x > 5.0 || (double) this.hero_ctrl.current_velocity.x < -5.0))
        {
          this.dashOffset = !this.hero_ctrl.cState.facingRight ? -this.dashLookAhead : this.dashLookAhead;
          if (this.mode == CameraTarget.TargetMode.LOCK_ZONE)
          {
            if ((double) x1 + (double) this.dashOffset > (double) this.xLockMax)
              this.dashOffset = 0.0f;
            if ((double) x1 + (double) this.dashOffset < (double) this.xLockMin)
              this.dashOffset = 0.0f;
            if ((double) x2 > (double) this.xLockMax || (double) x2 < (double) this.xLockMin)
              this.dashOffset = 0.0f;
          }
        }
        else if (this.superDashing)
        {
          this.dashOffset = !this.hero_ctrl.cState.facingRight ? -this.superDashLookAhead : this.superDashLookAhead;
          if (this.mode == CameraTarget.TargetMode.LOCK_ZONE)
          {
            if ((double) x1 + (double) this.dashOffset > (double) this.xLockMax)
              this.dashOffset = 0.0f;
            if ((double) x1 + (double) this.dashOffset < (double) this.xLockMin)
              this.dashOffset = 0.0f;
            if ((double) x2 > (double) this.xLockMax || (double) x2 < (double) this.xLockMin)
              this.dashOffset = 0.0f;
          }
        }
        else
          this.dashOffset = 0.0f;
        this.heroPrevPosition = this.heroTransform.position;
      }
      if ((Object) this.hero_ctrl != (Object) null && !this.hero_ctrl.cState.falling)
      {
        this.fallCatcher = 0.0f;
        this.fallStick = false;
      }
      if (this.mode == CameraTarget.TargetMode.FOLLOW_HERO || this.mode == CameraTarget.TargetMode.LOCK_ZONE)
      {
        if (this.hero_ctrl.cState.falling && (double) this.cameraCtrl.transform.position.y > (double) y2 + 0.10000000149011612 && !this.fallStick && !this.hero_ctrl.cState.transitioning && ((double) this.cameraCtrl.transform.position.y - 0.10000000149011612 >= (double) this.yLockMin || this.mode != CameraTarget.TargetMode.LOCK_ZONE))
        {
          this.cameraCtrl.transform.SetPositionY(this.cameraCtrl.transform.position.y - this.fallCatcher * Time.deltaTime);
          if (this.mode == CameraTarget.TargetMode.LOCK_ZONE && (double) this.cameraCtrl.transform.position.y < (double) this.yLockMin)
            this.cameraCtrl.transform.SetPositionY(this.yLockMin);
          if ((double) this.cameraCtrl.transform.position.y < 8.3000001907348633)
            this.cameraCtrl.transform.SetPositionY(8.3f);
          if ((double) this.fallCatcher < 25.0)
            this.fallCatcher += 80f * Time.deltaTime;
          if ((double) this.cameraCtrl.transform.position.y < (double) this.heroTransform.position.y + 0.10000000149011612)
            this.fallStick = true;
          this.transform.SetPositionY(this.cameraCtrl.transform.position.y);
          num = this.cameraCtrl.transform.position.y;
        }
        if (this.fallStick)
        {
          this.fallCatcher = 0.0f;
          if ((double) this.heroTransform.position.y + 0.10000000149011612 >= (double) this.yLockMin || this.mode != CameraTarget.TargetMode.LOCK_ZONE)
          {
            this.cameraCtrl.transform.SetPositionY(this.heroTransform.position.y + 0.1f);
            this.transform.SetPositionY(this.cameraCtrl.transform.position.y);
            num = this.cameraCtrl.transform.position.y;
          }
          if (this.mode == CameraTarget.TargetMode.LOCK_ZONE && (double) this.cameraCtrl.transform.position.y < (double) this.yLockMin)
            this.cameraCtrl.transform.SetPositionY(this.yLockMin);
          if ((double) this.cameraCtrl.transform.position.y < 8.3000001907348633)
            this.cameraCtrl.transform.SetPositionY(8.3f);
        }
      }
      if (!this.quaking)
        return;
      float newY = this.heroTransform.position.y;
      if (this.mode == CameraTarget.TargetMode.LOCK_ZONE && (double) newY < (double) this.yLockMin)
      {
        this.transform.SetPositionY(this.yLockMin);
        newY = this.yLockMin;
      }
      this.transform.SetPositionY(newY);
    }
  }

  public void EnterLockZone(
    float xLockMin_var,
    float xLockMax_var,
    float yLockMin_var,
    float yLockMax_var)
  {
    this.xLockMin = xLockMin_var;
    this.xLockMax = xLockMax_var;
    this.yLockMin = yLockMin_var;
    this.yLockMax = yLockMax_var;
    this.mode = CameraTarget.TargetMode.LOCK_ZONE;
    float x1 = this.transform.position.x;
    float y1 = this.transform.position.y;
    Vector3 position1 = this.transform.position;
    float x2 = this.heroTransform.position.x;
    float y2 = this.heroTransform.position.y;
    Vector3 position2 = this.heroTransform.position;
    if ((!this.enteredLeft || (double) this.xLockMin != 14.600000381469727) && (!this.enteredRight || (double) this.xLockMax != (double) this.cameraCtrl.xLimit))
      this.dampTimeX = this.dampTimeSlow;
    if ((!this.enteredBot || (double) this.yLockMin != 8.3000001907348633) && (!this.enteredTop || (double) this.yLockMax != (double) this.cameraCtrl.yLimit))
      this.dampTimeY = this.dampTimeSlow;
    this.slowTimer = this.slowTime;
    this.stickToHeroX = (double) x1 >= (double) x2 - (double) this.snapDistance && (double) x1 <= (double) x2 + (double) this.snapDistance;
    if ((double) y1 >= (double) y2 - (double) this.snapDistance && (double) y1 <= (double) y2 + (double) this.snapDistance)
      this.stickToHeroY = true;
    else
      this.stickToHeroY = false;
  }

  public void EnterLockZoneInstant(
    float xLockMin_var,
    float xLockMax_var,
    float yLockMin_var,
    float yLockMax_var)
  {
    this.xLockMin = xLockMin_var;
    this.xLockMax = xLockMax_var;
    this.yLockMin = yLockMin_var;
    this.yLockMax = yLockMax_var;
    this.mode = CameraTarget.TargetMode.LOCK_ZONE;
    if ((double) this.transform.position.x < (double) this.xLockMin)
      this.transform.SetPositionX(this.xLockMin);
    if ((double) this.transform.position.x > (double) this.xLockMax)
      this.transform.SetPositionX(this.xLockMax);
    if ((double) this.transform.position.y < (double) this.yLockMin)
      this.transform.SetPositionY(this.yLockMin);
    if ((double) this.transform.position.y > (double) this.yLockMax)
      this.transform.SetPositionY(this.yLockMax);
    this.stickToHeroX = true;
    this.stickToHeroY = true;
  }

  public void ExitLockZone()
  {
    if (this.mode == CameraTarget.TargetMode.FREE)
      return;
    this.mode = this.hero_ctrl.cState.hazardDeath || this.hero_ctrl.cState.dead || this.hero_ctrl.transitionState != HeroTransitionState.WAITING_TO_TRANSITION && this.hero_ctrl.transitionState != HeroTransitionState.WAITING_TO_ENTER_LEVEL ? CameraTarget.TargetMode.FREE : CameraTarget.TargetMode.FOLLOW_HERO;
    if ((!this.exitedLeft || (double) this.xLockMin != 14.600000381469727) && (!this.exitedRight || (double) this.xLockMax != (double) this.cameraCtrl.xLimit))
      this.dampTimeX = this.dampTimeSlow;
    if ((!this.exitedBot || (double) this.yLockMin != 8.3000001907348633) && (!this.exitedTop || (double) this.yLockMax != (double) this.cameraCtrl.yLimit))
      this.dampTimeY = this.dampTimeSlow;
    this.slowTimer = this.slowTime;
    this.stickToHeroX = false;
    this.stickToHeroY = false;
    this.fallStick = false;
    this.xLockMin = 0.0f;
    this.xLockMax = this.cameraCtrl.xLimit;
    this.yLockMin = 0.0f;
    this.yLockMax = this.cameraCtrl.yLimit;
    if (!((Object) this.hero_ctrl != (Object) null))
      return;
    this.stickToHeroX = (double) this.transform.position.x >= (double) this.heroTransform.position.x - (double) this.snapDistance && (double) this.transform.position.x <= (double) this.heroTransform.position.x + (double) this.snapDistance;
    if ((double) this.transform.position.y >= (double) this.heroTransform.position.y - (double) this.snapDistance && (double) this.transform.position.y <= (double) this.heroTransform.position.y + (double) this.snapDistance)
      this.stickToHeroY = true;
    else
      this.stickToHeroY = false;
  }

  private void SetDampTime()
  {
    if ((double) this.slowTimer > 0.0)
    {
      this.slowTimer -= Time.deltaTime;
    }
    else
    {
      if ((double) this.dampTimeX > (double) this.dampTimeNormal)
        this.dampTimeX -= 0.007f;
      else if ((double) this.dampTimeX < (double) this.dampTimeNormal)
        this.dampTimeX = this.dampTimeNormal;
      if ((double) this.dampTimeY > (double) this.dampTimeNormal)
      {
        this.dampTimeY -= 0.007f;
      }
      else
      {
        if ((double) this.dampTimeY >= (double) this.dampTimeNormal)
          return;
        this.dampTimeY = this.dampTimeNormal;
      }
    }
  }

  public void SetSuperDash(bool active) => this.superDashing = active;

  public void SetQuake(bool quake) => this.quaking = quake;

  public void FreezeInPlace() => this.mode = CameraTarget.TargetMode.FREE;

  public void PositionToStart()
  {
    float x1 = this.transform.position.x;
    Vector3 position = this.transform.position;
    float x2 = this.heroTransform.position.x;
    float y = this.heroTransform.position.y;
    this.velocityX = Vector3.zero;
    this.velocityY = Vector3.zero;
    this.destination = this.heroTransform.position;
    this.xOffset = !this.hero_ctrl.cState.facingRight ? -1f : 1f;
    if (this.mode == CameraTarget.TargetMode.LOCK_ZONE)
    {
      if ((double) x2 < (double) this.xLockMin && this.hero_ctrl.cState.facingRight)
        this.xOffset = (float) ((double) x2 - (double) x1 + 1.0);
      if ((double) x2 > (double) this.xLockMax && !this.hero_ctrl.cState.facingRight)
        this.xOffset = (float) ((double) x2 - (double) x1 - 1.0);
      if ((double) x1 + (double) this.xOffset > (double) this.xLockMax)
        this.xOffset = this.xLockMax - x1;
      if ((double) x1 + (double) this.xOffset < (double) this.xLockMin)
        this.xOffset = this.xLockMin - x1;
    }
    if ((double) this.xOffset < -(double) this.xLookAhead)
      this.xOffset = -this.xLookAhead;
    if ((double) this.xOffset > (double) this.xLookAhead)
      this.xOffset = this.xLookAhead;
    if (this.verboseMode)
      Debug.LogFormat("CT PTS - xOffset: {0} HeroPos: {1}, {2}", (object) this.xOffset, (object) x2, (object) y);
    if (this.mode == CameraTarget.TargetMode.FOLLOW_HERO)
    {
      if (this.verboseMode)
        Debug.LogFormat("CT PTS - Follow Hero - CT Pos: {0}", (object) this.transform.position);
      this.transform.position = this.cameraCtrl.KeepWithinSceneBounds(this.destination);
    }
    else if (this.mode == CameraTarget.TargetMode.LOCK_ZONE)
    {
      if ((double) this.destination.x < (double) this.xLockMin)
        this.destination.x = this.xLockMin;
      if ((double) this.destination.x > (double) this.xLockMax)
        this.destination.x = this.xLockMax;
      if ((double) this.destination.y < (double) this.yLockMin)
        this.destination.y = this.yLockMin;
      if ((double) this.destination.y > (double) this.yLockMax)
        this.destination.y = this.yLockMax;
      this.transform.position = this.destination;
      if (this.verboseMode)
        Debug.LogFormat("CT PTS - Lock Zone - CT Pos: {0}", (object) this.transform.position);
    }
    if (this.verboseMode)
      Debug.LogFormat("CT - PTS: HeroPos: {0} Mode: {1} Dest: {2}", (object) this.heroTransform.position, (object) this.mode, (object) this.destination);
    this.heroPrevPosition = this.heroTransform.position;
  }

  public enum TargetMode
  {
    FOLLOW_HERO,
    LOCK_ZONE,
    BOSS,
    FREE,
  }
}
