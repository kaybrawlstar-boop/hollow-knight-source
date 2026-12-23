// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.SettingsMenuItemStateAttribute
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[AttributeUsage(AttributeTargets.Method)]
public sealed class SettingsMenuItemStateAttribute : Attribute
{
  public string MenuItem { get; private set; }

  public SettingsMenuItemStateAttribute(string menuItem) => this.MenuItem = menuItem;
}
