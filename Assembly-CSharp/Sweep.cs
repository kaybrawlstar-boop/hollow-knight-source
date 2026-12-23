// Decompiled with JetBrains decompiler
// Type: Sweep
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public struct Sweep
{
  public int CardinalDirection;
  public Vector2 Direction;
  public Vector2 ColliderOffset;
  public Vector2 ColliderExtents;
  public float SkinThickness;
  public int RayCount;
  private const float DefaultSkinThickness = 0.1f;
  public const int DefaultRayCount = 3;

  public Sweep(Collider2D collider, int cardinalDirection, int rayCount, float skinThickness = 0.1f)
  {
    this.CardinalDirection = cardinalDirection;
    this.Direction = new Vector2((float) DirectionUtils.GetX(cardinalDirection), (float) DirectionUtils.GetY(cardinalDirection));
    this.ColliderOffset = collider.offset.MultiplyElements((Vector2) collider.transform.localScale);
    this.ColliderExtents = (Vector2) collider.bounds.extents;
    this.RayCount = rayCount;
    this.SkinThickness = skinThickness;
  }

  public bool Check(Vector2 offset, float distance, int layerMask)
  {
    return this.Check(offset, distance, layerMask, out float _);
  }

  public bool Check(Vector2 offset, float distance, int layerMask, out float clippedDistance)
  {
    if ((double) distance <= 0.0)
    {
      clippedDistance = 0.0f;
      return false;
    }
    Vector2 vector2_1 = this.ColliderOffset + Vector2.Scale(this.ColliderExtents, this.Direction);
    Vector2 vector2_2 = Vector2.Scale(this.ColliderExtents, new Vector2(Mathf.Abs(this.Direction.y), Mathf.Abs(this.Direction.x)));
    float num1 = distance;
    for (int index = 0; index < this.RayCount; ++index)
    {
      float num2 = (float) (2.0 * ((double) index / (double) (this.RayCount - 1)) - 1.0);
      Vector2 vector2_3 = vector2_1 + vector2_2 * num2 + this.Direction * -this.SkinThickness;
      Vector2 vector2_4 = offset + vector2_3;
      RaycastHit2D raycastHit2D = Physics2D.Raycast(vector2_4, this.Direction, num1 + this.SkinThickness, layerMask);
      float num3 = raycastHit2D.distance - this.SkinThickness;
      if ((bool) raycastHit2D && (double) num3 < (double) num1)
      {
        num1 = num3;
        Debug.DrawLine((Vector3) vector2_4, (Vector3) (vector2_4 + this.Direction * raycastHit2D.distance), Color.red);
      }
      else
        Debug.DrawLine((Vector3) vector2_4, (Vector3) (vector2_4 + this.Direction * (distance + this.SkinThickness)), Color.green);
    }
    clippedDistance = num1;
    return (double) distance - (double) num1 > (double) Mathf.Epsilon;
  }
}
