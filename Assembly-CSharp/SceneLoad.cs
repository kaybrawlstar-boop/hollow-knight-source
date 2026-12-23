// Decompiled with JetBrains decompiler
// Type: SceneLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class SceneLoad
{
  private readonly MonoBehaviour runner;
  private readonly string targetSceneName;
  public const int PhaseCount = 8;
  private readonly SceneLoad.PhaseInfo[] phaseInfos;

  public string TargetSceneName => this.targetSceneName;

  public bool IsFetchAllowed { get; set; }

  public bool IsActivationAllowed { get; set; }

  public bool IsUnloadAssetsRequired { get; set; }

  public bool IsGarbageCollectRequired { get; set; }

  public bool IsFinished { get; private set; }

  public SceneLoad(MonoBehaviour runner, string targetSceneName)
  {
    this.runner = runner;
    this.targetSceneName = targetSceneName;
    this.phaseInfos = new SceneLoad.PhaseInfo[8];
    for (int index = 0; index < 8; ++index)
      this.phaseInfos[index] = new SceneLoad.PhaseInfo()
      {
        BeginTime = new float?()
      };
  }

  public float? BeginTime => this.phaseInfos[0].BeginTime;

  private void RecordBeginTime(SceneLoad.Phases phase)
  {
    this.phaseInfos[(int) phase].BeginTime = new float?(Time.realtimeSinceStartup);
  }

  private void RecordEndTime(SceneLoad.Phases phase)
  {
    this.phaseInfos[(int) phase].EndTime = new float?(Time.realtimeSinceStartup);
  }

  public float? GetDuration(SceneLoad.Phases phase)
  {
    SceneLoad.PhaseInfo phaseInfo = this.phaseInfos[(int) phase];
    return phaseInfo.BeginTime.HasValue && phaseInfo.EndTime.HasValue ? new float?(phaseInfo.EndTime.Value - phaseInfo.BeginTime.Value) : new float?();
  }

  public void Begin() => this.runner.StartCoroutine((IEnumerator) this.BeginRoutine());

  private IEnumerator BeginRoutine()
  {
    SceneAdditiveLoadConditional.loadInSequence = true;
    yield return (object) this.runner.StartCoroutine((IEnumerator) ScenePreloader.FinishPendingOperations());
    this.RecordBeginTime(SceneLoad.Phases.FetchBlocked);
    while (!this.IsFetchAllowed)
      yield return (object) null;
    this.RecordEndTime(SceneLoad.Phases.FetchBlocked);
    this.RecordBeginTime(SceneLoad.Phases.Fetch);
    AsyncOperation loadOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(this.targetSceneName, LoadSceneMode.Additive);
    loadOperation.allowSceneActivation = false;
    while ((double) loadOperation.progress < 0.89999997615814209)
      yield return (object) null;
    this.RecordEndTime(SceneLoad.Phases.Fetch);
    if (this.FetchComplete != null)
    {
      try
      {
        this.FetchComplete();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) "Exception in responders to SceneLoad.FetchComplete. Attempting to continue load regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    this.RecordBeginTime(SceneLoad.Phases.ActivationBlocked);
    while (!this.IsActivationAllowed)
      yield return (object) null;
    this.RecordEndTime(SceneLoad.Phases.ActivationBlocked);
    this.RecordBeginTime(SceneLoad.Phases.Activation);
    if (this.WillActivate != null)
    {
      try
      {
        this.WillActivate();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) "Exception in responders to SceneLoad.WillActivate. Attempting to continue load regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    loadOperation.allowSceneActivation = true;
    yield return (object) loadOperation;
    this.RecordEndTime(SceneLoad.Phases.Activation);
    if (this.ActivationComplete != null)
    {
      try
      {
        this.ActivationComplete();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) "Exception in responders to SceneLoad.ActivationComplete. Attempting to continue load regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    this.RecordBeginTime(SceneLoad.Phases.UnloadUnusedAssets);
    if (this.IsUnloadAssetsRequired)
      yield return (object) Resources.UnloadUnusedAssets();
    this.RecordEndTime(SceneLoad.Phases.UnloadUnusedAssets);
    this.RecordBeginTime(SceneLoad.Phases.GarbageCollect);
    if (this.IsGarbageCollectRequired)
      GCManager.Collect();
    this.RecordEndTime(SceneLoad.Phases.GarbageCollect);
    if (this.Complete != null)
    {
      try
      {
        this.Complete();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) "Exception in responders to SceneLoad.Complete. Attempting to continue load regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    this.RecordBeginTime(SceneLoad.Phases.StartCall);
    yield return (object) null;
    this.RecordEndTime(SceneLoad.Phases.StartCall);
    if (this.StartCalled != null)
    {
      try
      {
        this.StartCalled();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) "Exception in responders to SceneLoad.StartCalled. Attempting to continue load regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    if (SceneAdditiveLoadConditional.ShouldLoadBoss)
    {
      this.RecordBeginTime(SceneLoad.Phases.LoadBoss);
      yield return (object) this.runner.StartCoroutine((IEnumerator) SceneAdditiveLoadConditional.LoadAll());
      this.RecordEndTime(SceneLoad.Phases.LoadBoss);
      try
      {
        if (this.BossLoaded != null)
          this.BossLoaded();
        if ((bool) (UnityEngine.Object) GameManager.instance)
          GameManager.instance.LoadedBoss();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) "Exception in responders to SceneLoad.BossLoaded. Attempting to continue load regardless.");
        Debug.LogException((Exception) ex);
      }
    }
    try
    {
      ScenePreloader.Cleanup();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) "Exception in responders to ScenePreloader.Cleanup. Attempting to continue load regardless.");
      Debug.LogException((Exception) ex);
    }
    this.IsFinished = true;
    if (this.Finish != null)
    {
      try
      {
        this.Finish();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) "Exception in responders to SceneLoad.Finish. Attempting to continue load regardless.");
        Debug.LogException((Exception) ex);
      }
    }
  }

  public event SceneLoad.FetchCompleteDelegate FetchComplete;

  public event SceneLoad.WillActivateDelegate WillActivate;

  public event SceneLoad.ActivationCompleteDelegate ActivationComplete;

  public event SceneLoad.CompleteDelegate Complete;

  public event SceneLoad.StartCalledDelegate StartCalled;

  public event SceneLoad.BossLoadCompleteDelegate BossLoaded;

  public event SceneLoad.FinishDelegate Finish;

  public enum Phases
  {
    FetchBlocked,
    Fetch,
    ActivationBlocked,
    Activation,
    UnloadUnusedAssets,
    GarbageCollect,
    StartCall,
    LoadBoss,
  }

  private class PhaseInfo
  {
    public float? BeginTime;
    public float? EndTime;
  }

  public delegate void FetchCompleteDelegate();

  public delegate void WillActivateDelegate();

  public delegate void ActivationCompleteDelegate();

  public delegate void CompleteDelegate();

  public delegate void StartCalledDelegate();

  public delegate void BossLoadCompleteDelegate();

  public delegate void FinishDelegate();
}
