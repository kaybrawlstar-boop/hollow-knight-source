// Decompiled with JetBrains decompiler
// Type: BossStatueSetUnlockIndicator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BossStatueSetUnlockIndicator : MonoBehaviour
{
  private int newStatueCount;

  private void Start()
  {
    foreach (BossStatue bossStatue in Object.FindObjectsOfType<BossStatue>())
    {
      if (this.CheckIfNewBossStatue(bossStatue.StatueState) || this.CheckIfNewBossStatue(bossStatue.DreamStatueState))
      {
        ++this.newStatueCount;
        bossStatue.OnSeenNewStatue += (BossStatue.SeenNewStatueEvent) (() =>
        {
          --this.newStatueCount;
          if (this.newStatueCount == 0)
          {
            GameManager.instance.playerData.SetBoolSwappedArgs(false, "unlockedNewBossStatue");
          }
          else
          {
            if (this.newStatueCount >= 0)
              return;
            Debug.LogError((object) "New statue count fell below zero. This means something has gone wrong!");
          }
        });
      }
    }
  }

  private bool CheckIfNewBossStatue(BossStatue.Completion completion)
  {
    return completion.isUnlocked && !completion.hasBeenSeen;
  }
}
