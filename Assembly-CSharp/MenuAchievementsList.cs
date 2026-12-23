// Decompiled with JetBrains decompiler
// Type: MenuAchievementsList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class MenuAchievementsList : MonoBehaviour
{
  public MenuAchievement menuAchievementPrefab;
  [SerializeField]
  private List<MenuAchievement> menuAchievementsList;

  [SerializeField]
  public bool init { get; private set; }

  public void AddMenuAchievement(MenuAchievement achievement)
  {
    this.menuAchievementsList.Add(achievement);
  }

  public MenuAchievement FindAchievement(string key)
  {
    for (int index = 0; index < this.menuAchievementsList.Count; ++index)
    {
      if (this.menuAchievementsList[index].name == key)
        return this.menuAchievementsList[index];
    }
    return (MenuAchievement) null;
  }

  public void MarkInit() => this.init = true;
}
