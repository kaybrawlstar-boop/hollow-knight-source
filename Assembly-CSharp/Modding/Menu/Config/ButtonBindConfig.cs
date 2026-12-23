// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.ButtonBindConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace Modding.Menu.Config;

/// <summary>
/// Configuration options for creating a menu buttonBind option.
/// </summary>
public struct ButtonBindConfig
{
  /// <summary>The displayed text for the name of the ButtonBind.</summary>
  public string Label;
  /// <summary>The style of the ButtonBind.</summary>
  public KeybindStyle? Style;
  /// <summary>
  /// The action to run when pressing the menu cancel key while selecting this item.
  /// </summary>
  public Action<MappableControllerButton> CancelAction;
}
