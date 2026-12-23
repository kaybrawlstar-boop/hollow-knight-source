// Decompiled with JetBrains decompiler
// Type: DesktopPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class DesktopPlatform : Platform, VibrationManager.IVibrationMixerProvider
{
  private string saveDirPath;
  private PlayerPrefsSharedData sharedData;
  private PlayerPrefsSharedData encryptedSharedData;
  private DesktopOnlineSubsystem onlineSubsystem;
  private PlatformVibrationHelper vibrationHelper;

  protected override void Awake()
  {
    base.Awake();
    this.saveDirPath = Application.persistentDataPath;
    this.sharedData = new PlayerPrefsSharedData((byte[]) null);
    this.encryptedSharedData = new PlayerPrefsSharedData(Platform.HollowKnightAESKeyBytes);
    this.CreateOnlineSubsystem();
    if (this.onlineSubsystem == null)
      this.OnOnlineSubsystemAchievementsFetched();
    this.vibrationHelper = new PlatformVibrationHelper();
  }

  private void CreateOnlineSubsystem()
  {
    List<DesktopPlatform.CreateOnlineSubsystemDelegate> subsystemDelegateList = new List<DesktopPlatform.CreateOnlineSubsystemDelegate>();
    if (SteamOnlineSubsystem.IsPackaged(this))
      subsystemDelegateList.Add((DesktopPlatform.CreateOnlineSubsystemDelegate) (() => (DesktopOnlineSubsystem) new SteamOnlineSubsystem(this)));
    if (GOGGalaxyOnlineSubsystem.IsPackaged(this))
      subsystemDelegateList.Add((DesktopPlatform.CreateOnlineSubsystemDelegate) (() => (DesktopOnlineSubsystem) new GOGGalaxyOnlineSubsystem(this)));
    if (GameCoreOnlineSubsystem.IsPackaged(this))
      subsystemDelegateList.Add((DesktopPlatform.CreateOnlineSubsystemDelegate) (() => (DesktopOnlineSubsystem) new GameCoreOnlineSubsystem(this)));
    if (subsystemDelegateList.Count == 0)
      Debug.LogFormat((UnityEngine.Object) this, "No online subsystems packaged.");
    else if (subsystemDelegateList.Count > 1)
    {
      Debug.LogErrorFormat((UnityEngine.Object) this, "Multiple online subsystems packaged.");
      Application.Quit();
    }
    else
    {
      this.onlineSubsystem = subsystemDelegateList[0]();
      Debug.LogFormat((UnityEngine.Object) this, "Selected online subsystem " + this.onlineSubsystem.GetType().Name);
      if (!(this.onlineSubsystem is GOGGalaxyOnlineSubsystem onlineSubsystem) || onlineSubsystem.DidInitialize)
        return;
      this.onlineSubsystem = (DesktopOnlineSubsystem) null;
      Debug.LogError((object) "GOG was not initialised, will not be used as online subsystem.");
    }
  }

  protected override void OnDestroy()
  {
    if (this.onlineSubsystem != null)
    {
      this.onlineSubsystem.Dispose();
      this.onlineSubsystem = (DesktopOnlineSubsystem) null;
    }
    this.vibrationHelper.Destroy();
    base.OnDestroy();
  }

  protected override void Update()
  {
    base.Update();
    if (this.onlineSubsystem != null)
      this.onlineSubsystem.Update();
    this.vibrationHelper.UpdateVibration();
  }

  public override string DisplayName => "Desktop";

  private string GetSaveSlotPath(int slotIndex, Platform.SaveSlotFileNameUsage usage)
  {
    return Path.Combine(this.saveDirPath, this.GetSaveSlotFileName(slotIndex, usage));
  }

  public override void IsSaveSlotInUse(int slotIndex, Action<bool> callback)
  {
    DesktopOnlineSubsystem onlineSubsystem = this.onlineSubsystem;
    if ((onlineSubsystem != null ? (onlineSubsystem.HandlesGameSaves ? 1 : 0) : 0) != 0)
      this.onlineSubsystem.IsSaveSlotInUse(slotIndex, callback);
    else
      this.LocalIsSaveSlotInUse(slotIndex, callback);
  }

  public void LocalIsSaveSlotInUse(int slotIndex, Action<bool> callback)
  {
    string saveSlotPath = this.GetSaveSlotPath(slotIndex, Platform.SaveSlotFileNameUsage.Primary);
    bool inUse;
    try
    {
      inUse = File.Exists(saveSlotPath);
    }
    catch (Exception ex)
    {
      Debug.LogException((Exception) ex);
      inUse = false;
    }
    CoreLoop.InvokeNext((Action) (() =>
    {
      Action<bool> action = callback;
      if (action == null)
        return;
      action(inUse);
    }));
  }

  public override void ReadSaveSlot(int slotIndex, Action<byte[]> callback)
  {
    DesktopOnlineSubsystem onlineSubsystem = this.onlineSubsystem;
    if ((onlineSubsystem != null ? (onlineSubsystem.HandlesGameSaves ? 1 : 0) : 0) != 0)
      this.onlineSubsystem.ReadSaveSlot(slotIndex, callback);
    else
      this.LocalReadSaveSlot(slotIndex, callback);
  }

  public void LocalReadSaveSlot(int slotIndex, Action<byte[]> callback)
  {
    string saveSlotPath = this.GetSaveSlotPath(slotIndex, Platform.SaveSlotFileNameUsage.Primary);
    byte[] bytes;
    try
    {
      bytes = File.ReadAllBytes(saveSlotPath);
    }
    catch (Exception ex)
    {
      Debug.LogException((Exception) ex);
      bytes = (byte[]) null;
    }
    CoreLoop.InvokeNext((Action) (() =>
    {
      Action<byte[]> action = callback;
      if (action == null)
        return;
      action(bytes);
    }));
  }

  public override void EnsureSaveSlotSpace(int slotIndex, Action<bool> callback)
  {
    CoreLoop.InvokeNext((Action) (() =>
    {
      Action<bool> action = callback;
      if (action == null)
        return;
      action(true);
    }));
  }

  public override void WriteSaveSlot(int slotIndex, byte[] bytes, Action<bool> callback)
  {
    DesktopOnlineSubsystem onlineSubsystem = this.onlineSubsystem;
    if ((onlineSubsystem != null ? (onlineSubsystem.HandlesGameSaves ? 1 : 0) : 0) != 0)
    {
      this.onlineSubsystem.WriteSaveSlot(slotIndex, bytes, callback);
    }
    else
    {
      string saveSlotPath1 = this.GetSaveSlotPath(slotIndex, Platform.SaveSlotFileNameUsage.Primary);
      string saveSlotPath2 = this.GetSaveSlotPath(slotIndex, Platform.SaveSlotFileNameUsage.Backup);
      string str = saveSlotPath1 + ".new";
      if (File.Exists(str))
        Debug.LogWarning((object) $"Temp file <b>{str}</b> was found and is likely corrupted. The file has been deleted.");
      try
      {
        File.WriteAllBytes(str, bytes);
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
      }
      try
      {
        File.WriteAllBytes(saveSlotPath1.Replace(".dat", "") + "_1.5.78.11833.dat", bytes);
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
      }
      bool successful;
      try
      {
        if (File.Exists(saveSlotPath1))
          File.Replace(str, saveSlotPath1, saveSlotPath2 + this.GetBackupNumber(saveSlotPath2).ToString());
        else
          File.Move(str, saveSlotPath1);
        successful = true;
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
        successful = false;
      }
      CoreLoop.InvokeNext((Action) (() =>
      {
        if (callback == null)
          return;
        callback(successful);
      }));
    }
  }

  private int GetBackupNumber(string backupPath)
  {
    int num1 = 0;
    int num2 = 3;
    string[] files = Directory.GetFiles(Path.GetDirectoryName(backupPath));
    List<string> stringList = new List<string>();
    foreach (string str in files)
    {
      if (str.StartsWith(backupPath))
        stringList.Add(str);
    }
    if (stringList.Count > 0)
    {
      int index1 = 0;
      int num3 = int.MaxValue;
      int num4 = 0;
      for (int index2 = stringList.Count - 1; index2 >= 0; --index2)
      {
        string s = stringList[index2].Replace(backupPath, "");
        if (s != "")
        {
          try
          {
            int num5 = int.Parse(s);
            if (num5 < num3)
            {
              num3 = num5;
              index1 = index2;
            }
            if (num5 > num4)
              num4 = num5;
          }
          catch
          {
            Debug.LogWarning((object) $"Backup file: {stringList[index2]} does not have a numerical extension, and will be ignored.");
          }
        }
      }
      num1 = num4;
      if (stringList.Count >= num2)
        File.Delete(stringList[index1]);
    }
    return num1 + 1;
  }

  public override void ClearSaveSlot(int slotIndex, Action<bool> callback)
  {
    DesktopOnlineSubsystem onlineSubsystem = this.onlineSubsystem;
    if ((onlineSubsystem != null ? (onlineSubsystem.HandlesGameSaves ? 1 : 0) : 0) != 0)
    {
      this.onlineSubsystem.ClearSaveSlot(slotIndex, callback);
    }
    else
    {
      string saveSlotPath = this.GetSaveSlotPath(slotIndex, Platform.SaveSlotFileNameUsage.Primary);
      bool successful;
      try
      {
        File.Delete(saveSlotPath);
        successful = true;
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
        successful = false;
      }
      CoreLoop.InvokeNext((Action) (() =>
      {
        if (callback == null)
          return;
        callback(successful);
      }));
    }
  }

  public override Platform.ISharedData SharedData => (Platform.ISharedData) this.sharedData;

  public override Platform.ISharedData EncryptedSharedData
  {
    get => (Platform.ISharedData) this.encryptedSharedData;
  }

  public override bool? IsAchievementUnlocked(string achievementId)
  {
    return this.onlineSubsystem != null ? this.onlineSubsystem.IsAchievementUnlocked(achievementId) : new bool?(this.EncryptedSharedData.GetBool(achievementId, false));
  }

  public override void PushAchievementUnlock(string achievementId)
  {
    if (this.onlineSubsystem != null)
      this.onlineSubsystem.PushAchievementUnlock(achievementId);
    this.EncryptedSharedData.SetBool(achievementId, true);
  }

  public override void ResetAchievements()
  {
    if (this.onlineSubsystem == null)
      return;
    this.onlineSubsystem.ResetAchievements();
  }

  public override bool AreAchievementsFetched
  {
    get
    {
      DesktopOnlineSubsystem onlineSubsystem = this.onlineSubsystem;
      return onlineSubsystem == null || onlineSubsystem.AreAchievementsFetched;
    }
  }

  public override bool HasNativeAchievementsDialog
  {
    get
    {
      DesktopOnlineSubsystem onlineSubsystem = this.onlineSubsystem;
      return onlineSubsystem == null ? base.HasNativeAchievementsDialog : onlineSubsystem.HasNativeAchievementsDialog;
    }
  }

  public override Platform.AcceptRejectInputStyles AcceptRejectInputStyle
  {
    get => Platform.AcceptRejectInputStyles.NonJapaneseStyle;
  }

  public bool IncludesPlugin(string pluginName)
  {
    string path = Path.Combine(Path.Combine(Application.dataPath, "Plugins"), pluginName);
    return File.Exists(path) || Directory.Exists(path);
  }

  public void OnOnlineSubsystemAchievementsFetched() => this.OnAchievementsFetched();

  public override bool ShowLanguageSelect => true;

  public override bool IsControllerImplicit
  {
    get
    {
      return (bool) (UnityEngine.Object) InputHandler.Instance && InputHandler.Instance.lastActiveController == BindingSourceType.DeviceBindingSource;
    }
  }

  public override bool WillPreloadSaveFiles
  {
    get
    {
      DesktopOnlineSubsystem onlineSubsystem = this.onlineSubsystem;
      return onlineSubsystem == null ? base.WillPreloadSaveFiles : onlineSubsystem.WillPreloadSaveFiles;
    }
  }

  public override Platform.EngagementRequirements EngagementRequirement
  {
    get
    {
      DesktopOnlineSubsystem onlineSubsystem = this.onlineSubsystem;
      return onlineSubsystem == null ? base.EngagementRequirement : onlineSubsystem.EngagementRequirement;
    }
  }

  public override Platform.EngagementStates EngagementState
  {
    get
    {
      DesktopOnlineSubsystem onlineSubsystem = this.onlineSubsystem;
      return onlineSubsystem == null ? base.EngagementState : onlineSubsystem.EngagementState;
    }
  }

  public override string EngagedDisplayName
  {
    get => this.onlineSubsystem?.EngagedDisplayName ?? base.EngagedDisplayName;
  }

  public override Texture2D EngagedDisplayImage
  {
    get => this.onlineSubsystem?.EngagedDisplayImage ?? base.EngagedDisplayImage;
  }

  public VibrationMixer GetVibrationMixer() => this.vibrationHelper.GetMixer();

  private delegate DesktopOnlineSubsystem CreateOnlineSubsystemDelegate();
}
