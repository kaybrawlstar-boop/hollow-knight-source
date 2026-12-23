// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.TextPanelConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu.Config;

/// <summary>Configuration options for creating a text panel.</summary>
public struct TextPanelConfig
{
  /// <summary>The text to render.</summary>
  public string Text;
  /// <summary>The font size of the text.</summary>
  public int Size;
  /// <summary>The font to render.</summary>
  public TextPanelConfig.TextFont Font;
  /// <summary>The position where the text should be anchored to.</summary>
  public TextAnchor Anchor;

  /// <summary>
  /// The four main fonts that Hollow Knight uses in the menus.
  /// </summary>
  public enum TextFont
  {
    /// <summary>The Trajan regular font.</summary>
    TrajanRegular,
    /// <summary>The Trajan bold font.</summary>
    TrajanBold,
    /// <summary>The perpetua font.</summary>
    Perpetua,
    /// <summary>The Noto Serif CJK SC regular font.</summary>
    NotoSerifCJKSCRegular,
  }
}
