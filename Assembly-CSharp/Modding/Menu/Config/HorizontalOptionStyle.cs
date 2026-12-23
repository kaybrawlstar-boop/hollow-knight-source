// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.HorizontalOptionStyle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu.Config;

/// <summary>The styling options for a horizontal option.</summary>
public struct HorizontalOptionStyle
{
  /// <summary>
  /// The style preset of a horizontal option in the vanilla game.
  /// </summary>
  public static readonly HorizontalOptionStyle VanillaStyle = new HorizontalOptionStyle()
  {
    Size = new RelVector2()
    {
      Relative = new Vector2(),
      Delta = new Vector2(1000f, 60f)
    },
    LabelTextSize = 46,
    ValueTextSize = 46
  };
  /// <summary>The size of the main option.</summary>
  public RelVector2 Size;
  /// <summary>The size of the text on the option label.</summary>
  public int LabelTextSize;
  /// <summary>The size of the text on the option value.</summary>
  public int ValueTextSize;
}
