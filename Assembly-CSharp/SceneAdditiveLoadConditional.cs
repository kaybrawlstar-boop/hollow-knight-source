// Decompiled with JetBrains decompiler
// Type: SceneAdditiveLoadConditional
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class SceneAdditiveLoadConditional : MonoBehaviour
{
  public string sceneNameToLoad = "";
  public string altSceneNameToLoad = "";
  private bool loadAlt;
  [Header("Main Tests")]
  public string needsPlayerDataBool = "";
  public bool playerDataBoolValue;
  [Space]
  public string needsPlayerDataInt = "";
  public int playerDataIntValue;
  public bool isIntValue;
  [Header("Extra tests (not tested if persistent bool true)")]
  public SceneAdditiveLoadConditional.BoolTest[] extraBoolTests;
  [Space]
  public SceneAdditiveLoadConditional.IntTest[] extraIntTests;
  [Space]
  public bool usePersistentBoolItem;
  public PersistentBoolData persistentBoolData;
  [Space]
  public string doorTrigger = "";
  private bool sceneLoaded;
  [Header("Save State On Load (not required)")]
  public PersistentBoolData saveStateData;
  private bool skipExtraTests;
  private static List<SceneAdditiveLoadConditional> additiveSceneLoads = new List<SceneAdditiveLoadConditional>();
  public static bool loadInSequence = false;

  private string SceneNameToLoad => !this.loadAlt ? this.sceneNameToLoad : this.altSceneNameToLoad;

  public static bool ShouldLoadBoss
  {
    get
    {
      return SceneAdditiveLoadConditional.additiveSceneLoads != null && SceneAdditiveLoadConditional.additiveSceneLoads.Count > 0;
    }
  }

  private void OnEnable()
  {
    if (!(this.sceneNameToLoad != ""))
      return;
    bool flag1 = false;
    if (this.saveStateData.id != "" && this.saveStateData.sceneName != "")
    {
      this.saveStateData.semiPersistent = false;
      PersistentBoolData myState = SceneData.instance.FindMyState(this.saveStateData);
      if (myState != null && myState.activated)
        this.skipExtraTests = true;
    }
    if (this.needsPlayerDataBool != "" && GameManager.instance.GetPlayerDataBool(this.needsPlayerDataBool) != this.playerDataBoolValue)
      flag1 = true;
    if (!flag1 && this.extraBoolTests != null && this.extraBoolTests.Length != 0 && !this.skipExtraTests)
    {
      foreach (SceneAdditiveLoadConditional.BoolTest extraBoolTest in this.extraBoolTests)
      {
        if (GameManager.instance.GetPlayerDataBool(extraBoolTest.playerDataBool) != extraBoolTest.value)
          flag1 = true;
      }
    }
    if (!flag1 && this.needsPlayerDataInt != "" && GameManager.instance.GetPlayerDataInt(this.needsPlayerDataInt) == this.playerDataIntValue != this.isIntValue)
      flag1 = true;
    if (!flag1 && this.extraIntTests != null && this.extraIntTests.Length > 1 && !this.skipExtraTests)
    {
      foreach (SceneAdditiveLoadConditional.IntTest extraIntTest in this.extraIntTests)
      {
        int playerDataInt = GameManager.instance.GetPlayerDataInt(extraIntTest.playerDataInt);
        int num = extraIntTest.otherPlayerDataInt == "" ? extraIntTest.value : GameManager.instance.GetPlayerDataInt(extraIntTest.otherPlayerDataInt);
        bool flag2 = false;
        switch (extraIntTest.testType)
        {
          case SceneAdditiveLoadConditional.IntTest.TestType.Equal:
            flag2 = playerDataInt == num;
            break;
          case SceneAdditiveLoadConditional.IntTest.TestType.Less:
            flag2 = playerDataInt < num;
            break;
          case SceneAdditiveLoadConditional.IntTest.TestType.More:
            flag2 = playerDataInt > num;
            break;
          case SceneAdditiveLoadConditional.IntTest.TestType.NotEqual:
            flag2 = playerDataInt != num;
            break;
          case SceneAdditiveLoadConditional.IntTest.TestType.LessOrEqual:
            flag2 = playerDataInt <= num;
            break;
          case SceneAdditiveLoadConditional.IntTest.TestType.MoreOrEqual:
            flag2 = playerDataInt >= num;
            break;
        }
        if (!flag2)
          flag1 = true;
      }
    }
    if (!flag1 && this.usePersistentBoolItem)
    {
      PersistentBoolData myState = SceneData.instance.FindMyState(this.persistentBoolData);
      if (myState != null && myState.activated)
        flag1 = true;
    }
    if (GameManager.instance.entryGateName != "dreamGate" && !flag1 && this.doorTrigger != "" && TransitionPoint.lastEntered != this.doorTrigger)
      flag1 = true;
    if (flag1)
    {
      if (this.altSceneNameToLoad == "")
        return;
      this.loadAlt = true;
    }
    else if (this.saveStateData.id != "" && this.saveStateData.sceneName != "")
    {
      this.saveStateData.activated = true;
      SceneData.instance.SaveMyState(this.saveStateData);
    }
    if (SceneAdditiveLoadConditional.loadInSequence)
      SceneAdditiveLoadConditional.additiveSceneLoads.Add(this);
    else
      this.StartCoroutine((IEnumerator) this.LoadRoutine(true));
  }

  private void OnDisable()
  {
    if (!this.sceneLoaded)
      return;
    SceneAdditiveLoadConditional.additiveSceneLoads.Remove(this);
    UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(this.SceneNameToLoad);
  }

  public static IEnumerator LoadAll()
  {
    if (SceneAdditiveLoadConditional.additiveSceneLoads != null)
    {
      foreach (SceneAdditiveLoadConditional additiveSceneLoad in SceneAdditiveLoadConditional.additiveSceneLoads)
      {
        if ((bool) (UnityEngine.Object) additiveSceneLoad)
          yield return (object) additiveSceneLoad.StartCoroutine((IEnumerator) additiveSceneLoad.LoadRoutine());
      }
    }
    SceneAdditiveLoadConditional.loadInSequence = false;
  }

  private IEnumerator LoadRoutine(bool callEvent = false)
  {
    bool inSequence = SceneAdditiveLoadConditional.loadInSequence;
    yield return (object) null;
    yield return (object) UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(this.SceneNameToLoad, LoadSceneMode.Additive);
    Debug.Log((object) $"Additively loaded scene: {this.SceneNameToLoad}{(inSequence ? " in sequence" : " out of sequence")}");
    this.sceneLoaded = true;
    if (callEvent && (bool) (UnityEngine.Object) GameManager.instance)
      GameManager.instance.LoadedBoss();
  }

  [Serializable]
  public struct BoolTest
  {
    public string playerDataBool;
    public bool value;
  }

  [Serializable]
  public struct IntTest
  {
    public string playerDataInt;
    public string otherPlayerDataInt;
    public int value;
    public SceneAdditiveLoadConditional.IntTest.TestType testType;

    public enum TestType
    {
      Equal,
      Less,
      More,
      NotEqual,
      LessOrEqual,
      MoreOrEqual,
    }
  }
}
