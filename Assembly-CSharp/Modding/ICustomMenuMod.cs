// Decompiled with JetBrains decompiler
// Type: Modding.ICustomMenuMod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding;

/// <summary>
/// Interface which signifies that this mod will register a custom menu in the mod list.
/// </summary>
public interface ICustomMenuMod : IMod, ILogger
{
  /// <summary>
  /// Will the toggle button (for an ITogglableMod) be inside the returned menu screen.
  /// If this is set, an `ITogglableMod` will not create the toggle entry in the main menu.
  /// </summary>
  bool ToggleButtonInsideMenu { get; }

  /// <summary>Gets the built menu screen.</summary>
  /// <param name="modListMenu">The menu screen that is the mod list menu.</param>
  /// <param name="toggleDelegates">
  /// The delegates used for toggling the mod.
  /// This will be null if `ToggleButtonInsideMenu` is false or the mod is not an `ITogglableMod`.
  /// </param>
  /// <remarks>
  /// The implementor of this method will need to add an option using `toggleDelegates`
  /// if they want it to appear in their menu. The mod loader will not add it automatically.
  /// </remarks>
  /// <returns></returns>
  MenuScreen GetMenuScreen(MenuScreen modListMenu, ModToggleDelegates? toggleDelegates);
}
