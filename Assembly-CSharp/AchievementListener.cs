// Decompiled with JetBrains decompiler
// Type: AchievementListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using TMPro;
using UnityEngine;

#nullable disable
public class AchievementListener : MonoBehaviour
{
  private GameManager gm;
  public SpriteRenderer icon;
  public TextMeshPro title;
  public TextMeshPro text;
  public PlayMakerFSM fsmToSendEvent;
  public string eventName;

  private void OnEnable()
  {
    if (!(bool) (Object) this.gm)
      this.gm = GameManager.instance;
    Debug.Log((object) (this.name + " enabled, subscribing to AwardAchievement."));
    this.gm.achievementHandler.AwardAchievementEvent += new AchievementHandler.AchievementAwarded(this.CaptureAchievementEvent);
  }

  private void OnDisable()
  {
    this.gm.achievementHandler.AwardAchievementEvent -= new AchievementHandler.AchievementAwarded(this.CaptureAchievementEvent);
  }

  private void CaptureAchievementEvent(string achievementKey)
  {
    Debug.Log((object) ("*** Achievement Awarded! *** " + achievementKey));
    Achievement achievement = this.gm.achievementHandler.achievementsList.FindAchievement(achievementKey);
    this.icon.sprite = achievement.earnedIcon;
    this.title.text = Language.Language.Get(achievement.localizedTitle, "Achievements");
    this.text.text = Language.Language.Get(achievement.localizedText, "Achievements");
    if (!(bool) (Object) this.fsmToSendEvent || string.IsNullOrEmpty(this.eventName))
      return;
    this.fsmToSendEvent.SendEvent(this.eventName);
  }
}
