// Decompiled with JetBrains decompiler
// Type: GOGGalaxyOnlineSubsystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Galaxy.Api;
using System;
using System.IO;
using UnityEngine;

#nullable disable
public class GOGGalaxyOnlineSubsystem : DesktopOnlineSubsystem
{
  private const string ClientId = "49793783576384298";
  private const string ClientSecret = "671f07c4f94af2359848f4780f9914dee9f3d7d7131d05c23f4258b2e7077d39";
  private DesktopPlatform platform;
  private bool didInitialize;
  private GOGGalaxyOnlineSubsystem.Authorization authorization;
  private GOGGalaxyOnlineSubsystem.Statistics statistics;

  public static bool IsPackaged(DesktopPlatform desktopPlatform)
  {
    return desktopPlatform.IncludesPlugin(Path.Combine("x86_64", "GalaxyCSharpGlue.dll"));
  }

  public bool DidInitialize => this.didInitialize;

  public GOGGalaxyOnlineSubsystem(DesktopPlatform platform)
  {
    this.platform = platform;
    try
    {
      GalaxyInstance.Init(new InitParams("49793783576384298", "671f07c4f94af2359848f4780f9914dee9f3d7d7131d05c23f4258b2e7077d39"));
      this.didInitialize = true;
    }
    catch (Exception ex)
    {
      Debug.LogException((Exception) ex);
    }
    if (this.didInitialize)
    {
      IListenerRegistrar ilistenerRegistrar = GalaxyInstance.ListenerRegistrar();
      this.authorization = new GOGGalaxyOnlineSubsystem.Authorization(this);
      ilistenerRegistrar.Register(GalaxyTypeAwareListenerAuth.GetListenerType(), (IGalaxyListener) this.authorization);
      this.statistics = new GOGGalaxyOnlineSubsystem.Statistics(this);
      ilistenerRegistrar.Register(GalaxyTypeAwareListenerUserStatsAndAchievementsRetrieve.GetListenerType(), (IGalaxyListener) this.statistics);
      this.authorization.SignIn();
    }
    else
      Debug.LogErrorFormat("GOG failed to initialize");
  }

  public override void Dispose()
  {
    if (this.statistics != null)
    {
      this.statistics.Dispose();
      this.statistics = (GOGGalaxyOnlineSubsystem.Statistics) null;
    }
    if (this.authorization != null)
    {
      this.authorization.Dispose();
      this.authorization = (GOGGalaxyOnlineSubsystem.Authorization) null;
    }
    if (this.didInitialize)
    {
      GalaxyInstance.Shutdown(true);
      this.didInitialize = false;
    }
    base.Dispose();
  }

  public override void Update()
  {
    base.Update();
    if (!this.didInitialize)
      return;
    GalaxyInstance.ProcessData();
  }

  private void OnAuthorized() => this.statistics.Request();

  public override bool AreAchievementsFetched
  {
    get => this.statistics != null && this.statistics.DidReceive;
  }

  private void OnStatisticsReceived() => this.platform.OnOnlineSubsystemAchievementsFetched();

  public override bool? IsAchievementUnlocked(string achievementId)
  {
    if (!this.authorization.IsAuthorized || !this.statistics.DidReceive)
    {
      Debug.LogErrorFormat("Unable to get achievement {0}, because GOG is not authenticated.", (object) achievementId);
      return new bool?();
    }
    bool unlocked = false;
    uint unlockTime = 0;
    try
    {
      GalaxyInstance.Stats().GetAchievement(achievementId, ref unlocked, ref unlockTime);
      return new bool?(unlocked);
    }
    catch (Exception ex)
    {
      Debug.LogException((Exception) ex);
      return new bool?();
    }
  }

  public override void PushAchievementUnlock(string achievementId)
  {
    if (this.authorization.IsAuthorized)
    {
      try
      {
        GalaxyInstance.Stats().SetAchievement(achievementId);
        GalaxyInstance.Stats().StoreStatsAndAchievements();
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
      }
    }
    else
      Debug.LogErrorFormat("Unable to push achievement {0}, because GOG is not authenticated.", (object) achievementId);
  }

  public override void ResetAchievements()
  {
    if (this.authorization.IsAuthorized)
    {
      try
      {
        GalaxyInstance.Stats().ResetStatsAndAchievements();
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
      }
    }
    else
      Debug.LogErrorFormat("Unable to reset achievements, because GOG is not authenticated.");
  }

  private class Authorization : GlobalAuthListener
  {
    private readonly GOGGalaxyOnlineSubsystem subsystem;
    private IUser user;
    private bool isAuthorized;

    public bool IsAuthorized => this.isAuthorized;

    public Authorization(GOGGalaxyOnlineSubsystem subsystem)
    {
      this.subsystem = subsystem;
      this.isAuthorized = false;
    }

    public override void OnAuthSuccess()
    {
      this.isAuthorized = true;
      Debug.LogFormat("GOG authorized");
      this.subsystem.OnAuthorized();
    }

    public override void OnAuthFailure(IAuthListener.FailureReason failureReason)
    {
      this.isAuthorized = false;
      Debug.LogErrorFormat("GOG authorization failed: {0}", (object) failureReason);
    }

    public override void OnAuthLost()
    {
      this.isAuthorized = false;
      Debug.LogErrorFormat("GOG authorization lost");
    }

    public void SignIn()
    {
      try
      {
        Debug.LogFormat("GOG signing in...");
        this.user = GalaxyInstance.User();
        this.user.SignInGalaxy();
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
      }
    }
  }

  private class Statistics : GlobalUserStatsAndAchievementsRetrieveListener
  {
    private readonly GOGGalaxyOnlineSubsystem subsystem;
    private bool didReceive;
    private IStats stats;

    public bool DidReceive => this.didReceive;

    public Statistics(GOGGalaxyOnlineSubsystem subsystem)
    {
      this.subsystem = subsystem;
      this.didReceive = false;
    }

    public override void OnUserStatsAndAchievementsRetrieveSuccess(GalaxyID userID)
    {
      Debug.LogFormat("Retrieved stats");
      this.didReceive = true;
      this.subsystem.OnStatisticsReceived();
    }

    public override void OnUserStatsAndAchievementsRetrieveFailure(
      GalaxyID userID,
      IUserStatsAndAchievementsRetrieveListener.FailureReason failureReason)
    {
      Debug.LogErrorFormat("Failed to retrieve stats: {0}", (object) failureReason);
    }

    public void Request()
    {
      Debug.LogFormat("GOG requesting user stats and achievements...");
      this.stats = GalaxyInstance.Stats();
      this.stats.RequestUserStatsAndAchievements();
    }
  }
}
