// Decompiled with JetBrains decompiler
// Type: Modding.ITogglableMod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding;

/// <inheritdoc />
/// <summary>
///     Interface which signifies that this mod can be loaded _and_ unloaded while in game. When re-initialized the mod
///     will be passed null rather than preloading again.
/// </summary>
public interface ITogglableMod : IMod, ILogger
{
  /// <summary>
  ///     Called when the Mod is disabled or unloaded.  Ensure you unhook any events that you hooked up in the Initialize
  ///     method.
  /// </summary>
  void Unload();
}
