// Decompiled with JetBrains decompiler
// Type: MenuSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class MenuSetting : MonoBehaviour
{
  public MenuSetting.MenuSettingType settingType;
  public MenuOptionHorizontal optionList;
  private GameManager gm;
  private GameSettings gs;
  private bool verboseMode;

  private void Start()
  {
    this.gm = GameManager.instance;
    this.gs = this.gm.gameSettings;
  }

  public void RefreshValueFromGameSettings(bool alsoApplySetting = false)
  {
    if (this.settingType == MenuSetting.MenuSettingType.CustomSetting && this.customRefreshSetting != null)
    {
      MenuSetting.RefreshSetting customRefreshSetting = this.customRefreshSetting;
      if (customRefreshSetting == null)
        return;
      customRefreshSetting(this, alsoApplySetting);
    }
    else
      this.orig_RefreshValueFromGameSettings(alsoApplySetting);
  }

  public void UpdateSetting(int settingIndex)
  {
    if (this.settingType == MenuSetting.MenuSettingType.CustomSetting && this.customApplySetting != null)
    {
      MenuSetting.ApplySetting customApplySetting = this.customApplySetting;
      if (customApplySetting == null)
        return;
      customApplySetting(this, settingIndex);
    }
    else
      this.orig_UpdateSetting(settingIndex);
  }

  public MenuSetting.ApplySetting customApplySetting { get; set; }

  public MenuSetting.RefreshSetting customRefreshSetting { get; set; }

  public void orig_UpdateSetting(int settingIndex)
  {
    if (this.verboseMode)
      Debug.Log((object) $"{this.settingType.ToString()} {settingIndex.ToString()}");
    if (this.gs == null)
      this.gs = GameManager.instance.gameSettings;
    if (this.settingType == MenuSetting.MenuSettingType.GameBackerCredits)
    {
      this.gs.backerCredits = settingIndex != 0 ? 1 : 0;
      this.gm.MatchBackerCreditsSetting();
    }
    else if (this.settingType == MenuSetting.MenuSettingType.NativeAchievements)
      this.gs.showNativeAchievementPopups = settingIndex != 0 ? 1 : 0;
    if (this.settingType == MenuSetting.MenuSettingType.FullScreen)
    {
      this.gs.fullScreen = settingIndex;
      if (settingIndex != 0)
      {
        if (settingIndex == 2)
          Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        else
          Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
      }
      else
        Screen.fullScreenMode = FullScreenMode.Windowed;
    }
    else if (this.settingType == MenuSetting.MenuSettingType.VSync)
    {
      if (settingIndex == 0)
      {
        this.gs.vSync = 0;
        QualitySettings.vSyncCount = 0;
      }
      else
      {
        this.gs.vSync = 1;
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = -1;
        UIManager.instance.DisableFrameCapSetting();
      }
    }
    else if (this.settingType == MenuSetting.MenuSettingType.ParticleLevel)
    {
      if (settingIndex == 0)
      {
        this.gs.particleEffectsLevel = 0;
        this.gm.RefreshParticleSystems();
      }
      else
      {
        this.gs.particleEffectsLevel = 1;
        this.gm.RefreshParticleSystems();
      }
    }
    else if (this.settingType == MenuSetting.MenuSettingType.ShaderQuality)
    {
      if (settingIndex == 0)
        this.gs.shaderQuality = ShaderQualities.Low;
      else if (settingIndex == 1)
        this.gs.shaderQuality = ShaderQualities.Medium;
      else
        this.gs.shaderQuality = ShaderQualities.High;
    }
    else if (this.settingType == MenuSetting.MenuSettingType.NativeInput)
    {
      GameSettings gameSettings = GameManager.instance.gameSettings;
      gameSettings.isNativeInput = settingIndex != 0;
      NativeInputModuleManager.IsUsed = gameSettings.isNativeInput;
    }
    else if (this.settingType == MenuSetting.MenuSettingType.ControllerRumble)
    {
      bool flag = settingIndex == 0;
      VibrationManager.IsMuted = flag;
      this.gs.vibrationMuted = flag;
    }
    else
    {
      if (this.settingType != MenuSetting.MenuSettingType.FrameCap)
        return;
      this.gs.frameCapOn = settingIndex == 1;
      if (settingIndex == 0)
      {
        Application.targetFrameRate = -1;
      }
      else
      {
        UIManager.instance.DisableVsyncSetting();
        Application.targetFrameRate = Platform.Current.SharedData.GetInt("VidTFR", 400);
      }
    }
  }

  public void orig_RefreshValueFromGameSettings(bool alsoApplySetting = false)
  {
    if (this.gs == null)
      this.gs = GameManager.instance.gameSettings;
    if (this.settingType == MenuSetting.MenuSettingType.FullScreen)
      this.optionList.SetOptionTo(this.gs.fullScreen);
    else if (this.settingType == MenuSetting.MenuSettingType.VSync)
      this.optionList.SetOptionTo(this.gs.vSync);
    else if (this.settingType == MenuSetting.MenuSettingType.ParticleLevel)
      this.optionList.SetOptionTo(this.gs.particleEffectsLevel);
    else if (this.settingType == MenuSetting.MenuSettingType.ShaderQuality)
      this.optionList.SetOptionTo((int) this.gs.shaderQuality);
    else if (this.settingType == MenuSetting.MenuSettingType.GameBackerCredits)
      this.optionList.SetOptionTo(this.gs.backerCredits);
    else if (this.settingType == MenuSetting.MenuSettingType.NativeAchievements)
      this.optionList.SetOptionTo(this.gs.showNativeAchievementPopups);
    else if (this.settingType == MenuSetting.MenuSettingType.ParticleLevel)
      this.optionList.SetOptionTo(this.gs.particleEffectsLevel);
    else if (this.settingType == MenuSetting.MenuSettingType.NativeInput)
      this.optionList.SetOptionTo(this.gs.isNativeInput ? 1 : 0);
    else if (this.settingType == MenuSetting.MenuSettingType.ControllerRumble)
      this.optionList.SetOptionTo(this.gs.vibrationMuted ? 0 : 1);
    else if (this.settingType == MenuSetting.MenuSettingType.FrameCap)
      this.optionList.SetOptionTo(this.gs.frameCapOn ? 1 : 0);
    if (!alsoApplySetting)
      return;
    this.UpdateSetting(this.optionList.selectedOptionIndex);
  }

  public enum MenuSettingType
  {
    Resolution = 10, // 0x0000000A
    FullScreen = 11, // 0x0000000B
    VSync = 12, // 0x0000000C
    MonitorSelect = 14, // 0x0000000E
    FrameCap = 15, // 0x0000000F
    ParticleLevel = 16, // 0x00000010
    ShaderQuality = 17, // 0x00000011
    GameLanguage = 33, // 0x00000021
    GameBackerCredits = 34, // 0x00000022
    NativeAchievements = 35, // 0x00000023
    NativeInput = 36, // 0x00000024
    ControllerRumble = 37, // 0x00000025
    CustomSetting = 38, // 0x00000026
  }

  public delegate void ApplySetting(MenuSetting self, int settingIndex);

  public delegate void RefreshSetting(MenuSetting self, bool alsoApplySetting);
}
