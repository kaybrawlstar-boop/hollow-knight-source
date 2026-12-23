// Decompiled with JetBrains decompiler
// Type: ConfigManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.IO;
using UnityEngine;

#nullable disable
public static class ConfigManager
{
  private static bool _isInit;
  private static string _path;

  public static float CameraShakeMultiplier { get; private set; }

  public static float ControllerRumbleMultiplier { get; private set; }

  private static bool IsConfigFileSupported
  {
    get
    {
      return Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.LinuxPlayer;
    }
  }

  public static bool IsSavingConfig { get; private set; }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  private static void Init()
  {
    ConfigManager._isInit = true;
    ConfigManager.CameraShakeMultiplier = 1f;
    ConfigManager.ControllerRumbleMultiplier = 1f;
    if (!ConfigManager.IsConfigFileSupported)
      return;
    ConfigManager._path = Path.Combine(Application.dataPath, "Config.ini");
    try
    {
      string contents = File.Exists(ConfigManager._path) ? File.ReadAllText(ConfigManager._path) : string.Empty;
      File.WriteAllText(ConfigManager._path, contents);
    }
    catch
    {
      ConfigManager._path = Path.Combine(Application.persistentDataPath, "AppConfig.ini");
    }
    if ((bool) (UnityEngine.Object) Platform.Current)
      ConfigManager.LoadConfig();
    else
      Platform.PlatformBecameCurrent += new Action(ConfigManager.LoadConfig);
  }

  private static void LoadConfig()
  {
    if (!ConfigManager.IsConfigFileSupported || !ConfigManager._isInit)
      return;
    if (File.Exists(ConfigManager._path))
    {
      INIParser iniParser = new INIParser();
      iniParser.Open(ConfigManager._path);
      string upper = iniParser.ReadValue("Localization", "Language", Language.Language.CurrentLanguage().ToString()).ToUpper();
      if (ConfigManager.IsLanguageValid(upper))
      {
        PlayerPrefs.SetInt("GameLangSet", 1);
        Language.Language.SwitchLanguage(upper);
      }
      else
        ConfigManager.SetDefaultLanguageSetting();
      string s = iniParser.ReadValue("VideoSettings", "FrameRateCap", 400.ToString());
      int result;
      if (int.TryParse(s, out result))
        Platform.Current.SharedData.SetInt("VidTFR", result);
      else
        Debug.LogError((object) $"Framerate cap ({s}) defined in \"{ConfigManager._path}\" is not valid!");
      ConfigManager.CameraShakeMultiplier = (float) iniParser.ReadValue("Accessibility", "CameraShakeMultiplier", 1.0);
      ConfigManager.ControllerRumbleMultiplier = (float) iniParser.ReadValue("Accessibility", "ControllerRumbleMultiplier", 1.0);
      iniParser.Close();
    }
    else
      ConfigManager.SetDefaultLanguageSetting();
    ConfigManager.SaveConfig();
    LogoLanguage objectOfType = UnityEngine.Object.FindObjectOfType<LogoLanguage>();
    if (!(bool) (UnityEngine.Object) objectOfType)
      return;
    objectOfType.SetSprite();
  }

  private static void SetDefaultLanguageSetting() => PlayerPrefs.SetInt("GameLangSet", 0);

  public static void SaveConfig()
  {
    if (!ConfigManager.IsConfigFileSupported || !ConfigManager._isInit)
      return;
    ConfigManager.IsSavingConfig = true;
    string langCode = Language.Language.CurrentLanguage().ToString();
    INIParser iniParser = new INIParser();
    iniParser.Open(ConfigManager._path);
    iniParser.WriteValue("Localization", "Language", langCode);
    iniParser.WriteValue("VideoSettings", "FrameRateCap", Platform.Current.SharedData.GetInt("VidTFR", 400));
    iniParser.WriteValue("Accessibility", "CameraShakeMultiplier", (double) ConfigManager.CameraShakeMultiplier);
    iniParser.WriteValue("Accessibility", "ControllerRumbleMultiplier", (double) ConfigManager.ControllerRumbleMultiplier);
    iniParser.Close();
    string str1 = File.ReadAllText(ConfigManager._path);
    string str2 = "Available Languages:\n";
    foreach (string language in Language.Language.GetLanguages())
    {
      Language.Language.SwitchLanguage(language);
      str2 = $"{str2} - {language} ({Language.Language.Get("LANG_" + language, "MainMenu")})\n";
    }
    Language.Language.SwitchLanguage(langCode);
    ConfigManager.IsSavingConfig = false;
    string contents = str2 + "\n" + str1;
    File.WriteAllText(ConfigManager._path, contents);
  }

  private static bool IsLanguageValid(string languageCode)
  {
    foreach (string language in Language.Language.GetLanguages())
    {
      if (language == languageCode)
        return true;
    }
    return false;
  }
}
