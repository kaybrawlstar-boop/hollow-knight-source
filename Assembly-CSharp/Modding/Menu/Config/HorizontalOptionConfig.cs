// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Config.HorizontalOptionConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu.Config;

/// <summary>Configuration options for creating a horizontal option.</summary>
public struct HorizontalOptionConfig
{
  /// <summary>The list of options to display.</summary>
  public string[] Options;
  /// <summary>The displayed name of the option.</summary>
  public string Label;
  /// <summary>The action to run when the menu setting is changed.</summary>
  public MenuSetting.ApplySetting ApplySetting;
  /// <summary>The action to run when loading the saved setting.</summary>
  public MenuSetting.RefreshSetting RefreshSetting;
  /// <summary>
  /// The action to run when pressing the menu cancel key while selecting this item.
  /// </summary>
  public Action<MenuSelectable> CancelAction;
  /// <summary>The styling of the menu option.</summary>
  public HorizontalOptionStyle? Style;
  /// <summary>
  /// The description of the option that gets displayed underneath.
  /// </summary>
  public DescriptionInfo? Description;
}
