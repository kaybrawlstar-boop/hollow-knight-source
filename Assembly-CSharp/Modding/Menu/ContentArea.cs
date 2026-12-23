// Decompiled with JetBrains decompiler
// Type: Modding.Menu.ContentArea
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu;

/// <summary>
/// A class used for adding menu items to a canvas in a specific layout.
/// </summary>
public class ContentArea
{
  /// <summary>The game object to place the new content in.</summary>
  public GameObject ContentObject { get; protected set; }

  /// <summary>The layout to apply to the content being added.</summary>
  public IContentLayout Layout { get; set; }

  /// <summary>The navigation graph builder to place selectables in.</summary>
  public INavigationGraph NavGraph { get; set; }

  /// <summary>
  /// Creates a new <c>ContentArea</c>.
  /// </summary>
  /// <param name="obj">The object to place the added content in.</param>
  /// <param name="layout">The layout to apply to the content being added.</param>
  /// <param name="navGraph">The navigation graph to place the selectables in.</param>
  public ContentArea(GameObject obj, IContentLayout layout, INavigationGraph navGraph)
  {
    this.ContentObject = obj;
    this.Layout = layout;
    this.NavGraph = navGraph;
  }

  /// <summary>
  /// Creates a new <c>ContentArea</c> with no navigation graph.
  /// </summary>
  /// <param name="obj">The object to place the added content in.</param>
  /// <param name="layout">The layout to apply to the content being added.</param>
  public ContentArea(GameObject obj, IContentLayout layout)
    : this(obj, layout, (INavigationGraph) new NullNavigationGraph())
  {
  }
}
