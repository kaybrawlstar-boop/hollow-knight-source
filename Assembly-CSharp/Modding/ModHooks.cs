// Decompiled with JetBrains decompiler
// Type: Modding.ModHooks
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using HutongGames.PlayMaker;
using JetBrains.Annotations;
using Modding.Delegates;
using Modding.Patches;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Modding;

/// <summary>Class to hook into various events for the game.</summary>
[PublicAPI]
public class ModHooks
{
  private const int _modVersion = 77;
  private static readonly string SettingsPath = Path.Combine(Application.persistentDataPath, "ModdingApi.GlobalSettings.json");
  private static ModHooks _instance;
  /// <summary>Dictionary of mods and their version #s</summary>
  public static readonly Dictionary<string, string> LoadedModsWithVersions = new Dictionary<string, string>();
  private static Console _console;
  /// <summary>The Version of the Modding API</summary>
  public static string ModVersion;
  /// <summary>Version of the Game</summary>
  public static GameVersionData version;

  /// <summary>A map of mods to their built menu screens.</summary>
  public static ReadOnlyDictionary<IMod, MenuScreen> BuiltModMenuScreens
  {
    get
    {
      return new ReadOnlyDictionary<IMod, MenuScreen>((IDictionary<IMod, MenuScreen>) ModListMenu.ModScreens);
    }
  }

  /// <summary>The global ModHooks settings.</summary>
  public static ModHooksGlobalSettings GlobalSettings { get; private set; } = new ModHooksGlobalSettings();

  /// <summary>Current instance of Modhooks.</summary>
  [Obsolete("All members of ModHooks are now static, use the type name instead.")]
  public static ModHooks Instance
  {
    get
    {
      if (ModHooks._instance != null)
        return ModHooks._instance;
      ModHooks._instance = new ModHooks();
      return ModHooks._instance;
    }
  }

  /// <summary>
  ///     Called whenever localization specific strings are requested
  /// </summary>
  /// <see cref="T:Modding.Delegates.LanguageGetProxy" />
  /// <remarks>N/A</remarks>
  public static event LanguageGetProxy LanguageGetHook;

  /// <summary>Called whenever game tries to show cursor</summary>
  public static event Action CursorHook;

  /// <summary>
  ///     Called whenever a new gameobject is created with a collider and playmaker2d
  /// </summary>
  /// <remarks>PlayMakerUnity2DProxy.Start</remarks>
  public static event Action<GameObject> ColliderCreateHook;

  /// <summary>
  ///     Called whenever game tries to create a new gameobject.  This happens often, care should be taken.
  /// </summary>
  public static event Func<GameObject, GameObject> ObjectPoolSpawnHook;

  /// <summary>Called when the game is fully closed</summary>
  /// <remarks>GameManager.OnApplicationQuit</remarks>
  public static event Action ApplicationQuitHook;

  /// <summary>
  /// Called whenever a HitInstance is created. Overrides hit.
  /// </summary>
  /// <see cref="T:Modding.Delegates.HitInstanceHandler" />
  public static event HitInstanceHandler HitInstanceHook;

  /// <summary>
  ///     Called when a SceneManager calls DrawBlackBorders and creates boarders for a scene. You may use or modify the
  ///     bounds of an area of the scene with these.
  /// </summary>
  /// <remarks>SceneManager.DrawBlackBorders</remarks>
  public static event Action<List<GameObject>> DrawBlackBordersHook;

  /// <summary>
  ///     Called when an enemy is enabled. Check this isDead flag to see if they're already dead. If you return true, this
  ///     will mark the enemy as already dead on load. Default behavior is to return the value inside "isAlreadyDead".
  /// </summary>
  /// <see cref="T:Modding.Delegates.OnEnableEnemyHandler" />
  /// <remarks>HealthManager.CheckPersistence</remarks>
  public static event OnEnableEnemyHandler OnEnableEnemyHook;

  /// <summary>
  ///     Called when an enemy recieves a death event. It looks like this event may be called multiple times on an enemy, so
  ///     check "eventAlreadyRecieved" to see if the event has been fired more than once.
  /// </summary>
  /// <see cref="T:Modding.Delegates.OnReceiveDeathEventHandler" />
  /// <remarks>EnemyDeathEffects.RecieveDeathEvent</remarks>
  public static event OnReceiveDeathEventHandler OnReceiveDeathEventHook;

  /// <summary>
  ///     Called when an enemy dies and a journal kill is recorded. You may use the "playerDataName" string or one of the
  ///     additional pre-formatted player data strings to look up values in playerData.
  /// </summary>
  /// <see cref="T:Modding.Delegates.RecordKillForJournalHandler" />
  /// <remarks>EnemyDeathEffects.OnRecordKillForJournal</remarks>
  public static event RecordKillForJournalHandler RecordKillForJournalHook;

  /// <summary>
  ///     Called when anything in the game tries to set a bool in player data
  /// </summary>
  /// <example>
  /// <code>
  /// public int KillCount { get; set; }
  /// 
  /// ModHooks.Instance.SetPlayerBoolHook += SetBool;
  /// 
  /// /*
  ///  * This uses the bool set to trigger a death, killing the player
  ///  * as well as preventing them from picking up dash, which could be used
  ///  * in something like a dashless mod.
  ///  *
  ///  * We are also able to use SetBool for counting things, as it is often
  ///  * called every time sometthing happens, regardless of the value
  ///  * this can be seen in our check for "killedMageLord", which counts the
  ///  * number of times the player kills Soul Master with the mod on.
  ///  */
  /// bool SetBool(string name, bool orig) {
  ///     switch (name) {
  ///         case "hasDash":
  ///             var hc = HeroController.instance;
  /// 
  ///             // Kill the player
  ///             hc.StartCoroutine(hc.Die());
  /// 
  ///             // Prevent dash from being picked up
  ///             return false;
  ///         case "killedMageLord":
  ///             // Just increment the counter.
  ///             KillCount++;
  /// 
  ///             // We could also do something like award them geo for each kill
  ///             // And despite being a set, this would trigger on *every* kill
  ///             HeroController.instance.AddGeo(300);
  /// 
  ///             // Not changing the value.
  ///             return orig;
  ///         default:
  ///             return orig;
  ///     }
  /// }
  /// </code>
  /// </example>
  /// <see cref="T:Modding.Delegates.SetBoolProxy" />
  /// <remarks>PlayerData.SetBool</remarks>
  public static event SetBoolProxy SetPlayerBoolHook;

  /// <summary>
  ///     Called when anything in the game tries to get a bool from player data
  /// </summary>
  /// <example>
  /// <code>
  /// ModHooks.GetPlayerBoolHook += GetBool;
  /// 
  /// // In this example, we always give the player dash, and
  /// // leave other bools as-is.
  /// bool? GetBool(string name, bool orig) {
  ///     return name == "canDash" ? true : orig;
  /// }
  /// </code>
  /// </example>
  /// <see cref="T:Modding.Delegates.GetBoolProxy" />
  /// <remarks>PlayerData.GetBool</remarks>
  public static event GetBoolProxy GetPlayerBoolHook;

  /// <summary>
  ///     Called when anything in the game tries to set an int in player data
  /// </summary>
  /// <example>
  /// <code>
  /// ModHooks.Instance.SetPlayerIntHook += SetInt;
  /// 
  /// int? SetInt(string name, int orig) {
  ///      // We could do something every time the player
  ///      // receives or loses geo.
  ///     if (name == "geo") {
  ///         // Let's give the player soul if they *gain* geo
  ///         if (PlayerData.instance.geo &lt; orig) {
  ///             PlayerData.instance.AddMPChargeSpa(10);
  ///         }
  ///     }
  /// 
  ///     // In this case, we aren't changing the value being set
  ///     // at all, so we just leave the value as the original for everything.
  ///     return orig;
  /// }
  /// </code>
  /// </example>
  /// <see cref="T:Modding.Delegates.SetIntProxy" />
  /// <remarks>PlayerData.SetInt</remarks>
  public static event SetIntProxy SetPlayerIntHook;

  /// <summary>
  ///     Called when anything in the game tries to get an int from player data
  /// </summary>
  /// <see cref="T:Modding.Delegates.GetIntProxy" />
  /// <example>
  /// <code>
  /// ModHooks.GetPlayerIntHook += GetInt;
  /// 
  /// // This overrides the number of charm slots we have to 999,
  /// // effectively giving us infinite charm notches.
  /// // We ignore any other GetInt calls.
  /// int? GetInt(string name, int orig) {
  ///     return name == "charmSlots" ? 999 : orig;
  /// }
  /// </code>
  /// </example>
  /// <see cref="T:Modding.Delegates.GetIntProxy" />
  /// <remarks>PlayerData.GetInt</remarks>
  public static event GetIntProxy GetPlayerIntHook;

  /// <summary>
  ///     Called when anything in the game tries to set a float in player data
  /// </summary>
  /// <see cref="T:Modding.Delegates.SetFloatProxy" />
  /// <remarks>PlayerData.SetFloat</remarks>
  public static event SetFloatProxy SetPlayerFloatHook;

  /// <summary>
  ///     Called when anything in the game tries to get a float from player data
  /// </summary>
  /// <see cref="T:Modding.Delegates.GetFloatProxy" />
  /// <remarks>PlayerData.GetFloat</remarks>
  public static event GetFloatProxy GetPlayerFloatHook;

  /// <summary>
  ///     Called when anything in the game tries to set a string in player data
  /// </summary>
  /// <see cref="T:Modding.Delegates.SetStringProxy" />
  /// <remarks>PlayerData.SetString</remarks>
  public static event SetStringProxy SetPlayerStringHook;

  /// <summary>
  ///     Called when anything in the game tries to get a string from player data
  /// </summary>
  /// <see cref="T:Modding.Delegates.GetStringProxy" />
  /// <remarks>PlayerData.GetString</remarks>
  public static event GetStringProxy GetPlayerStringHook;

  /// <summary>
  ///     Called when anything in the game tries to set a Vector3 in player data
  /// </summary>
  /// <see cref="T:Modding.Delegates.SetVector3Proxy" />
  /// <remarks>PlayerData.SetVector3</remarks>
  public static event SetVector3Proxy SetPlayerVector3Hook;

  /// <summary>
  ///     Called when anything in the game tries to get a Vector3 from player data
  /// </summary>
  /// <see cref="T:Modding.Delegates.GetVector3Proxy" />
  /// <remarks>PlayerData.GetVector3</remarks>
  public static event GetVector3Proxy GetPlayerVector3Hook;

  /// <summary>
  ///     Called when anything in the game tries to set a generic variable in player data
  /// </summary>
  /// <see cref="T:Modding.Delegates.SetVariableProxy" />
  /// <remarks>PlayerData.SetVariable</remarks>
  public static event SetVariableProxy SetPlayerVariableHook;

  /// <summary>
  ///     Called when anything in the game tries to get a generic variable from player data
  /// </summary>
  /// <see cref="T:Modding.Delegates.GetVariableProxy" />
  /// <remarks>PlayerData.GetVariable</remarks>
  [PublicAPI]
  public static event GetVariableProxy GetPlayerVariableHook;

  /// <summary>Called whenever blue health is updated</summary>
  public static event Func<int> BlueHealthHook;

  /// <summary>Called when health is taken from the player</summary>
  /// <remarks>HeroController.TakeHealth</remarks>
  public static event TakeHealthProxy TakeHealthHook;

  /// <summary>
  ///     Called when damage is dealt to the player, at the start of the take damage function.
  /// </summary>
  /// <see cref="T:Modding.Delegates.TakeDamageProxy" />
  /// <remarks>HeroController.TakeDamage</remarks>
  public static event TakeDamageProxy TakeDamageHook;

  /// <summary>
  ///     Called in the take damage function, immediately before applying damage (just before checking overcharm)
  /// </summary>
  /// <see cref="T:Modding.Delegates.AfterTakeDamageHandler" />
  public static event AfterTakeDamageHandler AfterTakeDamageHook;

  /// <summary>Called when the player dies</summary>
  /// <remarks>GameManager.PlayerDead</remarks>
  public static event Action BeforePlayerDeadHook;

  /// <summary>Called after the player dies</summary>
  /// <remarks>GameManager.PlayerDead</remarks>
  public static event Action AfterPlayerDeadHook;

  /// <summary>Called whenever the player attacks</summary>
  /// <remarks>HeroController.Attack</remarks>
  public static event Action<AttackDirection> AttackHook;

  /// <summary>Called at the start of the DoAttack function</summary>
  public static event Action DoAttackHook;

  /// <summary>Called at the end of the attack function</summary>
  /// <remarks>HeroController.Attack</remarks>
  public static event Action<AttackDirection> AfterAttackHook;

  /// <summary>Called whenever nail strikes something</summary>
  /// <see cref="T:Modding.Delegates.SlashHitHandler" />
  public static event SlashHitHandler SlashHitHook;

  /// <summary>Called after player values for charms have been set</summary>
  /// <see cref="T:Modding.Delegates.CharmUpdateHandler" />
  /// <remarks>HeroController.CharmUpdate</remarks>
  public static event CharmUpdateHandler CharmUpdateHook;

  /// <summary>Called whenever the hero updates</summary>
  /// <remarks>HeroController.Update</remarks>
  public static event Action HeroUpdateHook;

  /// <summary>
  ///     Called whenever the player heals, overrides health added.
  /// </summary>
  /// <remarks>PlayerData.health</remarks>
  public static event Func<int, int> BeforeAddHealthHook;

  /// <summary>
  ///     Called whenever focus cost is calculated, allows a focus cost multiplier.
  /// </summary>
  public static event Func<float> FocusCostHook;

  /// <summary>Called when Hero recovers Soul from hitting enemies</summary>
  /// <returns>The amount of soul to recover</returns>
  public static event Func<int, int> SoulGainHook;

  /// <summary>Called during dash function to change velocity</summary>
  /// <returns>A changed vector.</returns>
  /// <remarks>HeroController.Dash</remarks>
  public static event Func<Vector2, Vector2> DashVectorHook;

  /// <summary>
  ///     Called whenever the dash key is pressed.
  ///     Returns whether or not to override normal dash functionality - if true, preventing a normal dash
  /// </summary>
  /// <remarks>HeroController.LookForQueueInput</remarks>
  public static event Func<bool> DashPressedHook;

  /// <summary>Called directly after a save has been loaded</summary>
  /// <remarks>GameManager.LoadGame</remarks>
  public static event Action<int> SavegameLoadHook;

  /// <summary>Called directly after a save has been saved</summary>
  /// <remarks>GameManager.SaveGame</remarks>
  public static event Action<int> SavegameSaveHook;

  /// <summary>Called whenever a new game is started</summary>
  /// <remarks>GameManager.LoadFirstScene</remarks>
  public static event Action NewGameHook;

  /// <summary>Called before a save file is deleted</summary>
  /// <remarks>GameManager.ClearSaveFile</remarks>
  public static event Action<int> SavegameClearHook;

  /// <summary>
  ///     Called directly after a save has been loaded.  Allows for accessing SaveGame instance.
  /// </summary>
  /// <remarks>GameManager.LoadGame</remarks>
  public static event Action<SaveGameData> AfterSavegameLoadHook;

  /// <summary>
  ///     Called directly before save has been saved to allow for changes to the data before persisted.
  /// </summary>
  /// <remarks>GameManager.SaveGame</remarks>
  public static event Action<SaveGameData> BeforeSavegameSaveHook;

  /// <summary>
  ///     Overrides the filename to load for a given slot.  Return null to use vanilla names.
  /// </summary>
  public static event Func<int, string> GetSaveFileNameHook;

  /// <summary>Called after a game has been cleared from a slot.</summary>
  public static event Action<int> AfterSaveGameClearHook;

  internal static event Action<ModSavegameData> SaveLocalSettings;

  internal static event Action<ModSavegameData> LoadLocalSettings;

  /// <summary>Called after a new Scene has been loaded</summary>
  /// <remarks>N/A</remarks>
  public static event Action<string> SceneChanged;

  /// <summary>
  ///     Called right before a scene gets loaded, can change which scene gets loaded
  /// </summary>
  /// <remarks>N/A</remarks>
  public static event Func<string, string> BeforeSceneLoadHook;

  private static event Action _finishedLoadingModsHook;

  /// <summary>
  /// Event invoked when mods have finished loading. If modloading has already finished, subscribers will be invoked immediately.
  /// </summary>
  public static event Action FinishedLoadingModsHook
  {
    add
    {
      ModHooks._finishedLoadingModsHook += value;
      if (!ModLoader.LoadState.HasFlag((Enum) ModLoader.ModLoadState.Loaded))
        return;
      try
      {
        value();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    remove => ModHooks._finishedLoadingModsHook -= value;
  }

  static ModHooks()
  {
    GameVersion gameVersion;
    try
    {
      string[] strArray = "1.5.78.11833".Split('.');
      gameVersion.major = Convert.ToInt32(strArray[0]);
      gameVersion.minor = Convert.ToInt32(strArray[1]);
      gameVersion.revision = Convert.ToInt32(strArray[2]);
      gameVersion.package = Convert.ToInt32(strArray[3]);
    }
    catch (Exception ex)
    {
      gameVersion.major = 0;
      gameVersion.minor = 0;
      gameVersion.revision = 0;
      gameVersion.package = 0;
      Logger.APILogger.LogError("Failed obtaining game version:\n" + ex?.ToString());
    }
    ModHooks.version = new GameVersionData()
    {
      gameVersion = gameVersion
    };
    ModHooks.ModVersion = $"{ModHooks.version.GetGameVersionString()}-{77.ToString()}";
    ModHooks.FinishedLoadingModsHook += (Action) (() => ModHooks.ApplicationQuitHook += new Action(ModHooks.SaveGlobalSettings));
  }

  internal static void LoadGlobalSettings()
  {
    try
    {
      if (!File.Exists(ModHooks.SettingsPath))
        return;
      Logger.APILogger.Log("Loading Global Settings");
      using (FileStream fileStream = File.OpenRead(ModHooks.SettingsPath))
      {
        using (StreamReader streamReader = new StreamReader((Stream) fileStream))
        {
          ModHooksGlobalSettings hooksGlobalSettings = JsonConvert.DeserializeObject<ModHooksGlobalSettings>(streamReader.ReadToEnd(), new JsonSerializerSettings()
          {
            ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
            TypeNameHandling = TypeNameHandling.Auto,
            ObjectCreationHandling = ObjectCreationHandling.Replace,
            Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
          });
          if (hooksGlobalSettings == null)
            return;
          ModHooks.GlobalSettings = hooksGlobalSettings;
          Logger.SetLogLevel(ModHooks.GlobalSettings.LoggingLevel);
          Logger.SetUseShortLogLevel(ModHooks.GlobalSettings.ShortLoggingLevel);
          Logger.SetIncludeTimestampt(ModHooks.GlobalSettings.IncludeTimestamps);
        }
      }
    }
    catch (Exception ex)
    {
      Logger.APILogger.LogError((object) ex);
    }
  }

  internal static void SaveGlobalSettings()
  {
    try
    {
      Logger.APILogger.Log("Saving Global Settings");
      ModHooksGlobalSettings globalSettings = ModHooks.GlobalSettings;
      if (globalSettings == null)
        return;
      globalSettings.ModEnabledSettings = new Dictionary<string, bool>();
      foreach (ModLoader.ModInstance modInstance in ModLoader.ModInstances)
      {
        if (modInstance.Mod is ITogglableMod && !modInstance.Error.HasValue)
          globalSettings.ModEnabledSettings.Add(modInstance.Name, modInstance.Enabled);
      }
      if (File.Exists(ModHooks.SettingsPath + ".bak"))
        File.Delete(ModHooks.SettingsPath + ".bak");
      if (File.Exists(ModHooks.SettingsPath))
        File.Move(ModHooks.SettingsPath, ModHooks.SettingsPath + ".bak");
      using (FileStream fileStream = File.Create(ModHooks.SettingsPath))
      {
        using (StreamWriter streamWriter = new StreamWriter((Stream) fileStream))
          streamWriter.Write(JsonConvert.SerializeObject((object) globalSettings, Formatting.Indented, new JsonSerializerSettings()
          {
            ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
            TypeNameHandling = TypeNameHandling.Auto,
            Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
          }));
      }
    }
    catch (Exception ex)
    {
      Logger.APILogger.LogError((object) ex);
    }
  }

  internal static void LogConsole(string message, LogLevel level)
  {
    try
    {
      if (!ModHooks.GlobalSettings.ShowDebugLogInGame)
        return;
      if ((UnityEngine.Object) ModHooks._console == (UnityEngine.Object) null)
      {
        GameObject target = new GameObject();
        UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
        ModHooks._console = target.AddComponent<Console>();
      }
      ModHooks._console.AddText(message, level);
    }
    catch (Exception ex)
    {
      Debug.LogException((Exception) ex);
    }
  }

  /// <summary>
  ///     Called whenever localization specific strings are requested
  /// </summary>
  /// <remarks>N/A</remarks>
  internal static string LanguageGet(string key, string sheet)
  {
    string orig = Language.Language.GetInternal(key, sheet);
    if (ModHooks.LanguageGetHook == null)
      return orig;
    foreach (LanguageGetProxy invocation in ModHooks.LanguageGetHook.GetInvocationList())
    {
      try
      {
        orig = invocation(key, sheet, orig);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return orig;
  }

  /// <summary>Called whenever game tries to show cursor</summary>
  internal static void OnCursor(GameManager gm)
  {
    Cursor.lockState = CursorLockMode.None;
    if (ModHooks.CursorHook != null)
      ModHooks.CursorHook();
    else if (gm.isPaused)
      Cursor.visible = true;
    else
      Cursor.visible = false;
  }

  /// <summary>
  ///     Called whenever a new gameobject is created with a collider and playmaker2d
  /// </summary>
  /// <remarks>PlayMakerUnity2DProxy.Start</remarks>
  internal static void OnColliderCreate(GameObject go)
  {
    Logger.APILogger.LogFine("OnColliderCreate Invoked");
    if (ModHooks.ColliderCreateHook == null)
      return;
    foreach (Action<GameObject> invocation in ModHooks.ColliderCreateHook.GetInvocationList())
    {
      try
      {
        invocation(go);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called whenever game tries to show cursor</summary>
  internal static GameObject OnObjectPoolSpawn(GameObject go)
  {
    if (ModHooks.ObjectPoolSpawnHook == null)
      return go;
    foreach (Func<GameObject, GameObject> invocation in ModHooks.ObjectPoolSpawnHook.GetInvocationList())
    {
      try
      {
        go = invocation(go);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return go;
  }

  /// <summary>Called when the game is fully closed</summary>
  /// <remarks>GameManager.OnApplicationQuit</remarks>
  internal static void OnApplicationQuit()
  {
    Logger.APILogger.LogFine("OnApplicationQuit Invoked");
    if (ModHooks.ApplicationQuitHook == null)
      return;
    foreach (Action invocation in ModHooks.ApplicationQuitHook.GetInvocationList())
    {
      try
      {
        invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>
  ///     Called whenever a HitInstance is created. Overrides normal functionality
  /// </summary>
  /// <remarks>HutongGames.PlayMaker.Actions.TakeDamage</remarks>
  internal static HitInstance OnHitInstanceBeforeHit(Fsm owner, HitInstance hit)
  {
    Logger.APILogger.LogFine("OnHitInstance Invoked");
    if (ModHooks.HitInstanceHook == null)
      return hit;
    foreach (HitInstanceHandler invocation in ModHooks.HitInstanceHook.GetInvocationList())
    {
      try
      {
        hit = invocation(owner, hit);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return hit;
  }

  internal static void OnDrawBlackBorders(List<GameObject> borders)
  {
    Logger.APILogger.LogFine("OnDrawBlackBorders Invoked");
    if (ModHooks.DrawBlackBordersHook == null)
      return;
    foreach (Action<List<GameObject>> invocation in ModHooks.DrawBlackBordersHook.GetInvocationList())
    {
      try
      {
        invocation(borders);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  internal static bool OnEnableEnemy(GameObject enemy, bool isAlreadyDead)
  {
    Logger.APILogger.LogFine("OnEnableEnemy Invoked");
    if (ModHooks.OnEnableEnemyHook == null)
      return isAlreadyDead;
    foreach (OnEnableEnemyHandler invocation in ModHooks.OnEnableEnemyHook.GetInvocationList())
    {
      try
      {
        isAlreadyDead = invocation(enemy, isAlreadyDead);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return isAlreadyDead;
  }

  internal static void OnRecieveDeathEvent(
    EnemyDeathEffects enemyDeathEffects,
    bool eventAlreadyRecieved,
    ref float? attackDirection,
    ref bool resetDeathEvent,
    ref bool spellBurn,
    ref bool isWatery)
  {
    Logger.APILogger.LogFine("OnRecieveDeathEvent Invoked");
    if (ModHooks.OnReceiveDeathEventHook == null)
      return;
    foreach (OnReceiveDeathEventHandler invocation in ModHooks.OnReceiveDeathEventHook.GetInvocationList())
    {
      try
      {
        invocation(enemyDeathEffects, eventAlreadyRecieved, ref attackDirection, ref resetDeathEvent, ref spellBurn, ref isWatery);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  internal static void OnRecordKillForJournal(
    EnemyDeathEffects enemyDeathEffects,
    string playerDataName,
    string killedBoolPlayerDataLookupKey,
    string killCountIntPlayerDataLookupKey,
    string newDataBoolPlayerDataLookupKey)
  {
    Logger.APILogger.LogFine("RecordKillForJournal Invoked");
    if (ModHooks.RecordKillForJournalHook == null)
      return;
    foreach (RecordKillForJournalHandler invocation in ModHooks.RecordKillForJournalHook.GetInvocationList())
    {
      try
      {
        invocation(enemyDeathEffects, playerDataName, killedBoolPlayerDataLookupKey, killCountIntPlayerDataLookupKey, newDataBoolPlayerDataLookupKey);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  internal static void SetPlayerBool(string target, bool orig, PlayerData pd)
  {
    bool orig1 = orig;
    if (ModHooks.SetPlayerBoolHook != null)
    {
      foreach (SetBoolProxy invocation in ModHooks.SetPlayerBoolHook.GetInvocationList())
      {
        try
        {
          orig1 = invocation(target, orig1);
        }
        catch (Exception ex)
        {
          Logger.APILogger.LogError((object) ex);
        }
      }
    }
    pd.SetBoolInternal(target, orig1);
  }

  internal static bool GetPlayerBool(string target, PlayerData pd)
  {
    bool orig = pd.GetBoolInternal(target);
    if (ModHooks.GetPlayerBoolHook == null)
      return orig;
    foreach (GetBoolProxy invocation in ModHooks.GetPlayerBoolHook.GetInvocationList())
    {
      try
      {
        orig = invocation(target, orig);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return orig;
  }

  internal static void SetPlayerInt(string target, int orig, PlayerData pd)
  {
    int orig1 = orig;
    if (ModHooks.SetPlayerIntHook != null)
    {
      foreach (SetIntProxy invocation in ModHooks.SetPlayerIntHook.GetInvocationList())
      {
        try
        {
          orig1 = invocation(target, orig1);
        }
        catch (Exception ex)
        {
          Logger.APILogger.LogError((object) ex);
        }
      }
    }
    pd.SetIntInternal(target, orig1);
  }

  internal static int GetPlayerInt(string target, PlayerData pd)
  {
    int orig = pd.GetIntInternal(target);
    if (ModHooks.GetPlayerIntHook == null)
      return orig;
    foreach (GetIntProxy invocation in ModHooks.GetPlayerIntHook.GetInvocationList())
    {
      try
      {
        orig = invocation(target, orig);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return orig;
  }

  internal static void SetPlayerFloat(string target, float orig, PlayerData pd)
  {
    float orig1 = orig;
    if (ModHooks.SetPlayerFloatHook != null)
    {
      foreach (SetFloatProxy invocation in ModHooks.SetPlayerFloatHook.GetInvocationList())
      {
        try
        {
          orig1 = invocation(target, orig1);
        }
        catch (Exception ex)
        {
          Logger.APILogger.LogError((object) ex);
        }
      }
    }
    pd.SetFloatInternal(target, orig1);
  }

  internal static float GetPlayerFloat(string target, PlayerData pd)
  {
    float orig = pd.GetFloatInternal(target);
    if (ModHooks.GetPlayerFloatHook == null)
      return orig;
    foreach (GetFloatProxy invocation in ModHooks.GetPlayerFloatHook.GetInvocationList())
    {
      try
      {
        orig = invocation(target, orig);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return orig;
  }

  internal static void SetPlayerString(string target, string orig, PlayerData pd)
  {
    string res = orig;
    if (ModHooks.SetPlayerStringHook != null)
    {
      foreach (SetStringProxy invocation in ModHooks.SetPlayerStringHook.GetInvocationList())
      {
        try
        {
          res = invocation(target, res);
        }
        catch (Exception ex)
        {
          Logger.APILogger.LogError((object) ex);
        }
      }
    }
    pd.SetStringInternal(target, res);
  }

  internal static string GetPlayerString(string target, PlayerData pd)
  {
    string res = pd.GetStringInternal(target);
    if (ModHooks.GetPlayerStringHook == null)
      return res;
    foreach (GetStringProxy invocation in ModHooks.GetPlayerStringHook.GetInvocationList())
    {
      try
      {
        res = invocation(target, res);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return res;
  }

  internal static void SetPlayerVector3(string target, Vector3 orig, PlayerData pd)
  {
    Vector3 orig1 = orig;
    if (ModHooks.SetPlayerVector3Hook != null)
    {
      foreach (SetVector3Proxy invocation in ModHooks.SetPlayerVector3Hook.GetInvocationList())
      {
        try
        {
          orig1 = invocation(target, orig1);
        }
        catch (Exception ex)
        {
          Logger.APILogger.LogError((object) ex);
        }
      }
    }
    pd.SetVector3Internal(target, orig1);
  }

  internal static Vector3 GetPlayerVector3(string target, PlayerData pd)
  {
    Vector3 orig = pd.GetVector3Internal(target);
    if (ModHooks.GetPlayerVector3Hook == null)
      return orig;
    foreach (GetVector3Proxy invocation in ModHooks.GetPlayerVector3Hook.GetInvocationList())
    {
      try
      {
        orig = invocation(target, orig);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return orig;
  }

  internal static void SetPlayerVariable<T>(string target, T orig, PlayerData pd)
  {
    System.Type type = typeof (T);
    if (type == typeof (bool))
      ModHooks.SetPlayerBool(target, (bool) (object) orig, pd);
    else if (type == typeof (int))
      ModHooks.SetPlayerInt(target, (int) (object) orig, pd);
    else if (type == typeof (float))
      ModHooks.SetPlayerFloat(target, (float) (object) orig, pd);
    else if (type == typeof (string))
      ModHooks.SetPlayerString(target, (string) (object) orig, pd);
    else if (type == typeof (Vector3))
    {
      ModHooks.SetPlayerVector3(target, (Vector3) (object) orig, pd);
    }
    else
    {
      T obj = orig;
      if (ModHooks.SetPlayerVariableHook != null)
      {
        foreach (SetVariableProxy invocation in ModHooks.SetPlayerVariableHook.GetInvocationList())
        {
          try
          {
            obj = (T) invocation(type, target, (object) obj);
          }
          catch (Exception ex)
          {
            Logger.APILogger.LogError((object) ex);
          }
        }
      }
      pd.SetVariableInternal<T>(target, obj);
    }
  }

  internal static T GetPlayerVariable<T>(string target, PlayerData pd)
  {
    System.Type type = typeof (T);
    if (type == typeof (bool))
      return (T) (ValueType) ModHooks.GetPlayerBool(target, pd);
    if (type == typeof (int))
      return (T) (ValueType) ModHooks.GetPlayerInt(target, pd);
    if (type == typeof (float))
      return (T) (ValueType) ModHooks.GetPlayerFloat(target, pd);
    if (type == typeof (string))
      return (T) ModHooks.GetPlayerString(target, pd);
    if (type == typeof (Vector3))
      return (T) (ValueType) ModHooks.GetPlayerVector3(target, pd);
    T playerVariable = pd.GetVariableInternal<T>(target);
    if (ModHooks.GetPlayerVariableHook == null)
      return playerVariable;
    foreach (GetVariableProxy invocation in ModHooks.GetPlayerVariableHook.GetInvocationList())
    {
      try
      {
        playerVariable = (T) invocation(type, target, (object) playerVariable);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return playerVariable;
  }

  /// <summary>Called whenever blue health is updated</summary>
  internal static int OnBlueHealth()
  {
    Logger.APILogger.LogFine("OnBlueHealth Invoked");
    int num = 0;
    if (ModHooks.BlueHealthHook == null)
      return num;
    foreach (Func<int> invocation in ModHooks.BlueHealthHook.GetInvocationList())
    {
      try
      {
        num = invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return num;
  }

  /// <summary>Called when health is taken from the player</summary>
  /// <remarks>HeroController.TakeHealth</remarks>
  internal static int OnTakeHealth(int damage)
  {
    Logger.APILogger.LogFine("OnTakeHealth Invoked");
    if (ModHooks.TakeHealthHook == null)
      return damage;
    foreach (TakeHealthProxy invocation in ModHooks.TakeHealthHook.GetInvocationList())
    {
      try
      {
        damage = invocation(damage);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return damage;
  }

  /// <summary>
  ///     Called when damage is dealt to the player, at the start of the take damage function.
  /// </summary>
  /// <remarks>HeroController.TakeDamage</remarks>
  internal static int OnTakeDamage(ref int hazardType, int damage)
  {
    Logger.APILogger.LogFine("OnTakeDamage Invoked");
    if (ModHooks.TakeDamageHook == null)
      return damage;
    foreach (TakeDamageProxy invocation in ModHooks.TakeDamageHook.GetInvocationList())
    {
      try
      {
        damage = invocation(ref hazardType, damage);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return damage;
  }

  /// <summary>
  ///     Called in the take damage function, immediately before applying damage (just before checking overcharm)
  /// </summary>
  internal static int AfterTakeDamage(int hazardType, int damageAmount)
  {
    Logger.APILogger.LogFine("AfterTakeDamage Invoked");
    if (ModHooks.AfterTakeDamageHook == null)
      return damageAmount;
    foreach (AfterTakeDamageHandler invocation in ModHooks.AfterTakeDamageHook.GetInvocationList())
    {
      try
      {
        damageAmount = invocation(hazardType, damageAmount);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return damageAmount;
  }

  /// <summary>
  ///     Called when the player dies (at the beginning of the method)
  /// </summary>
  /// <remarks>GameManager.PlayerDead</remarks>
  internal static void OnBeforePlayerDead()
  {
    Logger.APILogger.LogFine("OnBeforePlayerDead Invoked");
    if (ModHooks.BeforePlayerDeadHook == null)
      return;
    foreach (Action invocation in ModHooks.BeforePlayerDeadHook.GetInvocationList())
    {
      try
      {
        invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>
  ///     Called after the player dies (at the end of the method)
  /// </summary>
  /// <remarks>GameManager.PlayerDead</remarks>
  internal static void OnAfterPlayerDead()
  {
    Logger.APILogger.LogFine("OnAfterPlayerDead Invoked");
    if (ModHooks.AfterPlayerDeadHook == null)
      return;
    foreach (Action invocation in ModHooks.AfterPlayerDeadHook.GetInvocationList())
    {
      try
      {
        invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called whenever the player attacks</summary>
  /// <remarks>HeroController.Attack</remarks>
  internal static void OnAttack(AttackDirection dir)
  {
    Logger.APILogger.LogFine("OnAttack Invoked");
    if (ModHooks.AttackHook == null)
      return;
    foreach (Action<AttackDirection> invocation in ModHooks.AttackHook.GetInvocationList())
    {
      try
      {
        invocation(dir);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called at the start of the DoAttack function</summary>
  internal static void OnDoAttack()
  {
    Logger.APILogger.LogFine("OnDoAttack Invoked");
    if (ModHooks.DoAttackHook == null)
      return;
    foreach (Action invocation in ModHooks.DoAttackHook.GetInvocationList())
    {
      try
      {
        invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called at the end of the attack function</summary>
  /// <remarks>HeroController.Attack</remarks>
  internal static void AfterAttack(AttackDirection dir)
  {
    Logger.APILogger.LogFine("AfterAttack Invoked");
    if (ModHooks.AfterAttackHook == null)
      return;
    foreach (Action<AttackDirection> invocation in ModHooks.AfterAttackHook.GetInvocationList())
    {
      try
      {
        invocation(dir);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called whenever nail strikes something</summary>
  internal static void OnSlashHit(Collider2D otherCollider, GameObject gameObject)
  {
    Logger.APILogger.LogFine("OnSlashHit Invoked");
    if ((UnityEngine.Object) otherCollider == (UnityEngine.Object) null || ModHooks.SlashHitHook == null)
      return;
    foreach (SlashHitHandler invocation in ModHooks.SlashHitHook.GetInvocationList())
    {
      try
      {
        invocation(otherCollider, gameObject);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  internal static void OnCharmUpdate(PlayerData pd, HeroController hc)
  {
    Logger.APILogger.LogFine("OnCharmUpdate Invoked");
    if (ModHooks.CharmUpdateHook == null)
      return;
    foreach (CharmUpdateHandler invocation in ModHooks.CharmUpdateHook.GetInvocationList())
    {
      try
      {
        invocation(pd, hc);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called whenever the hero updates</summary>
  /// <remarks>HeroController.Update</remarks>
  internal static void OnHeroUpdate()
  {
    if (ModHooks.HeroUpdateHook == null)
      return;
    foreach (Action invocation in ModHooks.HeroUpdateHook.GetInvocationList())
    {
      try
      {
        invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called whenever the player heals</summary>
  /// <remarks>PlayerData.health</remarks>
  internal static int BeforeAddHealth(int amount)
  {
    Logger.APILogger.LogFine("BeforeAddHealth Invoked");
    if (ModHooks.BeforeAddHealthHook == null)
      return amount;
    foreach (Func<int, int> invocation in ModHooks.BeforeAddHealthHook.GetInvocationList())
    {
      try
      {
        amount = invocation(amount);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return amount;
  }

  /// <summary>Called whenever focus cost is calculated</summary>
  internal static float OnFocusCost()
  {
    Logger.APILogger.LogFine("OnFocusCost Invoked");
    float num = 1f;
    if (ModHooks.FocusCostHook == null)
      return num;
    foreach (Func<float> invocation in ModHooks.FocusCostHook.GetInvocationList())
    {
      try
      {
        num = invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return num;
  }

  /// <summary>Called when Hero recovers Soul from hitting enemies</summary>
  internal static int OnSoulGain(int num)
  {
    Logger.APILogger.LogFine("OnSoulGain Invoked");
    if (ModHooks.SoulGainHook == null)
      return num;
    foreach (Func<int, int> invocation in ModHooks.SoulGainHook.GetInvocationList())
    {
      try
      {
        num = invocation(num);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return num;
  }

  /// <summary>Called during dash function to change velocity</summary>
  /// <remarks>HeroController.Dash</remarks>
  internal static Vector2 DashVelocityChange(Vector2 change)
  {
    Logger.APILogger.LogFine("DashVelocityChange Invoked");
    if (ModHooks.DashVectorHook == null)
      return change;
    foreach (Func<Vector2, Vector2> invocation in ModHooks.DashVectorHook.GetInvocationList())
    {
      try
      {
        change = invocation(change);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return change;
  }

  /// <summary>
  ///     Called whenever the dash key is pressed. Returns whether or not to override normal dash functionality
  /// </summary>
  /// <remarks>HeroController.LookForQueueInput</remarks>
  internal static bool OnDashPressed()
  {
    Logger.APILogger.LogFine("OnDashPressed Invoked");
    if (ModHooks.DashPressedHook == null)
      return false;
    bool flag = false;
    foreach (Func<bool> invocation in ModHooks.DashPressedHook.GetInvocationList())
    {
      try
      {
        flag |= invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return flag;
  }

  /// <summary>Called directly after a save has been loaded</summary>
  /// <remarks>GameManager.LoadGame</remarks>
  internal static void OnSavegameLoad(int id)
  {
    Logger.APILogger.LogFine("OnSavegameLoad Invoked");
    if (ModHooks.SavegameLoadHook == null)
      return;
    foreach (Action<int> invocation in ModHooks.SavegameLoadHook.GetInvocationList())
    {
      try
      {
        invocation(id);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called directly after a save has been saved</summary>
  /// <remarks>GameManager.SaveGame</remarks>
  internal static void OnSavegameSave(int id)
  {
    Logger.APILogger.LogFine("OnSavegameSave Invoked");
    if (ModHooks.SavegameSaveHook == null)
      return;
    foreach (Action<int> invocation in ModHooks.SavegameSaveHook.GetInvocationList())
    {
      try
      {
        invocation(id);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called whenever a new game is started</summary>
  /// <remarks>GameManager.LoadFirstScene</remarks>
  internal static void OnNewGame()
  {
    Logger.APILogger.LogFine("OnNewGame Invoked");
    if (ModHooks.NewGameHook == null)
      return;
    foreach (Action invocation in ModHooks.NewGameHook.GetInvocationList())
    {
      try
      {
        invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>Called before a save file is deleted</summary>
  /// <remarks>GameManager.ClearSaveFile</remarks>
  internal static void OnSavegameClear(int id)
  {
    Logger.APILogger.LogFine("OnSavegameClear Invoked");
    if (ModHooks.SavegameClearHook == null)
      return;
    foreach (Action<int> invocation in ModHooks.SavegameClearHook.GetInvocationList())
    {
      try
      {
        invocation(id);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>
  ///     Called directly after a save has been loaded.  Allows for accessing SaveGame instance.
  /// </summary>
  /// <remarks>GameManager.LoadGame</remarks>
  internal static void OnAfterSaveGameLoad(SaveGameData data)
  {
    Logger.APILogger.LogFine("OnAfterSaveGameLoad Invoked");
    if (ModHooks.AfterSavegameLoadHook == null)
      return;
    foreach (Action<SaveGameData> invocation in ModHooks.AfterSavegameLoadHook.GetInvocationList())
    {
      try
      {
        invocation(data);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>
  ///     Called directly before save has been saved to allow for changes to the data before persisted.
  /// </summary>
  /// <remarks>GameManager.SaveGame</remarks>
  internal static void OnBeforeSaveGameSave(SaveGameData data)
  {
    Logger.APILogger.LogFine("OnBeforeSaveGameSave Invoked");
    if (ModHooks.BeforeSavegameSaveHook == null)
      return;
    foreach (Action<SaveGameData> invocation in ModHooks.BeforeSavegameSaveHook.GetInvocationList())
    {
      try
      {
        invocation(data);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>
  ///     Overrides the filename to load for a given slot.  Return null to use vanilla names.
  /// </summary>
  internal static string GetSaveFileName(int saveSlot)
  {
    Logger.APILogger.LogFine("GetSaveFileName Invoked");
    if (ModHooks.GetSaveFileNameHook == null)
      return (string) null;
    string saveFileName = (string) null;
    foreach (Func<int, string> invocation in ModHooks.GetSaveFileNameHook.GetInvocationList())
    {
      try
      {
        saveFileName = invocation(saveSlot);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return saveFileName;
  }

  /// <summary>Called after a game has been cleared from a slot.</summary>
  internal static void OnAfterSaveGameClear(int saveSlot)
  {
    Logger.APILogger.LogFine("OnAfterSaveGameClear Invoked");
    if (ModHooks.AfterSaveGameClearHook == null)
      return;
    foreach (Action<int> invocation in ModHooks.AfterSaveGameClearHook.GetInvocationList())
    {
      try
      {
        invocation(saveSlot);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  internal static void OnSaveLocalSettings(ModSavegameData data)
  {
    data.loadedMods = ModHooks.LoadedModsWithVersions;
    Action<ModSavegameData> saveLocalSettings = ModHooks.SaveLocalSettings;
    if (saveLocalSettings == null)
      return;
    saveLocalSettings(data);
  }

  internal static void OnLoadLocalSettings(ModSavegameData data)
  {
    Action<ModSavegameData> loadLocalSettings = ModHooks.LoadLocalSettings;
    if (loadLocalSettings == null)
      return;
    loadLocalSettings(data);
  }

  /// <summary>Called after a new Scene has been loaded</summary>
  /// <remarks>N/A</remarks>
  internal static void OnSceneChanged(string targetScene)
  {
    Logger.APILogger.LogFine("OnSceneChanged Invoked");
    if (ModHooks.SceneChanged == null)
      return;
    foreach (Action<string> invocation in ModHooks.SceneChanged.GetInvocationList())
    {
      try
      {
        invocation(targetScene);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }

  /// <summary>
  ///     Called right before a scene gets loaded, can change which scene gets loaded
  /// </summary>
  /// <remarks>N/A</remarks>
  internal static string BeforeSceneLoad(string sceneName)
  {
    Logger.APILogger.LogFine("BeforeSceneLoad Invoked");
    if (ModHooks.BeforeSceneLoadHook == null)
      return sceneName;
    foreach (Func<string, string> invocation in ModHooks.BeforeSceneLoadHook.GetInvocationList())
    {
      try
      {
        sceneName = invocation(sceneName);
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
    return sceneName;
  }

  /// <summary>Gets a mod instance by name.</summary>
  /// <param name="name">The name of the mod.</param>
  /// <param name="onlyEnabled">Should the method only return the mod if it is enabled.</param>
  /// <param name="allowLoadError">Should the method return the mod even if it had load errors.</param>
  /// <returns></returns>
  public static IMod GetMod(string name, bool onlyEnabled = false, bool allowLoadError = false)
  {
    ModLoader.ModInstance modInstance;
    return !ModLoader.ModInstanceNameMap.TryGetValue(name, out modInstance) || onlyEnabled && !modInstance.Enabled || !allowLoadError && modInstance.Error.HasValue ? (IMod) null : modInstance.Mod;
  }

  /// <summary>Gets a mod instance by type.</summary>
  /// <param name="type">The type of the mod.</param>
  /// <param name="onlyEnabled">Should the method only return the mod if it is enabled.</param>
  /// <param name="allowLoadError">Should the method return the mod even if it had load errors.</param>
  /// <returns></returns>
  public static IMod GetMod(System.Type type, bool onlyEnabled = false, bool allowLoadError = false)
  {
    ModLoader.ModInstance modInstance;
    return !ModLoader.ModInstanceTypeMap.TryGetValue(type, out modInstance) || onlyEnabled && !modInstance.Enabled || !allowLoadError && modInstance.Error.HasValue ? (IMod) null : modInstance.Mod;
  }

  /// <summary>Gets if the mod is currently enabled.</summary>
  /// <param name="mod">The togglable mod to check.</param>
  /// <returns></returns>
  public static bool ModEnabled(ITogglableMod mod) => ModHooks.ModEnabled(mod.GetType());

  /// <summary>Gets if a mod is currently enabled.</summary>
  /// <param name="name">The name of the mod to check.</param>
  /// <returns></returns>
  public static bool ModEnabled(string name)
  {
    ModLoader.ModInstance modInstance;
    return !ModLoader.ModInstanceNameMap.TryGetValue(name, out modInstance) || modInstance.Enabled;
  }

  /// <summary>Gets if a mod is currently enabled.</summary>
  /// <param name="type">The type of the mod to check.</param>
  /// <returns></returns>
  public static bool ModEnabled(System.Type type)
  {
    ModLoader.ModInstance modInstance;
    return !ModLoader.ModInstanceTypeMap.TryGetValue(type, out modInstance) || modInstance.Enabled;
  }

  /// <summary>Returns an iterator over all mods.</summary>
  /// <param name="onlyEnabled">Should the iterator only contain enabled mods.</param>
  /// <param name="allowLoadError">Should the iterator contain mods which have load errors.</param>
  /// <returns></returns>
  public static IEnumerable<IMod> GetAllMods(bool onlyEnabled = false, bool allowLoadError = false)
  {
    return ModLoader.ModInstances.Where<ModLoader.ModInstance>((Func<ModLoader.ModInstance, bool>) (x =>
    {
      if (onlyEnabled && !x.Enabled)
        return false;
      return allowLoadError || !x.Error.HasValue;
    })).Select<ModLoader.ModInstance, IMod>((Func<ModLoader.ModInstance, IMod>) (x => x.Mod));
  }

  internal static void OnFinishedLoadingMods()
  {
    if (ModHooks._finishedLoadingModsHook == null)
      return;
    foreach (Action invocation in ModHooks._finishedLoadingModsHook.GetInvocationList())
    {
      try
      {
        invocation();
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError((object) ex);
      }
    }
  }
}
