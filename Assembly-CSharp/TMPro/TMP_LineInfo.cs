// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_LineInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace TMPro;

public struct TMP_LineInfo
{
  public int characterCount;
  public int visibleCharacterCount;
  public int spaceCount;
  public int wordCount;
  public int firstCharacterIndex;
  public int firstVisibleCharacterIndex;
  public int lastCharacterIndex;
  public int lastVisibleCharacterIndex;
  public float length;
  public float lineHeight;
  public float ascender;
  public float baseline;
  public float descender;
  public float maxAdvance;
  public float width;
  public float marginLeft;
  public float marginRight;
  public TextAlignmentOptions alignment;
  public Extents lineExtents;
}
