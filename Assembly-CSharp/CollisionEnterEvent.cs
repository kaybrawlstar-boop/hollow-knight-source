// Decompiled with JetBrains decompiler
// Type: CollisionEnterEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class CollisionEnterEvent : MonoBehaviour
{
  public bool checkDirection;
  public bool ignoreTriggers;
  public int otherLayer = 9;
  [HideInInspector]
  public bool doCollisionStay;
  private Collider2D col2d;
  private const float RAYCAST_LENGTH = 0.08f;
  private List<Vector2> topRays;
  private List<Vector2> rightRays;
  private List<Vector2> bottomRays;
  private List<Vector2> leftRays;

  public event CollisionEnterEvent.CollisionEvent OnCollisionEntered;

  public event CollisionEnterEvent.DirectionalCollisionEvent OnCollisionEnteredDirectional;

  private void Awake() => this.col2d = this.GetComponent<Collider2D>();

  private void OnCollisionEnter2D(Collision2D collision) => this.HandleCollision(collision);

  private void OnCollisionStay2D(Collision2D collision)
  {
    if (!this.doCollisionStay)
      return;
    this.HandleCollision(collision);
  }

  private void HandleCollision(Collision2D collision)
  {
    if (this.OnCollisionEntered != null)
      this.OnCollisionEntered(collision, this.gameObject);
    if (!this.checkDirection)
      return;
    this.CheckTouching((LayerMask) this.otherLayer, collision);
  }

  private void CheckTouching(LayerMask layer, Collision2D collision)
  {
    this.topRays = new List<Vector2>();
    List<Vector2> topRays1 = this.topRays;
    Bounds bounds1 = this.col2d.bounds;
    double x1 = (double) bounds1.min.x;
    bounds1 = this.col2d.bounds;
    double y1 = (double) bounds1.max.y;
    Vector2 vector2_1 = new Vector2((float) x1, (float) y1);
    topRays1.Add(vector2_1);
    List<Vector2> topRays2 = this.topRays;
    Bounds bounds2 = this.col2d.bounds;
    double x2 = (double) bounds2.center.x;
    bounds2 = this.col2d.bounds;
    double y2 = (double) bounds2.max.y;
    Vector2 vector2_2 = new Vector2((float) x2, (float) y2);
    topRays2.Add(vector2_2);
    this.topRays.Add((Vector2) this.col2d.bounds.max);
    this.rightRays = new List<Vector2>();
    this.rightRays.Add((Vector2) this.col2d.bounds.max);
    List<Vector2> rightRays1 = this.rightRays;
    Bounds bounds3 = this.col2d.bounds;
    double x3 = (double) bounds3.max.x;
    bounds3 = this.col2d.bounds;
    double y3 = (double) bounds3.center.y;
    Vector2 vector2_3 = new Vector2((float) x3, (float) y3);
    rightRays1.Add(vector2_3);
    List<Vector2> rightRays2 = this.rightRays;
    Bounds bounds4 = this.col2d.bounds;
    double x4 = (double) bounds4.max.x;
    bounds4 = this.col2d.bounds;
    double y4 = (double) bounds4.min.y;
    Vector2 vector2_4 = new Vector2((float) x4, (float) y4);
    rightRays2.Add(vector2_4);
    this.bottomRays = new List<Vector2>();
    List<Vector2> bottomRays1 = this.bottomRays;
    Bounds bounds5 = this.col2d.bounds;
    double x5 = (double) bounds5.max.x;
    bounds5 = this.col2d.bounds;
    double y5 = (double) bounds5.min.y;
    Vector2 vector2_5 = new Vector2((float) x5, (float) y5);
    bottomRays1.Add(vector2_5);
    List<Vector2> bottomRays2 = this.bottomRays;
    Bounds bounds6 = this.col2d.bounds;
    double x6 = (double) bounds6.center.x;
    bounds6 = this.col2d.bounds;
    double y6 = (double) bounds6.min.y;
    Vector2 vector2_6 = new Vector2((float) x6, (float) y6);
    bottomRays2.Add(vector2_6);
    this.bottomRays.Add((Vector2) this.col2d.bounds.min);
    this.leftRays = new List<Vector2>();
    this.leftRays.Add((Vector2) this.col2d.bounds.min);
    List<Vector2> leftRays1 = this.leftRays;
    Bounds bounds7 = this.col2d.bounds;
    double x7 = (double) bounds7.min.x;
    bounds7 = this.col2d.bounds;
    double y7 = (double) bounds7.center.y;
    Vector2 vector2_7 = new Vector2((float) x7, (float) y7);
    leftRays1.Add(vector2_7);
    List<Vector2> leftRays2 = this.leftRays;
    Bounds bounds8 = this.col2d.bounds;
    double x8 = (double) bounds8.min.x;
    bounds8 = this.col2d.bounds;
    double y8 = (double) bounds8.max.y;
    Vector2 vector2_8 = new Vector2((float) x8, (float) y8);
    leftRays2.Add(vector2_8);
    foreach (Vector2 topRay in this.topRays)
    {
      RaycastHit2D raycastHit2D = Physics2D.Raycast((Vector2) (Vector3) topRay, Vector2.up, 0.08f, 1 << (int) layer);
      if ((Object) raycastHit2D.collider != (Object) null && (!this.ignoreTriggers || !raycastHit2D.collider.isTrigger))
      {
        if (this.OnCollisionEnteredDirectional != null)
        {
          this.OnCollisionEnteredDirectional(CollisionEnterEvent.Direction.Top, collision);
          break;
        }
        break;
      }
    }
    foreach (Vector2 rightRay in this.rightRays)
    {
      RaycastHit2D raycastHit2D = Physics2D.Raycast((Vector2) (Vector3) rightRay, Vector2.right, 0.08f, 1 << (int) layer);
      if ((Object) raycastHit2D.collider != (Object) null && (!this.ignoreTriggers || !raycastHit2D.collider.isTrigger))
      {
        if (this.OnCollisionEnteredDirectional != null)
        {
          this.OnCollisionEnteredDirectional(CollisionEnterEvent.Direction.Right, collision);
          break;
        }
        break;
      }
    }
    foreach (Vector2 bottomRay in this.bottomRays)
    {
      RaycastHit2D raycastHit2D = Physics2D.Raycast((Vector2) (Vector3) bottomRay, -Vector2.up, 0.08f, 1 << (int) layer);
      if ((Object) raycastHit2D.collider != (Object) null && (!this.ignoreTriggers || !raycastHit2D.collider.isTrigger))
      {
        if (this.OnCollisionEnteredDirectional != null)
        {
          this.OnCollisionEnteredDirectional(CollisionEnterEvent.Direction.Bottom, collision);
          break;
        }
        break;
      }
    }
    foreach (Vector2 leftRay in this.leftRays)
    {
      RaycastHit2D raycastHit2D = Physics2D.Raycast((Vector2) (Vector3) leftRay, -Vector2.right, 0.08f, 1 << (int) layer);
      if ((Object) raycastHit2D.collider != (Object) null && (!this.ignoreTriggers || !raycastHit2D.collider.isTrigger))
      {
        if (this.OnCollisionEnteredDirectional == null)
          break;
        this.OnCollisionEnteredDirectional(CollisionEnterEvent.Direction.Left, collision);
        break;
      }
    }
  }

  public delegate void CollisionEvent(Collision2D collision, GameObject sender);

  public enum Direction
  {
    Left,
    Right,
    Top,
    Bottom,
  }

  public delegate void DirectionalCollisionEvent(
    CollisionEnterEvent.Direction direction,
    Collision2D collision);
}
