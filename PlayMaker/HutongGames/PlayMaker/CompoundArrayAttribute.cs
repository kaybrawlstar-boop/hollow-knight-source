// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.CompoundArrayAttribute
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[AttributeUsage(AttributeTargets.Field)]
public sealed class CompoundArrayAttribute : Attribute
{
  private readonly string name;
  private readonly string firstArrayName;
  private readonly string secondArrayName;

  public string Name => this.name;

  public string FirstArrayName => this.firstArrayName;

  public string SecondArrayName => this.secondArrayName;

  public CompoundArrayAttribute(string name, string firstArrayName, string secondArrayName)
  {
    this.name = name;
    this.firstArrayName = firstArrayName;
    this.secondArrayName = secondArrayName;
  }
}
