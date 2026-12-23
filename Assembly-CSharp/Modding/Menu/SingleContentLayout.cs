// Decompiled with JetBrains decompiler
// Type: Modding.Menu.SingleContentLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu;

/// <summary>A layout that places every object in the same position.</summary>
public class SingleContentLayout : IContentLayout
{
  /// <summary>The position to place the object in.</summary>
  public AnchoredPosition Position { get; set; }

  /// <summary>
  /// Creates a layout with the position anchoring the same spot on the child and parent together.
  /// </summary>
  /// <param name="anchor">The point to anchor the child to the parent.</param>
  public SingleContentLayout(Vector2 anchor)
    : this(new AnchoredPosition(anchor, anchor))
  {
  }

  /// <summary>
  /// Creates a layout from a <c>RectPosition</c>.
  /// </summary>
  /// <param name="pos">The position to place the objects in.</param>
  public SingleContentLayout(AnchoredPosition pos) => this.Position = pos;

  /// <summary>
  /// Modifies a <c>RectTransform</c> to place it in the specified location.
  /// </summary>
  /// <param name="rt">The <c>RectTransform</c> to modify.</param>
  public void ModifyNext(RectTransform rt) => this.Position.Reposition(rt);
}
