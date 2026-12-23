// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.ArrayEditorAttribute
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[AttributeUsage(AttributeTargets.Field)]
public sealed class ArrayEditorAttribute : Attribute
{
  private readonly VariableType variableType;
  private readonly Type objectType;
  private readonly string elementName;
  private readonly int fixedSize;
  private readonly int maxSize;
  private readonly int minSize;

  public VariableType VariableType => this.variableType;

  public Type ObjectType => this.objectType;

  public string ElementName => this.elementName;

  public int FixedSize => this.fixedSize;

  public bool Resizable => this.fixedSize == 0;

  public int MinSize => this.minSize;

  public int MaxSize => this.maxSize;

  public ArrayEditorAttribute(
    VariableType variableType,
    string elementName = "",
    int fixedSize = 0,
    int minSize = 0,
    int maxSize = 65536 /*0x010000*/)
  {
    this.variableType = variableType;
    this.elementName = elementName;
    this.fixedSize = fixedSize;
    this.minSize = minSize;
    this.maxSize = maxSize;
  }

  public ArrayEditorAttribute(
    Type objectType,
    string elementName = "",
    int fixedSize = 0,
    int minSize = 0,
    int maxSize = 65536 /*0x010000*/)
  {
    this.variableType = objectType.IsEnum ? VariableType.Enum : VariableType.Object;
    this.objectType = objectType;
    this.elementName = elementName;
    this.fixedSize = fixedSize;
    this.minSize = minSize;
    this.maxSize = maxSize;
  }
}
