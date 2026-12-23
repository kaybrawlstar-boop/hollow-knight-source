// Decompiled with JetBrains decompiler
// Type: Modding.ModLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using Modding.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
namespace Modding;

/// <summary>Handles loading of mods.</summary>
[PublicAPI]
internal static class ModLoader
{
  public static ModLoader.ModLoadState LoadState = ModLoader.ModLoadState.NotStarted;
  private static ModVersionDraw modVersionDraw;

  public static Dictionary<System.Type, ModLoader.ModInstance> ModInstanceTypeMap { get; private set; } = new Dictionary<System.Type, ModLoader.ModInstance>();

  public static Dictionary<string, ModLoader.ModInstance> ModInstanceNameMap { get; private set; } = new Dictionary<string, ModLoader.ModInstance>();

  public static HashSet<ModLoader.ModInstance> ModInstances { get; private set; } = new HashSet<ModLoader.ModInstance>();

  /// <summary>Try to add a ModInstance to the internal dictionaries.</summary>
  /// <param name="ty">The type of the mod.</param>
  /// <param name="mod">The ModInstance.</param>
  /// <returns>True if the ModInstance was successfully added; false otherwise.</returns>
  private static bool TryAddModInstance(System.Type ty, ModLoader.ModInstance mod)
  {
    if (ModLoader.ModInstanceNameMap.ContainsKey(mod.Name))
    {
      Logger.APILogger.LogWarn($"Found multiple mods with name {mod.Name}.");
      mod.Error = new ModLoader.ModErrorState?(ModLoader.ModErrorState.Duplicate);
      ModLoader.ModInstanceNameMap[mod.Name].Error = new ModLoader.ModErrorState?(ModLoader.ModErrorState.Duplicate);
      ModLoader.ModInstanceTypeMap[ty] = mod;
      ModLoader.ModInstances.Add(mod);
      return false;
    }
    ModLoader.ModInstanceTypeMap[ty] = mod;
    ModLoader.ModInstanceNameMap[mod.Name] = mod;
    ModLoader.ModInstances.Add(mod);
    return true;
  }

  /// <summary>
  /// Starts the main loading of all mods.
  /// This loads assemblies, constructs and initializes mods, and creates the mod list menu.<br />
  /// This method should only be called once in the lifetime of the game.
  /// </summary>
  /// <param name="coroutineHolder"></param>
  /// <returns></returns>
  public static IEnumerator LoadModsInit(GameObject coroutineHolder)
  {
    try
    {
      Logger.InitializeFileStream();
    }
    catch (Exception ex)
    {
      Logger.APILogger.LogError((object) ex);
    }
    Logger.APILogger.Log("Starting mod loading");
    string str1;
    switch (SystemInfo.operatingSystemFamily)
    {
      case OperatingSystemFamily.Other:
        str1 = (string) null;
        break;
      case OperatingSystemFamily.MacOSX:
        str1 = Path.Combine(Application.dataPath, "Resources", "Data", "Managed");
        break;
      case OperatingSystemFamily.Windows:
        str1 = Path.Combine(Application.dataPath, "Managed");
        break;
      case OperatingSystemFamily.Linux:
        str1 = Path.Combine(Application.dataPath, "Managed");
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    string path1 = str1;
    if (path1 == null)
    {
      ModLoader.LoadState |= ModLoader.ModLoadState.Loaded;
      UnityEngine.Object.Destroy((UnityEngine.Object) coroutineHolder);
    }
    else
    {
      ModHooks.LoadGlobalSettings();
      Logger.ClearOldModlogs();
      Logger.APILogger.LogDebug("Loading assemblies and constructing mods");
      string str2 = Path.Combine(path1, "Mods");
      string[] files = ((IEnumerable<string>) Directory.GetDirectories(str2)).Except<string>((IEnumerable<string>) new string[1]
      {
        Path.Combine(str2, "Disabled")
      }).SelectMany<string, string>((Func<string, IEnumerable<string>>) (d => (IEnumerable<string>) Directory.GetFiles(d, "*.dll"))).ToArray<string>();
      Logger.APILogger.LogDebug(string.Join(",\n", files));
      AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(Resolve);
      List<Assembly> assemblyList = new List<Assembly>(files.Length);
      foreach (string assemblyFile in files)
      {
        Logger.APILogger.LogDebug($"Loading assembly `{assemblyFile}`");
        try
        {
          assemblyList.Add(Assembly.LoadFrom(assemblyFile));
        }
        catch (FileLoadException ex)
        {
          Logger.APILogger.LogError($"Unable to load assembly - {ex}");
        }
        catch (BadImageFormatException ex)
        {
          Logger.APILogger.LogError($"Assembly is bad image. {ex}");
        }
        catch (PathTooLongException ex)
        {
          Logger.APILogger.LogError("Unable to load, path to dll is too long!");
        }
      }
      foreach (Assembly asm in assemblyList)
      {
        Logger.APILogger.LogDebug($"Loading mods in assembly `{asm.FullName}`");
        bool flag = false;
        try
        {
          foreach (System.Type ty in asm.GetTypesSafely())
          {
            if (ty.IsClass && !ty.IsAbstract && ty.IsSubclassOf(typeof (Mod)))
            {
              flag = true;
              Logger.APILogger.LogDebug($"Constructing mod `{ty.FullName}`");
              try
              {
                if (ty.GetConstructor(System.Type.EmptyTypes)?.Invoke(Array.Empty<object>()) is Mod mod)
                  ModLoader.TryAddModInstance(ty, new ModLoader.ModInstance()
                  {
                    Mod = (IMod) mod,
                    Enabled = false,
                    Error = new ModLoader.ModErrorState?(),
                    Name = mod.GetName()
                  });
              }
              catch (Exception ex)
              {
                Logger.APILogger.LogError((object) ex);
                ModLoader.TryAddModInstance(ty, new ModLoader.ModInstance()
                {
                  Mod = (IMod) null,
                  Enabled = false,
                  Error = new ModLoader.ModErrorState?(ModLoader.ModErrorState.Construct),
                  Name = ty.Name
                });
              }
            }
          }
        }
        catch (Exception ex)
        {
          Logger.APILogger.LogError((object) ex);
        }
        if (!flag)
        {
          AssemblyName name = asm.GetName();
          Logger.APILogger.Log($"Assembly {name.Name} ({name.Version}) loaded with 0 mods");
        }
      }
      List<string> scenes = new List<string>();
      for (int buildIndex = 0; buildIndex < SceneManager.sceneCountInBuildSettings; ++buildIndex)
      {
        string pathByBuildIndex = SceneUtility.GetScenePathByBuildIndex(buildIndex);
        scenes.Add(Path.GetFileNameWithoutExtension(pathByBuildIndex));
      }
      ModLoader.ModInstance[] orderedMods = ModLoader.ModInstanceTypeMap.Values.OrderBy<ModLoader.ModInstance, int>((Func<ModLoader.ModInstance, int>) (x =>
      {
        IMod mod = x.Mod;
        return mod == null ? 0 : mod.LoadPriority();
      })).ToArray<ModLoader.ModInstance>();
      Dictionary<string, List<(ModLoader.ModInstance, List<string>)>> toPreload = new Dictionary<string, List<(ModLoader.ModInstance, List<string>)>>();
      Dictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>> preloadedObjects = new Dictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>>();
      Dictionary<string, List<Func<IEnumerator>>> sceneHooks = new Dictionary<string, List<Func<IEnumerator>>>();
      Logger.APILogger.Log("Creating mod preloads");
      ModLoader.GetPreloads(orderedMods, scenes, toPreload, sceneHooks);
      if (toPreload.Count > 0 || sceneHooks.Count > 0)
        yield return (object) coroutineHolder.GetOrAddComponent<Preloader>().Preload(toPreload, preloadedObjects, sceneHooks);
      foreach (ModLoader.ModInstance modInstance in orderedMods)
      {
        if (modInstance.Error.HasValue)
        {
          Logger.APILogger.LogWarn($"Not loading mod {modInstance.Name}: error state {modInstance.Error}");
        }
        else
        {
          try
          {
            Dictionary<string, Dictionary<string, GameObject>> preloadedObjects1;
            preloadedObjects.TryGetValue(modInstance, out preloadedObjects1);
            ModLoader.LoadMod(modInstance, false, preloadedObjects1);
            bool flag;
            if (!ModHooks.GlobalSettings.ModEnabledSettings.TryGetValue(modInstance.Name, out flag))
              flag = true;
            if (!modInstance.Error.HasValue)
            {
              if (modInstance.Mod is ITogglableMod)
              {
                if (!flag)
                  ModLoader.UnloadMod(modInstance, false);
              }
            }
          }
          catch (Exception ex)
          {
            Logger.APILogger.LogError("Error: " + ex?.ToString());
          }
        }
      }
      GameObject target = new GameObject();
      ModLoader.modVersionDraw = target.AddComponent<ModVersionDraw>();
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
      ModLoader.UpdateModText();
      Logger.APILogger.Log("Finished loading mods:\n" + ModLoader.modVersionDraw.drawString);
      ModHooks.OnFinishedLoadingMods();
      ModLoader.LoadState |= ModLoader.ModLoadState.Loaded;
      new ModListMenu().InitMenuCreation();
      UnityEngine.Object.Destroy((UnityEngine.Object) coroutineHolder.gameObject);

      Assembly Resolve(object sender, ResolveEventArgs args)
      {
        AssemblyName asm_name = new AssemblyName(args.Name);
        string assemblyFile = ((IEnumerable<string>) files).FirstOrDefault<string>((Func<string, bool>) (x => x.EndsWith(asm_name.Name + ".dll")));
        return assemblyFile != null ? Assembly.LoadFrom(assemblyFile) : (Assembly) null;
      }
    }
  }

  private static void GetPreloads(
    ModLoader.ModInstance[] orderedMods,
    List<string> scenes,
    Dictionary<string, List<(ModLoader.ModInstance, List<string> objectNames)>> toPreload,
    Dictionary<string, List<Func<IEnumerator>>> sceneHooks)
  {
    foreach (ModLoader.ModInstance orderedMod in orderedMods)
    {
      if (!orderedMod.Error.HasValue)
      {
        Logger.APILogger.LogDebug($"Checking preloads for mod \"{orderedMod.Mod.GetName()}\"");
        List<(string, string)> valueTupleList1 = (List<(string, string)>) null;
        try
        {
          valueTupleList1 = orderedMod.Mod.GetPreloadNames();
        }
        catch (Exception ex)
        {
          Logger.APILogger.LogError($"Error getting preload names for mod {orderedMod.Name}\n{ex?.ToString()}");
        }
        try
        {
          foreach ((string key, Func<IEnumerator> func) in orderedMod.Mod.PreloadSceneHooks())
          {
            List<Func<IEnumerator>> funcList;
            if (!sceneHooks.TryGetValue(key, out funcList))
              sceneHooks[key] = funcList = new List<Func<IEnumerator>>();
            funcList.Add(func);
          }
        }
        catch (Exception ex)
        {
          Logger.APILogger.LogError($"Error getting preload hooks for mod {orderedMod.Name}\n{ex?.ToString()}");
        }
        if (valueTupleList1 != null)
        {
          Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
          foreach ((string key, string str) in valueTupleList1)
          {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(str))
              Logger.APILogger.LogWarn($"Mod `{orderedMod.Mod.GetName()}` passed null values to preload");
            else if (!scenes.Contains(key))
            {
              Logger.APILogger.LogWarn($"Mod `{orderedMod.Mod.GetName()}` attempted preload from non-existent scene `{key}`");
            }
            else
            {
              List<string> stringList;
              if (!dictionary.TryGetValue(key, out stringList))
              {
                stringList = new List<string>();
                dictionary[key] = stringList;
              }
              Logger.APILogger.LogFine($"Found object `{key}.{str}`");
              stringList.Add(str);
            }
          }
          foreach (KeyValuePair<string, List<string>> self in dictionary)
          {
            string key1;
            List<string> stringList1;
            self.Deconstruct<string, List<string>>(out key1, out stringList1);
            string key2 = key1;
            List<string> stringList2 = stringList1;
            List<(ModLoader.ModInstance, List<string>)> valueTupleList2;
            if (!toPreload.TryGetValue(key2, out valueTupleList2))
            {
              valueTupleList2 = new List<(ModLoader.ModInstance, List<string>)>();
              toPreload[key2] = valueTupleList2;
            }
            Logger.APILogger.LogFine($"`{orderedMod.Name}` preloads {stringList2.Count} objects in the `{key2}` scene");
            valueTupleList2.Add((orderedMod, stringList2));
            toPreload[key2] = valueTupleList2;
          }
        }
      }
    }
  }

  private static void UpdateModText()
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine("Modding API: " + ModHooks.ModVersion);
    foreach (ModLoader.ModInstance modInstance in ModLoader.ModInstances)
    {
      ModLoader.ModErrorState? error = modInstance.Error;
      if (error.HasValue)
      {
        switch (error.GetValueOrDefault())
        {
          case ModLoader.ModErrorState.Construct:
            stringBuilder.AppendLine(modInstance.Name + " : Failed to call constructor! Check ModLog.txt");
            continue;
          case ModLoader.ModErrorState.Duplicate:
            stringBuilder.AppendLine(modInstance.Name + " : Failed to load! Duplicate mod detected");
            continue;
          case ModLoader.ModErrorState.Initialize:
            stringBuilder.AppendLine(modInstance.Name + " : Failed to initialize! Check ModLog.txt");
            continue;
          case ModLoader.ModErrorState.Unload:
            stringBuilder.AppendLine(modInstance.Name + " : Failed to unload! Check ModLog.txt");
            continue;
          default:
            throw new ArgumentOutOfRangeException();
        }
      }
      else if (modInstance.Enabled)
        stringBuilder.AppendLine($"{modInstance.Name} : {modInstance.Mod.GetVersionSafe("ERROR")}");
    }
    ModLoader.modVersionDraw.drawString = stringBuilder.ToString();
  }

  internal static void LoadMod(
    ModLoader.ModInstance mod,
    bool updateModText = true,
    Dictionary<string, Dictionary<string, GameObject>> preloadedObjects = null)
  {
    try
    {
      if (mod != null)
      {
        if (!mod.Enabled)
        {
          if (!mod.Error.HasValue)
          {
            mod.Enabled = true;
            mod.Mod.Initialize(preloadedObjects);
          }
        }
      }
    }
    catch (Exception ex)
    {
      mod.Error = new ModLoader.ModErrorState?(ModLoader.ModErrorState.Initialize);
      Logger.APILogger.LogError($"Failed to load Mod `{mod.Mod.GetName()}`\n{ex}");
    }
    if (!updateModText)
      return;
    ModLoader.UpdateModText();
  }

  internal static void UnloadMod(ModLoader.ModInstance mod, bool updateModText = true)
  {
    try
    {
      if (mod != null)
      {
        if (mod.Mod is ITogglableMod mod1)
        {
          if (mod.Enabled)
          {
            if (!mod.Error.HasValue)
            {
              mod.Enabled = false;
              mod1.Unload();
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      mod.Error = new ModLoader.ModErrorState?(ModLoader.ModErrorState.Unload);
      Logger.APILogger.LogError($"Failed to unload Mod `{mod.Name}`\n{ex}");
    }
    if (!updateModText)
      return;
    ModLoader.UpdateModText();
  }

  [Flags]
  public enum ModLoadState
  {
    NotStarted = 0,
    Started = 1,
    Preloaded = 2,
    Loaded = 4,
  }

  public class ModInstance
  {
    public IMod Mod;
    public string Name;
    public ModLoader.ModErrorState? Error;
    public bool Enabled;
  }

  public enum ModErrorState
  {
    Construct,
    Duplicate,
    Initialize,
    Unload,
  }
}
