// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.DisplayOrderAttribute
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[AttributeUsage(AttributeTargets.Field)]
public sealed class DisplayOrderAttribute : Attribute
{
  private readonly int index;

  public int Index => this.index;

  public DisplayOrderAttribute(int orderIndex) => this.index = orderIndex;
}
