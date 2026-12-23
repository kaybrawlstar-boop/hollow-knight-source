// Decompiled with JetBrains decompiler
// Type: Modding.Menu.RelLength
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Menu;

/// <summary>
/// A struct to define a scalar length relative to a parent.
/// </summary>
/// <summary>
/// Creates a new <c>ParentRelLength</c> from a length delta and a normalized parent-relative length.
/// </summary>
/// <param name="lengthDelta">The pixels to be added to the size from the scaled parent-relative length.</param>
/// <param name="parentRelLength">The normalized parent-relative length.</param>
public struct RelLength(float lengthDelta, float parentRelLength)
{
  /// <summary>
  /// The length in pixels to increase the parent-relative length.
  /// </summary>
  public float Delta = lengthDelta;
  /// <summary>The normalized parent-relative length.</summary>
  public float Relative = parentRelLength;

  /// <summary>
  /// Creates a new absolute <c>ParentRelLength</c> from a length in pixels.
  /// </summary>
  /// <param name="length">The length in pixels.</param>
  public RelLength(float length)
    : this(length, 0.0f)
  {
  }

  /// <summary>
  /// Negates the <c>RelLenght</c>.
  /// </summary>
  public static RelLength operator -(RelLength self) => new RelLength(-self.Delta, -self.Relative);

  /// <summary>
  /// Adds two <c>RelLength</c>s together.
  /// </summary>
  public static RelLength operator +(RelLength lhs, RelLength rhs)
  {
    return new RelLength(lhs.Delta + rhs.Delta, lhs.Relative + rhs.Relative);
  }

  /// <summary>
  /// Subtracts one <c>RelVector2</c> from another.
  /// </summary>
  public static RelLength operator -(RelLength lhs, RelLength rhs)
  {
    return new RelLength(lhs.Delta - rhs.Delta, lhs.Relative - rhs.Relative);
  }

  /// <summary>
  /// Scales both dimensions of a <c>RelVector2</c> up by a constant factor.
  /// </summary>
  public static RelLength operator *(RelLength lhs, float rhs)
  {
    return new RelLength(lhs.Delta * rhs, lhs.Relative * rhs);
  }

  /// <summary>
  /// Scales both dimensions of a <c>RelVector2</c> up by a constant factor.
  /// </summary>
  public static RelLength operator *(float lhs, RelLength rhs) => rhs * lhs;

  /// <summary>
  /// Scales both dimensions of a <c>RelVector2</c> down by a constant factor.
  /// </summary>
  public static RelLength operator /(RelLength lhs, float rhs)
  {
    return new RelLength(lhs.Delta / rhs, lhs.Relative / rhs);
  }
}
