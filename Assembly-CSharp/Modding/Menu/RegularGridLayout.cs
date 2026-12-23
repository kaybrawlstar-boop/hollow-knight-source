// Decompiled with JetBrains decompiler
// Type: Modding.Menu.RegularGridLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu;

/// <summary>A layout to place items in a grid pattern.</summary>
public class RegularGridLayout : IContentLayout
{
  /// <summary>The "size" of a cell in the grid.</summary>
  public RelVector2 ItemAdvance { get; set; }

  /// <summary>The starting position of the first cell.</summary>
  public AnchoredPosition Start { get; set; }

  /// <summary>The maximum number of columns to allow.</summary>
  public int Columns { get; set; }

  /// <summary>The "index" of the next item to be placed.</summary>
  public int Index { get; set; }

  /// <summary>The position in grid cells of the next item.</summary>
  public Vector2Int IndexPos
  {
    get => new Vector2Int(this.Index % this.Columns, this.Index / this.Columns);
  }

  /// <summary>Creates a new regular grid layout.</summary>
  /// <param name="start">The starting position of the first item in the grid.</param>
  /// <param name="itemAdvance">The "size" of a cell in the grid.</param>
  /// <param name="columns">The maximum number of columns to allow.</param>
  public RegularGridLayout(AnchoredPosition start, RelVector2 itemAdvance, int columns)
  {
    this.Start = start;
    this.ItemAdvance = itemAdvance;
    this.Columns = columns;
  }

  /// <summary>Creates a single column, top down vertical layout.</summary>
  /// <param name="itemHeight">The height of each item.</param>
  /// <param name="start">The starting position.</param>
  /// <returns></returns>
  public static RegularGridLayout CreateVerticalLayout(float itemHeight, Vector2 start = default (Vector2))
  {
    return new RegularGridLayout(new AnchoredPosition()
    {
      ChildAnchor = new Vector2(0.5f, 1f),
      ParentAnchor = new Vector2(0.5f, 1f),
      Offset = start
    }, new RelVector2(new Vector2(0.0f, -itemHeight)), 1);
  }

  /// <summary>
  /// Modifies a <c>RectTransform</c> to place it in the next spot in the grid.
  /// </summary>
  /// <param name="rt">The <c>RectTransform</c> to modify.</param>
  public void ModifyNext(RectTransform rt)
  {
    (this.Start + this.ItemAdvance * (Vector2) this.IndexPos).Reposition(rt);
    ++this.Index;
  }

  /// <summary>
  /// Changes the column width of the layout, continuing where the layout left off.<br />
  /// This method should generally only be called at the end of a row,
  /// because otherwise it may cause an overlap of the currently placed menu items
  /// and the new menu items in the same row.<br />
  /// Internally this method resets the actual index count so a copy of index should be saved before calling
  /// this method if needed.
  /// </summary>
  /// <param name="columns">The new number of columns.</param>
  /// <param name="originalAnchor">The normalized anchor on the original "width" to place the new grid.</param>
  /// <param name="newSize">The new size of the grid element, or null to not change.</param>
  /// <param name="newAnchor">The normalized anchor on the new "width" to place the anchor.</param>
  public void ChangeColumns(
    int columns,
    float originalAnchor = 0.5f,
    RelVector2? newSize = null,
    float newAnchor = 0.5f)
  {
    RelVector2 relVector2 = newSize ?? this.ItemAdvance;
    RelVector2 itemAdvance = this.ItemAdvance;
    RelLength y = itemAdvance.y * (float) this.IndexPos.y;
    itemAdvance = this.ItemAdvance;
    RelLength relLength = itemAdvance.x * (float) this.Columns * originalAnchor - relVector2.x * (float) columns * newAnchor;
    RelLength x = this.Start.ChildAnchor.x * relVector2.x + relLength;
    this.Index = 0;
    this.Columns = columns;
    this.Start += new RelVector2(x, y);
    this.ItemAdvance = relVector2;
  }
}
