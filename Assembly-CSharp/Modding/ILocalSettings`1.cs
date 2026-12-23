// Decompiled with JetBrains decompiler
// Type: Modding.ILocalSettings`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding;

/// <summary>
/// An interface that signifies that the mod will save data into a save file.
/// </summary>
/// <typeparam name="S">The type representing the settings.</typeparam>
public interface ILocalSettings<S>
{
  /// <summary>Called when the mod just loaded the save data.</summary>
  /// <param name="s">The settings the mod loaded.</param>
  void OnLoadLocal(S s);

  /// <summary>Called when the mod needs to save data.</summary>
  /// <returns>The settings to be stored.</returns>
  S OnSaveLocal();
}
