// Decompiled with JetBrains decompiler
// Type: AchievementPopupHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AchievementPopupHandler : MonoBehaviour
{
  public static AchievementPopupHandler Instance;
  public AchievementPopup template;
  private List<AchievementPopup> popups = new List<AchievementPopup>();
  public bool reverseOrder;
  private AchievementHandler achievements;
  private AchievementPopup lastPopup;

  private void Awake()
  {
    AchievementPopupHandler.Instance = this;
    if (!(bool) (Object) this.template)
      return;
    this.popups.Add(this.template);
    this.template.gameObject.SetActive(false);
  }

  private void Start() => this.achievements = GameManager.instance.achievementHandler;

  public void Setup(AchievementHandler handler)
  {
    this.achievements = handler;
    if (Platform.Current.HasNativeAchievementsDialog)
      return;
    this.achievements.AwardAchievementEvent += new AchievementHandler.AchievementAwarded(this.HandleAchievementEvent);
  }

  private void HandleAchievementEvent(string key)
  {
    Achievement achievement = this.achievements.achievementsList.FindAchievement(key);
    Sprite earnedIcon = achievement.earnedIcon;
    string name = Language.Language.Get(achievement.localizedTitle, "Achievements");
    string description = Language.Language.Get(achievement.localizedText, "Achievements");
    AchievementPopup pooledPopup = this.GetPooledPopup();
    if ((bool) (Object) pooledPopup)
    {
      pooledPopup.Setup(earnedIcon, name, description);
      this.lastPopup = pooledPopup;
      pooledPopup.OnFinish += new AchievementPopup.SelfEvent(this.DisableAll);
    }
    else
      Debug.LogError((object) "Could not get achievement popup!");
  }

  private AchievementPopup GetPooledPopup()
  {
    AchievementPopup pooledPopup = (AchievementPopup) null;
    foreach (AchievementPopup popup in this.popups)
    {
      if (!popup.gameObject.activeSelf)
      {
        pooledPopup = popup;
        break;
      }
    }
    if ((Object) pooledPopup == (Object) null && (bool) (Object) this.template)
    {
      pooledPopup = Object.Instantiate<GameObject>(this.template.gameObject, this.template.transform.parent).GetComponent<AchievementPopup>();
      this.popups.Add(pooledPopup);
    }
    if (this.reverseOrder)
      pooledPopup.transform.SetAsFirstSibling();
    else
      pooledPopup.transform.SetAsLastSibling();
    pooledPopup.gameObject.SetActive(true);
    return pooledPopup;
  }

  private void DisableAll(AchievementPopup sender)
  {
    sender.OnFinish -= new AchievementPopup.SelfEvent(this.DisableAll);
    if (!((Object) sender == (Object) this.lastPopup))
      return;
    foreach (Component popup in this.popups)
      popup.gameObject.SetActive(false);
  }
}
