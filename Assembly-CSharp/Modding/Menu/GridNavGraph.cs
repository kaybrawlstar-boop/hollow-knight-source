// Decompiled with JetBrains decompiler
// Type: Modding.Menu.GridNavGraph
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>A navigation graph that connects selectables in a grid.</summary>
public class GridNavGraph : INavigationGraph
{
  private List<List<Selectable>> grid;

  /// <summary>The number of columns in the current row.</summary>
  public int Columns { get; private set; }

  /// <summary>Creates a new grid navigation graph.</summary>
  /// <param name="columns">The number of columns in the grid.</param>
  public GridNavGraph(int columns)
  {
    this.Columns = columns;
    this.grid = new List<List<Selectable>>()
    {
      new List<Selectable>()
    };
  }

  /// <summary>
  /// Starts a new row and changes the number of columns in the subsequent grid rows.
  /// </summary>
  /// <param name="columns">The new number of columns.</param>
  public void ChangeColumns(int columns)
  {
    this.Columns = columns;
    this.grid.Add(new List<Selectable>());
  }

  /// <inheritdoc />
  public void AddNavigationNode(Selectable selectable)
  {
    List<Selectable> selectableList = this.grid[this.grid.Count - 1];
    if (selectableList == null || selectableList.Count >= this.Columns)
    {
      selectableList = new List<Selectable>();
      this.grid.Add(selectableList);
    }
    selectableList.Add(selectable);
  }

  /// <inheritdoc />
  public Selectable BuildNavigation()
  {
    for (int index1 = 0; index1 < this.grid.Count; ++index1)
    {
      List<Selectable> wrapped1 = GridNavGraph.GetWrapped<List<Selectable>>(this.grid, index1 - 1);
      List<Selectable> list = this.grid[index1];
      List<Selectable> wrapped2 = GridNavGraph.GetWrapped<List<Selectable>>(this.grid, index1 + 1);
      Selectable selectable1 = wrapped1.Count != list.Count ? wrapped1[0] : (Selectable) null;
      Selectable selectable2 = wrapped2.Count != list.Count ? wrapped2[0] : (Selectable) null;
      for (int index2 = 0; index2 < list.Count; ++index2)
        list[index2].navigation = new Navigation()
        {
          mode = Navigation.Mode.Explicit,
          selectOnUp = selectable1 ?? wrapped1[index2],
          selectOnDown = selectable2 ?? wrapped2[index2],
          selectOnLeft = GridNavGraph.GetWrapped<Selectable>(list, index2 - 1),
          selectOnRight = GridNavGraph.GetWrapped<Selectable>(list, index2 + 1)
        };
    }
    return this.grid[0]?[0];
  }

  private static T GetWrapped<T>(List<T> list, int index)
  {
    if (index == -1)
      return list[list.Count - 1];
    return index == list.Count ? list[0] : list[index];
  }
}
