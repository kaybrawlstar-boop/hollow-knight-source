// Decompiled with JetBrains decompiler
// Type: Modding.LogLevelExt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding;

/// <summary>Methods for the logging level enum</summary>
public static class LogLevelExt
{
  /// <summary>
  ///     Converts the logging level enum into a short string.
  /// </summary>
  /// <param name="level">The logging level</param>
  /// <returns>A 1 character string of the value of the enum</returns>
  public static string ToShortString(LogLevel level)
  {
    string shortString;
    switch (level)
    {
      case LogLevel.Fine:
        shortString = "F";
        break;
      case LogLevel.Debug:
        shortString = "D";
        break;
      case LogLevel.Info:
        shortString = "I";
        break;
      case LogLevel.Warn:
        shortString = "W";
        break;
      case LogLevel.Error:
        shortString = "E";
        break;
      default:
        shortString = "";
        break;
    }
    return shortString;
  }
}
