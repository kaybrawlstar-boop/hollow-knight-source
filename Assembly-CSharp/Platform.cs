// Decompiled with JetBrains decompiler
// Type: Platform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Modding;
using System;
using System.Text;
using UnityEngine;

#nullable disable
public abstract class Platform : MonoBehaviour
{
  protected static readonly byte[] HollowKnightAESKeyBytes = Encoding.UTF8.GetBytes("UKu52ePUBwetZ9wNX88o54dnfKRu0T1l");
  public const int SaveSlotCount = 5;
  protected const string FirstSaveFileName = "user.dat";
  protected const string NonFirstSaveFileNameFormat = "user{0}.dat";
  protected const string BackupSuffix = ".bak";
  protected const string BackupMarkedForDeletionSuffix = ".del";
  private Platform.GraphicsTiers graphicsTier;
  private Platform.IDisengageHandler disengageHandler;
  private static Platform current;

  public static event Action PlatformBecameCurrent;

  public abstract string DisplayName { get; }

  public virtual SystemLanguage GetSystemLanguage() => Application.systemLanguage;

  public abstract bool ShowLanguageSelect { get; }

  public virtual bool IsFileSystemProtected => false;

  public virtual bool WillPreloadSaveFiles => true;

  public virtual bool IsSaveStoreMounted => true;

  public virtual void MountSaveStore()
  {
  }

  public static bool IsSaveSlotIndexValid(int slotIndex) => true;

  protected string GetSaveSlotFileName(int slotIndex, Platform.SaveSlotFileNameUsage usage)
  {
    string str = slotIndex == 0 ? "user.dat" : $"user{slotIndex}.dat";
    string saveFileName = ModHooks.GetSaveFileName(slotIndex);
    string saveSlotFileName = string.IsNullOrEmpty(saveFileName) ? str : saveFileName;
    switch (usage)
    {
      case Platform.SaveSlotFileNameUsage.Backup:
        saveSlotFileName += ".bak";
        break;
      case Platform.SaveSlotFileNameUsage.BackupMarkedForDeletion:
        saveSlotFileName += ".del";
        break;
    }
    return saveSlotFileName;
  }

  public abstract void IsSaveSlotInUse(int slotIndex, Action<bool> callback);

  public abstract void ReadSaveSlot(int slotIndex, Action<byte[]> callback);

  public abstract void EnsureSaveSlotSpace(int slotIndex, Action<bool> callback);

  public abstract void WriteSaveSlot(int slotIndex, byte[] binary, Action<bool> callback);

  public abstract void ClearSaveSlot(int slotIndex, Action<bool> callback);

  public abstract Platform.ISharedData SharedData { get; }

  public abstract Platform.ISharedData EncryptedSharedData { get; }

  public virtual void AdjustGameSettings(GameSettings gameSettings)
  {
  }

  public virtual bool IsFiringAchievementsFromSavesAllowed => true;

  public abstract bool? IsAchievementUnlocked(string achievementId);

  public abstract void PushAchievementUnlock(string achievementId);

  public abstract void ResetAchievements();

  public abstract bool AreAchievementsFetched { get; }

  public static event Platform.AchievementsFetchedDelegate AchievementsFetched;

  protected void OnAchievementsFetched()
  {
    if (Platform.AchievementsFetched == null)
      return;
    Platform.AchievementsFetched();
  }

  public virtual bool HasNativeAchievementsDialog => false;

  public virtual void ShowNativeAchievementsDialog()
  {
  }

  public virtual void SetSocialPresence(string socialStatusKey, bool isActive)
  {
  }

  public virtual void AddSocialStat(string name, int amount)
  {
  }

  public virtual void FlushSocialEvents()
  {
  }

  public virtual bool WillManageResolution => false;

  public virtual bool WillDisplayGraphicsSettings => true;

  public virtual void AdjustGraphicsSettings(GameSettings gameSettings)
  {
  }

  protected virtual Platform.GraphicsTiers InitialGraphicsTier => Platform.GraphicsTiers.High;

  public Platform.GraphicsTiers GraphicsTier => this.graphicsTier;

  protected void ChangeGraphicsTier(Platform.GraphicsTiers graphicsTier, bool isForced)
  {
    if (!(this.graphicsTier != graphicsTier | isForced))
      return;
    this.graphicsTier = graphicsTier;
    Debug.LogFormat((UnityEngine.Object) this, "Graphics tier changed to {0}", (object) graphicsTier);
    this.OnGraphicsTierChanged(graphicsTier);
  }

  protected virtual void OnGraphicsTierChanged(Platform.GraphicsTiers graphicsTier)
  {
    Shader.globalMaximumLOD = Platform.GetMaximumShaderLOD(graphicsTier);
    if (Platform.GraphicsTierChanged == null)
      return;
    Platform.GraphicsTierChanged(graphicsTier);
  }

  public static event Platform.GraphicsTierChangedDelegate GraphicsTierChanged;

  public static int GetMaximumShaderLOD(Platform.GraphicsTiers graphicsTier)
  {
    switch (graphicsTier)
    {
      case Platform.GraphicsTiers.VeryLow:
        return 700;
      case Platform.GraphicsTiers.Low:
        return 800;
      case Platform.GraphicsTiers.Medium:
        return 900;
      case Platform.GraphicsTiers.High:
        return 1000;
      default:
        return int.MaxValue;
    }
  }

  public virtual bool IsSpriteScalingApplied => false;

  public virtual float SpriteScalingFactor => 1f;

  public virtual bool WillDisplayControllerSettings => true;

  public virtual bool WillDisplayKeyboardSettings => true;

  public virtual bool WillDisplayQuitButton => true;

  public virtual bool IsControllerImplicit => false;

  public virtual bool IsMouseSupported => true;

  public virtual bool WillEverPauseOnControllerDisconnected => false;

  public virtual bool IsPausingOnControllerDisconnected => false;

  public abstract Platform.AcceptRejectInputStyles AcceptRejectInputStyle { get; }

  public static event Platform.AcceptRejectInputStyleChangedDelegate AcceptRejectInputStyleChanged;

  public Platform.MenuActions GetMenuAction(
    bool menuSubmitInput,
    bool menuCancelInput,
    bool jumpInput,
    bool attackInput,
    bool castInput)
  {
    bool controllerImplicit = this.IsControllerImplicit;
    if (controllerImplicit)
    {
      if (menuSubmitInput)
        return Platform.MenuActions.Submit;
      if (menuCancelInput)
        return Platform.MenuActions.Cancel;
    }
    switch (this.AcceptRejectInputStyle)
    {
      case Platform.AcceptRejectInputStyles.NonJapaneseStyle:
        if (jumpInput)
          return Platform.MenuActions.Submit;
        if (attackInput | castInput)
          return Platform.MenuActions.Cancel;
        break;
      case Platform.AcceptRejectInputStyles.JapaneseStyle:
        if (castInput)
          return Platform.MenuActions.Submit;
        if (jumpInput | attackInput)
          return Platform.MenuActions.Cancel;
        break;
    }
    if (!controllerImplicit)
    {
      if (menuSubmitInput)
        return Platform.MenuActions.Submit;
      if (menuCancelInput)
        return Platform.MenuActions.Cancel;
    }
    return Platform.MenuActions.None;
  }

  public virtual bool FetchScenesBeforeFade => false;

  public virtual float MaximumLoadDurationForNonCriticalGarbageCollection => 0.0f;

  public virtual int MaximumSceneTransitionsWithoutNonCriticalGarbageCollection => 0;

  public virtual Platform.EngagementRequirements EngagementRequirement
  {
    get => Platform.EngagementRequirements.Invisible;
  }

  public virtual Platform.EngagementStates EngagementState => Platform.EngagementStates.Engaged;

  public virtual bool IsSavingAllowedByEngagement => true;

  public virtual void ClearEngagement()
  {
  }

  public virtual void UpdateWaitingForEngagement()
  {
  }

  public virtual bool CanReEngage => false;

  public virtual string EngagedDisplayName => (string) null;

  public virtual Texture2D EngagedDisplayImage => (Texture2D) null;

  public Platform.IDisengageHandler DisengageHandler => this.disengageHandler;

  public virtual void SetDisengageHandler(Platform.IDisengageHandler disengageHandler)
  {
    this.disengageHandler = disengageHandler;
  }

  public event Platform.OnEngagedDisplayInfoChanged EngagedDisplayInfoChanged;

  public void NotifyEngagedDisplayInfoChanged()
  {
    if (this.EngagedDisplayInfoChanged == null)
      return;
    this.EngagedDisplayInfoChanged();
  }

  public virtual bool IsPlayerPrefsLoaded => true;

  public virtual bool RequiresPreferencesSyncOnEngage => false;

  public static Platform Current => Platform.current;

  protected virtual void Awake() => this.ChangeGraphicsTier(this.InitialGraphicsTier, true);

  protected virtual void OnDestroy()
  {
  }

  protected virtual void Update()
  {
  }

  protected virtual void BecomeCurrent()
  {
    Platform.current = this;
    if (Platform.PlatformBecameCurrent == null)
      return;
    Platform.PlatformBecameCurrent();
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  private static void Init() => Platform.CreatePlatform().BecomeCurrent();

  private static Platform CreatePlatform() => Platform.CreatePlatform<DesktopPlatform>();

  private static Platform CreatePlatform<PlatformTy>() where PlatformTy : Platform
  {
    GameObject target = new GameObject(typeof (PlatformTy).Name);
    PlatformTy platform = target.AddComponent<PlatformTy>();
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
    return (Platform) platform;
  }

  protected static bool IsPlatformSimulationEnabled => false;

  public static bool orig_IsSaveSlotIndexValid(int slotIndex) => slotIndex >= 0 && slotIndex < 5;

  protected string orig_GetSaveSlotFileName(int slotIndex, Platform.SaveSlotFileNameUsage usage)
  {
    string saveSlotFileName = slotIndex != 0 ? $"user{slotIndex}.dat" : "user.dat";
    switch (usage)
    {
      case Platform.SaveSlotFileNameUsage.Backup:
        saveSlotFileName += ".bak";
        break;
      case Platform.SaveSlotFileNameUsage.BackupMarkedForDeletion:
        saveSlotFileName += ".del";
        break;
    }
    return saveSlotFileName;
  }

  protected enum SaveSlotFileNameUsage
  {
    Primary,
    Backup,
    BackupMarkedForDeletion,
  }

  public interface ISharedData
  {
    bool HasKey(string key);

    void DeleteKey(string key);

    void DeleteAll();

    bool GetBool(string key, bool def);

    void SetBool(string key, bool val);

    int GetInt(string key, int def);

    void SetInt(string key, int val);

    float GetFloat(string key, float def);

    void SetFloat(string key, float val);

    string GetString(string key, string def);

    void SetString(string key, string val);

    void Save();
  }

  public delegate void AchievementsFetchedDelegate();

  public enum GraphicsTiers
  {
    VeryLow,
    Low,
    Medium,
    High,
  }

  public delegate void GraphicsTierChangedDelegate(Platform.GraphicsTiers graphicsTier);

  public enum AcceptRejectInputStyles
  {
    NonJapaneseStyle,
    JapaneseStyle,
  }

  public delegate void AcceptRejectInputStyleChangedDelegate();

  public enum MenuActions
  {
    None,
    Submit,
    Cancel,
  }

  public enum EngagementRequirements
  {
    Invisible,
    MustDisplay,
  }

  public enum EngagementStates
  {
    NotEngaged,
    EngagePending,
    Engaged,
  }

  public interface IDisengageHandler
  {
    void OnDisengage(Action next);
  }

  public delegate void OnEngagedDisplayInfoChanged();
}
