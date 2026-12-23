// Decompiled with JetBrains decompiler
// Type: BossScene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "New Boss Scene", menuName = "Hollow Knight/Boss Scene")]
public class BossScene : ScriptableObject
{
  [Tooltip("The name of the scene to load.")]
  public string sceneName;
  [Tooltip("Tests that need to succeed in order for this boss the be considered \"unlocked\". (for old save files - new saves will set each boss scene unlocked by name)")]
  public BossScene.BossTest[] bossTests;
  [Header("Sequence Only")]
  public BossScene baseBoss;
  public bool substituteBoss;
  [SerializeField]
  private Sprite displayIcon;
  [Tooltip("If this is checked this scene will not count toward overall sequence unlock, but will still only be loaded if it's unlocked.")]
  public bool isHidden;
  [SerializeField]
  private bool forceAssetUnload;
  [Header("Boss Statue Only")]
  public bool requireUnlock;
  [SerializeField]
  private BossScene tier1Scene;
  [SerializeField]
  private BossScene tier2Scene;
  [SerializeField]
  private BossScene tier3Scene;

  public Sprite DisplayIcon => this.displayIcon;

  public bool ForceAssetUnload => this.forceAssetUnload;

  public string Tier1Scene
  {
    get => !(bool) (UnityEngine.Object) this.tier1Scene ? this.sceneName : this.tier1Scene.sceneName;
  }

  public string Tier2Scene
  {
    get => !(bool) (UnityEngine.Object) this.tier2Scene ? this.sceneName : this.tier2Scene.sceneName;
  }

  public string Tier3Scene
  {
    get => !(bool) (UnityEngine.Object) this.tier3Scene ? this.sceneName : this.tier3Scene.sceneName;
  }

  public bool IsUnlocked(BossSceneCheckSource source)
  {
    return source == BossSceneCheckSource.Sequence && (bool) (UnityEngine.Object) this.baseBoss && this.baseBoss.IsUnlocked(source) || this.IsUnlockedSelf(source);
  }

  public bool IsUnlockedSelf(BossSceneCheckSource source)
  {
    if (GameManager.instance.playerData.GetVariable<List<string>>("unlockedBossScenes").Contains(this.name))
      return true;
    if (this.bossTests != null && this.bossTests.Length != 0)
    {
      foreach (BossScene.BossTest bossTest in this.bossTests)
      {
        if (bossTest.IsUnlocked())
          return true;
      }
    }
    else if (!this.requireUnlock || source != BossSceneCheckSource.Statue)
      return true;
    return false;
  }

  [Serializable]
  public class BossTest
  {
    public PersistentBoolData persistentBool;
    public BossScene.BossTest.BoolTest[] boolTests;
    public BossScene.BossTest.IntTest[] intTests;
    public BossScene.BossTest.SharedDataTest[] sharedData;

    public bool IsUnlocked()
    {
      bool flag1 = true;
      if (!string.IsNullOrEmpty(this.persistentBool.id) && !string.IsNullOrEmpty(this.persistentBool.sceneName))
      {
        PersistentBoolData myState = SceneData.instance.FindMyState(this.persistentBool);
        if (myState == null || !myState.activated)
          flag1 = false;
      }
      if (flag1)
      {
        foreach (BossScene.BossTest.BoolTest boolTest in this.boolTests)
        {
          if (GameManager.instance.GetPlayerDataBool(boolTest.playerDataBool) != boolTest.value)
          {
            flag1 = false;
            break;
          }
        }
      }
      if (flag1)
      {
        foreach (BossScene.BossTest.IntTest intTest in this.intTests)
        {
          int playerDataInt = GameManager.instance.GetPlayerDataInt(intTest.playerDataInt);
          if (playerDataInt > -9999)
          {
            bool flag2 = false;
            switch (intTest.comparison)
            {
              case BossScene.BossTest.IntTest.Comparison.Equal:
                flag2 = playerDataInt == intTest.value;
                break;
              case BossScene.BossTest.IntTest.Comparison.NotEqual:
                flag2 = playerDataInt != intTest.value;
                break;
              case BossScene.BossTest.IntTest.Comparison.MoreThan:
                flag2 = playerDataInt > intTest.value;
                break;
              case BossScene.BossTest.IntTest.Comparison.LessThan:
                flag2 = playerDataInt < intTest.value;
                break;
            }
            if (!flag2)
            {
              flag1 = false;
              break;
            }
          }
        }
      }
      if (flag1 && this.sharedData != null)
      {
        foreach (BossScene.BossTest.SharedDataTest sharedDataTest in this.sharedData)
        {
          if (sharedDataTest == BossScene.BossTest.SharedDataTest.GGUnlock && GameManager.instance.GetStatusRecordInt("RecBossRushMode") == 1)
            flag1 = false;
        }
      }
      return flag1;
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
      public int value;
      public BossScene.BossTest.IntTest.Comparison comparison;

      public enum Comparison
      {
        Equal,
        NotEqual,
        MoreThan,
        LessThan,
      }
    }

    public enum SharedDataTest
    {
      GGUnlock,
    }
  }
}
