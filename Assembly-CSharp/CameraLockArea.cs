// Decompiled with JetBrains decompiler
// Type: CameraLockArea
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class CameraLockArea : MonoBehaviour
{
  private bool verboseMode;
  public float cameraXMin;
  public float cameraYMin;
  public float cameraXMax;
  public float cameraYMax;
  private float leftSideX;
  private float rightSideX;
  private float topSideY;
  private float botSideY;
  private Vector3 heroPos;
  private bool enteredLeft;
  private bool enteredRight;
  private bool enteredTop;
  private bool enteredBot;
  private bool exitedLeft;
  private bool exitedRight;
  private bool exitedTop;
  private bool exitedBot;
  public bool preventLookUp;
  public bool preventLookDown;
  public bool maxPriority;
  private GameCameras gcams;
  private CameraController cameraCtrl;
  private CameraTarget camTarget;
  private Collider2D box2d;

  private void Awake() => this.box2d = this.GetComponent<Collider2D>();

  private IEnumerator Start()
  {
    this.gcams = GameCameras.instance;
    if (!((Object) this.gcams == (Object) null))
    {
      this.cameraCtrl = this.gcams.cameraController;
      this.camTarget = this.gcams.cameraTarget;
      Scene scene = this.gameObject.scene;
      if (!((Object) this.cameraCtrl == (Object) null))
      {
        while ((Object) this.cameraCtrl.tilemap == (Object) null || this.cameraCtrl.tilemap.gameObject.scene != scene)
          yield return (object) null;
        if (!this.ValidateBounds())
          Debug.LogError((object) $"Camera bounds are unspecified for {this.name}, please specify lock area bounds for this Camera Lock Area.");
        if ((Object) this.box2d != (Object) null)
        {
          Bounds bounds = this.box2d.bounds;
          this.leftSideX = bounds.min.x;
          bounds = this.box2d.bounds;
          this.rightSideX = bounds.max.x;
          bounds = this.box2d.bounds;
          this.botSideY = bounds.min.y;
          bounds = this.box2d.bounds;
          this.topSideY = bounds.max.y;
        }
      }
    }
  }

  private bool IsInApplicableGameState()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if ((Object) unsafeInstance == (Object) null)
      return false;
    return unsafeInstance.gameState == GameState.PLAYING || unsafeInstance.gameState == GameState.ENTERING_LEVEL;
  }

  public void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (!this.IsInApplicableGameState() || !otherCollider.CompareTag("Player"))
      return;
    this.heroPos = otherCollider.gameObject.transform.position;
    if ((Object) this.box2d != (Object) null)
    {
      this.camTarget.enteredLeft = (double) this.heroPos.x > (double) this.leftSideX - 1.0 && (double) this.heroPos.x < (double) this.leftSideX + 1.0;
      this.camTarget.enteredRight = (double) this.heroPos.x > (double) this.rightSideX - 1.0 && (double) this.heroPos.x < (double) this.rightSideX + 1.0;
      this.camTarget.enteredTop = (double) this.heroPos.y > (double) this.topSideY - 2.0 && (double) this.heroPos.y < (double) this.topSideY + 2.0;
      this.camTarget.enteredBot = (double) this.heroPos.y > (double) this.botSideY - 1.0 && (double) this.heroPos.y < (double) this.botSideY + 1.0;
    }
    this.cameraCtrl.LockToArea(this);
    if (!this.verboseMode)
      return;
    Debug.Log((object) ("Lockzone Enter Lock " + this.name));
  }

  public void OnTriggerStay2D(Collider2D otherCollider)
  {
    if (!this.isActiveAndEnabled || !this.box2d.isActiveAndEnabled)
    {
      Debug.LogWarning((object) "Fix for Unity trigger event queue!");
    }
    else
    {
      if (!this.IsInApplicableGameState() || !otherCollider.CompareTag("Player"))
        return;
      if (this.verboseMode)
        Debug.Log((object) ("Lockzone Stay Lock " + this.name));
      this.cameraCtrl.LockToArea(this);
    }
  }

  public void OnTriggerExit2D(Collider2D otherCollider)
  {
    if (!otherCollider.CompareTag("Player"))
      return;
    this.heroPos = otherCollider.gameObject.transform.position;
    if ((Object) this.box2d != (Object) null)
    {
      this.camTarget.exitedLeft = (double) this.heroPos.x > (double) this.leftSideX - 1.0 && (double) this.heroPos.x < (double) this.leftSideX + 1.0;
      this.camTarget.exitedRight = (double) this.heroPos.x > (double) this.rightSideX - 1.0 && (double) this.heroPos.x < (double) this.rightSideX + 1.0;
      this.camTarget.exitedTop = (double) this.heroPos.y > (double) this.topSideY - 2.0 && (double) this.heroPos.y < (double) this.topSideY + 2.0;
      this.camTarget.exitedBot = (double) this.heroPos.y > (double) this.botSideY - 1.0 && (double) this.heroPos.y < (double) this.botSideY + 1.0;
    }
    this.cameraCtrl.ReleaseLock(this);
    if (!this.verboseMode)
      return;
    Debug.Log((object) ("Lockzone Exit Lock " + this.name));
  }

  public void OnDisable()
  {
    if (!((Object) this.cameraCtrl != (Object) null))
      return;
    this.cameraCtrl.ReleaseLock(this);
  }

  private bool ValidateBounds()
  {
    if ((double) this.cameraXMin == -1.0)
      this.cameraXMin = 14.6f;
    if ((double) this.cameraXMax == -1.0)
      this.cameraXMax = this.cameraCtrl.xLimit;
    if ((double) this.cameraYMin == -1.0)
      this.cameraYMin = 8.3f;
    if ((double) this.cameraYMax == -1.0)
      this.cameraYMax = this.cameraCtrl.yLimit;
    return (double) this.cameraXMin != 0.0 || (double) this.cameraXMax != 0.0 || (double) this.cameraYMin != 0.0 || (double) this.cameraYMax != 0.0;
  }

  public void SetXMin(float xmin) => this.cameraXMin = xmin;

  public void SetXMax(float xmax) => this.cameraXMax = xmax;

  private IEnumerator orig_Start()
  {
    this.gcams = GameCameras.instance;
    this.cameraCtrl = this.gcams.cameraController;
    this.camTarget = this.gcams.cameraTarget;
    Scene scene = this.gameObject.scene;
    while ((Object) this.cameraCtrl.tilemap == (Object) null || this.cameraCtrl.tilemap.gameObject.scene != scene)
      yield return (object) null;
    if (!this.ValidateBounds())
      Debug.LogError((object) $"Camera bounds are unspecified for {this.name}, please specify lock area bounds for this Camera Lock Area.");
    if ((Object) this.box2d != (Object) null)
    {
      Bounds bounds = this.box2d.bounds;
      this.leftSideX = bounds.min.x;
      bounds = this.box2d.bounds;
      this.rightSideX = bounds.max.x;
      bounds = this.box2d.bounds;
      this.botSideY = bounds.min.y;
      bounds = this.box2d.bounds;
      this.topSideY = bounds.max.y;
    }
  }
}
