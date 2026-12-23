// Decompiled with JetBrains decompiler
// Type: VideoMenuOptions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HKMenu;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class VideoMenuOptions : MonoBehaviour, IMenuOptionLayout
{
  public MenuScreen videoMenuScreen;
  public MenuSelectable vsyncOption;
  public MenuSelectable frameCapOption;
  public MenuSelectable screenScaleOption;
  public MenuSelectable resetButton;
  public MenuSelectable applyButton;

  public void ConfigureNavigation()
  {
    if (!GameManager.instance.gameConfig.enableTFRSetting)
      return;
    this.frameCapOption.transform.parent.gameObject.SetActive(true);
    this.vsyncOption.navigation = this.vsyncOption.navigation with
    {
      selectOnDown = (Selectable) this.frameCapOption
    };
    this.screenScaleOption.navigation = this.screenScaleOption.navigation with
    {
      selectOnUp = (Selectable) this.frameCapOption
    };
  }
}
