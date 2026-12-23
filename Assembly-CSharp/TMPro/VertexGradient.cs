// Decompiled with JetBrains decompiler
// Type: TMPro.VertexGradient
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace TMPro;

[Serializable]
public struct VertexGradient
{
  public Color topLeft;
  public Color topRight;
  public Color bottomLeft;
  public Color bottomRight;

  public VertexGradient(Color color)
  {
    this.topLeft = color;
    this.topRight = color;
    this.bottomLeft = color;
    this.bottomRight = color;
  }

  public VertexGradient(Color color0, Color color1, Color color2, Color color3)
  {
    this.topLeft = color0;
    this.topRight = color1;
    this.bottomLeft = color2;
    this.bottomRight = color3;
  }
}
