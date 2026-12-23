// Decompiled with JetBrains decompiler
// Type: GameCoreOnlineSubsystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using XGamingRuntime;

#nullable disable
public class GameCoreOnlineSubsystem : DesktopOnlineSubsystem
{
  private const string SCID = "00000000-0000-0000-0000-00007abd14db";
  private AchievementIDMap achievementIdMap;
  private HashSet<int> awardedAchievements;
  private XUserHandle _userHandle;
  private XblContextHandle _xblContextHandle;
  private XGameSaveProviderHandle _gameSaveProviderHandle;
  private XGameSaveContainerHandle _gameSaveContainerHandle;
  private string userDisplayName;
  private Texture2D userDisplayImage;
  private DesktopPlatform platform;

  public static bool IsPackaged(DesktopPlatform desktopPlatform)
  {
    return desktopPlatform.IncludesPlugin(Path.Combine("x86_64", "XGamingRuntimeThunks.dll"));
  }

  public GameCoreOnlineSubsystem(DesktopPlatform platform)
  {
    this.platform = platform;
    this.achievementIdMap = Resources.Load<AchievementIDMap>("XB1AchievementMap");
    this.awardedAchievements = new HashSet<int>();
    if (!GameCoreOnlineSubsystem.Succeeded(SDK.XGameRuntimeInitialize(), "Initialize gaming runtime"))
      return;
    SDK.XUserAddAsync(XUserAddOptions.AddDefaultUserAllowingUI, new XUserAddCompleted(this.AddUserComplete));
  }

  public override void Update()
  {
    base.Update();
    SDK.XTaskQueueDispatch();
  }

  public override Platform.EngagementRequirements EngagementRequirement
  {
    get => Platform.EngagementRequirements.MustDisplay;
  }

  public override Platform.EngagementStates EngagementState
  {
    get
    {
      return !string.IsNullOrEmpty(this.userDisplayName) ? Platform.EngagementStates.Engaged : Platform.EngagementStates.NotEngaged;
    }
  }

  public override string EngagedDisplayName => this.userDisplayName;

  public override Texture2D EngagedDisplayImage => this.userDisplayImage;

  public override bool AreAchievementsFetched => false;

  public override bool HasNativeAchievementsDialog => true;

  public override void PushAchievementUnlock(string achievementId)
  {
    int? serviceId = (UnityEngine.Object) this.achievementIdMap != (UnityEngine.Object) null ? this.achievementIdMap.GetServiceIdForInternalId(achievementId) : new int?();
    ulong userId;
    if (!serviceId.HasValue || (UnityEngine.Object) this.achievementIdMap == (UnityEngine.Object) null || !GameCoreOnlineSubsystem.Succeeded(SDK.XUserGetId(this._userHandle, out userId), "Get Xbox user ID"))
      return;
    HashSet<int> currentAwardedAchievements = this.awardedAchievements;
    if (currentAwardedAchievements.Contains(serviceId.Value))
      return;
    SDK.XBL.XblAchievementsUpdateAchievementAsync(this._xblContextHandle, userId, serviceId.Value.ToString(), 100U, (SDK.XBL.XblAchievementsUpdateAchievementResult) (hresult =>
    {
      if (!GameCoreOnlineSubsystem.Succeeded(hresult, "Unlock achievement"))
        return;
      currentAwardedAchievements.Add(serviceId.Value);
    }));
  }

  public override bool? IsAchievementUnlocked(string achievementId) => new bool?();

  public override void ResetAchievements()
  {
  }

  private string GetSaveContainerName(int slotIndex) => "save" + slotIndex.ToString();

  private string GetSaveFileName(int slotIndex) => $"user{slotIndex.ToString()}.dat";

  public override bool HandlesGameSaves => true;

  public override bool WillPreloadSaveFiles => false;

  public override void IsSaveSlotInUse(int slotIndex, Action<bool> callback)
  {
    if (!GameCoreOnlineSubsystem.Succeeded(SDK.XGameSaveGetContainerInfo(this._gameSaveProviderHandle, this.GetSaveContainerName(slotIndex), out XGameSaveContainerInfo _), "Get container info"))
    {
      Action<bool> action = callback;
      if (action == null)
        return;
      action(false);
    }
    else
      this.ReadSaveSlot(slotIndex, (Action<byte[]>) (bytes =>
      {
        Action<bool> action = callback;
        if (action == null)
          return;
        action(bytes != null);
      }));
  }

  public override void ReadSaveSlot(int slotIndex, Action<byte[]> callback)
  {
    GameCoreOnlineSubsystem.Succeeded(SDK.XGameSaveCreateContainer(this._gameSaveProviderHandle, this.GetSaveContainerName(slotIndex), out this._gameSaveContainerHandle), "Create container in Read");
    SDK.XGameSaveReadBlobDataAsync(this._gameSaveContainerHandle, new string[1]
    {
      this.GetSaveFileName(slotIndex)
    }, (XGameSaveReadBlobDataCompleted) ((hresult, blobs) =>
    {
      if (!GameCoreOnlineSubsystem.Succeeded(hresult, "Read Blob"))
      {
        Action<byte[]> action = callback;
        if (action == null)
          return;
        action((byte[]) null);
      }
      else
      {
        byte[] numArray = (byte[]) null;
        XGameSaveBlob[] xgameSaveBlobArray = blobs;
        int index = 0;
        if (index < xgameSaveBlobArray.Length)
          numArray = xgameSaveBlobArray[index].Data;
        Action<byte[]> action = callback;
        if (action == null)
          return;
        action(numArray);
      }
    }));
  }

  public override void WriteSaveSlot(int slotIndex, byte[] bytes, Action<bool> callback)
  {
    GameCoreOnlineSubsystem.Succeeded(SDK.XGameSaveCreateContainer(this._gameSaveProviderHandle, this.GetSaveContainerName(slotIndex), out this._gameSaveContainerHandle), "Create container in Write");
    XGameSaveUpdateHandle updateHandle;
    if (!GameCoreOnlineSubsystem.Succeeded(SDK.XGameSaveCreateUpdate(this._gameSaveContainerHandle, this.GetSaveContainerName(slotIndex), out updateHandle), "Update container"))
    {
      Action<bool> action = callback;
      if (action == null)
        return;
      action(false);
    }
    else if (!GameCoreOnlineSubsystem.Succeeded(SDK.XGameSaveSubmitBlobWrite(updateHandle, this.GetSaveFileName(slotIndex), bytes), "Submit blob write"))
    {
      Action<bool> action = callback;
      if (action == null)
        return;
      action(false);
    }
    else
      SDK.XGameSaveSubmitUpdateAsync(updateHandle, (XGameSaveSubmitUpdateCompleted) (hresult =>
      {
        if (GameCoreOnlineSubsystem.Succeeded(hresult, "Game save submit update complete"))
        {
          Action<bool> action = callback;
          if (action == null)
            return;
          action(true);
        }
        else
        {
          Action<bool> action = callback;
          if (action == null)
            return;
          action(false);
        }
      }));
  }

  public override void ClearSaveSlot(int slotIndex, Action<bool> callback)
  {
    if (!GameCoreOnlineSubsystem.Succeeded(SDK.XGameSaveDeleteContainer(this._gameSaveProviderHandle, this.GetSaveContainerName(slotIndex)), "Get container info"))
    {
      if (callback == null)
        return;
      callback(false);
    }
    else
    {
      if (callback == null)
        return;
      callback(true);
    }
  }

  private static bool Succeeded(int hresult, string operationFriendlyName)
  {
    bool flag = false;
    if (hresult >= 0)
    {
      flag = true;
    }
    else
    {
      string str = hresult.ToString("X8");
      Debug.LogError((object) $"{operationFriendlyName + " failed."} Error code: hr=0x{str}");
    }
    return flag;
  }

  private void AddUserComplete(int hresult, XUserHandle userHandle)
  {
    if (!GameCoreOnlineSubsystem.Succeeded(hresult, "Sign in."))
      return;
    Debug.Log((object) "Signed in!");
    this._userHandle = userHandle;
    this.CompletePostSignInInitialization();
  }

  private void CompletePostSignInInitialization()
  {
    string gamertag;
    if (GameCoreOnlineSubsystem.Succeeded(SDK.XUserGetGamertag(this._userHandle, XUserGamertagComponent.UniqueModern, out gamertag), "Get gamertag."))
    {
      Debug.Log((object) "Got gamertag!");
      this.userDisplayName = gamertag;
      this.platform.NotifyEngagedDisplayInfoChanged();
    }
    SDK.XUserGetGamerPictureAsync(this._userHandle, XUserGamerPictureSize.Small, (XUserGetGamerPictureCompleted) ((hresult, buffer) =>
    {
      if (!GameCoreOnlineSubsystem.Succeeded(hresult, "Get user display pic."))
        return;
      this.userDisplayImage = new Texture2D(64 /*0x40*/, 64 /*0x40*/, TextureFormat.BGRA32, false, false);
      this.userDisplayImage.LoadImage(buffer);
      this.platform.NotifyEngagedDisplayInfoChanged();
    }));
    GameCoreOnlineSubsystem.Succeeded(SDK.XBL.XblInitialize("00000000-0000-0000-0000-00007abd14db"), "Initialize Xbox Live");
    GameCoreOnlineSubsystem.Succeeded(SDK.XBL.XblContextCreateHandle(this._userHandle, out this._xblContextHandle), "Create Xbox Live context");
    this.awardedAchievements = new HashSet<int>();
    SDK.XGameSaveInitializeProviderAsync(this._userHandle, "00000000-0000-0000-0000-00007abd14db", false, (XGameSaveInitializeProviderCompleted) ((hresult, handle) =>
    {
      if (!GameCoreOnlineSubsystem.Succeeded(hresult, "Init game save provider"))
        return;
      this._gameSaveProviderHandle = handle;
      Debug.Log((object) "Initialized game save provider!");
      this.MigrateLocalSaves();
    }));
  }

  private void MigrateLocalSaves()
  {
    for (int index = 1; index <= 4; ++index)
    {
      int slotIndex = index;
      this.platform.LocalReadSaveSlot(slotIndex, (Action<byte[]>) (localBytes =>
      {
        if (localBytes == null)
          return;
        this.platform.ReadSaveSlot(slotIndex, (Action<byte[]>) (bytes =>
        {
          if (bytes != null)
            return;
          this.platform.WriteSaveSlot(slotIndex, localBytes, (Action<bool>) (success => Debug.Log((object) $"Migrated local slot {slotIndex} to cloud.")));
        }));
      }));
    }
  }
}
