// Decompiled with JetBrains decompiler
// Type: SaveDataUpgradeHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

#nullable disable
public static class SaveDataUpgradeHandler
{
  private static readonly SaveDataUpgradeHandler.SceneSplit[] splitScenes = new SaveDataUpgradeHandler.SceneSplit[9]
  {
    new SaveDataUpgradeHandler.SceneSplit("Deepnest_26", "1.3.0.0", new string[1]
    {
      "Deepnest_26b"
    }),
    new SaveDataUpgradeHandler.SceneSplit("Deepnest_East_14", "1.3.0.0", new string[1]
    {
      "Deepnest_East_14b"
    }),
    new SaveDataUpgradeHandler.SceneSplit("Ruins1_31", "1.3.0.1", new string[1]
    {
      "Ruins1_31b"
    }),
    new SaveDataUpgradeHandler.SceneSplit("Hive_03", "1.3.0.2", new string[1]
    {
      "Hive_03_c"
    }),
    new SaveDataUpgradeHandler.SceneSplit("Ruins2_01", "1.3.0.2", new string[1]
    {
      "Ruins2_01_b"
    }),
    new SaveDataUpgradeHandler.SceneSplit("Ruins2_11", "1.3.0.2", new string[1]
    {
      "Ruins2_11_b"
    }),
    new SaveDataUpgradeHandler.SceneSplit("Ruins2_03", "1.3.0.3", new string[1]
    {
      "Ruins2_03b"
    }),
    new SaveDataUpgradeHandler.SceneSplit("Ruins1_05", "1.3.0.3", new string[1]
    {
      "Ruins1_05c"
    }),
    new SaveDataUpgradeHandler.SceneSplit("Hive_01", "1.3.0.4", new string[1]
    {
      "Hive_01_b"
    })
  };
  private static readonly Dictionary<System.Type, SaveDataUpgradeHandler.SystemDataUpgrade> systemDataUpgrades = new Dictionary<System.Type, SaveDataUpgradeHandler.SystemDataUpgrade>()
  {
    {
      typeof (InputHandler),
      new SaveDataUpgradeHandler.SystemDataUpgrade()
      {
        TargetVersion = new Version("1.4.0.0"),
        UpgradeAction = (Action<object>) (obj =>
        {
          InputHandler inputHandler = (InputHandler) obj;
          inputHandler.ResetDefaultKeyBindings();
          inputHandler.ResetDefaultControllerButtonBindings();
          inputHandler.ResetAllControllerButtonBindings();
        })
      }
    }
  };

  private static string CleanupVersionText(string versionText)
  {
    return Regex.Replace(versionText, "[A-Za-z ]", "");
  }

  private static void ClearDreamGate(
    SaveDataUpgradeHandler.SceneSplit sceneSplit,
    ref string dreamGateScene)
  {
    if (!(sceneSplit.SceneName == dreamGateScene))
      return;
    dreamGateScene = "";
  }

  private static void UpdateMap(
    SaveDataUpgradeHandler.SceneSplit sceneSplit,
    ref List<string> scenesMapped)
  {
    if (!scenesMapped.Contains(sceneSplit.SceneName))
      return;
    foreach (string newSceneName in sceneSplit.NewSceneNames)
    {
      if (!scenesMapped.Contains(newSceneName))
        scenesMapped.Add(newSceneName);
    }
  }

  public static void UpgradeSaveData(ref PlayerData playerData)
  {
    if (playerData.GetString("dreamGateScene") == "Hive_05")
      playerData.SetStringSwappedArgs("", "dreamGateScene");
    foreach (SaveDataUpgradeHandler.SceneSplit splitScene in SaveDataUpgradeHandler.splitScenes)
    {
      if (splitScene.ShouldHandleSplit(playerData.GetString("version")))
      {
        SaveDataUpgradeHandler.ClearDreamGate(splitScene, ref playerData.dreamGateScene);
        SaveDataUpgradeHandler.UpdateMap(splitScene, ref playerData.scenesMapped);
      }
    }
    PersistentBoolData persistentBoolData1 = new PersistentBoolData()
    {
      id = "Mawlek Body",
      sceneName = "Crossroads_09"
    };
    PersistentBoolData persistentBoolData2 = new PersistentBoolData()
    {
      id = "Battle Scene",
      sceneName = "Crossroads_09"
    };
    PersistentBoolData myState = SceneData.instance.FindMyState(persistentBoolData1);
    if (myState != null && myState.activated)
    {
      persistentBoolData2.activated = true;
      SceneData.instance.SaveMyState(persistentBoolData2);
    }
    if (playerData.GetBool("gotShadeCharm"))
      playerData.SetIntSwappedArgs(4, "royalCharmState");
    if (playerData.GetBool("colosseumGoldCompleted") && !playerData.GetVariable<List<string>>("unlockedBossScenes").Contains("God Tamer Boss Scene"))
      playerData.GetVariable<List<string>>("unlockedBossScenes").Add("God Tamer Boss Scene");
    bool flag = false;
    for (int index = playerData.GetVariable<List<string>>("unlockedBossScenes").Count - 1; index >= 0; --index)
    {
      if (!(playerData.GetVariable<List<string>>("unlockedBossScenes")[index] != "God Tamer Boss Scene"))
      {
        if (flag)
          playerData.GetVariable<List<string>>("unlockedBossScenes").RemoveAt(index);
        else
          flag = true;
      }
    }
  }

  public static void UpgradeSystemData<T>(T system)
  {
    System.Type key1 = typeof (T);
    if (!SaveDataUpgradeHandler.systemDataUpgrades.ContainsKey(key1))
      return;
    string key2 = $"lastSystemVersion_{key1.ToString()}";
    Version version = new Version(Platform.Current.SharedData.GetString(key2, "0.0.0.0"));
    SaveDataUpgradeHandler.SystemDataUpgrade systemDataUpgrade = SaveDataUpgradeHandler.systemDataUpgrades[key1];
    Version targetVersion = systemDataUpgrade.TargetVersion;
    if (!(version < targetVersion))
      return;
    systemDataUpgrade.UpgradeAction((object) system);
    Platform.Current.SharedData.SetString(key2, "1.5.78.11833");
  }

  private class SceneSplit
  {
    public string SceneName;
    public string Version;
    public string[] NewSceneNames;

    public SceneSplit(string sceneName, string version, params string[] newSceneNames)
    {
      this.SceneName = sceneName;
      this.Version = version;
      this.NewSceneNames = newSceneNames;
    }

    public bool ShouldHandleSplit(string otherVersion)
    {
      otherVersion = SaveDataUpgradeHandler.CleanupVersionText(otherVersion);
      return new Version(this.Version).CompareTo(new Version(otherVersion)) > 0;
    }
  }

  private struct SystemDataUpgrade
  {
    public Version TargetVersion;
    public Action<object> UpgradeAction;
  }
}
