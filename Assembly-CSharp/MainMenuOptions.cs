// Decompiled with JetBrains decompiler
// Type: MainMenuOptions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine.UI;

#nullable disable
public class MainMenuOptions : PreselectOption
{
  public MenuButton startButton;
  public MenuButton optionsButton;
  public MenuButton achievementsButton;
  public MenuButton extrasButton;
  public MenuButton quitButton;

  public void ConfigureNavigation()
  {
    if (Platform.Current.HasNativeAchievementsDialog && GameManager.instance.gameConfig.hideExtrasMenu)
    {
      this.achievementsButton.gameObject.SetActive(false);
      this.extrasButton.gameObject.SetActive(false);
      Navigation navigation1 = this.optionsButton.navigation;
      Navigation navigation2 = this.quitButton.navigation;
      navigation1.selectOnDown = (Selectable) this.quitButton;
      navigation2.selectOnUp = (Selectable) this.optionsButton;
      this.optionsButton.navigation = navigation1;
      this.quitButton.navigation = navigation2;
    }
    else if (Platform.Current.HasNativeAchievementsDialog)
    {
      this.achievementsButton.gameObject.SetActive(false);
      Navigation navigation3 = this.optionsButton.navigation;
      Navigation navigation4 = this.extrasButton.navigation;
      navigation3.selectOnDown = (Selectable) this.extrasButton;
      navigation4.selectOnUp = (Selectable) this.optionsButton;
      this.optionsButton.navigation = navigation3;
      this.extrasButton.navigation = navigation4;
    }
    else
    {
      if (!GameManager.instance.gameConfig.hideExtrasMenu)
        return;
      this.extrasButton.gameObject.SetActive(false);
      Navigation navigation5 = this.achievementsButton.navigation;
      Navigation navigation6 = this.quitButton.navigation;
      navigation5.selectOnDown = (Selectable) this.quitButton;
      navigation6.selectOnUp = (Selectable) this.achievementsButton;
      this.achievementsButton.navigation = navigation5;
      this.quitButton.navigation = navigation6;
    }
  }
}
