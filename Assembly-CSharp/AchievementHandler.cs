// Decompiled with JetBrains decompiler
// Type: AchievementHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AchievementHandler : MonoBehaviour
{
  private GameManager gm;
  public AchievementsList achievementsListPrefab;
  public Sprite hiddenAchievementIcon;
  private List<string> queuedAchievements = new List<string>();
  private Dictionary<string, List<string>> achievementWhiteLists = new Dictionary<string, List<string>>()
  {
    {
      "GODS_GLORY",
      new List<string>()
      {
        "PANTHEON1",
        "PANTHEON2",
        "PANTHEON3",
        "PANTHEON4",
        "ENDINGD",
        "COMPLETIONGG"
      }
    }
  };

  public AchievementsList achievementsList { get; private set; }

  public event AchievementHandler.AchievementAwarded AwardAchievementEvent;

  private void Awake()
  {
    this.achievementsList = Object.Instantiate<AchievementsList>(this.achievementsListPrefab, this.transform);
  }

  private void Start() => this.gm = GameManager.instance;

  public void AwardAchievementToPlayer(string key)
  {
    if (this.achievementsList.FindAchievement(key) != null)
    {
      if (!this.CanAwardAchievement(key) || Platform.Current.IsAchievementUnlocked(key).GetValueOrDefault())
        return;
      Platform.Current.PushAchievementUnlock(key);
      if (this.gm.gameSettings.showNativeAchievementPopups != 1)
        return;
      if (this.AwardAchievementEvent != null)
        this.AwardAchievementEvent(key);
      else
        Debug.LogError((object) "AwardAchievement has no subscribers.");
    }
    else
      Debug.LogError((object) ("No such achievement exists in the AchievementsList: " + key));
  }

  public bool AchievementWasAwarded(string key)
  {
    if (this.achievementsList.FindAchievement(key) != null)
      return Platform.Current.IsAchievementUnlocked(key).GetValueOrDefault();
    Debug.LogError((object) ("No such achievement exists in AchievementsList: " + key));
    return false;
  }

  public void ResetAllAchievements() => Platform.Current.ResetAchievements();

  public void FlushRecordsToDisk() => Platform.Current.SharedData.Save();

  public void QueueAchievement(string key)
  {
    if (this.queuedAchievements.Contains(key))
      return;
    this.queuedAchievements.Add(key);
  }

  public void AwardQueuedAchievements()
  {
    foreach (string queuedAchievement in this.queuedAchievements)
      this.AwardAchievementToPlayer(queuedAchievement);
    this.queuedAchievements.Clear();
  }

  public void AwardAllAchievements()
  {
    foreach (Achievement achievement in this.achievementsList.achievements)
      this.AwardAchievementToPlayer(achievement.key);
  }

  private bool CanAwardAchievement(string key)
  {
    if ((bool) (Object) GameManager.instance)
    {
      string currentMapZone = GameManager.instance.GetCurrentMapZone();
      if (this.achievementWhiteLists.ContainsKey(currentMapZone) && !this.achievementWhiteLists[currentMapZone].Contains(key))
      {
        Debug.LogWarning((object) $"Achievement <b>{key}</b> can not be awarded in map zone <b>{currentMapZone}</b>");
        return false;
      }
    }
    return true;
  }

  public delegate void AchievementAwarded(string key);
}
