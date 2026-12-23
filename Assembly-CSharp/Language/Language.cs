// Decompiled with JetBrains decompiler
// Type: Language.Language
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Modding;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using UnityEngine;

#nullable disable
namespace Language;

public static class Language
{
  public static string settingsAssetPath = "Assets/Localization/Resources/Languages/LocalizationSettings.asset";
  private static LocalizationSettings _settings = (LocalizationSettings) null;
  private static List<string> availableLanguages;
  private static LanguageCode currentLanguage = LanguageCode.N;
  private static Dictionary<string, Dictionary<string, string>> currentEntrySheets;
  private const string LastLanguageKey = "M2H_lastLanguage";

  public static LocalizationSettings settings
  {
    get
    {
      if ((UnityEngine.Object) Language.Language._settings == (UnityEngine.Object) null)
        Language.Language._settings = (LocalizationSettings) Resources.Load("Languages/" + Path.GetFileNameWithoutExtension(Language.Language.settingsAssetPath), (System.Type) typeof (LocalizationSettings));
      return Language.Language._settings;
    }
  }

  static Language()
  {
    Language.Language.LoadAvailableLanguages();
    Language.Language.LoadLanguage();
  }

  public static void LoadLanguage()
  {
    string langCode = Language.Language.RestoreLanguageSelection();
    Debug.LogFormat("Restored language code '{0}'", (object) langCode);
    Language.Language.SwitchLanguage(langCode);
  }

  private static string RestoreLanguageSelection()
  {
    if ((bool) (UnityEngine.Object) Platform.Current && Platform.Current.SharedData.HasKey("M2H_lastLanguage"))
    {
      string str = Platform.Current.SharedData.GetString("M2H_lastLanguage", "");
      Debug.LogFormat("Loaded saved language code '{0}'", (object) str);
      if (Language.Language.availableLanguages.Contains(str))
        return str;
      Debug.LogErrorFormat("Loaded saved language code '{0}' is not an available language", (object) str);
    }
    if (Language.Language.settings.useSystemLanguagePerDefault)
    {
      SystemLanguage systemLanguage = Platform.Current.GetSystemLanguage();
      Debug.LogFormat("Loaded system language '{0}'", (object) systemLanguage);
      string str = Language.Language.LanguageNameToCode(systemLanguage).ToString();
      Debug.LogFormat("Loaded system language code '{0}'", (object) str);
      if (Language.Language.availableLanguages.Contains(str))
        return str;
      Debug.LogErrorFormat("System language code '{0}' is not an available language", (object) str);
    }
    Debug.LogFormat("Falling back to default language code '{0}'", (object) Language.Language.settings.defaultLangCode);
    return LocalizationSettings.GetLanguageEnum(Language.Language.settings.defaultLangCode).ToString();
  }

  public static void LoadAvailableLanguages()
  {
    Language.Language.availableLanguages = new List<string>();
    if (Language.Language.settings.sheetTitles == null || Language.Language.settings.sheetTitles.Length == 0)
    {
      Debug.Log((object) "None available");
    }
    else
    {
      foreach (LanguageCode languageCode in Enum.GetValues(typeof (LanguageCode)))
      {
        if (Language.Language.HasLanguageFile(languageCode.ToString() ?? "", Language.Language.settings.sheetTitles[0]))
          Language.Language.availableLanguages.Add(languageCode.ToString() ?? "");
      }
      StringBuilder stringBuilder = new StringBuilder("Discovered supported languages: ");
      for (int index = 0; index < Language.Language.availableLanguages.Count; ++index)
      {
        stringBuilder.Append(Language.Language.availableLanguages[index]);
        if (index < Language.Language.availableLanguages.Count - 1)
          stringBuilder.Append(", ");
      }
      Debug.Log((object) stringBuilder.ToString());
      Resources.UnloadUnusedAssets();
    }
  }

  public static string[] GetLanguages() => Language.Language.availableLanguages.ToArray();

  public static bool SwitchLanguage(string langCode)
  {
    return Language.Language.SwitchLanguage(LocalizationSettings.GetLanguageEnum(langCode));
  }

  public static bool SwitchLanguage(LanguageCode code)
  {
    if (Language.Language.availableLanguages.Contains(code.ToString() ?? ""))
    {
      Language.Language.DoSwitch(code);
      return true;
    }
    Debug.LogError((object) $"Could not switch from language {Language.Language.currentLanguage.ToString()} to {code.ToString()}");
    if (Language.Language.currentLanguage == LanguageCode.N)
    {
      if (Language.Language.availableLanguages.Count > 0)
      {
        Language.Language.DoSwitch(LocalizationSettings.GetLanguageEnum(Language.Language.availableLanguages[0]));
        Debug.LogError((object) $"Switched to {Language.Language.currentLanguage.ToString()} instead");
      }
      else
      {
        Debug.LogError((object) ("Please verify that you have the file: Resources/Languages/" + code.ToString()));
        Debug.Break();
      }
    }
    return false;
  }

  private static void DoSwitch(LanguageCode newLang)
  {
    if ((bool) (UnityEngine.Object) Platform.Current)
    {
      Platform.Current.SharedData.SetString("M2H_lastLanguage", newLang.ToString() ?? "");
      Platform.Current.SharedData.Save();
    }
    Language.Language.currentLanguage = newLang;
    Language.Language.currentEntrySheets = new Dictionary<string, Dictionary<string, string>>();
    foreach (string sheetTitle in Language.Language.settings.sheetTitles)
    {
      Language.Language.currentEntrySheets[sheetTitle] = new Dictionary<string, string>();
      string languageFileContents = Language.Language.GetLanguageFileContents(sheetTitle);
      if (languageFileContents != "")
      {
        using (XmlReader xmlReader = XmlReader.Create((TextReader) new StringReader(languageFileContents)))
        {
          while (xmlReader.ReadToFollowing("entry"))
          {
            xmlReader.MoveToFirstAttribute();
            string key = xmlReader.Value;
            xmlReader.MoveToElement();
            string str = xmlReader.ReadElementContentAsString().Trim().UnescapeXML();
            Language.Language.currentEntrySheets[sheetTitle][key] = str;
          }
        }
      }
    }
    foreach (LocalizedAsset localizedAsset in (LocalizedAsset[]) UnityEngine.Object.FindObjectsOfType((System.Type) typeof (LocalizedAsset)))
      localizedAsset.LocalizeAsset();
    Language.Language.SendMonoMessage("ChangedLanguage", (object) Language.Language.currentLanguage);
    if (ConfigManager.IsSavingConfig)
      return;
    ConfigManager.SaveConfig();
  }

  public static UnityEngine.Object GetAsset(string name)
  {
    return Resources.Load($"Languages/Assets/{Language.Language.CurrentLanguage().ToString()}/{name}");
  }

  private static bool HasLanguageFile(string lang, string sheetTitle)
  {
    return Resources.Load($"Languages/{lang}_{sheetTitle}", (System.Type) typeof (TextAsset)) != (UnityEngine.Object) null;
  }

  private static string GetLanguageFileContents(string sheetTitle)
  {
    TextAsset textAsset = (TextAsset) Resources.Load($"Languages/{Language.Language.currentLanguage.ToString()}_{sheetTitle}", (System.Type) typeof (TextAsset));
    return !((UnityEngine.Object) textAsset != (UnityEngine.Object) null) ? "" : textAsset.text;
  }

  public static LanguageCode CurrentLanguage() => Language.Language.currentLanguage;

  public static string Get(string key) => Language.Language.Get(key, Language.Language.settings.sheetTitles[0]);

  public static string Get(string key, string sheetTitle) => ModHooks.LanguageGet(key, sheetTitle);

  public static bool Has(string key) => Language.Language.Has(key, Language.Language.settings.sheetTitles[0]);

  public static bool Has(string key, string sheetTitle)
  {
    return Language.Language.currentEntrySheets != null && Language.Language.currentEntrySheets.ContainsKey(sheetTitle) && Language.Language.currentEntrySheets[sheetTitle].ContainsKey(key);
  }

  private static void SendMonoMessage(string methodString, params object[] parameters)
  {
    if (parameters != null && parameters.Length > 1)
      Debug.LogError((object) "We cannot pass more than one argument currently!");
    foreach (GameObject gameObject in (GameObject[]) UnityEngine.Object.FindObjectsOfType((System.Type) typeof (GameObject)))
    {
      if ((bool) (UnityEngine.Object) gameObject && (UnityEngine.Object) gameObject.transform.parent == (UnityEngine.Object) null)
      {
        if (parameters != null && parameters.Length == 1)
          gameObject.gameObject.BroadcastMessage(methodString, parameters[0], SendMessageOptions.DontRequireReceiver);
        else
          gameObject.gameObject.BroadcastMessage(methodString, SendMessageOptions.DontRequireReceiver);
      }
    }
  }

  public static LanguageCode LanguageNameToCode(SystemLanguage name)
  {
    if (name == SystemLanguage.Afrikaans)
      return LanguageCode.AF;
    if (name == SystemLanguage.Arabic)
      return LanguageCode.AR;
    if (name == SystemLanguage.Basque)
      return LanguageCode.BA;
    if (name == SystemLanguage.Belarusian)
      return LanguageCode.BE;
    if (name == SystemLanguage.Bulgarian)
      return LanguageCode.BG;
    if (name == SystemLanguage.Catalan)
      return LanguageCode.CA;
    if (name == SystemLanguage.Chinese)
      return LanguageCode.ZH;
    if (name == SystemLanguage.Czech)
      return LanguageCode.CS;
    if (name == SystemLanguage.Danish)
      return LanguageCode.DA;
    if (name == SystemLanguage.Dutch)
      return LanguageCode.NL;
    if (name == SystemLanguage.English)
      return LanguageCode.EN;
    if (name == SystemLanguage.Estonian)
      return LanguageCode.ET;
    if (name == SystemLanguage.Faroese)
      return LanguageCode.FA;
    if (name == SystemLanguage.Finnish)
      return LanguageCode.FI;
    if (name == SystemLanguage.French)
      return LanguageCode.FR;
    if (name == SystemLanguage.German)
      return LanguageCode.DE;
    if (name == SystemLanguage.Greek)
      return LanguageCode.EL;
    if (name == SystemLanguage.Hebrew)
      return LanguageCode.HE;
    if (name == SystemLanguage.Hungarian)
      return LanguageCode.HU;
    if (name == SystemLanguage.Icelandic)
      return LanguageCode.IS;
    if (name == SystemLanguage.Indonesian)
      return LanguageCode.ID;
    if (name == SystemLanguage.Italian)
      return LanguageCode.IT;
    if (name == SystemLanguage.Japanese)
      return LanguageCode.JA;
    if (name == SystemLanguage.Korean)
      return LanguageCode.KO;
    if (name == SystemLanguage.Latvian)
      return LanguageCode.LA;
    if (name == SystemLanguage.Lithuanian)
      return LanguageCode.LT;
    if (name == SystemLanguage.Norwegian)
      return LanguageCode.NO;
    if (name == SystemLanguage.Polish)
      return LanguageCode.PL;
    if (name == SystemLanguage.Portuguese)
      return LanguageCode.PT;
    if (name == SystemLanguage.Romanian)
      return LanguageCode.RO;
    if (name == SystemLanguage.Russian)
      return LanguageCode.RU;
    if (name == SystemLanguage.SerboCroatian)
      return LanguageCode.SH;
    if (name == SystemLanguage.Slovak)
      return LanguageCode.SK;
    if (name == SystemLanguage.Slovenian)
      return LanguageCode.SL;
    if (name == SystemLanguage.Spanish)
      return LanguageCode.ES;
    if (name == SystemLanguage.Swedish)
      return LanguageCode.SW;
    if (name == SystemLanguage.Thai)
      return LanguageCode.TH;
    if (name == SystemLanguage.Turkish)
      return LanguageCode.TR;
    if (name == SystemLanguage.Ukrainian)
      return LanguageCode.UK;
    if (name == SystemLanguage.Vietnamese)
      return LanguageCode.VI;
    if (name == SystemLanguage.Hungarian)
      return LanguageCode.HU;
    if (name == SystemLanguage.ChineseSimplified || name == SystemLanguage.ChineseTraditional)
      return LanguageCode.ZH;
    return LanguageCode.N;
  }

  public static string GetInternal(string key, string sheetTitle)
  {
    if (Language.Language.currentEntrySheets == null || !Language.Language.currentEntrySheets.ContainsKey(sheetTitle))
    {
      Debug.LogError((object) $"The sheet with title \"{sheetTitle}\" does not exist!");
      return string.Empty;
    }
    return Language.Language.currentEntrySheets[sheetTitle].ContainsKey(key) ? Language.Language.currentEntrySheets[sheetTitle][key] : $"#!#{key}#!#";
  }

  public static string orig_Get(string key, string sheetTitle)
  {
    if (Language.Language.currentEntrySheets == null || !Language.Language.currentEntrySheets.ContainsKey(sheetTitle))
    {
      Debug.LogError((object) $"The sheet with title \"{sheetTitle}\" does not exist!");
      return "";
    }
    return Language.Language.currentEntrySheets[sheetTitle].ContainsKey(key) ? Language.Language.currentEntrySheets[sheetTitle][key] : $"#!#{key}#!#";
  }
}
