// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.MenuButtonConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu.Config;

/// <summary>Configuration options for creating a menu button.</summary>
public struct MenuButtonConfig
{
  /// <summary>The text to render on the button.</summary>
  public string Label;
  /// <summary>The action to run when the button is pressed.</summary>
  public Action<MenuButton> SubmitAction;
  /// <summary>
  /// Whether the button when activated proceeds to a new menu.
  /// </summary>
  public bool Proceed;
  /// <summary>
  /// The action to run when pressing the menu cancel key while selecting this item.
  /// </summary>
  public Action<MenuSelectable> CancelAction;
  /// <summary>The styling of the menu button.</summary>
  public MenuButtonStyle? Style;
  /// <summary>
  /// The description of the option that gets displayed underneath.
  /// </summary>
  public DescriptionInfo? Description;
}
