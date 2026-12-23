// Decompiled with JetBrains decompiler
// Type: Modding.Menu.AnchoredPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu;

/// <summary>
/// A struct to define anchored positioning relative to a parent.
/// </summary>
/// <summary>
/// Creates a new <c>RectPosition</c>.
/// </summary>
/// <param name="parentAnchor">The normalized point on the parent to anchor the child on.</param>
/// <param name="childAnchor">The normalized point on the child to anchor to the parent.</param>
/// <param name="offset">The offset from the parent anchor to the child anchor.</param>
public struct AnchoredPosition(Vector2 parentAnchor, Vector2 childAnchor, Vector2 offset = default (Vector2))
{
  /// <summary>
  /// The normalized anchoring point on the parent rectangle that will get anchored to the child.
  /// </summary>
  /// <remarks>
  /// The lower left corner is (0, 0) and the upper right corner is (1, 1).
  /// </remarks>
  public Vector2 ParentAnchor = parentAnchor;
  /// <summary>
  /// The normalized anchoring point on this rectangle that will get anchored to the parent.
  /// </summary>
  /// <remarks>
  /// The lower left corner is (0, 0) and the upper right corner is (1, 1).
  /// </remarks>
  public Vector2 ChildAnchor = childAnchor;
  /// <summary>
  /// The offset in pixels of the <c>childAnchor</c> from the <c>parentAnchor</c>.
  /// </summary>
  public Vector2 Offset = offset;

  /// <summary>
  /// Translate a <c>RectTransform</c> based on the fields in this struct.
  /// </summary>
  /// <param name="rt">The <c>RectTransform</c> to modify.</param>
  public void Reposition(RectTransform rt)
  {
    this.GetRepositioned((RectTransformData) rt).Apply(rt);
  }

  /// <summary>
  /// Get a translated <c>RectTransformData</c> based on the fields in this struct.
  /// </summary>
  /// <param name="rt">The <c>RectTransformData</c> to translate.</param>
  /// <returns></returns>
  public RectTransformData GetRepositioned(RectTransformData rt)
  {
    Vector2 vector2 = this.ParentAnchor - AnchoredPosition.ParentPointFromChild(rt, this.ChildAnchor);
    rt.pivot = this.ChildAnchor;
    rt.anchorMin += vector2;
    rt.anchorMax += vector2;
    rt.anchoredPosition = this.Offset;
    return rt;
  }

  /// <summary>
  /// Creates a <c>RectPosition</c> from an anchor on a sibling rectangle.
  /// </summary>
  /// <param name="selfAnchor">The normalized point on a rect to anchor to the sibling.</param>
  /// <param name="sibling">The sibling rectangle to anchor to.</param>
  /// <param name="siblingAnchor">The normalized point on the sibling to anchor to.</param>
  /// <param name="offset">The offset in pixels of the <c>selfAnchor</c> to the sibling anchor point.</param>
  /// <returns></returns>
  public static AnchoredPosition FromSiblingAnchor(
    Vector2 selfAnchor,
    RectTransformData sibling,
    Vector2 siblingAnchor,
    Vector2 offset)
  {
    return new AnchoredPosition(AnchoredPosition.ParentPointFromChild(sibling, siblingAnchor), selfAnchor, sibling.anchoredPosition + offset);
  }

  /// <summary>
  /// Gets a normalized point on the parent from a normalized point on the child.
  /// </summary>
  /// <param name="child">The child rectangle.</param>
  /// <param name="childPoint">A normalized point on the child.</param>
  /// <returns></returns>
  public static Vector2 ParentPointFromChild(RectTransformData child, Vector2 childPoint)
  {
    return child.anchorMin + (child.anchorMax - child.anchorMin) * childPoint;
  }

  /// <summary>Translates an anchored position by a relative vector.</summary>
  public static AnchoredPosition operator +(AnchoredPosition lhs, RelVector2 rhs)
  {
    return new AnchoredPosition(lhs.ParentAnchor + rhs.Relative, lhs.ChildAnchor, lhs.Offset + rhs.Delta);
  }

  /// <summary>Translates an anchored position by a relative vector.</summary>
  public static AnchoredPosition operator +(RelVector2 lhs, AnchoredPosition rhs) => rhs + lhs;
}
