// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.WalkLeftRight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public class WalkLeftRight : FsmStateAction
{
  public FsmOwnerDefault gameObject;
  public float walkSpeed = 4f;
  public bool spriteFacesLeft;
  public FsmString groundLayer = (FsmString) "Terrain";
  public float turnDelay = 1f;
  private float nextTurnTime;
  [Header("Animation")]
  public FsmString walkAnimName;
  public FsmString turnAnimName;
  public FsmBool startLeft;
  public FsmBool startRight;
  public FsmBool keepDirection;
  private float scaleX_pos;
  private float scaleX_neg;
  private const float wallRayHeight = 0.5f;
  private const float wallRayLength = 0.1f;
  private const float groundRayLength = 1f;
  private GameObject target;
  private Rigidbody2D body;
  private tk2dSpriteAnimator spriteAnimator;
  private Collider2D collider;
  private Coroutine walkRoutine;
  private Coroutine turnRoutine;
  private bool shouldTurn;

  private float Direction
  {
    get
    {
      return (bool) (Object) this.target ? Mathf.Sign(this.target.transform.localScale.x) * (this.spriteFacesLeft ? -1f : 1f) : 0.0f;
    }
  }

  public override void OnEnter()
  {
    this.UpdateIfTargetChanged();
    this.SetupStartingDirection();
    this.walkRoutine = this.StartCoroutine((IEnumerator) this.Walk());
  }

  public override void OnExit()
  {
    if (this.walkRoutine != null)
    {
      this.StopCoroutine(this.walkRoutine);
      this.walkRoutine = (Coroutine) null;
    }
    if (this.turnRoutine == null)
      return;
    this.StopCoroutine(this.turnRoutine);
    this.turnRoutine = (Coroutine) null;
  }

  private void UpdateIfTargetChanged()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!((Object) ownerDefaultTarget != (Object) this.target))
      return;
    this.target = ownerDefaultTarget;
    this.body = this.target.GetComponent<Rigidbody2D>();
    this.spriteAnimator = this.target.GetComponent<tk2dSpriteAnimator>();
    this.collider = this.target.GetComponent<Collider2D>();
  }

  private IEnumerator Walk()
  {
    if ((bool) (Object) this.spriteAnimator)
      this.spriteAnimator.Play(this.walkAnimName.Value);
    while (true)
    {
      if ((bool) (Object) this.body)
      {
        this.body.velocity = this.body.velocity with
        {
          x = this.walkSpeed * this.Direction
        };
        if (this.shouldTurn || this.CheckIsGrounded() && (this.CheckWall() || this.CheckFloor()) && (double) Time.time >= (double) this.nextTurnTime)
        {
          this.shouldTurn = false;
          this.nextTurnTime = Time.time + this.turnDelay;
          this.turnRoutine = this.StartCoroutine((IEnumerator) this.Turn());
          yield return (object) this.turnRoutine;
        }
      }
      yield return (object) new WaitForFixedUpdate();
    }
  }

  private IEnumerator Turn()
  {
    this.body.velocity = this.body.velocity with
    {
      x = 0.0f
    };
    tk2dSpriteAnimationClip clipByName = this.spriteAnimator.GetClipByName(this.turnAnimName.Value);
    if (clipByName != null)
    {
      float seconds = (float) clipByName.frames.Length / clipByName.fps;
      this.spriteAnimator.Play(clipByName);
      yield return (object) new WaitForSeconds(seconds);
    }
    Vector3 localScale = this.target.transform.localScale;
    localScale.x *= -1f;
    this.target.transform.localScale = localScale;
    if ((bool) (Object) this.spriteAnimator)
      this.spriteAnimator.Play(this.walkAnimName.Value);
    this.turnRoutine = (Coroutine) null;
  }

  private bool CheckWall()
  {
    UnityEngine.Bounds bounds = this.collider.bounds;
    Vector2 center = (Vector2) bounds.center;
    bounds = this.collider.bounds;
    Vector2 vector2_1 = new Vector2(0.0f, (float) (-((double) bounds.size.y / 2.0) + 0.5));
    Vector2 vector2_2 = center + vector2_1;
    Vector2 direction = Vector2.right * this.Direction;
    float distance = (float) ((double) this.collider.bounds.size.x / 2.0 + 0.10000000149011612);
    Debug.DrawLine((Vector3) vector2_2, (Vector3) (vector2_2 + direction * distance));
    return (Object) Physics2D.Raycast(vector2_2, direction, distance, 256 /*0x0100*/).collider != (Object) null;
  }

  private bool CheckFloor()
  {
    UnityEngine.Bounds bounds = this.collider.bounds;
    Vector2 center = (Vector2) bounds.center;
    bounds = this.collider.bounds;
    double x = ((double) bounds.size.x / 2.0 + 0.10000000149011612) * (double) this.Direction;
    bounds = this.collider.bounds;
    double y = -((double) bounds.size.y / 2.0) + 0.5;
    Vector2 vector2_1 = new Vector2((float) x, (float) y);
    Vector2 vector2_2 = center + vector2_1;
    Debug.DrawLine((Vector3) vector2_2, (Vector3) (vector2_2 + Vector2.down * 1f));
    return !((Object) Physics2D.Raycast(vector2_2, Vector2.down, 1f, 256 /*0x0100*/).collider != (Object) null);
  }

  private bool CheckIsGrounded()
  {
    UnityEngine.Bounds bounds = this.collider.bounds;
    Vector2 center = (Vector2) bounds.center;
    bounds = this.collider.bounds;
    Vector2 vector2_1 = new Vector2(0.0f, (float) (-((double) bounds.size.y / 2.0) + 0.5));
    Vector2 vector2_2 = center + vector2_1;
    Debug.DrawLine((Vector3) vector2_2, (Vector3) (vector2_2 + Vector2.down * 1f));
    return (Object) Physics2D.Raycast(vector2_2, Vector2.down, 1f, 256 /*0x0100*/).collider != (Object) null;
  }

  private void SetupStartingDirection()
  {
    if ((double) this.target.transform.localScale.x < 0.0)
    {
      if (!this.spriteFacesLeft && this.startRight.Value)
        this.shouldTurn = true;
      if (this.spriteFacesLeft && this.startLeft.Value)
        this.shouldTurn = true;
    }
    else
    {
      if (this.spriteFacesLeft && this.startRight.Value)
        this.shouldTurn = true;
      if (!this.spriteFacesLeft && this.startLeft.Value)
        this.shouldTurn = true;
    }
    if (!this.startLeft.Value && !this.startRight.Value && !this.keepDirection.Value && (double) Random.Range(0.0f, 100f) <= 50.0)
      this.shouldTurn = true;
    this.startLeft.Value = false;
    this.startRight.Value = false;
  }
}
