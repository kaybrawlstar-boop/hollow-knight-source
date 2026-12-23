// Decompiled with JetBrains decompiler
// Type: Modding.Logger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
namespace Modding;

/// <summary>Shared logger for mods to use.</summary>
[PublicAPI]
public static class Logger
{
  private static readonly object Locker = new object();
  private static StreamWriter Writer;
  private static LogLevel _logLevel;
  private static bool _shortLoggingLevel;
  private static bool _includeTimestamps;
  private static string OldLogDir = Path.Combine(Application.persistentDataPath, "Old ModLogs");
  internal static readonly SimpleLogger APILogger = new SimpleLogger("API");

  internal static void InitializeFileStream()
  {
    Debug.Log((object) "Creating Mod Logger");
    Logger._logLevel = LogLevel.Debug;
    Directory.CreateDirectory(Logger.OldLogDir);
    string path = Path.Combine(Application.persistentDataPath, "ModLog.txt");
    Logger.BackupLog(path, Logger.OldLogDir);
    FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
    lock (Logger.Locker)
      Logger.Writer = new StreamWriter((Stream) fileStream, Encoding.UTF8)
      {
        AutoFlush = true
      };
    File.SetCreationTimeUtc(path, DateTime.UtcNow);
  }

  private static void BackupLog(string path, string dir)
  {
    if (!File.Exists(path))
      return;
    string str = File.GetCreationTimeUtc(path).ToString("MM dd yyyy (HH mm ss)", (IFormatProvider) CultureInfo.InvariantCulture);
    File.Move(path, Path.Combine(dir, $"ModLog {str}.txt"));
  }

  internal static void ClearOldModlogs()
  {
    string path1 = Path.Combine(Application.persistentDataPath, "Old ModLogs");
    Logger.APILogger.Log($"Deleting modlogs older than {ModHooks.GlobalSettings.ModlogMaxAge} days ago");
    DateTime limit = DateTime.UtcNow.AddDays((double) -ModHooks.GlobalSettings.ModlogMaxAge);
    foreach (string path2 in ((IEnumerable<string>) Directory.GetFiles(path1)).Where<string>((Func<string, bool>) (f => File.GetCreationTimeUtc(f) < limit)))
      File.Delete(path2);
  }

  internal static void SetLogLevel(LogLevel level) => Logger._logLevel = level;

  internal static void SetUseShortLogLevel(bool value) => Logger._shortLoggingLevel = value;

  internal static void SetIncludeTimestampt(bool value) => Logger._includeTimestamps = value;

  /// <summary>
  ///     Checks to ensure that the logger level is currently high enough for this message, if it is, write it.
  /// </summary>
  /// <param name="message">Message to log</param>
  /// <param name="level">Level of Log</param>
  public static void Log(string message, LogLevel level)
  {
    if (Logger._logLevel > level)
      return;
    DateTime dateTime = DateTime.Now;
    dateTime = dateTime.ToUniversalTime();
    string str1 = $"[{dateTime.ToString("HH:mm:ss")}]:";
    string str2 = Logger._shortLoggingLevel ? $"[{LogLevelExt.ToShortString(level).ToUpper()}]:" : $"[{level.ToString().ToUpper()}]:";
    Logger.WriteToFile(Logger.ExpandLines(Logger._includeTimestamps ? str1 + str2 : str2, message), level);
  }

  /// <summary>
  /// Returns a copy of <paramref name="message" /> with the string <paramref name="prefixText" /> prepended to each line.
  /// </summary>
  /// <param name="prefixText">The prefix text.</param>
  /// <param name="message">The message.</param>
  private static string ExpandLines(string prefixText, string message)
  {
    string[] strArray = message.Split(new string[2]
    {
      "\r\n",
      "\n"
    }, StringSplitOptions.None);
    return prefixText + string.Join(Environment.NewLine + prefixText, strArray) + Environment.NewLine;
  }

  /// <summary>
  ///     Checks to ensure that the logger level is currently high enough for this message, if it is, write it.
  /// </summary>
  /// <param name="message">Message to log</param>
  /// <param name="level">Level of Log</param>
  public static void Log(object message, LogLevel level) => Logger.Log(message.ToString(), level);

  /// <summary>
  ///     Finest/Lowest level of logging.  Usually reserved for developmental testing.
  /// </summary>
  /// <param name="message">Message to log</param>
  public static void LogFine(string message) => Logger.Log(message, LogLevel.Fine);

  /// <summary>
  ///     Finest/Lowest level of logging.  Usually reserved for developmental testing.
  /// </summary>
  /// <param name="message">Message to log</param>
  public static void LogFine(object message) => Logger.Log(message.ToString(), LogLevel.Fine);

  /// <summary>
  ///     Log at the debug level.  Usually reserved for diagnostics.
  /// </summary>
  /// <param name="message">Message to log</param>
  public static void LogDebug(string message) => Logger.Log(message, LogLevel.Debug);

  /// <summary>
  ///     Log at the debug level.  Usually reserved for diagnostics.
  /// </summary>
  /// <param name="message">Message to log</param>
  public static void LogDebug(object message) => Logger.Log(message, LogLevel.Debug);

  /// <summary>Log at the info level.</summary>
  /// <param name="message">Message to log</param>
  public static void Log(string message) => Logger.Log(message, LogLevel.Info);

  /// <summary>Log at the info level.</summary>
  /// <param name="message">Message to log</param>
  public static void Log(object message) => Logger.Log(message, LogLevel.Info);

  /// <summary>Log at the warning level.</summary>
  /// <param name="message">Message to log</param>
  public static void LogWarn(string message) => Logger.Log(message, LogLevel.Warn);

  /// <summary>Log at the warning level.</summary>
  /// <param name="message">Message to log</param>
  public static void LogWarn(object message) => Logger.Log(message, LogLevel.Warn);

  /// <summary>Log at the error level.</summary>
  /// <param name="message">Message to log</param>
  public static void LogError(string message) => Logger.Log(message, LogLevel.Error);

  /// <summary>Log at the error level.</summary>
  /// <param name="message">Message to log</param>
  public static void LogError(object message) => Logger.Log(message, LogLevel.Error);

  /// <summary>Locks file to write, writes to file, releases lock.</summary>
  /// <param name="text">Text to write</param>
  /// <param name="level">Level of Log</param>
  private static void WriteToFile(string text, LogLevel level)
  {
    lock (Logger.Locker)
    {
      ModHooks.LogConsole(text, level);
      Logger.Writer?.Write(text);
    }
  }
}
