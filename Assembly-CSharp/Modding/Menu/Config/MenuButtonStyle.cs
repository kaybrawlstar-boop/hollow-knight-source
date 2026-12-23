// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.MenuButtonStyle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Menu.Config;

/// <summary>The styling options for a menu button.</summary>
public struct MenuButtonStyle
{
  /// <summary>The style preset of a menu button in the vanilla game.</summary>
  public static readonly MenuButtonStyle VanillaStyle = new MenuButtonStyle()
  {
    Height = new RelLength(60f),
    TextSize = 45
  };
  /// <summary>The size of the menu button.</summary>
  public RelLength Height;
  /// <summary>The size of the text on the button.</summary>
  public int TextSize;
}
