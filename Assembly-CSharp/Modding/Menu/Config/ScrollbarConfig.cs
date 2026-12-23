// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.ScrollbarConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu.Config;

/// <summary>Configuration options for creating a scrollbar.</summary>
public struct ScrollbarConfig
{
  /// <summary>The menu navigation to apply to the scrollbar.</summary>
  public Navigation Navigation;
  /// <summary>The anchored poisition to place the scrollbar.</summary>
  public AnchoredPosition Position;
  /// <summary>
  /// The action to run when pressing the menu cancel key while selecting this item.
  /// </summary>
  public Action<MenuPreventDeselect> CancelAction;

  /// <summary>
  /// A function to get padding for the selection scrolling. The returned tuple is `(bottom, top)`.
  /// </summary>
  public Func<RectTransform, (float, float)> SelectionPadding { get; set; }
}
