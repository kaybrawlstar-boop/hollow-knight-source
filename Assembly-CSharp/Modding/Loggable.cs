// Decompiled with JetBrains decompiler
// Type: Modding.Loggable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding;

/// <inheritdoc />
/// <summary>
///     Base class that allows other classes to have context specific logging
/// </summary>
public abstract class Loggable : ILogger
{
  internal string ClassName;

  /// <summary>Basic setup for Loggable.</summary>
  protected Loggable() => this.ClassName = this.GetType().Name;

  /// <inheritdoc />
  /// <summary>
  ///     Log at the fine/detailed level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void LogFine(string message) => Logger.LogFine(this.FormatLogMessage(message));

  /// <inheritdoc />
  /// <summary>
  ///     Log at the fine/detailed level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void LogFine(object message) => Logger.LogFine(this.FormatLogMessage(message));

  /// <inheritdoc />
  /// <summary>
  ///     Log at the debug level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void LogDebug(string message) => Logger.LogDebug(this.FormatLogMessage(message));

  /// <inheritdoc />
  /// <summary>
  ///     Log at the debug level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void LogDebug(object message) => Logger.LogDebug(this.FormatLogMessage(message));

  /// <inheritdoc />
  /// <summary>
  ///     Log at the info level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void Log(string message) => Logger.Log(this.FormatLogMessage(message));

  /// <inheritdoc />
  /// <summary>
  ///     Log at the info level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void Log(object message) => Logger.Log(this.FormatLogMessage(message));

  /// <inheritdoc />
  /// <summary>
  ///     Log at the warn level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void LogWarn(string message) => Logger.LogWarn(this.FormatLogMessage(message));

  /// <inheritdoc />
  /// <summary>
  ///     Log at the warn level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void LogWarn(object message) => Logger.LogWarn(this.FormatLogMessage(message));

  /// <inheritdoc />
  /// <summary>
  ///     Log at the error level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void LogError(string message) => Logger.LogError(this.FormatLogMessage(message));

  /// <inheritdoc />
  /// <summary>
  ///     Log at the error level.  Includes the Mod's name in the output.
  /// </summary>
  /// <param name="message">Message to log</param>
  public void LogError(object message) => Logger.LogError(this.FormatLogMessage(message));

  /// <summary>Formats a log message as "[TypeName] - Message"</summary>
  /// <param name="message">Message to be formatted.</param>
  /// <returns>Formatted Message</returns>
  private string FormatLogMessage(string message)
  {
    return $"[{this.ClassName}] - {message}".Replace("\n", $"\n[{this.ClassName}] - ");
  }

  /// <summary>Formats a log message as "[TypeName] - Message"</summary>
  /// <param name="message">Message to be formatted.</param>
  /// <returns>Formatted Message</returns>
  private string FormatLogMessage(object message)
  {
    return this.FormatLogMessage(message?.ToString() ?? "null");
  }
}
