// Decompiled with JetBrains decompiler
// Type: TMPro.KerningPair
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace TMPro;

[Serializable]
public class KerningPair
{
  public int AscII_Left;
  public int AscII_Right;
  public float XadvanceOffset;

  public KerningPair(int left, int right, float offset)
  {
    this.AscII_Left = left;
    this.AscII_Right = right;
    this.XadvanceOffset = offset;
  }
}
