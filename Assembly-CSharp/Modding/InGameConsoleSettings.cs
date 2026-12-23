// Decompiled with JetBrains decompiler
// Type: Modding.InGameConsoleSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

#nullable disable
namespace Modding;

/// <summary>Settins related to the in-game console</summary>
public class InGameConsoleSettings
{
  /// <summary>Wheter to use colors in the log console.</summary>
  public bool UseLogColors;
  /// <summary>
  ///     The color to use for Fine logging when UseLogColors is enabled
  /// </summary>
  public string FineColor = "grey";
  /// <summary>
  ///     The color to use for Info logging when UseLogColors is enabled
  /// </summary>
  public string InfoColor = "white";
  /// <summary>
  ///     The color to use for Debug logging when UseLogColors is enabled
  /// </summary>
  public string DebugColor = "white";
  /// <summary>
  ///     The color to use for Warning logging when UseLogColors is enabled
  /// </summary>
  public string WarningColor = "yellow";
  /// <summary>
  ///     The color to use for Error logging when UseLogColors is enabled
  /// </summary>
  public string ErrorColor = "red";
  /// <summary>The color to use when UseLogColors is disabled</summary>
  public string DefaultColor = "white";
  /// <summary>Determines the key used for toggling console</summary>
  [JsonConverter(typeof (StringEnumConverter))]
  public KeyCode ToggleHotkey = KeyCode.F10;
  /// <summary>
  ///     Determines the maximum messages to be diaplayed in console
  /// </summary>
  public int MaxMessageCount = 24;
  /// <summary>Determines the system font to use for console</summary>
  public string Font = "";
  /// <summary>Determines the font size to use for console</summary>
  public int FontSize = 12;
}
