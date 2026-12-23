// Decompiled with JetBrains decompiler
// Type: Modding.IMenuMod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;

#nullable disable
namespace Modding;

/// <summary>
/// Interface which signifies that this mod will register a menu in the mod list.
/// </summary>
public interface IMenuMod : IMod, ILogger
{
  /// <summary>
  /// Will the toggle button (for an ITogglableMod) be inside the returned menu screen.
  /// If this is set, an `ITogglableMod` will not create the toggle entry in the main menu.
  /// </summary>
  bool ToggleButtonInsideMenu { get; }

  /// <summary>Gets the data for the custom menu.</summary>
  /// <remarks>
  /// The implementor of this method will need to add the `toggleButtonEntry`
  /// if they want it to appear in their menu. The mod loader will not add it automatically.
  /// </remarks>
  /// <param name="toggleButtonEntry">
  /// An entry representing the mod toggle button.
  /// This will be null if `ToggleButtonInsideMenu` is false or the mod is not an `ITogglableMod`.
  /// </param>
  /// <returns></returns>
  List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry);

  /// <summary>A struct representing a menu option.</summary>
  /// <summary>Creates a new menu entry.</summary>
  struct MenuEntry(
    string name,
    string[] values,
    string description,
    Action<int> saver,
    Func<int> loader)
  {
    /// <summary>The name of the setting.</summary>
    public string Name = name;
    /// <summary>The description of the setting. May be null.</summary>
    public string Description = description;
    /// <summary>The values to display for the setting.</summary>
    public string[] Values = values;
    /// <summary>A function to take the current value index and save it.</summary>
    public Action<int> Saver = saver;
    /// <summary>
    /// A function to get the saved data and convert it into a value index.
    /// </summary>
    public Func<int> Loader = loader;
  }
}
