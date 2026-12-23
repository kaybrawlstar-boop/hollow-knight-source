// Decompiled with JetBrains decompiler
// Type: LocalisationHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class LocalisationHelper
{
  private static Dictionary<LocalisationHelper.FontSource, Dictionary<string, string>> substitutions = new Dictionary<LocalisationHelper.FontSource, Dictionary<string, string>>()
  {
    {
      LocalisationHelper.FontSource.Trajan,
      new Dictionary<string, string>() { { "ß", "ss" } }
    }
  };

  public static string GetProcessed(this string text, LocalisationHelper.FontSource fontSource)
  {
    if (LocalisationHelper.substitutions.ContainsKey(fontSource))
    {
      string str = text;
      foreach (KeyValuePair<string, string> keyValuePair in LocalisationHelper.substitutions[fontSource])
        str = str.Replace(keyValuePair.Key, keyValuePair.Value);
      if (str != text)
      {
        Debug.Log((object) $"LocalisationHelper processed string \"<b>{text}</b>\", result: \"<b>{str}</b>\".");
        text = str;
      }
    }
    return text;
  }

  public enum FontSource
  {
    Trajan,
    Perpetua,
  }
}
