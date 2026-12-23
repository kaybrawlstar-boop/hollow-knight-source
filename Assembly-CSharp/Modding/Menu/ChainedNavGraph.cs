// Decompiled with JetBrains decompiler
// Type: Modding.Menu.ChainedNavGraph
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>
/// A navigation graph that chains selectables like a circular linked list.
/// </summary>
public class ChainedNavGraph : INavigationGraph
{
  private Selectable first;
  private Selectable last;
  private ChainedNavGraph.ChainDir dir;

  /// <summary>Creates a new chained navigation graph.</summary>
  /// <param name="dir">The direction to place successive selectables.</param>
  public ChainedNavGraph(ChainedNavGraph.ChainDir dir = ChainedNavGraph.ChainDir.Down)
  {
    this.dir = dir;
  }

  /// <inheritdoc />
  public void AddNavigationNode(Selectable selectable)
  {
    if ((Object) this.first == (Object) null)
    {
      this.first = selectable;
      this.last = selectable;
      this.first.navigation = new Navigation()
      {
        mode = Navigation.Mode.Explicit
      };
    }
    else
    {
      switch (this.dir)
      {
        case ChainedNavGraph.ChainDir.Down:
          selectable.navigation = new Navigation()
          {
            selectOnDown = this.first,
            selectOnUp = this.last,
            mode = Navigation.Mode.Explicit
          };
          this.first.navigation = this.first.navigation with
          {
            selectOnUp = selectable
          };
          this.last.navigation = this.last.navigation with
          {
            selectOnDown = selectable
          };
          this.last = selectable;
          break;
        case ChainedNavGraph.ChainDir.Up:
          selectable.navigation = new Navigation()
          {
            selectOnUp = this.first,
            selectOnDown = this.last,
            mode = Navigation.Mode.Explicit
          };
          this.first.navigation = this.first.navigation with
          {
            selectOnDown = selectable
          };
          this.last.navigation = this.last.navigation with
          {
            selectOnUp = selectable
          };
          this.last = selectable;
          break;
        case ChainedNavGraph.ChainDir.Right:
          selectable.navigation = new Navigation()
          {
            selectOnRight = this.first,
            selectOnLeft = this.last,
            mode = Navigation.Mode.Explicit
          };
          this.first.navigation = this.first.navigation with
          {
            selectOnLeft = selectable
          };
          this.last.navigation = this.last.navigation with
          {
            selectOnRight = selectable
          };
          this.last = selectable;
          break;
        case ChainedNavGraph.ChainDir.Left:
          selectable.navigation = new Navigation()
          {
            selectOnLeft = this.first,
            selectOnRight = this.last,
            mode = Navigation.Mode.Explicit
          };
          this.first.navigation = this.first.navigation with
          {
            selectOnRight = selectable
          };
          this.last.navigation = this.last.navigation with
          {
            selectOnLeft = selectable
          };
          this.last = selectable;
          break;
      }
    }
  }

  /// <inheritdoc />
  public Selectable BuildNavigation() => this.first;

  /// <summary>The direction to chain selectables.</summary>
  public enum ChainDir
  {
    /// <summary>Place successive selectables downwards.</summary>
    Down,
    /// <summary>Place successive selectables upwards.</summary>
    Up,
    /// <summary>Place successive selectables rightwards.</summary>
    Right,
    /// <summary>Place successive selectables leftwards.</summary>
    Left,
  }
}
