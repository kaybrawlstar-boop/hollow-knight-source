// Decompiled with JetBrains decompiler
// Type: tk2dTextMeshData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class tk2dTextMeshData
{
  public int version;
  public tk2dFontData font;
  public string text = "";
  public Color color = Color.white;
  public Color color2 = Color.white;
  public bool useGradient;
  public int textureGradient;
  public TextAnchor anchor = TextAnchor.LowerLeft;
  public int renderLayer;
  public Vector3 scale = Vector3.one;
  public bool kerning;
  public int maxChars = 16 /*0x10*/;
  public bool inlineStyling;
  public bool formatting;
  public int wordWrapWidth;
  public float spacing;
  public float lineSpacing;
}
