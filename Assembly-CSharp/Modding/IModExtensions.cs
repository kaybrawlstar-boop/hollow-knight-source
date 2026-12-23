// Decompiled with JetBrains decompiler
// Type: Modding.IModExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace Modding;

internal static class IModExtensions
{
  public static string GetVersionSafe(this IMod mod, string returnOnError)
  {
    try
    {
      return mod.GetVersion();
    }
    catch (Exception ex)
    {
      Logger.APILogger.LogError($"Error determining version for {mod.GetName()}\n{ex?.ToString()}");
      return returnOnError;
    }
  }
}
