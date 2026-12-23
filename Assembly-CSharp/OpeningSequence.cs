// Decompiled with JetBrains decompiler
// Type: OpeningSequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class OpeningSequence : MonoBehaviour
{
  [SerializeField]
  private ChainSequence chainSequence;
  [SerializeField]
  private ThreadPriority streamingLoadPriority;
  [SerializeField]
  private ThreadPriority completedLoadPriority;
  [SerializeField]
  private float skipChargeDuration;
  private bool isAsync;
  private bool isLevelReady;
  private AsyncOperation asyncKnightLoad;
  private AsyncOperation asyncWorldLoad;
  private float skipChargeTimer;

  protected void OnEnable()
  {
    this.chainSequence.TransitionedToNextSequence += new ChainSequence.TransitionedToNextSequenceDelegate(this.OnChangingSequences);
  }

  protected void OnDisable()
  {
    this.chainSequence.TransitionedToNextSequence -= new ChainSequence.TransitionedToNextSequenceDelegate(this.OnChangingSequences);
  }

  protected IEnumerator Start()
  {
    this.isAsync = Platform.Current.FetchScenesBeforeFade;
    return this.isAsync ? this.StartAsync() : this.StartSync();
  }

  protected IEnumerator StartAsync()
  {
    GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");
    GameCameras.instance.DisableImageEffects();
    PlayMakerFSM.BroadcastEvent("START FADE OUT");
    Debug.LogFormat((Object) this, "Starting opening sequence.");
    GameManager.instance.ui.SetState(UIState.CUTSCENE);
    GameManager.instance.inputHandler.SetSkipMode(SkipPromptMode.NOT_SKIPPABLE_DUE_TO_LOADING);
    this.chainSequence.Begin();
    ThreadPriority lastLoadPriority = Application.backgroundLoadingPriority;
    Application.backgroundLoadingPriority = this.streamingLoadPriority;
    this.asyncKnightLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Knight_Pickup", LoadSceneMode.Additive);
    this.asyncKnightLoad.allowSceneActivation = false;
    this.asyncWorldLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Tutorial_01", LoadSceneMode.Single);
    this.asyncWorldLoad.allowSceneActivation = false;
    this.isLevelReady = false;
    while (this.chainSequence.IsPlaying)
    {
      if (!this.isLevelReady)
      {
        this.isLevelReady = OpeningSequence.IsLevelReady(this.asyncKnightLoad) && OpeningSequence.IsLevelReady(this.asyncWorldLoad);
        if (this.isLevelReady)
          Debug.LogFormat((Object) this, "Levels are ready before cinematics are finished. Cinematics made skippable.");
      }
      SkipPromptMode newMode = this.chainSequence.IsCurrentSkipped || (double) this.skipChargeTimer < (double) this.skipChargeDuration ? SkipPromptMode.NOT_SKIPPABLE : (this.isLevelReady ? SkipPromptMode.SKIP_PROMPT : SkipPromptMode.NOT_SKIPPABLE_DUE_TO_LOADING);
      if (GameManager.instance.inputHandler.skipMode != newMode)
        GameManager.instance.inputHandler.SetSkipMode(newMode);
      yield return (object) null;
    }
    if (!this.isLevelReady)
      Debug.LogFormat((Object) this, "Cinematics are finished before levels are ready. Blocking.");
    Application.backgroundLoadingPriority = this.completedLoadPriority;
    GameManager.instance.inputHandler.SetSkipMode(SkipPromptMode.NOT_SKIPPABLE);
    yield return (object) new WaitForSeconds(1.2f);
    this.asyncKnightLoad.allowSceneActivation = true;
    yield return (object) this.asyncKnightLoad;
    this.asyncKnightLoad = (AsyncOperation) null;
    GameManager.instance.OnWillActivateFirstLevel();
    this.asyncWorldLoad.allowSceneActivation = true;
    GameManager.instance.nextSceneName = "Tutorial_01";
    yield return (object) this.asyncWorldLoad;
    this.asyncWorldLoad = (AsyncOperation) null;
    Application.backgroundLoadingPriority = lastLoadPriority;
    UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(this.gameObject.scene);
    GameManager.instance.SetupSceneRefs(true);
    GameManager.instance.BeginScene();
    GameManager.instance.OnNextLevelReady();
    GameCameras.instance.EnableImageEffects(true, false);
  }

  protected IEnumerator StartSync()
  {
    GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");
    GameCameras.instance.DisableImageEffects();
    PlayMakerFSM.BroadcastEvent("START FADE OUT");
    Debug.LogFormat((Object) this, "Starting opening sequence.");
    GameManager.instance.ui.SetState(UIState.CUTSCENE);
    this.chainSequence.Begin();
    while (this.chainSequence.IsPlaying)
    {
      SkipPromptMode newMode = this.chainSequence.IsCurrentSkipped || (double) this.skipChargeTimer < (double) this.skipChargeDuration ? SkipPromptMode.NOT_SKIPPABLE : SkipPromptMode.SKIP_PROMPT;
      if (GameManager.instance.inputHandler.skipMode != newMode)
        GameManager.instance.inputHandler.SetSkipMode(newMode);
      yield return (object) null;
    }
    GameManager.instance.inputHandler.SetSkipMode(SkipPromptMode.NOT_SKIPPABLE);
    AsyncOperation asyncOperation1 = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Knight_Pickup", LoadSceneMode.Additive);
    asyncOperation1.allowSceneActivation = true;
    yield return (object) asyncOperation1;
    GameManager.instance.OnWillActivateFirstLevel();
    GameManager.instance.nextSceneName = "Tutorial_01";
    AsyncOperation asyncOperation2 = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Tutorial_01", LoadSceneMode.Single);
    asyncOperation2.allowSceneActivation = true;
    yield return (object) asyncOperation2;
    UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(this.gameObject.scene);
    GameManager.instance.SetupSceneRefs(true);
    GameManager.instance.BeginScene();
    GameManager.instance.OnNextLevelReady();
    GameCameras.instance.EnableImageEffects(true, false);
  }

  protected void Update() => this.skipChargeTimer += Time.unscaledDeltaTime;

  private static bool IsLevelReady(AsyncOperation operation)
  {
    return (double) operation.progress >= 0.89999997615814209;
  }

  public IEnumerator Skip()
  {
    Debug.LogFormat("Opening sequience skipping.");
    this.chainSequence.SkipSingle();
    while (this.chainSequence.IsCurrentSkipped)
    {
      this.skipChargeTimer = 0.0f;
      yield return (object) null;
    }
  }

  private void OnChangingSequences()
  {
    Debug.LogFormat("Opening sequience changing sequences.");
    this.skipChargeTimer = 0.0f;
    if (!this.isAsync || this.asyncKnightLoad == null || this.asyncKnightLoad.allowSceneActivation)
      return;
    this.asyncKnightLoad.allowSceneActivation = true;
  }
}
