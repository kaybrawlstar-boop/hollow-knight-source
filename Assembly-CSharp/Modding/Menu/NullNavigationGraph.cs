// Decompiled with JetBrains decompiler
// Type: Modding.Menu.NullNavigationGraph
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Runtime.InteropServices;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>A navigation graph that does nothing.</summary>
[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct NullNavigationGraph : INavigationGraph
{
  /// <summary>Do nothing with the passed in selectable.</summary>
  /// <param name="selectable"></param>
  public void AddNavigationNode(Selectable selectable)
  {
  }

  /// <inheritdoc />
  public Selectable BuildNavigation() => (Selectable) null;
}
