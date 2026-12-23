// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.DescriptionStyle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu.Config;

/// <summary>
/// The styling options of a horizontal option's description text
/// </summary>
public struct DescriptionStyle
{
  /// <summary>
  /// The style preset of a single line description in the vanilla game.
  /// </summary>
  public static readonly DescriptionStyle HorizOptionSingleLineVanillaStyle = new DescriptionStyle()
  {
    TextSize = 38,
    TextAnchor = TextAnchor.UpperLeft,
    Size = new RelVector2(new RelLength(0.0f, 1f), new RelLength(40f))
  };
  /// <summary>
  /// The style preset of a single line description in the vanilla game.
  /// </summary>
  public static readonly DescriptionStyle MenuButtonSingleLineVanillaStyle = new DescriptionStyle()
  {
    TextSize = 38,
    TextAnchor = TextAnchor.UpperCenter,
    Size = new RelVector2(new RelLength(1000f), new RelLength(40f))
  };
  /// <summary>The size of the text on the description.</summary>
  public int TextSize;
  /// <summary>The position the text should be anchored in.</summary>
  public TextAnchor TextAnchor;
  /// <summary>The height of the description text.</summary>
  public RelVector2 Size;
}
