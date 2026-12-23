// Decompiled with JetBrains decompiler
// Type: CameraController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

#nullable disable
public class CameraController : MonoBehaviour
{
  private bool verboseMode;
  public CameraController.CameraMode mode;
  private CameraController.CameraMode prevMode;
  public bool atSceneBounds;
  public bool atHorizontalSceneBounds;
  private bool isGameplayScene;
  private bool teleporting;
  public Vector3 lastFramePosition;
  public Vector2 lastLockPosition;
  private Coroutine fadeInFailSafeCo;
  [Header("Inspector Variables")]
  public float dampTime;
  public float dampTimeX;
  public float dampTimeY;
  public float dampTimeFalling;
  public float heroBotYLimit;
  private float panTime;
  private float currentPanTime;
  private Vector3 velocity;
  private Vector3 velocityX;
  private Vector3 velocityY;
  public float fallOffset;
  public float fallOffset_multiplier;
  public Vector3 destination;
  public float maxVelocity;
  public float maxVelocityFalling;
  private float maxVelocityCurrent;
  private float horizontalOffset;
  public float lookOffset;
  private float startLockedTimer;
  private float targetDeltaX;
  private float targetDeltaY;
  [HideInInspector]
  public Vector2 panToTarget;
  public float sceneWidth;
  public float sceneHeight;
  public float xLimit;
  public float yLimit;
  private CameraLockArea currentLockArea;
  private Vector3 panStartPos;
  private Vector3 panEndPos;
  public Camera cam;
  private HeroController hero_ctrl;
  private GameManager gm;
  public tk2dTileMap tilemap;
  public CameraTarget camTarget;
  private PlayMakerFSM fadeFSM;
  private Transform cameraParent;
  public List<CameraLockArea> lockZoneList;
  public float xLockMin;
  public float xLockMax;
  public float yLockMin;
  public float yLockMax;

  public void GameInit()
  {
    this.gm = GameManager.instance;
    this.cam = this.GetComponent<Camera>();
    this.cameraParent = this.transform.parent.transform;
    this.fadeFSM = FSMUtility.LocateFSM(this.gameObject, "CameraFade");
    this.ApplyEffectConfiguration(false, false);
    this.gm.UnloadingLevel += new GameManager.UnloadLevel(this.OnLevelUnload);
  }

  public void SceneInit()
  {
    this.startLockedTimer = 0.5f;
    this.velocity = Vector3.zero;
    bool isBloomForced = false;
    if (this.gm.IsGameplayScene())
    {
      this.isGameplayScene = true;
      if ((Object) this.hero_ctrl == (Object) null)
      {
        this.hero_ctrl = HeroController.instance;
        this.hero_ctrl.heroInPosition += new HeroController.HeroInPosition(this.PositionToHero);
      }
      this.lockZoneList = new List<CameraLockArea>();
      this.GetTilemapInfo();
      this.xLockMin = 0.0f;
      this.xLockMax = this.xLimit;
      this.yLockMin = 0.0f;
      this.yLockMax = this.yLimit;
      this.dampTimeX = this.dampTime;
      this.dampTimeY = this.dampTime;
      this.maxVelocityCurrent = this.maxVelocity;
      string currentMapZone = this.gm.GetCurrentMapZone();
      if (currentMapZone == MapZone.WHITE_PALACE.ToString() || currentMapZone == MapZone.GODS_GLORY.ToString())
        isBloomForced = true;
      string name = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
      if (name != null && name.StartsWith("Dream_Guardian_"))
        isBloomForced = true;
    }
    else
    {
      this.isGameplayScene = false;
      if (this.gm.IsMenuScene())
        isBloomForced = true;
    }
    this.ApplyEffectConfiguration(this.isGameplayScene, isBloomForced);
  }

  public void ApplyEffectConfiguration(bool isGameplayLevel, bool isBloomForced)
  {
    bool flag = Platform.Current.GraphicsTier > Platform.GraphicsTiers.Low;
    this.GetComponent<FastNoise>().enabled = isGameplayLevel & flag;
    this.GetComponent<BloomOptimized>().enabled = flag | isBloomForced;
    this.GetComponent<BrightnessEffect>().enabled = flag;
    this.GetComponent<ColorCorrectionCurves>().enabled = true;
  }

  private void LateUpdate()
  {
    float x1 = this.transform.position.x;
    float y1 = this.transform.position.y;
    float z = this.transform.position.z;
    float x2 = this.cameraParent.position.x;
    float y2 = this.cameraParent.position.y;
    if (this.isGameplayScene && this.mode != CameraController.CameraMode.FROZEN)
    {
      this.lookOffset = !this.hero_ctrl.cState.lookingUp ? (!this.hero_ctrl.cState.lookingDown ? 0.0f : (float) ((double) this.hero_ctrl.transform.position.y - (double) this.camTarget.transform.position.y - 6.0)) : (float) ((double) this.hero_ctrl.transform.position.y - (double) this.camTarget.transform.position.y + 6.0);
      this.UpdateTargetDestinationDelta();
      Vector3 vector3 = new Vector3(this.targetDeltaX, this.targetDeltaY, 0.0f) - this.cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, this.cam.WorldToViewportPoint(this.camTarget.transform.position).z));
      this.destination = new Vector3(x1 + vector3.x, y1 + vector3.y, z);
      if (this.mode == CameraController.CameraMode.LOCKED && (Object) this.currentLockArea != (Object) null)
      {
        if ((double) this.lookOffset > 0.0 && this.currentLockArea.preventLookUp && (double) this.destination.y > (double) this.currentLockArea.cameraYMax)
          this.destination = (double) this.transform.position.y <= (double) this.currentLockArea.cameraYMax ? new Vector3(this.destination.x, this.currentLockArea.cameraYMax, this.destination.z) : new Vector3(this.destination.x, this.destination.y - this.lookOffset, this.destination.z);
        if ((double) this.lookOffset < 0.0 && this.currentLockArea.preventLookDown && (double) this.destination.y < (double) this.currentLockArea.cameraYMin)
          this.destination = (double) this.transform.position.y >= (double) this.currentLockArea.cameraYMin ? new Vector3(this.destination.x, this.currentLockArea.cameraYMin, this.destination.z) : new Vector3(this.destination.x, this.destination.y - this.lookOffset, this.destination.z);
      }
      if (this.mode == CameraController.CameraMode.FOLLOWING || this.mode == CameraController.CameraMode.LOCKED)
        this.destination = this.KeepWithinSceneBounds(this.destination);
      this.transform.SetPosition2D(Vector3.SmoothDamp(this.transform.position, new Vector3(this.destination.x, y1, z), ref this.velocityX, this.dampTimeX).x, Vector3.SmoothDamp(this.transform.position, new Vector3(x1, this.destination.y, z), ref this.velocityY, this.dampTimeY).y);
      x1 = this.transform.position.x;
      float y3 = this.transform.position.y;
      if ((double) this.velocity.magnitude > (double) this.maxVelocityCurrent)
        this.velocity = this.velocity.normalized * this.maxVelocityCurrent;
    }
    if (!this.isGameplayScene)
      return;
    if ((double) x1 + (double) x2 < 14.600000381469727)
      this.transform.SetPositionX(14.6f);
    if ((double) this.transform.position.x + (double) x2 > (double) this.xLimit)
      this.transform.SetPositionX(this.xLimit);
    if ((double) this.transform.position.y + (double) y2 < 8.3000001907348633)
      this.transform.SetPositionY(8.3f);
    if ((double) this.transform.position.y + (double) y2 > (double) this.yLimit)
      this.transform.SetPositionY(this.yLimit);
    if ((double) this.startLockedTimer <= 0.0)
      return;
    this.startLockedTimer -= Time.deltaTime;
  }

  private void OnDisable()
  {
    if (!((Object) this.hero_ctrl != (Object) null))
      return;
    this.hero_ctrl.heroInPosition -= new HeroController.HeroInPosition(this.PositionToHero);
  }

  public void FreezeInPlace(bool freezeTargetAlso = false)
  {
    this.SetMode(CameraController.CameraMode.FROZEN);
    if (!freezeTargetAlso)
      return;
    this.camTarget.FreezeInPlace();
  }

  public void FadeOut(CameraFadeType type)
  {
    this.SetMode(CameraController.CameraMode.FROZEN);
    switch (type)
    {
      case CameraFadeType.LEVEL_TRANSITION:
        this.fadeFSM.Fsm.Event("FADE OUT");
        break;
      case CameraFadeType.HERO_DEATH:
        this.fadeFSM.Fsm.Event("RESPAWN FADE");
        break;
      case CameraFadeType.HERO_HAZARD_DEATH:
        this.fadeFSM.Fsm.Event("HAZARD FADE");
        break;
      case CameraFadeType.JUST_FADE:
        this.fadeFSM.Fsm.Event("JUST FADE");
        break;
      case CameraFadeType.START_FADE:
        this.fadeFSM.Fsm.Event("START FADE");
        break;
    }
  }

  public void FadeSceneIn() => GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");

  public void LockToArea(CameraLockArea lockArea)
  {
    if (this.lockZoneList.Contains(lockArea))
      return;
    if (this.verboseMode)
      Debug.LogFormat("LockZone Activated: {0} at startLockedTimer {1} ({2}s)", (object) lockArea.name, (object) this.startLockedTimer, (object) Time.timeSinceLevelLoad);
    this.lockZoneList.Add(lockArea);
    if ((Object) this.currentLockArea != (Object) null && this.currentLockArea.maxPriority && !lockArea.maxPriority)
      return;
    this.currentLockArea = lockArea;
    this.SetMode(CameraController.CameraMode.LOCKED);
    this.xLockMin = (double) lockArea.cameraXMin >= 0.0 ? lockArea.cameraXMin : 14.6f;
    this.xLockMax = (double) lockArea.cameraXMax >= 0.0 ? lockArea.cameraXMax : this.xLimit;
    this.yLockMin = (double) lockArea.cameraYMin >= 0.0 ? lockArea.cameraYMin : 8.3f;
    this.yLockMax = (double) lockArea.cameraYMax >= 0.0 ? lockArea.cameraYMax : this.yLimit;
    if ((double) this.startLockedTimer > 0.0)
    {
      this.camTarget.transform.SetPosition2D(this.KeepWithinLockBounds((Vector2) this.hero_ctrl.transform.position));
      this.camTarget.destination = this.camTarget.transform.position;
      this.camTarget.EnterLockZoneInstant(this.xLockMin, this.xLockMax, this.yLockMin, this.yLockMax);
      this.transform.SetPosition2D(this.KeepWithinLockBounds((Vector2) this.hero_ctrl.transform.position));
      this.destination = this.transform.position;
    }
    else
      this.camTarget.EnterLockZone(this.xLockMin, this.xLockMax, this.yLockMin, this.yLockMax);
  }

  public void ReleaseLock(CameraLockArea lockarea)
  {
    this.lockZoneList.Remove(lockarea);
    if (this.verboseMode)
      Debug.Log((object) ("LockZone Released " + lockarea.name));
    if ((Object) lockarea == (Object) this.currentLockArea)
    {
      if (this.lockZoneList.Count > 0)
      {
        this.currentLockArea = this.lockZoneList[this.lockZoneList.Count - 1];
        this.xLockMin = this.currentLockArea.cameraXMin;
        this.xLockMax = this.currentLockArea.cameraXMax;
        this.yLockMin = this.currentLockArea.cameraYMin;
        this.yLockMax = this.currentLockArea.cameraYMax;
        this.camTarget.enteredFromLockZone = true;
        this.camTarget.EnterLockZone(this.xLockMin, this.xLockMax, this.yLockMin, this.yLockMax);
      }
      else
      {
        this.lastLockPosition = (Vector2) this.transform.position;
        if ((Object) this.camTarget != (Object) null)
        {
          this.camTarget.enteredFromLockZone = false;
          this.camTarget.ExitLockZone();
        }
        this.currentLockArea = (CameraLockArea) null;
        if (this.hero_ctrl.cState.hazardDeath || this.hero_ctrl.cState.dead || this.gm.gameState == GameState.EXITING_LEVEL)
          return;
        this.SetMode(CameraController.CameraMode.FOLLOWING);
      }
    }
    else
    {
      if (!this.verboseMode)
        return;
      Debug.Log((object) "LockZone was not the current lock when removed.");
    }
  }

  public void ResetStartTimer() => this.startLockedTimer = 0.5f;

  public void SnapTo(float x, float y)
  {
    this.camTarget.transform.position = new Vector3(x, y, this.camTarget.transform.position.z);
    this.transform.position = new Vector3(x, y, this.transform.position.z);
  }

  private void UpdateTargetDestinationDelta()
  {
    this.targetDeltaX = this.camTarget.transform.position.x + this.camTarget.xOffset + this.camTarget.dashOffset;
    this.targetDeltaY = this.camTarget.transform.position.y + this.camTarget.fallOffset + this.lookOffset;
  }

  public void SetMode(CameraController.CameraMode newMode)
  {
    if (newMode == this.mode)
      return;
    if (newMode == CameraController.CameraMode.PREVIOUS)
    {
      this.mode = this.prevMode;
    }
    else
    {
      this.prevMode = this.mode;
      this.mode = newMode;
    }
  }

  public Vector3 KeepWithinSceneBounds(Vector3 targetDest)
  {
    Vector3 vector3 = targetDest;
    bool flag1 = false;
    bool flag2 = false;
    if ((double) vector3.x < 14.600000381469727)
    {
      vector3 = new Vector3(14.6f, vector3.y, vector3.z);
      flag1 = true;
      flag2 = true;
    }
    if ((double) vector3.x > (double) this.xLimit)
    {
      vector3 = new Vector3(this.xLimit, vector3.y, vector3.z);
      flag1 = true;
      flag2 = true;
    }
    if ((double) vector3.y < 8.3000001907348633)
    {
      vector3 = new Vector3(vector3.x, 8.3f, vector3.z);
      flag1 = true;
    }
    if ((double) vector3.y > (double) this.yLimit)
    {
      vector3 = new Vector3(vector3.x, this.yLimit, vector3.z);
      flag1 = true;
    }
    this.atSceneBounds = flag1;
    this.atHorizontalSceneBounds = flag2;
    return vector3;
  }

  private Vector2 KeepWithinSceneBounds(Vector2 targetDest)
  {
    bool flag = false;
    if ((double) targetDest.x < 14.600000381469727)
    {
      targetDest = new Vector2(14.6f, targetDest.y);
      flag = true;
    }
    if ((double) targetDest.x > (double) this.xLimit)
    {
      targetDest = new Vector2(this.xLimit, targetDest.y);
      flag = true;
    }
    if ((double) targetDest.y < 8.3000001907348633)
    {
      targetDest = new Vector2(targetDest.x, 8.3f);
      flag = true;
    }
    if ((double) targetDest.y > (double) this.yLimit)
    {
      targetDest = new Vector2(targetDest.x, this.yLimit);
      flag = true;
    }
    this.atSceneBounds = flag;
    return targetDest;
  }

  private bool IsAtSceneBounds(Vector2 targetDest)
  {
    bool flag = false;
    if ((double) targetDest.x <= 14.600000381469727)
      flag = true;
    if ((double) targetDest.x >= (double) this.xLimit)
      flag = true;
    if ((double) targetDest.y <= 8.3000001907348633)
      flag = true;
    if ((double) targetDest.y >= (double) this.yLimit)
      flag = true;
    return flag;
  }

  private bool IsAtHorizontalSceneBounds(Vector2 targetDest, out bool leftSide)
  {
    bool flag = false;
    leftSide = false;
    if ((double) targetDest.x <= 14.600000381469727)
    {
      flag = true;
      leftSide = true;
    }
    if ((double) targetDest.x >= (double) this.xLimit)
    {
      flag = true;
      leftSide = false;
    }
    return flag;
  }

  private bool IsTouchingSides(float x)
  {
    bool flag = false;
    if ((double) x <= 14.600000381469727)
      flag = true;
    if ((double) x >= (double) this.xLimit)
      flag = true;
    return flag;
  }

  public Vector2 KeepWithinLockBounds(Vector2 targetDest)
  {
    float x = targetDest.x;
    float y = targetDest.y;
    if ((double) x < (double) this.xLockMin)
      x = this.xLockMin;
    if ((double) x > (double) this.xLockMax)
      x = this.xLockMax;
    if ((double) y < (double) this.yLockMin)
      y = this.yLockMin;
    if ((double) y > (double) this.yLockMax)
      y = this.yLockMax;
    return new Vector2(x, y);
  }

  private void GetTilemapInfo()
  {
    this.tilemap = this.gm.tilemap;
    this.sceneWidth = (float) this.tilemap.width;
    this.sceneHeight = (float) this.tilemap.height;
    this.xLimit = this.sceneWidth - 14.6f;
    this.yLimit = this.sceneHeight - 8.3f;
  }

  public void PositionToHero(bool forceDirect)
  {
    this.StartCoroutine((IEnumerator) this.DoPositionToHero(forceDirect));
  }

  private IEnumerator DoPositionToHero(bool forceDirect)
  {
    yield return (object) new WaitForFixedUpdate();
    this.GetTilemapInfo();
    this.camTarget.PositionToStart();
    this.UpdateTargetDestinationDelta();
    CameraController.CameraMode previousMode = this.mode;
    this.SetMode(CameraController.CameraMode.FROZEN);
    this.teleporting = true;
    Vector3 newPosition = this.KeepWithinSceneBounds(this.camTarget.transform.position);
    if (this.verboseMode)
      Debug.LogFormat("CC - STR: NewPosition: {0} TargetDelta: ({1}, {2}) CT-XOffset: {3} HeroPos: {4} CT-Pos: {5}", (object) newPosition, (object) this.targetDeltaX, (object) this.targetDeltaY, (object) this.camTarget.xOffset, (object) this.hero_ctrl.transform.position, (object) this.camTarget.transform.position);
    if (forceDirect)
    {
      if (this.verboseMode)
        Debug.Log((object) "====> TEST 1a - ForceDirect Positioning Mode");
      this.transform.SetPosition2D((Vector2) newPosition);
    }
    else
    {
      if (this.verboseMode)
        Debug.Log((object) "====> TEST 1b - Normal Positioning Mode");
      bool leftSide;
      int num = this.IsAtHorizontalSceneBounds((Vector2) newPosition, out leftSide) ? 1 : 0;
      bool flag = false;
      if ((Object) this.currentLockArea != (Object) null)
        flag = true;
      if (flag)
      {
        if (this.verboseMode)
          Debug.Log((object) "====> TEST 3 - Lock Zone Active");
        this.PositionToHeroFacing((Vector2) newPosition, true);
        this.transform.SetPosition2D(this.KeepWithinLockBounds((Vector2) this.transform.position));
      }
      else
      {
        if (this.verboseMode)
          Debug.Log((object) "====> TEST 4 - No Lock Zone");
        this.PositionToHeroFacing((Vector2) newPosition, false);
      }
      if (num != 0)
      {
        if (this.verboseMode)
          Debug.Log((object) "====> TEST 2 - At Horizontal Scene Bounds");
        if (leftSide && !this.hero_ctrl.cState.facingRight || !leftSide && this.hero_ctrl.cState.facingRight)
        {
          if (this.verboseMode)
            Debug.Log((object) "====> TEST 2a - Hero Facing Bounds");
          this.transform.SetPosition2D((Vector2) newPosition);
        }
        else
        {
          if (this.verboseMode)
            Debug.Log((object) "====> TEST 2b - Hero Facing Inwards");
          if (this.IsTouchingSides(this.targetDeltaX))
          {
            if (this.verboseMode)
              Debug.Log((object) "Xoffset still touching sides");
            this.transform.SetPosition2D((Vector2) newPosition);
          }
          else
          {
            if (this.verboseMode)
              Debug.LogFormat("Not Touching Sides with Xoffset CT: {0} Hero: {1}", (object) this.camTarget.transform.position, (object) this.hero_ctrl.transform.position);
            if (this.hero_ctrl.cState.facingRight)
              this.transform.SetPosition2D(this.hero_ctrl.transform.position.x + 1f, newPosition.y);
            else
              this.transform.SetPosition2D(this.hero_ctrl.transform.position.x - 1f, newPosition.y);
          }
        }
      }
    }
    this.destination = this.transform.position;
    this.velocity = Vector3.zero;
    this.velocityX = Vector3.zero;
    this.velocityY = Vector3.zero;
    yield return (object) new WaitForSeconds(0.1f);
    GameCameras.instance.cameraFadeFSM.Fsm.Event("LEVEL LOADED");
    this.teleporting = false;
    switch (previousMode)
    {
      case CameraController.CameraMode.FROZEN:
        this.SetMode(CameraController.CameraMode.FOLLOWING);
        break;
      case CameraController.CameraMode.LOCKED:
        if ((Object) this.currentLockArea != (Object) null)
        {
          this.SetMode(previousMode);
          break;
        }
        this.SetMode(CameraController.CameraMode.FOLLOWING);
        break;
      default:
        this.SetMode(previousMode);
        break;
    }
    if (this.verboseMode)
      Debug.LogFormat("CC - PositionToHero FIN: - TargetDelta: ({0}, {1}) Destination: {2} CT-XOffset: {3} NewPosition: {4} CamTargetPos: {5} HeroPos: {6}", (object) this.targetDeltaX, (object) this.targetDeltaY, (object) this.destination, (object) this.camTarget.xOffset, (object) newPosition, (object) this.camTarget.transform.position, (object) this.hero_ctrl.transform.position);
  }

  private void PositionToHeroFacing()
  {
    if (this.hero_ctrl.cState.facingRight)
      this.transform.SetPosition2D(this.camTarget.transform.position.x + 1f, this.camTarget.transform.position.y);
    else
      this.transform.SetPosition2D(this.camTarget.transform.position.x - 1f, this.camTarget.transform.position.y);
  }

  private void PositionToHeroFacing(Vector2 newPosition, bool useXOffset)
  {
    if (useXOffset)
      this.transform.SetPosition2D(newPosition.x + this.camTarget.xOffset, newPosition.y);
    else if (this.hero_ctrl.cState.facingRight)
      this.transform.SetPosition2D(newPosition.x + 1f, newPosition.y);
    else
      this.transform.SetPosition2D(newPosition.x - 1f, newPosition.y);
  }

  private Vector2 GetPositionToHeroFacing(Vector2 newPosition, bool useXOffset)
  {
    if (useXOffset)
      return new Vector2(newPosition.x + this.camTarget.xOffset, newPosition.y);
    return this.hero_ctrl.cState.facingRight ? new Vector2(newPosition.x + 1f, newPosition.y) : new Vector2(newPosition.x - 1f, newPosition.y);
  }

  private IEnumerator FadeInFailSafe()
  {
    yield return (object) new WaitForSeconds(5f);
    if (this.fadeFSM.ActiveStateName != "Normal" && this.fadeFSM.ActiveStateName != "FadingOut")
    {
      Debug.LogFormat("Failsafe fade in activated. State: {0} Scene: {1}", (object) this.fadeFSM.ActiveStateName, (object) this.gm.sceneName);
      this.fadeFSM.Fsm.Event("FADE SCENE IN");
    }
  }

  private void StopFailSafe()
  {
    if (this.fadeInFailSafeCo == null)
      return;
    this.StopCoroutine(this.fadeInFailSafeCo);
  }

  private void OnLevelUnload()
  {
    if (this.verboseMode)
      Debug.Log((object) $"Removing cam locks. ({this.lockZoneList.Count.ToString()} total)");
    while (this.lockZoneList.Count > 0)
      this.ReleaseLock(this.lockZoneList[0]);
  }

  private void OnDestroy()
  {
    if (!((Object) this.gm != (Object) null))
      return;
    this.gm.UnloadingLevel -= new GameManager.UnloadLevel(this.OnLevelUnload);
  }

  public enum CameraMode
  {
    FROZEN,
    FOLLOWING,
    LOCKED,
    PANNING,
    FADEOUT,
    FADEIN,
    PREVIOUS,
  }
}
