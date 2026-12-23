// Decompiled with JetBrains decompiler
// Type: Modding.ModToggleDelegates
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace Modding;

/// <summary>Delegates to load an unload a mod through the menu.</summary>
public struct ModToggleDelegates
{
  /// <summary>
  /// Sets the mod to an enabled or disabled state. This will not be updated until menu is hidden
  /// </summary>
  public Action<bool> SetModEnabled;
  /// <summary>
  /// Gets if the mod is enabled or disabled. This will not be updated until menu is hidden
  /// </summary>
  public Func<bool> GetModEnabled;
  /// <summary>Left in for backwards compatibility.</summary>
  [Obsolete("No longer needed to explicitly call this. Using 'SetModEnabled' is enough to toggle the state of the mod")]
  public Action ApplyChange;
}
