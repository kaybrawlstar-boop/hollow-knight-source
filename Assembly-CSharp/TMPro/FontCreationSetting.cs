// Decompiled with JetBrains decompiler
// Type: TMPro.FontCreationSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace TMPro;

[Serializable]
public struct FontCreationSetting
{
  public string fontSourcePath;
  public int fontSizingMode;
  public int fontSize;
  public int fontPadding;
  public int fontPackingMode;
  public int fontAtlasWidth;
  public int fontAtlasHeight;
  public int fontCharacterSet;
  public int fontStyle;
  public float fontStlyeModifier;
  public int fontRenderMode;
  public bool fontKerning;
}
