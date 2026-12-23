// Decompiled with JetBrains decompiler
// Type: Climber
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class Climber : MonoBehaviour
{
  public bool startRight = true;
  private bool clockwise = true;
  public float speed = 2f;
  public float spinTime = 0.25f;
  [Space]
  public float wallRayPadding = 0.1f;
  [Space]
  public Vector2 constrain = new Vector2(0.1f, 0.1f);
  private Vector2 previousPos;
  public float minTurnDistance = 0.25f;
  private Vector2 previousTurnPos;
  private Climber.Direction currentDirection;
  private Coroutine turnRoutine;
  private Rigidbody2D body;
  private BoxCollider2D col;
  private tk2dSpriteAnimator anim;

  private void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.col = this.GetComponent<BoxCollider2D>();
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
  }

  private void Start()
  {
    this.StickToGround();
    float num1 = Mathf.Sign(this.transform.localScale.x);
    if (!this.startRight)
      num1 *= -1f;
    this.clockwise = (double) num1 > 0.0;
    float num2 = this.transform.eulerAngles.z % 360f;
    this.currentDirection = (double) num2 < 45.0 || (double) num2 > 135.0 ? ((double) num2 < 135.0 || (double) num2 > 225.0 ? ((double) num2 < 225.0 || (double) num2 > 315.0 ? (this.clockwise ? Climber.Direction.Right : Climber.Direction.Left) : (this.clockwise ? Climber.Direction.Down : Climber.Direction.Up)) : (this.clockwise ? Climber.Direction.Left : Climber.Direction.Right)) : (this.clockwise ? Climber.Direction.Up : Climber.Direction.Down);
    Recoil component = this.GetComponent<Recoil>();
    if ((bool) (UnityEngine.Object) component)
    {
      component.SkipFreezingByController = true;
      component.OnHandleFreeze += new Recoil.FreezeEvent(this.Stun);
    }
    this.previousPos = (Vector2) this.transform.position;
    this.StartCoroutine((IEnumerator) this.Walk());
  }

  private IEnumerator Walk()
  {
    this.anim.Play(nameof (Walk));
    this.body.velocity = this.GetVelocity(this.currentDirection);
    while (true)
    {
      Vector2 position = (Vector2) this.transform.position;
      bool flag = false;
      if ((double) Mathf.Abs(position.x - this.previousPos.x) > (double) this.constrain.x)
      {
        position.x = this.previousPos.x;
        flag = true;
      }
      if ((double) Mathf.Abs(position.y - this.previousPos.y) > (double) this.constrain.y)
      {
        position.y = this.previousPos.y;
        flag = true;
      }
      if (flag)
        this.transform.position = (Vector3) position;
      else
        this.previousPos = (Vector2) this.transform.position;
      if ((double) Vector3.Distance((Vector3) this.previousTurnPos, this.transform.position) >= (double) this.minTurnDistance)
      {
        if (!this.CheckGround())
        {
          this.turnRoutine = this.StartCoroutine((IEnumerator) this.Turn(this.clockwise));
          yield return (object) this.turnRoutine;
        }
        else if (this.CheckWall())
        {
          this.turnRoutine = this.StartCoroutine((IEnumerator) this.Turn(!this.clockwise, true));
          yield return (object) this.turnRoutine;
        }
      }
      yield return (object) null;
    }
  }

  private IEnumerator Turn(bool turnClockwise, bool tweenPos = false)
  {
    this.body.velocity = Vector2.zero;
    float currentRotation = this.transform.eulerAngles.z;
    float targetRotation = currentRotation + (turnClockwise ? -90f : 90f);
    Vector3 currentPos = this.transform.position;
    Vector3 targetPos = currentPos + (Vector3) this.GetTweenPos(this.currentDirection);
    for (float elapsed = 0.0f; (double) elapsed < (double) this.spinTime; elapsed += Time.deltaTime)
    {
      float t = elapsed / this.spinTime;
      this.transform.SetRotation2D(Mathf.Lerp(currentRotation, targetRotation, t));
      if (tweenPos)
        this.transform.position = Vector3.Lerp(currentPos, targetPos, t);
      yield return (object) null;
    }
    this.transform.SetRotation2D(targetRotation);
    int num = (int) (this.currentDirection + (turnClockwise ? 1 : -1));
    int length = Enum.GetNames(typeof (Climber.Direction)).Length;
    if (num < 0)
      num = length - 1;
    else if (num >= length)
      num = 0;
    this.currentDirection = (Climber.Direction) num;
    this.body.velocity = this.GetVelocity(this.currentDirection);
    this.previousPos = (Vector2) this.transform.position;
    this.previousTurnPos = this.previousPos;
    this.turnRoutine = (Coroutine) null;
  }

  private Vector2 GetVelocity(Climber.Direction direction)
  {
    Vector2 velocity = Vector2.zero;
    switch (direction)
    {
      case Climber.Direction.Right:
        velocity = new Vector2(this.speed, 0.0f);
        break;
      case Climber.Direction.Down:
        velocity = new Vector2(0.0f, -this.speed);
        break;
      case Climber.Direction.Left:
        velocity = new Vector2(-this.speed, 0.0f);
        break;
      case Climber.Direction.Up:
        velocity = new Vector2(0.0f, this.speed);
        break;
    }
    return velocity;
  }

  private bool CheckGround()
  {
    return (UnityEngine.Object) this.FireRayLocal(Vector2.down, 1f).collider != (UnityEngine.Object) null;
  }

  private bool CheckWall()
  {
    return (UnityEngine.Object) this.FireRayLocal(this.clockwise ? Vector2.right : Vector2.left, this.col.size.x / 2f + this.wallRayPadding).collider != (UnityEngine.Object) null;
  }

  public void Stun()
  {
    if (this.turnRoutine != null)
      return;
    this.StopAllCoroutines();
    this.StartCoroutine((IEnumerator) this.DoStun());
  }

  private IEnumerator DoStun()
  {
    this.body.velocity = Vector2.zero;
    yield return (object) this.StartCoroutine((IEnumerator) this.anim.PlayAnimWait("Stun"));
    this.StartCoroutine((IEnumerator) this.Walk());
  }

  private RaycastHit2D FireRayLocal(Vector2 direction, float length)
  {
    Vector2 vector2_1 = (Vector2) this.transform.TransformPoint((Vector3) this.col.offset);
    Vector2 vector2_2 = (Vector2) this.transform.TransformDirection((Vector3) direction);
    RaycastHit2D raycastHit2D = Physics2D.Raycast(vector2_1, vector2_2, length, 256 /*0x0100*/);
    Debug.DrawRay((Vector3) vector2_1, (Vector3) vector2_2);
    return raycastHit2D;
  }

  private Vector2 GetTweenPos(Climber.Direction direction)
  {
    Vector2 tweenPos = Vector2.zero;
    switch (direction)
    {
      case Climber.Direction.Right:
        tweenPos = this.clockwise ? new Vector2(this.col.size.x / 2f, this.col.size.y / 2f) : new Vector2(this.col.size.x / 2f, (float) -((double) this.col.size.y / 2.0));
        tweenPos.x += this.wallRayPadding;
        break;
      case Climber.Direction.Down:
        tweenPos = this.clockwise ? new Vector2(this.col.size.x / 2f, (float) -((double) this.col.size.y / 2.0)) : new Vector2((float) -((double) this.col.size.x / 2.0), (float) -((double) this.col.size.y / 2.0));
        tweenPos.y -= this.wallRayPadding;
        break;
      case Climber.Direction.Left:
        tweenPos = this.clockwise ? new Vector2((float) -((double) this.col.size.x / 2.0), (float) -((double) this.col.size.y / 2.0)) : new Vector2((float) -((double) this.col.size.x / 2.0), this.col.size.y / 2f);
        tweenPos.x -= this.wallRayPadding;
        break;
      case Climber.Direction.Up:
        tweenPos = this.clockwise ? new Vector2((float) -((double) this.col.size.x / 2.0), this.col.size.y / 2f) : new Vector2(this.col.size.x / 2f, this.col.size.y / 2f);
        tweenPos.y += this.wallRayPadding;
        break;
    }
    return tweenPos;
  }

  private void StickToGround()
  {
    RaycastHit2D raycastHit2D = this.FireRayLocal(Vector2.down, 2f);
    if (!((UnityEngine.Object) raycastHit2D.collider != (UnityEngine.Object) null))
      return;
    this.transform.position = (Vector3) raycastHit2D.point;
  }

  private enum Direction
  {
    Right,
    Down,
    Left,
    Up,
  }
}
