// Decompiled with JetBrains decompiler
// Type: Modding.Menu.MenuResources
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu;

/// <summary>Cached resources for the menu api to use</summary>
public class MenuResources
{
  public static Font TrajanRegular { get; private set; }

  public static Font TrajanBold { get; private set; }

  public static Font Perpetua { get; private set; }

  public static Font NotoSerifCJKSCRegular { get; private set; }

  public static RuntimeAnimatorController MenuTopFleurAnimator { get; private set; }

  public static RuntimeAnimatorController MenuCursorAnimator { get; private set; }

  public static RuntimeAnimatorController MenuButtonFlashAnimator { get; private set; }

  public static AnimatorOverrideController TextHideShowAnimator { get; private set; }

  public static Sprite ScrollbarHandleSprite { get; private set; }

  public static Sprite ScrollbarBackgroundSprite { get; private set; }

  static MenuResources() => MenuResources.ReloadResources();

  /// <summary>
  /// Reloads all resources, searching to find each one again.
  /// </summary>
  public static void ReloadResources()
  {
    foreach (RuntimeAnimatorController animatorController in Resources.FindObjectsOfTypeAll<RuntimeAnimatorController>())
    {
      if ((Object) animatorController != (Object) null)
      {
        switch (animatorController.name)
        {
          case "Menu Animate In Out":
            MenuResources.MenuTopFleurAnimator = animatorController;
            continue;
          case "Menu Fleur":
            MenuResources.MenuCursorAnimator = animatorController;
            continue;
          case "Menu Flash Effect":
            MenuResources.MenuButtonFlashAnimator = animatorController;
            continue;
          default:
            continue;
        }
      }
    }
    foreach (AnimatorOverrideController overrideController in Resources.FindObjectsOfTypeAll<AnimatorOverrideController>())
    {
      if ((Object) overrideController != (Object) null && overrideController.name == "TextHideShow")
        MenuResources.TextHideShowAnimator = overrideController;
    }
    foreach (Font font in Resources.FindObjectsOfTypeAll<Font>())
    {
      if ((Object) font != (Object) null)
      {
        switch (font.name)
        {
          case "TrajanPro-Regular":
            MenuResources.TrajanRegular = font;
            continue;
          case "TrajanPro-Bold":
            MenuResources.TrajanBold = font;
            continue;
          case "Perpetua":
            MenuResources.Perpetua = font;
            continue;
          case "NotoSerifCJKsc-Regular":
            MenuResources.NotoSerifCJKSCRegular = font;
            continue;
          default:
            continue;
        }
      }
    }
    foreach (Sprite sprite in Resources.FindObjectsOfTypeAll<Sprite>())
    {
      if ((Object) sprite != (Object) null)
      {
        switch (sprite.name)
        {
          case "scrollbar_fleur_new":
            MenuResources.ScrollbarHandleSprite = sprite;
            continue;
          case "scrollbar_single":
            MenuResources.ScrollbarBackgroundSprite = sprite;
            continue;
          default:
            continue;
        }
      }
    }
  }
}
