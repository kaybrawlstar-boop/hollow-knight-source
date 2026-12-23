// Decompiled with JetBrains decompiler
// Type: GameMenuOptions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using HKMenu;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class GameMenuOptions : MonoBehaviour, IMenuOptionLayout
{
  public MenuScreen gameOptionsMenuScreen;
  public MenuSelectable languageOption;
  public GameObject languageOptionDescription;
  public MenuSelectable backerOption;
  public MenuSelectable nativeAchievementsOption;
  public MenuSelectable resetButton;
  public MenuSelectable applyButton;
  public bool reconfigureOnEnable;

  private void OnEnable()
  {
    if (!this.reconfigureOnEnable)
      return;
    this.ConfigureNavigation();
  }

  public void ConfigureNavigation()
  {
    if (GameManager.instance.gameState != GameState.MAIN_MENU)
    {
      this.languageOption.interactable = false;
      this.languageOption.transform.parent.gameObject.SetActive(true);
      this.languageOptionDescription.SetActive(true);
      Navigation navigation1 = this.backerOption.navigation;
      Navigation navigation2 = this.applyButton.navigation;
      navigation1.selectOnUp = (Selectable) this.applyButton;
      navigation2.selectOnDown = (Selectable) this.backerOption;
      this.backerOption.navigation = navigation1;
      this.applyButton.navigation = navigation2;
      this.gameOptionsMenuScreen.defaultHighlight = (Selectable) this.backerOption;
    }
    else
    {
      this.languageOption.interactable = true;
      this.languageOption.transform.parent.gameObject.SetActive(true);
      this.languageOptionDescription.SetActive(false);
      this.gameOptionsMenuScreen.defaultHighlight = (Selectable) this.languageOption;
    }
    if ((bool) (Object) this.languageOption && this.languageOption is MenuLanguageSetting)
      ((MenuLanguageSetting) this.languageOption).UpdateAlpha();
    if (!Platform.Current.HasNativeAchievementsDialog)
      return;
    this.nativeAchievementsOption.transform.parent.gameObject.SetActive(false);
  }
}
