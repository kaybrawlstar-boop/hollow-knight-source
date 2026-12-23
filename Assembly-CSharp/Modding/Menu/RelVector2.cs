// Decompiled with JetBrains decompiler
// Type: Modding.Menu.RelVector2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu;

/// <summary>A struct to define size relative to a parent.</summary>
public struct RelVector2
{
  /// <summary>
  /// The size in pixels to increase the parent-relative size of the rect.
  /// </summary>
  public Vector2 Delta;
  /// <summary>The normalized parent-relative size of the rect.</summary>
  public Vector2 Relative;

  /// <summary>The x component of this vector.</summary>
  public RelLength x
  {
    get => new RelLength(this.Delta.x, this.Relative.x);
    set
    {
      this.Delta.x = value.Delta;
      this.Relative.x = value.Relative;
    }
  }

  /// <summary>The y component of this vector.</summary>
  public RelLength y
  {
    get => new RelLength(this.Delta.y, this.Relative.y);
    set
    {
      this.Delta.y = value.Delta;
      this.Relative.y = value.Relative;
    }
  }

  /// <summary>
  /// Creates a <c>RectSize</c> from two parent-relative lengths.
  /// </summary>
  /// <param name="x">The length on the <c>x</c> axis.</param>
  /// <param name="y">The length on the <c>y</c> axis.</param>
  /// <returns></returns>
  public RelVector2(RelLength x, RelLength y)
  {
    this.Delta = new Vector2(x.Delta, y.Delta);
    this.Relative = new Vector2(x.Relative, y.Relative);
  }

  /// <summary>
  /// Creates a <c>RectSize</c> from a size delta and a normalized parent-relative size.
  /// </summary>
  /// <param name="sizeDelta">The size delta in pixels.</param>
  /// <param name="parentRelSize">The normalized parent-relative size.</param>
  public RelVector2(Vector2 sizeDelta, Vector2 parentRelSize)
  {
    this.Delta = sizeDelta;
    this.Relative = parentRelSize;
  }

  /// <summary>
  /// Creates a <c>RectSize</c> from an absolute size in pixels.
  /// </summary>
  /// <param name="size">The size in pixels.</param>
  public RelVector2(Vector2 size)
    : this(size, new Vector2())
  {
  }

  /// <summary>
  /// Gets a <c>RectTransformData</c> with the correct sizing information.
  /// </summary>
  /// <returns></returns>
  public RectTransformData GetBaseTransformData()
  {
    return new RectTransformData()
    {
      sizeDelta = this.Delta,
      anchorMin = new Vector2(),
      anchorMax = this.Relative
    };
  }

  /// <summary>
  /// Negates each element in a <c>RelVector2</c>.
  /// </summary>
  public static RelVector2 operator -(RelVector2 self)
  {
    return new RelVector2(-self.Delta, -self.Relative);
  }

  /// <summary>
  /// Adds two <c>RelVector2</c>s together.
  /// </summary>
  public static RelVector2 operator +(RelVector2 lhs, RelVector2 rhs)
  {
    return new RelVector2(lhs.Delta + rhs.Delta, lhs.Relative + rhs.Relative);
  }

  /// <summary>
  /// Subtracts one <c>RelVector2</c> from another.
  /// </summary>
  public static RelVector2 operator -(RelVector2 lhs, RelVector2 rhs)
  {
    return new RelVector2(lhs.Delta - rhs.Delta, lhs.Relative - rhs.Relative);
  }

  /// <summary>
  /// Scales both dimensions of a <c>RelVector2</c> up by a constant factor.
  /// </summary>
  public static RelVector2 operator *(RelVector2 lhs, float rhs)
  {
    return new RelVector2(lhs.Delta * rhs, lhs.Relative * rhs);
  }

  /// <summary>
  /// Scales both dimensions of a <c>RelVector2</c> up by a constant factor.
  /// </summary>
  public static RelVector2 operator *(float lhs, RelVector2 rhs) => rhs * lhs;

  /// <summary>
  /// Scales both dimensions of a <c>RelVector2</c> up by the respective factor in a <c>Vector2</c>.
  /// </summary>
  public static RelVector2 operator *(RelVector2 lhs, Vector2 rhs)
  {
    return new RelVector2(lhs.Delta * rhs, lhs.Relative * rhs);
  }

  /// <summary>
  /// Scales both dimensions of a <c>RelVector2</c> down by a constant factor.
  /// </summary>
  public static RelVector2 operator /(RelVector2 lhs, float rhs)
  {
    return new RelVector2(lhs.Delta / rhs, lhs.Relative / rhs);
  }
}
