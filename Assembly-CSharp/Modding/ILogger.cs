// Decompiled with JetBrains decompiler
// Type: Modding.ILogger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;

#nullable disable
namespace Modding;

/// <summary>Logging Utility</summary>
[PublicAPI]
public interface ILogger
{
  /// <summary>
  ///     Log at the info level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void Log(string message);

  /// <summary>
  ///     Log at the info level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void Log(object message);

  /// <summary>
  ///     Log at the debug level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void LogDebug(string message);

  /// <summary>
  ///     Log at the debug level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void LogDebug(object message);

  /// <summary>
  ///     Log at the error level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void LogError(string message);

  /// <summary>
  ///     Log at the error level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void LogError(object message);

  /// <summary>
  ///     Log at the fine level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void LogFine(string message);

  /// <summary>
  ///     Log at the fine level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void LogFine(object message);

  /// <summary>
  ///     Log at the warn level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void LogWarn(string message);

  /// <summary>
  ///     Log at the warn level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  void LogWarn(object message);
}
