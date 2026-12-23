// Decompiled with JetBrains decompiler
// Type: CommandLineArguments
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public static class CommandLineArguments
{
  private const StringComparison ArgumentComparison = StringComparison.OrdinalIgnoreCase;
  private const string ShowPerformanceHUDFlag = "--show-performance-hud";
  private const string RemoteSaveDirectoryPrefix = "--remote-save-directory=";
  private const string EnableDeveloperCheatsFlag = "--enable-developer-cheats";

  public static bool ShowPerformanceHUD { get; private set; }

  public static string RemoteSaveDirectory { get; private set; }

  public static bool EnableDeveloperCheats { get; private set; }

  static CommandLineArguments()
  {
    if (Application.isEditor)
      return;
    string[] commandLineArgs = Environment.GetCommandLineArgs();
    if (commandLineArgs == null)
      return;
    for (int index = 0; index < commandLineArgs.Length; ++index)
    {
      string str = commandLineArgs[index];
      if (str.Equals("--show-performance-hud", StringComparison.OrdinalIgnoreCase))
        CommandLineArguments.ShowPerformanceHUD = true;
      else if (str.Equals("--enable-developer-cheats", StringComparison.OrdinalIgnoreCase))
        CommandLineArguments.EnableDeveloperCheats = true;
      else if (str.StartsWith("--remote-save-directory=", StringComparison.OrdinalIgnoreCase))
        CommandLineArguments.RemoteSaveDirectory = str.Substring("--remote-save-directory=".Length);
    }
  }
}
