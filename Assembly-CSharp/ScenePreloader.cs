// Decompiled with JetBrains decompiler
// Type: ScenePreloader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class ScenePreloader : MonoBehaviour
{
  public string sceneNameToLoad = "";
  public string needsPlayerDataBool = "";
  public bool playerDataBoolValue;
  private float startLoadTime;
  private float endLoadTime;
  private float? loadTime;
  private static List<ScenePreloader.SceneLoadOp> pendingOperations = new List<ScenePreloader.SceneLoadOp>();
  private static List<ScenePreloader.SceneLoadOp> completedOperations = new List<ScenePreloader.SceneLoadOp>();

  private void Start()
  {
    this.loadTime = new float?();
    if (!(this.sceneNameToLoad != "") || this.needsPlayerDataBool != "" && GameManager.instance.GetPlayerDataBool(this.needsPlayerDataBool) != this.playerDataBoolValue)
      return;
    this.StartCoroutine((IEnumerator) this.LoadRoutine());
  }

  private void OnGUI()
  {
    if (!Debug.isDebugBuild && !Application.isEditor && Application.platform != RuntimePlatform.Switch || !this.loadTime.HasValue)
      return;
    GUI.Label(new Rect(10f, 5f, 500f, 50f), $"Preloaded Level:{this.sceneNameToLoad}, Time: {this.loadTime}");
  }

  private IEnumerator LoadRoutine()
  {
    yield return (object) null;
    AsyncOperation async = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(this.sceneNameToLoad, LoadSceneMode.Additive);
    async.allowSceneActivation = false;
    ScenePreloader.pendingOperations.Add(new ScenePreloader.SceneLoadOp(this.sceneNameToLoad, async));
    this.startLoadTime = Time.unscaledTime;
    while ((double) async.progress < 0.89999997615814209)
      yield return (object) null;
    this.endLoadTime = Time.unscaledTime;
    this.loadTime = new float?(this.endLoadTime - this.startLoadTime);
  }

  public static IEnumerator FinishPendingOperations()
  {
    if (ScenePreloader.pendingOperations != null)
    {
      foreach (ScenePreloader.SceneLoadOp pendingOperation in ScenePreloader.pendingOperations)
      {
        pendingOperation.operation.allowSceneActivation = true;
        ScenePreloader.completedOperations.Add(pendingOperation);
        yield return (object) pendingOperation.operation;
      }
      ScenePreloader.pendingOperations.Clear();
    }
  }

  public static void Cleanup()
  {
    if (ScenePreloader.completedOperations == null)
      return;
    foreach (ScenePreloader.SceneLoadOp completedOperation in ScenePreloader.completedOperations)
      UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(completedOperation.sceneName);
    ScenePreloader.completedOperations.Clear();
  }

  public class SceneLoadOp
  {
    public AsyncOperation operation;
    public string sceneName;

    public SceneLoadOp(string sceneName, AsyncOperation operation)
    {
      this.sceneName = sceneName;
      this.operation = operation;
    }
  }
}
