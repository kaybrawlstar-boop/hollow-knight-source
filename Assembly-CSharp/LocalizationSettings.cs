// Decompiled with JetBrains decompiler
// Type: LocalizationSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Language;
using System;
using UnityEngine;

#nullable disable
[Serializable]
public class LocalizationSettings : ScriptableObject
{
  public string[] sheetTitles;
  public bool useSystemLanguagePerDefault = true;
  public string defaultLangCode = "EN";
  public string gDocsURL;

  public static LanguageCode GetLanguageEnum(string langCode)
  {
    langCode = langCode.ToUpper();
    foreach (LanguageCode languageEnum in Enum.GetValues(typeof (LanguageCode)))
    {
      if (languageEnum.ToString().Equals(langCode, StringComparison.InvariantCultureIgnoreCase))
        return languageEnum;
    }
    Debug.LogError((object) $"ERORR: There is no language: [{langCode}]");
    return LanguageCode.EN;
  }
}
