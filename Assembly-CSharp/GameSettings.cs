// Decompiled with JetBrains decompiler
// Type: GameSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using System;
using UnityEngine;

#nullable disable
[Serializable]
public class GameSettings
{
  private bool verboseMode;
  private string settingLog = "Loaded Setting: {0} ({1})";
  private string[] commArgs;
  [Header("Game Settings")]
  public SupportedLanguages gameLanguage;
  public int backerCredits;
  public int showNativeAchievementPopups;
  public bool isNativeInput;
  public bool vibrationMuted;
  [Header("Audio Settings")]
  public float masterVolume;
  public float musicVolume;
  public float soundVolume;
  [Header("Video Settings")]
  public int fullScreen;
  public int vSync;
  public int useDisplay;
  public float overScanAdjustment;
  public float brightnessAdjustment;
  public int overscanAdjusted;
  public int brightnessAdjusted;
  public int targetFrameRate;
  public bool frameCapOn;
  public int particleEffectsLevel;
  public ShaderQualities shaderQuality;
  [Header("Controller Settings")]
  public ControllerMapping controllerMapping;
  [Header("Keyboard Settings")]
  public string jumpKey;
  public string attackKey;
  public string dashKey;
  public string castKey;
  public string superDashKey;
  public string dreamNailKey;
  public string quickMapKey;
  public string quickCastKey;
  public string inventoryKey;
  public string upKey;
  public string downKey;
  public string leftKey;
  public string rightKey;

  public GameSettings()
  {
    this.verboseMode = false;
    this.ResetGameOptionsSettings();
    this.ResetAudioSettings();
    this.ResetVideoSettings();
  }

  public void LoadGameOptionsSettings()
  {
    this.LoadEnum<SupportedLanguages>("GameLang", ref this.gameLanguage, SupportedLanguages.EN);
    this.LoadInt("GameBackers", ref this.backerCredits, 0);
    this.LoadInt("GameNativePopups", ref this.showNativeAchievementPopups, 0);
    this.LoadBool("NativeInput", ref this.isNativeInput, true);
    this.vibrationMuted = Platform.Current.SharedData.GetBool("RumbleMuted", false);
  }

  public void SaveGameOptionsSettings()
  {
    Platform.Current.SharedData.SetInt("GameLang", (int) this.gameLanguage);
    Platform.Current.SharedData.SetInt("GameBackers", this.backerCredits);
    Platform.Current.SharedData.SetInt("GameNativePopups", this.showNativeAchievementPopups);
    Platform.Current.SharedData.SetInt("NativeInput", this.isNativeInput ? 1 : 0);
    Platform.Current.SharedData.SetBool("RumbleMuted", this.vibrationMuted);
    Platform.Current.SharedData.Save();
  }

  public void ResetGameOptionsSettings()
  {
    this.gameLanguage = SupportedLanguages.EN;
    this.backerCredits = 0;
    this.showNativeAchievementPopups = 0;
    this.isNativeInput = true;
  }

  public void LoadVideoSettings()
  {
    if (this.CommandArgumentUsed("-resetres"))
      Screen.SetResolution(1920, 1080, true);
    this.LoadInt("VidFullscreen", ref this.fullScreen, 2);
    this.LoadInt("VidVSync", ref this.vSync, 0);
    this.LoadInt("VidDisplay", ref this.useDisplay, 0);
    this.LoadInt("VidTFR", ref this.targetFrameRate, 400);
    this.LoadBool("VidFC", ref this.frameCapOn, true);
    this.LoadInt("VidParticles", ref this.particleEffectsLevel, 1);
    this.LoadEnum<ShaderQualities>("ShaderQuality", ref this.shaderQuality, this.HasSetting("VidFullscreen") ? ShaderQualities.High : ShaderQualities.Medium);
  }

  public void SaveVideoSettings()
  {
    Platform.Current.SharedData.SetInt("VidFullscreen", this.fullScreen);
    Platform.Current.SharedData.SetInt("VidVSync", this.vSync);
    Platform.Current.SharedData.SetInt("VidDisplay", this.useDisplay);
    Platform.Current.SharedData.SetInt("VidTFR", this.targetFrameRate);
    Platform.Current.SharedData.SetBool("VidFC", this.frameCapOn);
    Platform.Current.SharedData.SetInt("VidParticles", this.particleEffectsLevel);
    Platform.Current.SharedData.SetInt("ShaderQuality", (int) this.shaderQuality);
    Platform.Current.SharedData.Save();
  }

  public void ResetVideoSettings()
  {
    this.fullScreen = 2;
    this.vSync = 0;
    this.useDisplay = 0;
    this.targetFrameRate = 400;
    this.frameCapOn = true;
    this.particleEffectsLevel = 1;
    this.overscanAdjusted = 0;
    this.overScanAdjustment = 0.0f;
    this.brightnessAdjusted = 0;
    this.brightnessAdjustment = 20f;
    this.shaderQuality = ShaderQualities.Medium;
  }

  public void LoadOverscanSettings()
  {
    this.LoadFloat("VidOSValue", ref this.overScanAdjustment, 0.0f);
  }

  public void SaveOverscanSettings()
  {
    Platform.Current.SharedData.SetFloat("VidOSValue", this.overScanAdjustment);
    this.overscanAdjusted = 1;
    Platform.Current.SharedData.SetInt("VidOSSet", this.overscanAdjusted);
    if (this.verboseMode)
      this.LogSavedKey("VidOSValue", this.overScanAdjustment);
    Platform.Current.SharedData.Save();
  }

  public void ResetOverscanSettings() => this.overScanAdjustment = 0.0f;

  public void LoadOverscanConfigured() => this.LoadInt("VidOSSet", ref this.overscanAdjusted, 0);

  public void LoadBrightnessSettings()
  {
    this.LoadFloat("VidBrightValue", ref this.brightnessAdjustment, 20f);
  }

  public void SaveBrightnessSettings()
  {
    Platform.Current.SharedData.SetFloat("VidBrightValue", this.brightnessAdjustment);
    this.brightnessAdjusted = 1;
    Platform.Current.SharedData.SetInt("VidBrightSet", this.brightnessAdjusted);
    if (this.verboseMode)
      this.LogSavedKey("VidBrightValue", this.brightnessAdjustment);
    Platform.Current.SharedData.Save();
  }

  public void ResetBrightnessSettings() => this.brightnessAdjustment = 20f;

  public void LoadBrightnessConfigured()
  {
    this.brightnessAdjusted = Platform.Current.SharedData.GetInt("VidBrightSet", 0);
  }

  public void LoadAudioSettings()
  {
    this.LoadFloat("MasterVolume", ref this.masterVolume, 10f);
    this.LoadFloat("MusicVolume", ref this.musicVolume, 10f);
    this.LoadFloat("SoundVolume", ref this.soundVolume, 10f);
  }

  public void SaveAudioSettings()
  {
    Platform.Current.SharedData.SetFloat("MasterVolume", this.masterVolume);
    Platform.Current.SharedData.SetFloat("MusicVolume", this.musicVolume);
    Platform.Current.SharedData.SetFloat("SoundVolume", this.soundVolume);
    Platform.Current.SharedData.Save();
  }

  public void ResetAudioSettings()
  {
    this.masterVolume = 10f;
    this.musicVolume = 10f;
    this.soundVolume = 10f;
  }

  public void LoadKeyboardSettings()
  {
    this.LoadAndUpgradeKeyboardKey("KeyJump", ref this.jumpKey, Key.Z);
    this.LoadAndUpgradeKeyboardKey("KeyAttack", ref this.attackKey, Key.X);
    this.LoadAndUpgradeKeyboardKey("KeyDash", ref this.dashKey, Key.C);
    this.LoadAndUpgradeKeyboardKey("KeyCast", ref this.castKey, Key.A);
    this.LoadAndUpgradeKeyboardKey("KeySupDash", ref this.superDashKey, Key.S);
    this.LoadAndUpgradeKeyboardKey("KeyDreamnail", ref this.dreamNailKey, Key.D);
    this.LoadAndUpgradeKeyboardKey("KeyQuickMap", ref this.quickMapKey, Key.Tab);
    this.LoadAndUpgradeKeyboardKey("KeyQuickCast", ref this.quickCastKey, Key.F);
    this.LoadAndUpgradeKeyboardKey("KeyInventory", ref this.inventoryKey, Key.I);
    this.LoadAndUpgradeKeyboardKey("KeyUp", ref this.upKey, Key.UpArrow);
    this.LoadAndUpgradeKeyboardKey("KeyDown", ref this.downKey, Key.DownArrow);
    this.LoadAndUpgradeKeyboardKey("KeyLeft", ref this.leftKey, Key.LeftArrow);
    this.LoadAndUpgradeKeyboardKey("KeyRight", ref this.rightKey, Key.RightArrow);
  }

  private void LoadAndUpgradeKeyboardKey(string prefsKey, ref string setString, Key defaultKey)
  {
    string def = defaultKey.ToString();
    if (this.LoadString(prefsKey + "_V2", ref setString, def))
      return;
    Key val = Key.None;
    if (this.LoadEnum<Key>(prefsKey, ref val, defaultKey))
    {
      switch (val)
      {
        case Key.F5:
          setString = "LeftButton";
          break;
        case Key.F6:
          setString = "RightButton";
          break;
        case Key.F7:
          setString = "MiddleButton";
          break;
        default:
          setString = val.ToString();
          break;
      }
    }
    else
      setString = def;
  }

  public void SaveKeyboardSettings()
  {
    Platform.Current.SharedData.SetString("KeyJump_V2", this.jumpKey);
    Platform.Current.SharedData.SetString("KeyAttack_V2", this.attackKey);
    Platform.Current.SharedData.SetString("KeyDash_V2", this.dashKey);
    Platform.Current.SharedData.SetString("KeyCast_V2", this.castKey);
    Platform.Current.SharedData.SetString("KeySupDash_V2", this.superDashKey);
    Platform.Current.SharedData.SetString("KeyDreamnail_V2", this.dreamNailKey);
    Platform.Current.SharedData.SetString("KeyQuickMap_V2", this.quickMapKey);
    Platform.Current.SharedData.SetString("KeyQuickCast_V2", this.quickCastKey);
    Platform.Current.SharedData.SetString("KeyInventory_V2", this.inventoryKey);
    Platform.Current.SharedData.SetString("KeyUp_V2", this.upKey);
    Platform.Current.SharedData.SetString("KeyDown_V2", this.downKey);
    Platform.Current.SharedData.SetString("KeyLeft_V2", this.leftKey);
    Platform.Current.SharedData.SetString("KeyRight_V2", this.rightKey);
  }

  public bool LoadGamepadSettings(GamepadType gamepadType)
  {
    gamepadType = this.RemapGamepadTypeForSettings(gamepadType);
    if (gamepadType != GamepadType.NONE)
    {
      string key = "Controller" + gamepadType.ToString();
      string val = "";
      if (this.LoadString(key, ref val, ""))
      {
        this.controllerMapping = JsonUtility.FromJson<ControllerMapping>(val);
        return true;
      }
    }
    return false;
  }

  public void SaveGamepadSettings(GamepadType gamepadType)
  {
    gamepadType = this.RemapGamepadTypeForSettings(gamepadType);
    string key = "Controller" + gamepadType.ToString();
    string json = JsonUtility.ToJson((object) this.controllerMapping);
    Platform.Current.SharedData.SetString(key, json);
    this.LogSavedKey(key, json);
    Platform.Current.SharedData.Save();
  }

  public void ResetGamepadSettings(GamepadType gamepadType)
  {
    gamepadType = this.RemapGamepadTypeForSettings(gamepadType);
    this.controllerMapping = new ControllerMapping();
    this.controllerMapping.gamepadType = gamepadType;
    if (!this.verboseMode)
      return;
    Debug.LogFormat("ResetSettings - {0}", (object) gamepadType);
  }

  private GamepadType RemapGamepadTypeForSettings(GamepadType sourceType)
  {
    GamepadType gamepadType = sourceType != GamepadType.SWITCH_PRO_CONTROLLER ? sourceType : GamepadType.SWITCH_JOYCON_DUAL;
    if (gamepadType != sourceType)
      Debug.LogFormat("Remapped GamepadType from {0} to {1}", (object) sourceType.ToString(), (object) gamepadType.ToString());
    return gamepadType;
  }

  private bool LoadInt(string key, ref int val, int def)
  {
    if (Platform.Current.SharedData.HasKey(key))
    {
      val = Platform.Current.SharedData.GetInt(key, def);
      if (this.verboseMode)
        this.LogLoadedKey(key, val);
      return true;
    }
    val = def;
    if (this.verboseMode)
      this.LogMissingKey(key);
    return false;
  }

  private bool HasSetting(string key) => Platform.Current.SharedData.HasKey(key);

  private bool LoadEnum<EnumTy>(string key, ref EnumTy val, EnumTy def)
  {
    int val1 = (int) (object) val;
    int num = this.LoadInt(key, ref val1, (int) (object) def) ? 1 : 0;
    val = (EnumTy) (ValueType) val1;
    return num != 0;
  }

  private bool LoadBool(string key, ref bool val, bool def)
  {
    int val1 = val ? 1 : 0;
    int num = this.LoadInt(key, ref val1, def ? 1 : 0) ? 1 : 0;
    val = val1 > 0;
    return num != 0;
  }

  private bool LoadFloat(string key, ref float val, float def)
  {
    if (Platform.Current.SharedData.HasKey(key))
    {
      val = Platform.Current.SharedData.GetFloat(key, def);
      if (this.verboseMode)
        this.LogLoadedKey(key, val);
      return true;
    }
    val = def;
    if (this.verboseMode)
      this.LogMissingKey(key);
    return false;
  }

  private bool LoadString(string key, ref string val, string def)
  {
    if (Platform.Current.SharedData.HasKey(key))
    {
      val = Platform.Current.SharedData.GetString(key, def);
      if (this.verboseMode)
        this.LogLoadedKey(key, val);
      return true;
    }
    val = def;
    if (this.verboseMode)
      this.LogMissingKey(key);
    return false;
  }

  private void LogMissingKey(string key)
  {
    Debug.LogFormat("LoadSettings - {0} setting not found. Loading defaults.", (object) key);
  }

  private void LogLoadedKey(string key, int value)
  {
    Debug.LogFormat("LoadSettings - {0} Loaded ({1})", (object) key, (object) value);
  }

  private void LogLoadedKey(string key, float value)
  {
    Debug.LogFormat("LoadSettings - {0} Loaded ({1})", (object) key, (object) value);
  }

  private void LogLoadedKey(string key, string value)
  {
    Debug.LogFormat("LoadSettings - {0} Loaded ({1})", (object) key, (object) value);
  }

  private void LogSavedKey(string key, int value)
  {
    Debug.LogFormat("SaveSettings - {0} Saved ({1})", (object) key, (object) value);
  }

  private void LogSavedKey(string key, float value)
  {
    Debug.LogFormat("SaveSettings - {0} Saved ({1})", (object) key, (object) value);
  }

  private void LogSavedKey(string key, string value)
  {
    Debug.LogFormat("SaveSettings - {0} Saved ({1})", (object) key, (object) value);
  }

  public bool CommandArgumentUsed(string arg)
  {
    string[] commandLineArgs = Environment.GetCommandLineArgs();
    if (commandLineArgs == null)
      return false;
    foreach (string str in commandLineArgs)
    {
      if (str.Equals(arg))
        return true;
    }
    return false;
  }
}
