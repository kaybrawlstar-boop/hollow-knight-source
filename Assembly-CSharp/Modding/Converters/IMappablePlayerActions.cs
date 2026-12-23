// Decompiled with JetBrains decompiler
// Type: Modding.Converters.IMappablePlayerActions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Converters;

/// <summary>
/// An interface to signify mappable player actions to be used in conjunction with <c>PlayerActionSetConverter</c>.
/// </summary>
public interface IMappablePlayerActions
{
  /// <summary>
  /// Checks if the passed in string should be read/written from the JSON stream
  /// </summary>
  /// <param name="name">The name of the player action</param>
  /// <returns></returns>
  bool IsMappable(string name);
}
