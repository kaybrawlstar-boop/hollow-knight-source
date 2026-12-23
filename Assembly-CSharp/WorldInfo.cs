// Decompiled with JetBrains decompiler
// Type: WorldInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class WorldInfo : ScriptableObject
{
  public WorldInfo.SceneInfo[] Scenes;
  private static string[] NonGameplaySceneName = new string[20]
  {
    "Pre_Menu_Intro",
    "Menu_Title",
    "BetaEnd",
    "Knight_Pickup",
    "Opening_Sequence",
    "Prologue_Excerpt",
    "Intro_Cutscene_Prologue",
    "Intro_Cutscene",
    "Cinematic_Stag_travel",
    "Cinematic_Ending_A",
    "Cinematic_Ending_B",
    "Cinematic_Ending_C",
    "End_Credits",
    "Cinematic_MrMushroom",
    "Menu_Credits",
    "End_Game_Completion",
    "PermaDeath",
    "PermaDeath_Unlock",
    "Cinematic_Ending_D",
    "Cinematic_Ending_E"
  };

  public static bool NameLooksLikeGameplayScene(string sceneName)
  {
    return Array.IndexOf<string>(WorldInfo.NonGameplaySceneName, sceneName) == -1 && !sceneName.EndsWith("_boss_defeated", StringComparison.InvariantCultureIgnoreCase) && !sceneName.EndsWith("_boss", StringComparison.InvariantCultureIgnoreCase) && !sceneName.EndsWith("_preload", StringComparison.InvariantCultureIgnoreCase);
  }

  public WorldInfo.SceneInfo GetSceneInfo(string sceneName)
  {
    for (int index = 0; index < this.Scenes.Length; ++index)
    {
      WorldInfo.SceneInfo scene = this.Scenes[index];
      if (scene.SceneName.Equals(sceneName, StringComparison.InvariantCultureIgnoreCase))
        return scene;
    }
    return (WorldInfo.SceneInfo) null;
  }

  [Serializable]
  public class SceneInfo
  {
    public string SceneName;
    public WorldInfo.TransitionInfo[] Transitions;
    public int ZoneTags;
  }

  [Serializable]
  public struct TransitionInfo
  {
    public string DoorName;
    public string DestinationSceneName;
    public string DestinationDoorName;
  }

  [Flags]
  public enum ZoneTags
  {
    None = 0,
    Room = 1,
    Crossroads = 2,
    Ruins = 4,
    Fungus1 = 8,
    Fungus2 = 16, // 0x00000010
    Fungus3 = 32, // 0x00000020
    Cliffs = 64, // 0x00000040
    RestingGrounds = 128, // 0x00000080
    Mines = 256, // 0x00000100
    Deepnest = 512, // 0x00000200
    Deepnest_East = 1024, // 0x00000400
    Abyss = 2048, // 0x00000800
    Waterways = 4096, // 0x00001000
    White_Palace = 8192, // 0x00002000
    Hive = 16384, // 0x00004000
    Grimm = 32768, // 0x00008000
    Dream = 65536, // 0x00010000
    Tutorial = 131072, // 0x00020000
    SpecialA = 262144, // 0x00040000
    SpecialB = 524288, // 0x00080000
  }
}
