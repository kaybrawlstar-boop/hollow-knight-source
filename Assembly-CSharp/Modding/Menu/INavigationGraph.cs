// Decompiled with JetBrains decompiler
// Type: Modding.Menu.INavigationGraph
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>
/// An interface that assembles <c>Selectable</c>s into a coherent navigation graph.
/// </summary>
public interface INavigationGraph
{
  /// <summary>
  /// Registers a <c>Selectable</c> into the current navigation graph.
  /// </summary>
  /// <param name="selectable">The selectable to add.</param>
  void AddNavigationNode(Selectable selectable);

  /// <summary>
  /// Builds the currently registered navigation nodes into a complete graph
  /// and returns the selectable to start selected, or null if there are none.<br />
  /// If the navigation graph implementation sets it in place this method may not do anything.
  /// </summary>
  Selectable BuildNavigation();
}
