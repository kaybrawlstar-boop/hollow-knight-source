// Decompiled with JetBrains decompiler
// Type: InControl.Logger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace InControl;

public class Logger
{
  public static event Action<LogMessage> OnLogMessage;

  public static void LogInfo(string text)
  {
    if (Logger.OnLogMessage == null)
      return;
    LogMessage logMessage = new LogMessage()
    {
      text = text,
      type = LogMessageType.Info
    };
    Logger.OnLogMessage(logMessage);
  }

  public static void LogWarning(string text)
  {
    if (Logger.OnLogMessage == null)
      return;
    LogMessage logMessage = new LogMessage()
    {
      text = text,
      type = LogMessageType.Warning
    };
    Logger.OnLogMessage(logMessage);
  }

  public static void LogError(string text)
  {
    if (Logger.OnLogMessage == null)
      return;
    LogMessage logMessage = new LogMessage()
    {
      text = text,
      type = LogMessageType.Error
    };
    Logger.OnLogMessage(logMessage);
  }
}
