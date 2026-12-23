// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.MenuTitleStyle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu.Config;

/// <summary>The styling options for the menu title.</summary>
public struct MenuTitleStyle
{
  /// <summary>
  /// The style preset of a standard menu title in the vanilla game.
  /// </summary>
  public static readonly MenuTitleStyle vanillaStyle = new MenuTitleStyle()
  {
    Pos = new AnchoredPosition()
    {
      ChildAnchor = new Vector2(0.5f, 0.5f),
      ParentAnchor = new Vector2(0.5f, 0.5f),
      Offset = new Vector2(0.0f, 544f)
    },
    TextSize = 75
  };
  /// <summary>The position of the title.</summary>
  public AnchoredPosition Pos;
  /// <summary>The text size of the title.</summary>
  public int TextSize;
}
