// Decompiled with JetBrains decompiler
// Type: BossSequenceController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

#nullable disable
public static class BossSequenceController
{
  private static BossSequenceController.BossSequenceData currentData;
  private static BossSequence currentSequence;
  private static int bossIndex;

  public static bool BoundNail
  {
    get
    {
      return BossSequenceController.currentData != null && (BossSequenceController.currentData.bindings & BossSequenceController.ChallengeBindings.Nail) == BossSequenceController.ChallengeBindings.Nail;
    }
  }

  public static bool BoundShell
  {
    get
    {
      return BossSequenceController.currentData != null && (BossSequenceController.currentData.bindings & BossSequenceController.ChallengeBindings.Shell) == BossSequenceController.ChallengeBindings.Shell;
    }
  }

  public static bool BoundCharms
  {
    get
    {
      return BossSequenceController.currentData != null && (BossSequenceController.currentData.bindings & BossSequenceController.ChallengeBindings.Charms) == BossSequenceController.ChallengeBindings.Charms;
    }
  }

  public static bool BoundSoul
  {
    get
    {
      return BossSequenceController.currentData != null && (BossSequenceController.currentData.bindings & BossSequenceController.ChallengeBindings.Soul) == BossSequenceController.ChallengeBindings.Soul;
    }
  }

  public static bool KnightDamaged
  {
    get
    {
      return BossSequenceController.currentData != null && BossSequenceController.currentData.knightDamaged;
    }
    set
    {
      if (BossSequenceController.currentData == null)
        return;
      BossSequenceController.currentData.knightDamaged = value;
    }
  }

  public static BossSequenceDoor.Completion PreviousCompletion
  {
    get => BossSequenceController.currentData.previousCompletion;
  }

  public static float Timer
  {
    get
    {
      return BossSequenceController.currentData == null ? 0.0f : BossSequenceController.currentData.timer;
    }
    set
    {
      if (BossSequenceController.currentData == null)
        return;
      BossSequenceController.currentData.timer = value;
    }
  }

  public static bool WasCompleted { get; private set; }

  public static bool IsInSequence
  {
    get
    {
      return BossSequenceController.currentData != null && (UnityEngine.Object) BossSequenceController.currentSequence != (UnityEngine.Object) null;
    }
  }

  public static bool IsLastBossScene
  {
    get => BossSequenceController.bossIndex >= BossSequenceController.currentSequence.Count - 1;
  }

  public static int BossIndex => BossSequenceController.bossIndex;

  public static int BossCount
  {
    get
    {
      return !(bool) (UnityEngine.Object) BossSequenceController.currentSequence ? 0 : BossSequenceController.currentSequence.Count;
    }
  }

  public static bool ShouldUnlockGGMode
  {
    get
    {
      if (GameManager.instance.GetStatusRecordInt("RecBossRushMode") > 0)
        return false;
      int num = 0;
      foreach (FieldInfo field in typeof (PlayerData).GetFields())
      {
        if (field.FieldType == typeof (BossSequenceDoor.Completion) && ((BossSequenceDoor.Completion) field.GetValue((object) GameManager.instance.playerData)).completed)
          ++num;
      }
      return num >= 3;
    }
  }

  public static int BoundMaxHealth
  {
    get
    {
      int num = !GameManager.instance.playerData.GetBool("equippedCharm_23") || GameManager.instance.playerData.GetBool("brokenCharm_23") ? 0 : 2;
      return BossSequenceController.currentSequence.maxHealth + num;
    }
  }

  public static int BoundNailDamage
  {
    get
    {
      int num = GameManager.instance.playerData.GetInt("nailDamage");
      return num <= BossSequenceController.currentSequence.nailDamage ? Mathf.RoundToInt((float) num * BossSequenceController.currentSequence.lowerNailDamagePercentage) : BossSequenceController.currentSequence.nailDamage;
    }
  }

  public static bool ForceAssetUnload
  {
    get
    {
      return (bool) (UnityEngine.Object) BossSequenceController.currentSequence && BossSequenceController.bossIndex < BossSequenceController.currentSequence.Count && BossSequenceController.bossIndex >= 0 && BossSequenceController.currentSequence.GetBossScene(BossSequenceController.bossIndex).ForceAssetUnload;
    }
  }

  public static void Reset()
  {
    BossSequenceController.currentData = (BossSequenceController.BossSequenceData) null;
    BossSequenceController.currentSequence = (BossSequence) null;
    BossSequenceController.bossIndex = 0;
  }

  public static void SetupNewSequence(
    BossSequence sequence,
    BossSequenceController.ChallengeBindings bindings,
    string playerData)
  {
    BossSequenceController.currentSequence = sequence;
    StaticVariableList.SetValue<string>("currentBossDoorPD", playerData);
    BossSequenceController.bossIndex = 0;
    BossSequenceController.currentData = new BossSequenceController.BossSequenceData()
    {
      bindings = bindings,
      timer = 0.0f,
      playerData = playerData,
      bossSequenceName = BossSequenceController.currentSequence.name,
      previousCompletion = GameManager.instance.GetPlayerDataVariable<BossSequenceDoor.Completion>(playerData)
    };
    BossSequenceController.WasCompleted = false;
    GameManager.instance.playerData.SetVariableSwappedArgs<BossSequenceController.BossSequenceData>((BossSequenceController.BossSequenceData) null, "currentBossSequence");
    BossSequenceController.SetupBossScene();
  }

  public static void CheckLoadSequence(MonoBehaviour caller)
  {
    if (!((UnityEngine.Object) BossSequenceController.currentSequence == (UnityEngine.Object) null))
      return;
    BossSequenceController.LoadCurrentSequence(caller);
  }

  private static void LoadCurrentSequence(MonoBehaviour caller)
  {
    BossSequenceController.currentData = GameManager.instance.playerData.GetVariable<BossSequenceController.BossSequenceData>("currentBossSequence");
    if (BossSequenceController.currentData == null || string.IsNullOrEmpty(BossSequenceController.currentData.bossSequenceName))
    {
      Debug.LogError((object) "Cannot load existing boss sequence if there is none!");
    }
    else
    {
      BossSequenceController.currentSequence = Resources.Load<BossSequence>(Path.Combine("GG", BossSequenceController.currentData.bossSequenceName));
      if ((bool) (UnityEngine.Object) BossSequenceController.currentSequence)
      {
        string name = BossSceneController.Instance.gameObject.scene.name;
        BossSequenceController.bossIndex = -1;
        for (int index = 0; index < BossSequenceController.currentSequence.Count; ++index)
        {
          if (BossSequenceController.currentSequence.GetSceneAt(index) == name)
          {
            BossSequenceController.bossIndex = index;
            break;
          }
        }
        if (BossSequenceController.bossIndex < 0)
          Debug.LogError((object) $"Could not find current scene {name} in boss sequence {BossSequenceController.currentSequence.name}");
        BossSequenceController.SetupBossScene();
        caller.StartCoroutine((IEnumerator) BossSequenceController.ResetBindingDisplay());
      }
      else
        Debug.LogError((object) "Boss sequence couldn't be loaded by name!");
    }
  }

  public static void ApplyBindings()
  {
    if (BossSequenceController.BoundNail)
      EventRegister.SendEvent("SHOW BOUND NAIL");
    if (BossSequenceController.BoundCharms)
    {
      BossSequenceController.currentData.previousEquippedCharms = GameManager.instance.playerData.GetVariable<List<int>>("equippedCharms").ToArray();
      GameManager.instance.playerData.GetVariable<List<int>>("equippedCharms").Clear();
      BossSequenceController.currentData.wasOvercharmed = GameManager.instance.playerData.GetBool("overcharmed");
      GameManager.instance.playerData.SetBoolSwappedArgs(false, "overcharmed");
      BossSequenceController.SetCharmsEquipped(false);
      EventRegister.SendEvent("SHOW BOUND CHARMS");
    }
    HeroController.instance.CharmUpdate();
    PlayMakerFSM.BroadcastEvent("CHARM EQUIP CHECK");
    EventRegister.SendEvent("UPDATE BLUE HEALTH");
    PlayMakerFSM.BroadcastEvent("HUD IN");
    if (BossSequenceController.BoundSoul)
      EventRegister.SendEvent("BIND VESSEL ORB");
    GameManager.instance.playerData.ClearMP();
    GameManager.instance.soulOrb_fsm.SendEvent("MP LOSE");
    GameManager.instance.soulVessel_fsm.SendEvent("MP RESERVE DOWN");
    PlayMakerFSM.BroadcastEvent("CHARM INDICATOR CHECK");
  }

  public static void RestoreBindings()
  {
    if (!(bool) (UnityEngine.Object) GameManager.instance || !(bool) (UnityEngine.Object) HeroController.instance)
      return;
    if (BossSequenceController.BoundCharms)
    {
      GameManager.instance.playerData.SetVariableSwappedArgs<List<int>>(new List<int>((IEnumerable<int>) BossSequenceController.currentData.previousEquippedCharms), "equippedCharms");
      BossSequenceController.SetCharmsEquipped(true);
      GameManager.instance.playerData.SetBoolSwappedArgs(BossSequenceController.currentData.wasOvercharmed, "overcharmed");
    }
    HeroController.instance.CharmUpdate();
    if (BossSequenceController.currentData != null)
      BossSequenceController.currentData.bindings = BossSequenceController.ChallengeBindings.None;
    GameManager.instance.playerData.ClearMP();
    GameManager.instance.playerData.MaxHealth();
    EventRegister.SendEvent("UPDATE BLUE HEALTH");
    EventRegister.SendEvent("HIDE BOUND NAIL");
    PlayMakerFSM.BroadcastEvent("CHARM EQUIP CHECK");
    EventRegister.SendEvent("HIDE BOUND CHARMS");
    GameManager.instance.soulOrb_fsm.SendEvent("MP LOSE");
    EventRegister.SendEvent("UNBIND VESSEL ORB");
    PlayMakerFSM.BroadcastEvent("CHARM INDICATOR CHECK");
    PlayMakerFSM.BroadcastEvent("HUD IN");
  }

  private static IEnumerator ResetBindingDisplay()
  {
    while (!GameCameras.instance.hudCamera.gameObject.activeInHierarchy)
      yield return (object) null;
    BossSequenceController.ApplyBindings();
  }

  private static void SetupBossScene()
  {
    BossSceneController.SetupEventDelegate setupEvent = (BossSceneController.SetupEventDelegate) null;
    setupEvent = (BossSceneController.SetupEventDelegate) (self =>
    {
      self.DreamReturnEvent = "DREAM EXIT";
      if ((bool) (UnityEngine.Object) self.customExitPoint)
      {
        if (BossSequenceController.currentSequence.GetSceneAt(BossSequenceController.bossIndex - 1) != self.gameObject.scene.name)
          BossSequenceController.IncrementBossIndex();
        if (BossSequenceController.bossIndex >= BossSequenceController.currentSequence.Count)
        {
          Debug.LogError((object) "The last Boss Scene in a sequence can not have a custom exit point!");
        }
        else
        {
          string sceneAt = BossSequenceController.currentSequence.GetSceneAt(BossSequenceController.bossIndex);
          string str = "door_dreamEnter";
          self.customExitPoint.targetScene = sceneAt;
          self.customExitPoint.entryPoint = str;
        }
        BossSceneController.SetupEvent = setupEvent;
      }
      if (BossSequenceController.bossIndex == 0)
        self.ApplyBindings();
      if (false)
        return;
      self.OnBossSceneComplete += (Action) (() => BossSequenceController.FinishBossScene(self, setupEvent));
    });
    BossSceneController.SetupEvent = setupEvent;
  }

  private static void IncrementBossIndex()
  {
    ++BossSequenceController.bossIndex;
    if (BossSequenceController.bossIndex >= BossSequenceController.currentSequence.Count || BossSequenceController.currentSequence.CanLoad(BossSequenceController.bossIndex))
      return;
    BossSequenceController.IncrementBossIndex();
  }

  private static void FinishBossScene(
    BossSceneController self,
    BossSceneController.SetupEventDelegate setupEvent)
  {
    BossSequenceController.IncrementBossIndex();
    if (BossSequenceController.bossIndex >= BossSequenceController.currentSequence.Count)
    {
      BossSequenceController.FinishLastBossScene(self);
    }
    else
    {
      Debug.Log((object) "Continuing boss sequence...");
      GameManager.instance.playerData.SetVariableSwappedArgs<BossSequenceController.BossSequenceData>(BossSequenceController.currentData, "currentBossSequence");
      PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(self.gameObject, "Dream Enter Next Scene");
      if ((bool) (UnityEngine.Object) fsmOnGameObject)
      {
        fsmOnGameObject.FsmVariables.FindFsmString("To Scene").Value = BossSequenceController.currentSequence.GetSceneAt(BossSequenceController.bossIndex);
        fsmOnGameObject.FsmVariables.FindFsmString("Entry Door").Value = "door_dreamEnter";
        fsmOnGameObject.SendEvent("DREAM RETURN");
      }
      BossSceneController.SetupEvent = setupEvent;
    }
  }

  private static void FinishLastBossScene(BossSceneController self)
  {
    BossSequenceController.WasCompleted = true;
    if (!string.IsNullOrEmpty(BossSequenceController.currentSequence.achievementKey))
      GameManager.instance.QueueAchievement(BossSequenceController.currentSequence.achievementKey);
    BossSequenceDoor.Completion previousCompletion = BossSequenceController.currentData.previousCompletion with
    {
      completed = true
    };
    if (BossSequenceController.BoundNail)
      previousCompletion.boundNail = true;
    if (BossSequenceController.BoundShell)
      previousCompletion.boundShell = true;
    if (BossSequenceController.BoundCharms)
      previousCompletion.boundCharms = true;
    if (BossSequenceController.BoundSoul)
      previousCompletion.boundSoul = true;
    if (BossSequenceController.BoundNail && BossSequenceController.BoundShell && BossSequenceController.BoundCharms && BossSequenceController.BoundSoul)
      previousCompletion.allBindings = true;
    if (!BossSequenceController.KnightDamaged)
      previousCompletion.noHits = true;
    GameManager.instance.SetPlayerDataVariable<BossSequenceDoor.Completion>(BossSequenceController.currentData.playerData, previousCompletion);
    HeroController.instance.MaxHealth();
    string str = "GG_End_Sequence";
    if (!string.IsNullOrEmpty(BossSequenceController.currentSequence.customEndScene))
    {
      if (string.IsNullOrEmpty(BossSequenceController.currentSequence.customEndScenePlayerData) || !GameManager.instance.GetPlayerDataBool(BossSequenceController.currentSequence.customEndScenePlayerData))
        str = BossSequenceController.currentSequence.customEndScene;
      if (!string.IsNullOrEmpty(BossSequenceController.currentSequence.customEndScenePlayerData))
        GameManager.instance.SetPlayerDataBool(BossSequenceController.currentSequence.customEndScenePlayerData, true);
    }
    StaticVariableList.SetValue<string>("ggEndScene", str);
    self.DoDreamReturn();
  }

  public static bool CheckIfSequence(BossSequence sequence)
  {
    return (UnityEngine.Object) BossSequenceController.currentSequence == (UnityEngine.Object) sequence;
  }

  private static void SetMinValue(ref int variable, params int[] values)
  {
    variable = Mathf.Min(variable, Mathf.Min(values));
  }

  private static void SetCharmsEquipped(bool value)
  {
    if (BossSequenceController.currentData == null)
      return;
    foreach (int previousEquippedCharm in BossSequenceController.currentData.previousEquippedCharms)
      GameManager.instance.SetPlayerDataBool("equippedCharm_" + previousEquippedCharm.ToString(), value);
  }

  [Flags]
  public enum ChallengeBindings
  {
    None = 0,
    Nail = 1,
    Shell = 2,
    Charms = 4,
    Soul = 8,
  }

  [Serializable]
  public class BossSequenceData
  {
    public BossSequenceController.ChallengeBindings bindings;
    public float timer;
    public bool knightDamaged;
    public string playerData;
    public BossSequenceDoor.Completion previousCompletion;
    public int[] previousEquippedCharms;
    public bool wasOvercharmed;
    public string bossSequenceName;
  }
}
