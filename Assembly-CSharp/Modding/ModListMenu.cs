// Decompiled with JetBrains decompiler
// Type: Modding.ModListMenu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using Modding.Menu;
using Modding.Menu.Config;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding;

internal class ModListMenu
{
  private MenuScreen screen;
  private Dictionary<ModLoader.ModInstance, bool> changedMods = new Dictionary<ModLoader.ModInstance, bool>();
  public static Dictionary<IMod, MenuScreen> ModScreens = new Dictionary<IMod, MenuScreen>();

  internal void InitMenuCreation()
  {
    UIManager.BeforeHideDynamicMenu += new Action(this.ToggleMods);
    UIManager.EditMenus += (Action) (() =>
    {
      ModListMenu.ModScreens = new Dictionary<IMod, MenuScreen>();
      MenuBuilder menuBuilder = new MenuBuilder(nameof (ModListMenu));
      this.screen = menuBuilder.Screen;
      menuBuilder.CreateTitle("Mods", MenuTitleStyle.vanillaStyle).SetDefaultNavGraph((INavigationGraph) new ChainedNavGraph()).CreateContentPane(RectTransformData.FromSizeAndPos(new RelVector2(new Vector2(1920f, 903f)), new AnchoredPosition(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.0f, -60f)))).CreateControlPane(RectTransformData.FromSizeAndPos(new RelVector2(new Vector2(1920f, 259f)), new AnchoredPosition(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.0f, -502f)))).AddContent((IContentLayout) new NullContentLayout(), (Action<ContentArea>) (c => c.AddScrollPaneContent(new ScrollbarConfig()
      {
        CancelAction = (Action<MenuPreventDeselect>) (_ => this.ApplyChanges()),
        Navigation = new Navigation()
        {
          mode = Navigation.Mode.Explicit
        },
        Position = new AnchoredPosition()
        {
          ChildAnchor = new Vector2(0.0f, 1f),
          ParentAnchor = new Vector2(1f, 1f),
          Offset = new Vector2(-310f, 0.0f)
        },
        SelectionPadding = (Func<RectTransform, (float, float)>) (_ => (-120f, 120f))
      }, new RelLength(0.0f), (IContentLayout) RegularGridLayout.CreateVerticalLayout(105f), (Action<ContentArea>) (c =>
      {
        foreach (ModLoader.ModInstance modInstance in ModLoader.ModInstances)
        {
          ModLoader.ModInstance modInst = modInstance;
          if (!modInst.Error.HasValue)
          {
            ModToggleDelegates? toggleDelegates = new ModToggleDelegates?();
            if (modInst.Mod is ITogglableMod)
            {
              try
              {
                IMod mod4 = modInst.Mod;
                if ((!(mod4 is IMenuMod menuMod2) || !menuMod2.ToggleButtonInsideMenu) && (!(mod4 is ICustomMenuMod customMenuMod2) || !customMenuMod2.ToggleButtonInsideMenu))
                {
                  RectTransform component = c.ContentObject.GetComponent<RectTransform>();
                  component.sizeDelta = new Vector2(0.0f, component.sizeDelta.y + 105f);
                  MenuOptionHorizontal horizontalOption;
                  c.AddHorizontalOption(modInst.Name, new HorizontalOptionConfig()
                  {
                    ApplySetting = (MenuSetting.ApplySetting) ((self, ind) => this.changedMods[modInst] = ind == 1),
                    CancelAction = (Action<MenuSelectable>) (_ => this.ApplyChanges()),
                    Label = modInst.Name,
                    Options = new string[2]
                    {
                      Language.Language.Get("MOH_OFF", "MainMenu"),
                      Language.Language.Get("MOH_ON", "MainMenu")
                    },
                    RefreshSetting = (MenuSetting.RefreshSetting) ((self, apply) => self.optionList.SetOptionTo(modInst.Enabled ? 1 : 0)),
                    Style = new HorizontalOptionStyle?(HorizontalOptionStyle.VanillaStyle),
                    Description = new DescriptionInfo?(new DescriptionInfo()
                    {
                      Text = "v" + modInst.Mod.GetVersionSafe("???")
                    })
                  }, out horizontalOption);
                  horizontalOption.menuSetting.RefreshValueFromGameSettings();
                }
                else
                  toggleDelegates = new ModToggleDelegates?(new ModToggleDelegates()
                  {
                    SetModEnabled = (Action<bool>) (enabled => this.changedMods[modInst] = enabled),
                    GetModEnabled = (Func<bool>) (() => modInst.Enabled),
                    ApplyChange = (Action) (() => { })
                  });
              }
              catch (Exception ex)
              {
                Logger.APILogger.LogError((object) ex);
              }
            }
            if (modInst.Mod is IMenuMod)
            {
              try
              {
                MenuScreen menu = this.CreateModMenu(modInst, toggleDelegates);
                RectTransform component = c.ContentObject.GetComponent<RectTransform>();
                component.sizeDelta = new Vector2(0.0f, component.sizeDelta.y + 105f);
                c.AddMenuButton(modInst.Name + "_Settings", new MenuButtonConfig()
                {
                  Style = new MenuButtonStyle?(MenuButtonStyle.VanillaStyle),
                  CancelAction = (Action<MenuSelectable>) (_ => this.ApplyChanges()),
                  Label = modInst.Mod.GetMenuButtonText(),
                  SubmitAction = (Action<MenuButton>) (_ => UIManager.instance.UIGoToDynamicMenu(menu)),
                  Proceed = true,
                  Description = new DescriptionInfo?(new DescriptionInfo()
                  {
                    Text = "v" + modInst.Mod.GetVersionSafe("???")
                  })
                });
                ModListMenu.ModScreens[modInst.Mod] = menu;
              }
              catch (Exception ex)
              {
                Logger.APILogger.LogError($"Error creating menu for IMenuMod {modInst.Name}\n{ex?.ToString()}");
              }
            }
            else if (modInst.Mod is ICustomMenuMod mod3)
            {
              try
              {
                MenuScreen menu = mod3.GetMenuScreen(this.screen, toggleDelegates);
                RectTransform component = c.ContentObject.GetComponent<RectTransform>();
                component.sizeDelta = new Vector2(0.0f, component.sizeDelta.y + 105f);
                c.AddMenuButton(modInst.Name + "_Settings", new MenuButtonConfig()
                {
                  Style = new MenuButtonStyle?(MenuButtonStyle.VanillaStyle),
                  CancelAction = (Action<MenuSelectable>) (_ => this.ApplyChanges()),
                  Label = modInst.Mod.GetMenuButtonText(),
                  SubmitAction = (Action<MenuButton>) (_ => UIManager.instance.UIGoToDynamicMenu(menu)),
                  Proceed = true,
                  Description = new DescriptionInfo?(new DescriptionInfo()
                  {
                    Text = "v" + modInst.Mod.GetVersionSafe("???")
                  })
                });
                ModListMenu.ModScreens[modInst.Mod] = menu;
              }
              catch (Exception ex)
              {
                Logger.APILogger.LogError($"Error creating menu for ICustomMenuMod {modInst.Name}\n{ex?.ToString()}");
              }
            }
          }
        }
      })))).AddControls((IContentLayout) new SingleContentLayout(new AnchoredPosition(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.0f, -64f))), (Action<ContentArea>) (c => c.AddMenuButton("BackButton", new MenuButtonConfig()
      {
        Label = Language.Language.Get("NAV_BACK", "MainMenu"),
        CancelAction = (Action<MenuSelectable>) (_ => this.ApplyChanges()),
        SubmitAction = (Action<MenuButton>) (_ => this.ApplyChanges()),
        Proceed = true,
        Style = new MenuButtonStyle?(MenuButtonStyle.VanillaStyle)
      }))).Build();
      MenuScreen optionsMenuScreen = UIManager.instance.optionsMenuScreen;
      MenuButtonList mbl = optionsMenuScreen.gameObject.GetComponent<MenuButtonList>();
      new ContentArea(optionsMenuScreen.content.gameObject, (IContentLayout) new SingleContentLayout(new Vector2(0.5f, 0.5f))).AddWrappedItem("ModMenuButtonWrapper", (Action<ContentArea>) (c =>
      {
        MenuButton button;
        c.AddMenuButton("ModMenuButton", new MenuButtonConfig()
        {
          CancelAction = (Action<MenuSelectable>) (self => UIManager.instance.UILeaveOptionsMenu()),
          Label = "Mods",
          SubmitAction = new Action<MenuButton>(this.GoToModListMenu),
          Proceed = true,
          Style = new MenuButtonStyle?(MenuButtonStyle.VanillaStyle)
        }, out button);
        mbl.AddSelectableEnd((Selectable) button, 1);
      }));
      mbl.RecalculateNavigation();
    });
  }

  private void ToggleMods()
  {
    foreach (KeyValuePair<ModLoader.ModInstance, bool> changedMod in this.changedMods)
    {
      ModLoader.ModInstance key;
      bool flag1;
      changedMod.Deconstruct<ModLoader.ModInstance, bool>(out key, out flag1);
      ModLoader.ModInstance mod = key;
      bool flag2 = flag1;
      string name = mod.Name;
      if (flag2)
        ModLoader.LoadMod(mod);
      else
        ModLoader.UnloadMod(mod);
    }
    this.changedMods.Clear();
  }

  private void ApplyChanges()
  {
    this.ToggleMods();
    UIManager.instance.UILeaveDynamicMenu(UIManager.instance.optionsMenuScreen, MainMenuState.OPTIONS_MENU);
  }

  private MenuScreen CreateModMenu(
    ModLoader.ModInstance modInst,
    ModToggleDelegates? toggleDelegates)
  {
    IMenuMod mod = modInst.Mod as IMenuMod;
    IMenuMod.MenuEntry? nullable;
    if (toggleDelegates.HasValue)
    {
      ModToggleDelegates dels = toggleDelegates.GetValueOrDefault();
      nullable = new IMenuMod.MenuEntry?(new IMenuMod.MenuEntry()
      {
        Name = modInst.Name,
        Values = new string[2]
        {
          Language.Language.Get("MOH_OFF", "MainMenu"),
          Language.Language.Get("MOH_ON", "MainMenu")
        },
        Saver = (Action<int>) (v => dels.SetModEnabled(v == 1)),
        Loader = (Func<int>) (() => dels.GetModEnabled() ? 1 : 0)
      });
    }
    else
      nullable = new IMenuMod.MenuEntry?();
    IMenuMod.MenuEntry? toggleButtonEntry = nullable;
    return MenuUtils.CreateMenuScreen(modInst.Name, mod.GetMenuData(toggleButtonEntry), this.screen);
  }

  private void GoToModListMenu(object _) => this.GoToModListMenu();

  private void GoToModListMenu() => UIManager.instance.UIGoToDynamicMenu(this.screen);
}
