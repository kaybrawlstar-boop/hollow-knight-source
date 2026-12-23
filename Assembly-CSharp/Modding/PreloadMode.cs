// Decompiled with JetBrains decompiler
// Type: Modding.PreloadMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;

#nullable disable
namespace Modding;

/// <summary>Strategy preloading game objects</summary>
[PublicAPI]
public enum PreloadMode
{
  /// <summary>Load the entire scene unmodified into memory</summary>
  FullScene,
  /// <summary>
  ///     Preprocess the scenes into an assetbundle, containing filtered versions of the originals
  /// </summary>
  RepackScene,
  /// <summary>
  ///     Preprocess the scenes into an assetbundle that contains individual game object assets
  /// </summary>
  RepackAssets,
}
