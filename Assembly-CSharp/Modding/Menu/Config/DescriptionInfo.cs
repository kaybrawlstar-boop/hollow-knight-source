// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.DescriptionInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Menu.Config;

/// <summary>
/// Configuration options for a horizontal option's description text.
/// </summary>
public struct DescriptionInfo
{
  /// <summary>The text of the description.</summary>
  public string Text;
  /// <summary>The styling of the description text.</summary>
  public DescriptionStyle? Style;
}
