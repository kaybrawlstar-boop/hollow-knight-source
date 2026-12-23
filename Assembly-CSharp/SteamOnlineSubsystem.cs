// Decompiled with JetBrains decompiler
// Type: SteamOnlineSubsystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Steamworks;
using System;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
public class SteamOnlineSubsystem : DesktopOnlineSubsystem
{
  private DesktopPlatform platform;
  private bool didInitialize;
  private bool statsReceived;
  private SteamAPIWarningMessageHook_t warningCallback;
  private Callback<GameOverlayActivated_t> gameOverlayCallback;
  private Callback<UserStatsReceived_t> statsReceivedCallback;
  private Callback<SteamShutdown_t> steamShutdownCallback;
  private Callback<UserAchievementStored_t> achievementStoredCallback;

  public static bool IsPackaged(DesktopPlatform desktopPlatform)
  {
    return desktopPlatform.IncludesPlugin(Path.Combine("x86_64", "steam_api64.dll"));
  }

  public SteamOnlineSubsystem(DesktopPlatform platform)
  {
    this.platform = platform;
    if (!Packsize.Test())
      Debug.LogErrorFormat("Steamworks packsize incorrect.");
    if (!DllCheck.Test())
      Debug.LogErrorFormat("Steamworks binaries out of date or missing.");
    if (SteamAPI.RestartAppIfNecessary(new AppId_t(367520U)))
    {
      Debug.LogError((object) "Application was not launched through Steam! Shutting down...");
      Application.Quit();
    }
    Debug.LogFormat("Steam initializing");
    if (this.didInitialize = SteamAPI.Init())
    {
      this.warningCallback = new SteamAPIWarningMessageHook_t(this.OnSteamLogMessage);
      SteamClient.SetWarningMessageHook(this.warningCallback);
      this.gameOverlayCallback = Callback<GameOverlayActivated_t>.Create(new Callback<GameOverlayActivated_t>.DispatchDelegate(this.OnGameOverlayActivated));
      this.statsReceivedCallback = Callback<UserStatsReceived_t>.Create(new Callback<UserStatsReceived_t>.DispatchDelegate(this.OnStatsReceived));
      this.steamShutdownCallback = Callback<SteamShutdown_t>.Create(new Callback<SteamShutdown_t>.DispatchDelegate(this.OnSteamShutdown));
      this.achievementStoredCallback = Callback<UserAchievementStored_t>.Create(new Callback<UserAchievementStored_t>.DispatchDelegate(this.OnAchievementStored));
      Debug.LogFormat("Steam logged in as {0}", (object) SteamFriends.GetPersonaName());
      if (SteamUserStats.RequestCurrentStats())
        return;
      Debug.LogErrorFormat("Steam unable to request current stats.");
    }
    else
      Debug.LogErrorFormat("Steam failed to initialize");
  }

  public override void Dispose()
  {
    if (this.didInitialize)
    {
      Debug.LogFormat("Shutting down Steam API.");
      SteamAPI.Shutdown();
    }
    base.Dispose();
  }

  public override void Update()
  {
    base.Update();
    SteamAPI.RunCallbacks();
  }

  private void OnSteamLogMessage(int severity, StringBuilder content)
  {
    string format = "Steam: " + content.ToString();
    if (severity == 1)
      Debug.LogWarningFormat(format);
    else
      Debug.LogFormat(format);
  }

  private void OnGameOverlayActivated(GameOverlayActivated_t ev)
  {
    Debug.LogFormat("Steam overlay became {0}.", ev.m_bActive == (byte) 0 ? (object) "closed" : (object) "opened");
  }

  private void OnStatsReceived(UserStatsReceived_t ev)
  {
    if (ev.m_eResult == EResult.k_EResultOK)
    {
      this.statsReceived = true;
      Debug.LogFormat("Steam stats received.");
      this.platform.OnOnlineSubsystemAchievementsFetched();
    }
    else
      Debug.LogErrorFormat("Steam failed to receive stats: {0}", (object) ev.m_eResult);
  }

  public override bool AreAchievementsFetched => this.statsReceived;

  private void OnSteamShutdown(SteamShutdown_t ev)
  {
    Debug.LogFormat("Steam shut down.");
    this.didInitialize = false;
  }

  private void OnAchievementStored(UserAchievementStored_t ev)
  {
    Debug.LogFormat("Steam achievement {0} ({1}/{2}) upload complete", (object) ev.m_rgchAchievementName, (object) ev.m_nCurProgress, (object) ev.m_nMaxProgress);
  }

  public override void PushAchievementUnlock(string achievementId)
  {
    if (this.didInitialize)
    {
      try
      {
        SteamUserStats.SetAchievement(achievementId);
        SteamUserStats.StoreStats();
        Debug.LogFormat("Pushing achievement {0}", (object) achievementId);
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
      }
    }
    else
      Debug.LogErrorFormat("Unable to unlock achievement {0}, because Steam is not initialized", (object) achievementId);
  }

  public override bool? IsAchievementUnlocked(string achievementId)
  {
    if (this.didInitialize)
    {
      try
      {
        bool pbAchieved;
        if (SteamUserStats.GetAchievement(achievementId, out pbAchieved))
          return new bool?(pbAchieved);
        Debug.LogErrorFormat("Failed to retrieve achievement state for {0}", (object) achievementId);
        return new bool?();
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
        return new bool?();
      }
    }
    else
    {
      Debug.LogErrorFormat("Unable to retrieve achievement state for {0}, because Steam is not initialized", (object) achievementId);
      return new bool?();
    }
  }

  public override void ResetAchievements()
  {
    if (this.didInitialize)
    {
      try
      {
        SteamUserStats.ResetAllStats(true);
        Debug.LogFormat("Reset all stats");
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
      }
    }
    else
      Debug.LogErrorFormat("Unable to reset all stats, because Steam is not initialized");
  }
}
