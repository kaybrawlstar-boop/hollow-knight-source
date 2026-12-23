// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.CheckForComponentAttribute
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
public sealed class CheckForComponentAttribute : Attribute
{
  private readonly Type type0;
  private readonly Type type1;
  private readonly Type type2;

  public Type Type0 => this.type0;

  public Type Type1 => this.type1;

  public Type Type2 => this.type2;

  public CheckForComponentAttribute(Type type0) => this.type0 = type0;

  public CheckForComponentAttribute(Type type0, Type type1)
  {
    this.type0 = type0;
    this.type1 = type1;
  }

  public CheckForComponentAttribute(Type type0, Type type1, Type type2)
  {
    this.type0 = type0;
    this.type1 = type1;
    this.type2 = type2;
  }
}
