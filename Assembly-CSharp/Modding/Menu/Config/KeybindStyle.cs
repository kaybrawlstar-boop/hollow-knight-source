// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.KeybindStyle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Menu.Config;

/// <summary>The styling options of a keybind menu item.</summary>
public struct KeybindStyle
{
  /// <summary>The style preset of a keybind in the vanilla game.</summary>
  public static readonly KeybindStyle VanillaStyle = new KeybindStyle()
  {
    LabelTextSize = 37
  };
  /// <summary>The text size of the label text.</summary>
  public int LabelTextSize;
}
