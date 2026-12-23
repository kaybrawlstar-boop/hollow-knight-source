// Decompiled with JetBrains decompiler
// Type: Modding.Preloader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Modding.Utils;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
namespace Modding;

internal class Preloader : MonoBehaviour
{
  private ProgressBar progressBar;

  private static string DataPath
  {
    get
    {
      return Application.platform != RuntimePlatform.OSXPlayer ? Application.dataPath : Path.Combine(Application.dataPath, "Resources", "Data");
    }
  }

  private void Start() => this.progressBar = this.gameObject.AddComponent<ProgressBar>();

  public IEnumerator Preload(
    Dictionary<string, List<(ModLoader.ModInstance, List<string>)>> toPreload,
    Dictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>> preloadedObjects,
    Dictionary<string, List<Func<IEnumerator>>> sceneHooks)
  {
    Stopwatch stopwatch = Stopwatch.StartNew();
    Preloader.MuteAllAudio();
    bool flag = sceneHooks.Sum<KeyValuePair<string, List<Func<IEnumerator>>>>((Func<KeyValuePair<string, List<Func<IEnumerator>>>, int>) (kvp => kvp.Value.Count)) > 0;
    Logger.APILogger.Log($"Preloading using mode {ModHooks.GlobalSettings.PreloadMode}");
    PreloadMode preloadMode = ModHooks.GlobalSettings.PreloadMode;
    if (preloadMode != PreloadMode.FullScene)
    {
      try
      {
        Marshal.PrelinkAll(typeof (UnitySceneRepacker));
      }
      catch (DllNotFoundException ex)
      {
        Logger.APILogger.LogWarn("Unable to load UnitySceneRepacker, falling back to full scene loads.");
        preloadMode = PreloadMode.FullScene;
      }
    }
    switch (preloadMode)
    {
      case PreloadMode.FullScene:
        yield return (object) this.DoPreloadScenes(toPreload, (IDictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>>) preloadedObjects, sceneHooks);
        break;
      case PreloadMode.RepackScene:
        yield return (object) this.DoPreloadRepackedScenes(toPreload, (IDictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>>) preloadedObjects, sceneHooks);
        break;
      case PreloadMode.RepackAssets:
        if (flag)
        {
          Logger.APILogger.LogWarn($"Some mods ({string.Join(", ", (IEnumerable<string>) sceneHooks.Keys)}) use scene hooks, falling back to \"RepackScene\" preload mode");
          yield return (object) this.DoPreloadRepackedScenes(toPreload, (IDictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>>) preloadedObjects, sceneHooks);
          break;
        }
        yield return (object) this.DoPreloadAssetBundle(toPreload, (IDictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>>) preloadedObjects, sceneHooks);
        break;
      default:
        Logger.APILogger.LogError($"Unknown preload mode {ModHooks.GlobalSettings.PreloadMode}. Expected one of: full-scene, repack-scene, repack-assets");
        break;
    }
    yield return (object) this.CleanUpPreloading();
    Preloader.UnmuteAllAudio();
    Logger.APILogger.LogError($"Finished preloading in {stopwatch.ElapsedMilliseconds / 1000L:F2}s");
  }

  /// <summary>Mutes all audio from AudioListeners.</summary>
  private static void MuteAllAudio() => AudioListener.pause = true;

  private IEnumerator DoPreloadAssetBundle(
    Dictionary<string, List<(ModLoader.ModInstance Mod, List<string> Preloads)>> toPreload,
    IDictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>> preloadedObjects,
    Dictionary<string, List<Func<IEnumerator>>> sceneHooks)
  {
    string preloadsJson = JsonConvert.SerializeObject((object) toPreload.ToDictionary<KeyValuePair<string, List<(ModLoader.ModInstance, List<string>)>>, string, IEnumerable<string>>((Func<KeyValuePair<string, List<(ModLoader.ModInstance, List<string>)>>, string>) (k => k.Key), (Func<KeyValuePair<string, List<(ModLoader.ModInstance, List<string>)>>, IEnumerable<string>>) (v => v.Value.SelectMany<(ModLoader.ModInstance, List<string>), string>((Func<(ModLoader.ModInstance, List<string>), IEnumerable<string>>) (x => (IEnumerable<string>) x.Preloads)).Distinct<string>())));
    byte[] binary = (byte[]) null;
    try
    {
      RepackStats repackStats;
      (binary, repackStats) = UnitySceneRepacker.Repack("modding_api_asset_bundle", Preloader.DataPath, preloadsJson, UnitySceneRepacker.Mode.AssetBundle);
      Logger.APILogger.Log($"Repacked {toPreload.Count} preload scenes from {repackStats.ObjectsBefore} to {repackStats.ObjectsAfter} objects ({(ValueType) (float) ((double) binary.Length / 1024.0 / 1024.0):F2}MB)");
    }
    catch (Exception ex)
    {
      Logger.APILogger.LogError($"Error trying to repack preloads into asset bundle: {ex}");
    }
    if (binary == null)
    {
      yield return (object) this.DoPreloadScenes(toPreload, preloadedObjects, sceneHooks);
    }
    else
    {
      AssetBundleCreateRequest op = AssetBundle.LoadFromMemoryAsync(binary);
      if (op == null)
      {
        this.progressBar.Progress = 1f;
      }
      else
      {
        yield return (object) op;
        AssetBundle assetBundle = op.assetBundle;
        HashSet<AssetBundleRequest> queue = new HashSet<AssetBundleRequest>();
        foreach (KeyValuePair<string, List<(ModLoader.ModInstance, List<string>)>> self in toPreload)
        {
          string key1;
          List<(ModLoader.ModInstance, List<string>)> valueTupleList;
          self.Deconstruct<string, List<(ModLoader.ModInstance, List<string>)>>(out key1, out valueTupleList);
          string sceneName = key1;
          foreach ((ModLoader.ModInstance key2, List<string> stringList) in valueTupleList)
          {
            Dictionary<string, Dictionary<string, GameObject>> dictionary;
            if (!preloadedObjects.TryGetValue(key2, out dictionary))
            {
              dictionary = new Dictionary<string, Dictionary<string, GameObject>>();
              preloadedObjects[key2] = dictionary;
            }
            Dictionary<string, GameObject> modScenePreloads;
            if (!dictionary.TryGetValue(sceneName, out modScenePreloads))
            {
              modScenePreloads = new Dictionary<string, GameObject>();
              dictionary[sceneName] = modScenePreloads;
            }
            foreach (string str in stringList)
            {
              string path = str;
              if (!modScenePreloads.ContainsKey(path))
              {
                string assetName = $"{sceneName}/{path}.prefab";
                AssetBundleRequest request = assetBundle.LoadAssetAsync<GameObject>(assetName);
                request.completed += (Action<AsyncOperation>) (_ =>
                {
                  queue.Remove(request);
                  GameObject asset = (GameObject) request.asset;
                  if (!(bool) (UnityEngine.Object) asset)
                    Logger.APILogger.LogError($"    could not load '{assetName}'");
                  else if (modScenePreloads.ContainsKey(path))
                    Logger.APILogger.LogWarn($"Duplicate preload by {mod.Name}: '{path}' in '{sceneName}'");
                  else
                    modScenePreloads.Add(path, asset);
                });
                queue.Add(request);
              }
            }
          }
        }
        int total = queue.Count;
        while (queue.Count > 0)
        {
          this.progressBar.Progress = (float) (total - queue.Count) / (float) total;
          yield return (object) null;
        }
      }
    }
  }

  /// <summary>
  ///     Preload using `DoPreloadScenes`, but first preprocess them to only contain relevant objects
  /// </summary>
  private IEnumerator DoPreloadRepackedScenes(
    Dictionary<string, List<(ModLoader.ModInstance Mod, List<string> Preloads)>> toPreload,
    IDictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>> preloadedObjects,
    Dictionary<string, List<Func<IEnumerator>>> sceneHooks)
  {
    string preloadJson = JsonConvert.SerializeObject((object) toPreload.ToDictionary<KeyValuePair<string, List<(ModLoader.ModInstance, List<string>)>>, string, IEnumerable<string>>((Func<KeyValuePair<string, List<(ModLoader.ModInstance, List<string>)>>, string>) (k => k.Key), (Func<KeyValuePair<string, List<(ModLoader.ModInstance, List<string>)>>, IEnumerable<string>>) (v => v.Value.SelectMany<(ModLoader.ModInstance, List<string>), string>((Func<(ModLoader.ModInstance, List<string>), IEnumerable<string>>) (x => (IEnumerable<string>) x.Preloads)).Distinct<string>())));
    byte[] bundleData = (byte[]) null;
    Task task = Task.Run((Action) (() =>
    {
      try
      {
        RepackStats repackStats;
        (bundleData, repackStats) = UnitySceneRepacker.Repack("modding_api_scene_bundle", Preloader.DataPath, preloadJson, UnitySceneRepacker.Mode.SceneBundle);
        Logger.APILogger.Log($"Repacked {toPreload.Count} preload scenes from {repackStats.ObjectsBefore} to {repackStats.ObjectsAfter} objects ({(ValueType) (float) ((double) bundleData.Length / 1024.0 / 1024.0):F2}MB)");
      }
      catch (Exception ex)
      {
        Logger.APILogger.LogError($"Error trying to repack preloads into assetbundle: {ex}");
      }
    }));
    yield return (object) new WaitUntil((Func<bool>) (() => task.IsCompleted));
    if (bundleData == null)
    {
      yield return (object) this.DoPreloadScenes(toPreload, preloadedObjects, sceneHooks);
    }
    else
    {
      AssetBundle repackBundle = AssetBundle.LoadFromMemory(bundleData);
      if ((UnityEngine.Object) repackBundle == (UnityEngine.Object) null)
      {
        Logger.APILogger.LogWarn("Scene repacking during preloading produced an unloadable asset bundle");
        yield return (object) this.DoPreloadScenes(toPreload, preloadedObjects, sceneHooks);
      }
      else
      {
        HashSet<string> stringSet = new HashSet<string>(sceneHooks.Select<KeyValuePair<string, List<Func<IEnumerator>>>, string>((Func<KeyValuePair<string, List<Func<IEnumerator>>>, string>) (x => x.Key)));
        Dictionary<string, List<(ModLoader.ModInstance, List<string>)>> shared = new Dictionary<string, List<(ModLoader.ModInstance, List<string>)>>();
        Dictionary<string, List<(ModLoader.ModInstance, List<string>)>> toPreload1 = new Dictionary<string, List<(ModLoader.ModInstance, List<string>)>>();
        foreach (KeyValuePair<string, List<(ModLoader.ModInstance, List<string>)>> self in toPreload)
        {
          string key1;
          List<(ModLoader.ModInstance, List<string>)> valueTupleList1;
          self.Deconstruct<string, List<(ModLoader.ModInstance, List<string>)>>(out key1, out valueTupleList1);
          string key2 = key1;
          List<(ModLoader.ModInstance, List<string>)> valueTupleList2 = valueTupleList1;
          (stringSet.Contains(key2) ? shared : toPreload1)[key2] = valueTupleList2;
        }
        yield return (object) this.DoPreloadScenes(toPreload1, preloadedObjects, new Dictionary<string, List<Func<IEnumerator>>>(), "modding_api_scene_bundle_", 0.5f);
        yield return (object) this.DoPreloadScenes(shared, preloadedObjects, sceneHooks, progressAlpha: 0.5f, progressBeta: 0.5f);
        repackBundle.Unload(true);
      }
    }
  }

  /// <summary>
  ///     Preload original scenes using a queue bounded by GlobalSettings.PreloadBatchSize
  /// </summary>
  private IEnumerator DoPreloadScenes(
    Dictionary<string, List<(ModLoader.ModInstance Mod, List<string> Preloads)>> toPreload,
    IDictionary<ModLoader.ModInstance, Dictionary<string, Dictionary<string, GameObject>>> preloadedObjects,
    Dictionary<string, List<Func<IEnumerator>>> sceneHooks,
    string scenePrefix = "",
    float progressAlpha = 1f,
    float progressBeta = 0.0f)
  {
    List<string> sceneNames = toPreload.Keys.Union<string>((IEnumerable<string>) sceneHooks.Keys).ToList<string>();
    Dictionary<string, int> scenePriority = new Dictionary<string, int>();
    Dictionary<string, (AsyncOperation, AsyncOperation)> sceneAsyncOperationHolder = new Dictionary<string, (AsyncOperation, AsyncOperation)>();
    foreach (string key in sceneNames)
    {
      int num = 0;
      List<(ModLoader.ModInstance, List<string>)> source;
      if (toPreload.TryGetValue(key, out source))
        num += source.Select<(ModLoader.ModInstance, List<string>), int>((Func<(ModLoader.ModInstance, List<string>), int>) (x => x.Preloads.Count)).Sum();
      scenePriority[key] = num;
      sceneAsyncOperationHolder[key] = ((AsyncOperation) null, (AsyncOperation) null);
    }
    List<AsyncOperation> preloadOperationQueue = new List<AsyncOperation>(ModHooks.GlobalSettings.PreloadBatchSize);
    int i = 0;
    float num1 = 0.0f;
    while ((double) num1 < 1.0)
    {
      while (preloadOperationQueue.Count < ModHooks.GlobalSettings.PreloadBatchSize && i < sceneNames.Count && (double) num1 < 1.0)
        StartPreloadOperation(sceneNames[i++]);
      yield return (object) null;
      num1 = sceneAsyncOperationHolder.Values.Select<(AsyncOperation, AsyncOperation), float>((Func<(AsyncOperation, AsyncOperation), float>) (x =>
      {
        AsyncOperation load = x.load;
        double num2 = (load != null ? (double) load.progress : 0.0) * 0.5;
        AsyncOperation unload = x.unload;
        double num3 = (unload != null ? (double) unload.progress : 0.0) * 0.5;
        return (float) (num2 + num3);
      })).Average();
      this.progressBar.Progress = num1 * progressAlpha + progressBeta;
    }
    this.progressBar.Progress = 1f * progressAlpha + progressBeta;

    Dictionary<string, GameObject> GetModScenePreloadedObjects(
      ModLoader.ModInstance mod,
      string sceneName)
    {
      Dictionary<string, Dictionary<string, GameObject>> dictionary;
      if (!preloadedObjects.TryGetValue(mod, out dictionary))
        preloadedObjects[mod] = dictionary = new Dictionary<string, Dictionary<string, GameObject>>();
      Dictionary<string, GameObject> preloadedObjects;
      if (!dictionary.TryGetValue(sceneName, out preloadedObjects))
        dictionary[sceneName] = preloadedObjects = new Dictionary<string, GameObject>();
      return preloadedObjects;
    }

    IEnumerator GetPreloadObjectsOperation(string sceneName)
    {
      Scene sceneByName = SceneManager.GetSceneByName(scenePrefix + sceneName);
      GameObject[] rootObjects = sceneByName.GetRootGameObjects();
      foreach (GameObject gameObject in rootObjects)
        gameObject.SetActive(false);
      List<Func<IEnumerator>> source;
      if (sceneHooks.TryGetValue(sceneByName.name, out source))
      {
        IEnumerator[] enumeratorArray = source.Select<Func<IEnumerator>, IEnumerator>((Func<Func<IEnumerator>, IEnumerator>) (x => x())).ToArray<IEnumerator>();
        for (int index = 0; index < enumeratorArray.Length; ++index)
          yield return (object) enumeratorArray[index];
        enumeratorArray = (IEnumerator[]) null;
      }
      List<(ModLoader.ModInstance, List<string>)> valueTupleList;
      if (toPreload.TryGetValue(sceneName, out valueTupleList))
      {
        foreach ((ModLoader.ModInstance mod, List<string> stringList) in valueTupleList)
        {
          Logger.APILogger.LogFine($"Fetching objects for mod \"{mod.Mod.GetName()}\"");
          Dictionary<string, GameObject> preloadedObjects = GetModScenePreloadedObjects(mod, sceneName);
          foreach (string str in stringList)
          {
            Logger.APILogger.LogFine($"Fetching object \"{str}\"");
            GameObject gameObjectFromArray;
            try
            {
              gameObjectFromArray = UnityExtensions.GetGameObjectFromArray(rootObjects, str);
            }
            catch (ArgumentException ex)
            {
              Logger.APILogger.LogWarn("Invalid GameObject name " + str);
              continue;
            }
            if ((UnityEngine.Object) gameObjectFromArray == (UnityEngine.Object) null)
            {
              Logger.APILogger.LogWarn($"Could not find object \"{str}\" in scene \"{sceneName}\", requested by mod `{mod.Mod.GetName()}`");
            }
            else
            {
              GameObject target = UnityEngine.Object.Instantiate<GameObject>(gameObjectFromArray);
              UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
              target.SetActive(false);
              preloadedObjects[str] = target;
            }
          }
        }
      }
    }

    void CleanupPreloadOperation(string sceneName)
    {
      Logger.APILogger.LogFine($"Unloading scene \"{sceneName}\"");
      AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(scenePrefix + sceneName);
      sceneAsyncOperationHolder[sceneName] = (sceneAsyncOperationHolder[sceneName].Item1, unloadOp);
      unloadOp.completed += (Action<AsyncOperation>) (_ => preloadOperationQueue.Remove(unloadOp));
      preloadOperationQueue.Add(unloadOp);
    }

    void StartPreloadOperation(string sceneName)
    {
      Logger.APILogger.LogFine($"Loading scene \"{sceneName}\"");
      AsyncOperation load = SceneManager.LoadSceneAsync(scenePrefix + sceneName, LoadSceneMode.Additive);
      this.StartCoroutine((IEnumerator) DoLoad(load));
      sceneAsyncOperationHolder[sceneName] = (load, (AsyncOperation) null);
      load.priority = scenePriority[sceneName];
      preloadOperationQueue.Add(load);

      IEnumerator DoLoad(AsyncOperation load)
      {
        yield return (object) load;
        preloadOperationQueue.Remove(load);
        yield return (object) GetPreloadObjectsOperation(sceneName);
        CleanupPreloadOperation(sceneName);
      }
    }
  }

  /// <summary>Clean up everything from preloading.</summary>
  /// <returns></returns>
  private IEnumerator CleanUpPreloading()
  {
    Logger.APILogger.LogDebug("Preload done, returning to main menu");
    ModLoader.LoadState |= ModLoader.ModLoadState.Preloaded;
    yield return (object) SceneManager.LoadSceneAsync("Quit_To_Menu");
    while (SceneManager.GetActiveScene().name != "Menu_Title")
      yield return (object) new WaitForEndOfFrame();
    UnityEngine.Object.Destroy((UnityEngine.Object) this.progressBar);
  }

  /// <summary>Unmutes all audio from AudioListeners.</summary>
  private static void UnmuteAllAudio() => AudioListener.pause = false;
}
