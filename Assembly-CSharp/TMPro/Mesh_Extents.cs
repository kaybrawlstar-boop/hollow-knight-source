// Decompiled with JetBrains decompiler
// Type: TMPro.Mesh_Extents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace TMPro;

[Serializable]
public struct Mesh_Extents(Vector2 min, Vector2 max)
{
  public Vector2 min = min;
  public Vector2 max = max;

  public override string ToString()
  {
    return $"Min ({this.min.x.ToString("f2")}, {this.min.y.ToString("f2")})   Max ({this.max.x.ToString("f2")}, {this.max.y.ToString("f2")})";
  }
}
