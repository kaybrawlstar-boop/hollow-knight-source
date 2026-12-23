// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_Glyph
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace TMPro;

[Serializable]
public class TMP_Glyph : TMP_TextElement
{
  public static TMP_Glyph Clone(TMP_Glyph source)
  {
    TMP_Glyph tmpGlyph = new TMP_Glyph();
    tmpGlyph.id = source.id;
    tmpGlyph.x = source.x;
    tmpGlyph.y = source.y;
    tmpGlyph.width = source.width;
    tmpGlyph.height = source.height;
    tmpGlyph.xOffset = source.xOffset;
    tmpGlyph.yOffset = source.yOffset;
    tmpGlyph.xAdvance = source.xAdvance;
    tmpGlyph.scale = source.scale;
    return tmpGlyph;
  }
}
