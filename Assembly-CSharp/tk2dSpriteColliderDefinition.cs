// Decompiled with JetBrains decompiler
// Type: tk2dSpriteColliderDefinition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class tk2dSpriteColliderDefinition
{
  public tk2dSpriteColliderDefinition.Type type;
  public Vector3 origin;
  public float angle;
  public string name = "";
  public Vector3[] vectors = new Vector3[0];
  public float[] floats = new float[0];

  public tk2dSpriteColliderDefinition(
    tk2dSpriteColliderDefinition.Type type,
    Vector3 origin,
    float angle)
  {
    this.type = type;
    this.origin = origin;
    this.angle = angle;
  }

  public float Radius
  {
    get => this.type != tk2dSpriteColliderDefinition.Type.Circle ? 0.0f : this.floats[0];
  }

  public Vector3 Size
  {
    get => this.type != tk2dSpriteColliderDefinition.Type.Box ? Vector3.zero : this.vectors[0];
  }

  public enum Type
  {
    Box,
    Circle,
  }
}
