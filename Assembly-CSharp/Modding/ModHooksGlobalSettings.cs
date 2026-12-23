// Decompiled with JetBrains decompiler
// Type: Modding.ModHooksGlobalSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Collections.Generic;

#nullable disable
namespace Modding;

/// <summary>Class to hold GlobalSettings for the Modding API</summary>
[PublicAPI]
public class ModHooksGlobalSettings
{
  [JsonProperty]
  internal Dictionary<string, bool> ModEnabledSettings = new Dictionary<string, bool>();
  /// <summary>Logging Level to use.</summary>
  public LogLevel LoggingLevel = LogLevel.Info;
  /// <summary>
  ///     Determines if the logs should have a short log level instead of the full name.
  /// </summary>
  public bool ShortLoggingLevel;
  /// <summary>
  ///     Determines if the logs should have a timestamp attached to each line of logging.
  /// </summary>
  public bool IncludeTimestamps;
  /// <summary>All settings related to the the in game console</summary>
  public InGameConsoleSettings ConsoleSettings = new InGameConsoleSettings();
  /// <summary>
  ///     Determines if Debug Console (Which displays Messages from Logger) should be shown.
  /// </summary>
  public bool ShowDebugLogInGame;
  /// <summary>
  ///     Determines for the preloading how many different scenes should be loaded at once.
  /// </summary>
  public int PreloadBatchSize = 5;
  /// <summary>
  ///     Determines the strategy used for preloading game objects.
  /// </summary>
  [JsonConverter(typeof (StringEnumConverter))]
  public PreloadMode PreloadMode = PreloadMode.RepackAssets;
  /// <summary>Maximum number of days to preserve modlogs for.</summary>
  public int ModlogMaxAge = 7;
}
