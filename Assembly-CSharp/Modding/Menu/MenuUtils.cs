// Decompiled with JetBrains decompiler
// Type: Modding.Menu.MenuUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Modding.Menu.Config;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>
/// Class containing some utilities for creating Menu Screens in the default style.
/// </summary>
public static class MenuUtils
{
  /// <summary>
  /// Create a MenuBuilder with the default size and position data, but no content or controls.
  /// </summary>
  /// <param name="title">The title to give the menu screen.</param>
  /// <returns>The MenuBuilder object.</returns>
  public static MenuBuilder CreateMenuBuilder(string title)
  {
    return new MenuBuilder(title).CreateTitle(title, MenuTitleStyle.vanillaStyle).CreateContentPane(RectTransformData.FromSizeAndPos(new RelVector2(new Vector2(1920f, 903f)), new AnchoredPosition(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.0f, -60f)))).CreateControlPane(RectTransformData.FromSizeAndPos(new RelVector2(new Vector2(1920f, 259f)), new AnchoredPosition(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.0f, -502f)))).SetDefaultNavGraph((INavigationGraph) new ChainedNavGraph());
  }

  /// <summary>
  /// Create a MenuBuilder with the default size and position data and a back button, but no content.
  /// </summary>
  /// <param name="title">The title to give the menu screen.</param>
  /// <param name="returnScreen">The screen to return to when the user hits back.</param>
  /// <param name="backButton">The back button.</param>
  /// <returns>The MenuBuilder object.</returns>
  public static MenuBuilder CreateMenuBuilderWithBackButton(
    string title,
    MenuScreen returnScreen,
    out MenuButton backButton)
  {
    MenuButton _backButton = (MenuButton) null;
    MenuBuilder builderWithBackButton = MenuUtils.CreateMenuBuilder(title).AddControls((IContentLayout) new SingleContentLayout(new AnchoredPosition(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.0f, -64f))), (Action<ContentArea>) (c => c.AddMenuButton("BackButton", new MenuButtonConfig()
    {
      Label = Language.Language.Get("NAV_BACK", "MainMenu"),
      CancelAction = (Action<MenuSelectable>) (_ => UIManager.instance.UIGoToDynamicMenu(returnScreen)),
      SubmitAction = (Action<MenuButton>) (_ => UIManager.instance.UIGoToDynamicMenu(returnScreen)),
      Proceed = true,
      Style = new MenuButtonStyle?(MenuButtonStyle.VanillaStyle)
    }, out _backButton)));
    backButton = _backButton;
    return builderWithBackButton;
  }

  /// <summary>Add Horizontal Options to the content area.</summary>
  /// <param name="entries">The menu data.</param>
  /// <param name="c">The content area to add the entries to.</param>
  /// <param name="returnScreen">The screen to return to when the user hits cancel.</param>
  public static void AddModMenuContent(
    List<IMenuMod.MenuEntry> entries,
    ContentArea c,
    MenuScreen returnScreen)
  {
    foreach (IMenuMod.MenuEntry entry1 in entries)
    {
      IMenuMod.MenuEntry entry = entry1;
      ContentArea content = c;
      string name = entry.Name;
      HorizontalOptionConfig horizontalOptionConfig = new HorizontalOptionConfig();
      horizontalOptionConfig.ApplySetting = (MenuSetting.ApplySetting) ((_, i) => entry.Saver(i));
      horizontalOptionConfig.RefreshSetting = (MenuSetting.RefreshSetting) ((s, _) => s.optionList.SetOptionTo(entry.Loader()));
      horizontalOptionConfig.CancelAction = (Action<MenuSelectable>) (_ => UIManager.instance.UIGoToDynamicMenu(returnScreen));
      ref HorizontalOptionConfig local1 = ref horizontalOptionConfig;
      DescriptionInfo? nullable;
      if (!string.IsNullOrEmpty(entry.Description))
        nullable = new DescriptionInfo?(new DescriptionInfo()
        {
          Text = entry.Description
        });
      else
        nullable = new DescriptionInfo?();
      local1.Description = nullable;
      horizontalOptionConfig.Label = entry.Name;
      horizontalOptionConfig.Options = entry.Values;
      horizontalOptionConfig.Style = new HorizontalOptionStyle?(HorizontalOptionStyle.VanillaStyle);
      HorizontalOptionConfig config = horizontalOptionConfig;
      MenuOptionHorizontal optionHorizontal;
      ref MenuOptionHorizontal local2 = ref optionHorizontal;
      content.AddHorizontalOption(name, config, out local2);
      optionHorizontal.menuSetting.RefreshValueFromGameSettings();
    }
  }

  /// <summary>Create a menu screen in the default style.</summary>
  /// <param name="title">The title to give the menu screen.</param>
  /// <param name="menuData">The data for the horizontal options.</param>
  /// <param name="returnScreen">The screen to return to when the user hits back.</param>
  /// <returns>A built menu screen in the default style.</returns>
  public static MenuScreen CreateMenuScreen(
    string title,
    List<IMenuMod.MenuEntry> menuData,
    MenuScreen returnScreen)
  {
    MenuButton backButton;
    MenuBuilder builderWithBackButton = MenuUtils.CreateMenuBuilderWithBackButton(title, returnScreen, out backButton);
    if (menuData.Count > 5)
      builderWithBackButton.AddContent((IContentLayout) new NullContentLayout(), (Action<ContentArea>) (c => c.AddScrollPaneContent(new ScrollbarConfig()
      {
        CancelAction = (Action<MenuPreventDeselect>) (_ => UIManager.instance.UIGoToDynamicMenu(returnScreen)),
        Navigation = new Navigation()
        {
          mode = Navigation.Mode.Explicit,
          selectOnUp = (Selectable) backButton,
          selectOnDown = (Selectable) backButton
        },
        Position = new AnchoredPosition()
        {
          ChildAnchor = new Vector2(0.0f, 1f),
          ParentAnchor = new Vector2(1f, 1f),
          Offset = new Vector2(-310f, 0.0f)
        }
      }, new RelLength((float) menuData.Count * 105f), (IContentLayout) RegularGridLayout.CreateVerticalLayout(105f), (Action<ContentArea>) (c => MenuUtils.AddModMenuContent(menuData, c, returnScreen)))));
    else
      builderWithBackButton.AddContent((IContentLayout) RegularGridLayout.CreateVerticalLayout(105f), (Action<ContentArea>) (c => MenuUtils.AddModMenuContent(menuData, c, returnScreen)));
    return builderWithBackButton.Build();
  }
}
