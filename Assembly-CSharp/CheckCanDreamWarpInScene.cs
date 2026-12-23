// Decompiled with JetBrains decompiler
// Type: CheckCanDreamWarpInScene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System;
using System.Collections.Generic;

#nullable disable
[ActionCategory("Hollow Knight")]
public class CheckCanDreamWarpInScene : FSMUtility.CheckFsmStateAction
{
  private static Func<bool> bossRushCheck = (Func<bool>) (() => !GameManager.instance.playerData.GetBool("bossRushMode"));
  private Dictionary<string, Func<bool>> sceneCheckFunctions = new Dictionary<string, Func<bool>>()
  {
    {
      "GG_Atrium",
      CheckCanDreamWarpInScene.bossRushCheck
    },
    {
      "GG_Atrium_Roof",
      CheckCanDreamWarpInScene.bossRushCheck
    },
    {
      "GG_Workshop",
      CheckCanDreamWarpInScene.bossRushCheck
    },
    {
      "GG_Blue_Room",
      CheckCanDreamWarpInScene.bossRushCheck
    },
    {
      "GG_Land_of_Storms",
      (Func<bool>) (() => false)
    },
    {
      "GG_Unlock_Wastes",
      (Func<bool>) (() => false)
    }
  };

  public override bool IsTrue
  {
    get
    {
      string sceneNameString = GameManager.instance.GetSceneNameString();
      return !this.sceneCheckFunctions.ContainsKey(sceneNameString) || this.sceneCheckFunctions[sceneNameString]();
    }
  }
}
