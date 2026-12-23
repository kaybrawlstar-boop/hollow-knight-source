// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.TranslateContinuous
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Translates a Game Object per FixedUpdate, and also raycasts to detect if terrain is passed through. Move on EITHER x or y only! Ie cardinal directions ")]
public class TranslateContinuous : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The game object to translate.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Translation along x axis.")]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("Translation along y axis.")]
  public FsmFloat y;
  public FsmInt[] layerMask;
  private GameObject go;
  private int moveDirection;
  private BoxCollider2D collider;
  private Vector2 point1Offset;
  private Vector2 point2Offset;
  private Vector2 point3Offset;
  private Vector2 rayOrigin1;
  private Vector2 rayOrigin2;
  private Vector2 rayOrigin3;
  private Vector2 rayCastDirection;
  private Vector2 debugDirection;
  private float moveDistance;
  private Vector2 translate;
  private bool hitWall;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
  }

  public override void Awake() => this.Fsm.HandleFixedUpdate = true;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) this.go == (Object) null)
    {
      Debug.Log((object) "Tried to translate, but GameObject is null???? Wow.");
      this.Finish();
    }
    this.collider = this.go.GetComponent<BoxCollider2D>();
    if ((double) this.x.Value < 0.0)
    {
      this.moveDirection = 2;
      this.rayCastDirection = new Vector2(1f, 0.0f);
      this.moveDistance = this.x.Value - this.collider.bounds.size.x;
      this.debugDirection = new Vector2(this.x.Value, 0.0f);
    }
    else if ((double) this.x.Value > 0.0)
    {
      this.moveDirection = 0;
      this.rayCastDirection = new Vector2(1f, 0.0f);
      this.moveDistance = this.x.Value + this.collider.bounds.size.x;
      this.debugDirection = new Vector2(this.x.Value, 0.0f);
    }
    else if ((double) this.y.Value < 0.0)
    {
      this.moveDirection = 3;
      this.rayCastDirection = new Vector2(0.0f, 1f);
      this.moveDistance = this.y.Value - this.collider.bounds.size.y;
      this.debugDirection = new Vector2(0.0f, this.y.Value);
    }
    else if ((double) this.y.Value > 0.0)
    {
      this.moveDirection = 1;
      this.rayCastDirection = new Vector2(0.0f, 1f);
      this.moveDistance = this.y.Value + this.collider.bounds.size.y;
      this.debugDirection = new Vector2(0.0f, this.y.Value);
    }
    if (this.moveDirection == 0 || this.moveDirection == 3)
      this.point1Offset = new Vector2(this.collider.offset.x - this.collider.bounds.size.x / 2f, this.collider.offset.y + this.collider.bounds.size.y / 2f);
    if (this.moveDirection == 1 || this.moveDirection == 2)
      this.point1Offset = new Vector2(this.collider.offset.x + this.collider.bounds.size.x / 2f, this.collider.offset.y - this.collider.bounds.size.y / 2f);
    if (this.moveDirection == 2 || this.moveDirection == 3)
      this.point2Offset = new Vector2(this.collider.offset.x + this.collider.bounds.size.x / 2f, this.collider.offset.y + this.collider.bounds.size.y / 2f);
    if (this.moveDirection == 0 || this.moveDirection == 1)
      this.point2Offset = new Vector2(this.collider.offset.x - this.collider.bounds.size.x / 2f, this.collider.offset.y - this.collider.bounds.size.y / 2f);
    if (this.moveDirection == 0)
      this.point3Offset = new Vector2(this.collider.offset.x - this.collider.bounds.size.x / 2f, this.collider.offset.y);
    else if (this.moveDirection == 1)
      this.point3Offset = new Vector2(this.collider.offset.x, this.collider.offset.y - this.collider.bounds.size.y / 2f);
    else if (this.moveDirection == 2)
      this.point3Offset = new Vector2(this.collider.offset.x + this.collider.bounds.size.x / 2f, this.collider.offset.y);
    else if (this.moveDirection == 3)
      this.point3Offset = new Vector2(this.collider.offset.x, this.collider.offset.y + this.collider.bounds.size.y / 2f);
    this.DoTranslate();
  }

  public override void OnFixedUpdate() => this.DoTranslate();

  private void DoTranslate()
  {
    this.hitWall = false;
    this.translate = new Vector2(this.x.Value, this.y.Value);
    this.rayOrigin1 = new Vector2(this.go.transform.position.x + this.point1Offset.x, this.go.transform.position.y + this.point1Offset.y);
    this.rayOrigin2 = new Vector2(this.go.transform.position.x + this.point2Offset.x, this.go.transform.position.y + this.point2Offset.y);
    this.rayOrigin3 = new Vector2(this.go.transform.position.x + this.point3Offset.x, this.go.transform.position.y + this.point3Offset.y);
    Debug.DrawLine((Vector3) this.rayOrigin2, (Vector3) new Vector2(this.rayOrigin2.x + this.moveDistance, this.rayOrigin2.y), Color.yellow);
    RaycastHit2D raycastHit2D1 = Physics2D.Raycast(this.rayOrigin1, this.rayCastDirection, this.moveDistance, 256 /*0x0100*/);
    RaycastHit2D raycastHit2D2 = Physics2D.Raycast(this.rayOrigin2, this.rayCastDirection, this.moveDistance, 256 /*0x0100*/);
    RaycastHit2D raycastHit2D3 = Physics2D.Raycast(this.rayOrigin3, this.rayCastDirection, this.moveDistance, 256 /*0x0100*/);
    bool flag1 = (Object) raycastHit2D1.collider != (Object) null;
    bool flag2 = (Object) raycastHit2D2.collider != (Object) null;
    bool flag3 = (Object) raycastHit2D3.collider != (Object) null;
    if (flag1 | flag2 | flag3)
    {
      float a = 0.0f;
      if (this.moveDirection == 2)
      {
        if (flag1)
        {
          a = raycastHit2D1.point.x;
          if (flag2)
            a = Mathf.Max(a, raycastHit2D2.point.x);
          if (flag3)
            a = Mathf.Max(a, raycastHit2D3.point.x);
        }
        else if (flag2)
        {
          a = raycastHit2D2.point.x;
          if (flag3)
            a = Mathf.Max(a, raycastHit2D3.point.x);
        }
        else if (flag3)
          a = raycastHit2D3.point.x;
        this.translate.x += a - (this.rayOrigin1.x + this.rayCastDirection.x * this.moveDistance);
        this.hitWall = true;
      }
      if (this.moveDirection == 0)
      {
        if (flag1)
        {
          a = raycastHit2D1.point.x;
          if (flag2)
            a = Mathf.Min(a, raycastHit2D2.point.x);
          if (flag3)
            a = Mathf.Min(a, raycastHit2D3.point.x);
        }
        else if (flag2)
        {
          a = raycastHit2D2.point.x;
          if (flag3)
            a = Mathf.Min(a, raycastHit2D3.point.x);
        }
        else if (flag3)
          a = raycastHit2D3.point.x;
        this.translate.x += a - (this.rayOrigin1.x + this.rayCastDirection.x * this.moveDistance);
        this.hitWall = true;
      }
      if (this.moveDirection == 1)
      {
        if (flag1)
        {
          a = raycastHit2D1.point.y;
          if (flag2)
            a = Mathf.Min(a, raycastHit2D2.point.y);
          if (flag3)
            a = Mathf.Min(a, raycastHit2D3.point.y);
        }
        else if (flag2)
        {
          a = raycastHit2D2.point.y;
          if (flag3)
            a = Mathf.Min(a, raycastHit2D3.point.y);
        }
        else if (flag3)
          a = raycastHit2D3.point.y;
        this.translate.y += a - (this.rayOrigin1.y + this.rayCastDirection.y * this.moveDistance);
        this.hitWall = true;
      }
      if (this.moveDirection == 3)
      {
        if (flag1)
        {
          a = raycastHit2D1.point.y;
          if (flag2)
            a = Mathf.Max(a, raycastHit2D2.point.y);
          if (flag3)
            a = Mathf.Max(a, raycastHit2D3.point.y);
        }
        else if (flag2)
        {
          a = raycastHit2D2.point.y;
          if (flag3)
            a = Mathf.Max(a, raycastHit2D3.point.y);
        }
        else if (flag3)
          a = raycastHit2D3.point.y;
        this.translate.y += a - (this.rayOrigin1.y + this.rayCastDirection.y * this.moveDistance);
        this.hitWall = true;
      }
    }
    else
      this.hitWall = false;
    if (this.hitWall)
      this.Finish();
    else
      this.go.transform.Translate((Vector3) this.translate, Space.World);
  }
}
