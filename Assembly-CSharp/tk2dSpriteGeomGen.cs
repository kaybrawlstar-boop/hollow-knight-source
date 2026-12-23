// Decompiled with JetBrains decompiler
// Type: tk2dSpriteGeomGen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class tk2dSpriteGeomGen
{
  private static readonly int[] boxIndicesBack = new int[36]
  {
    0,
    1,
    2,
    2,
    1,
    3,
    6,
    5,
    4,
    7,
    5,
    6,
    3,
    7,
    6,
    2,
    3,
    6,
    4,
    5,
    1,
    4,
    1,
    0,
    6,
    4,
    0,
    6,
    0,
    2,
    1,
    7,
    3,
    5,
    7,
    1
  };
  private static readonly int[] boxIndicesFwd = new int[36]
  {
    2,
    1,
    0,
    3,
    1,
    2,
    4,
    5,
    6,
    6,
    5,
    7,
    6,
    7,
    3,
    6,
    3,
    2,
    1,
    5,
    4,
    0,
    1,
    4,
    0,
    4,
    6,
    2,
    0,
    6,
    3,
    7,
    1,
    1,
    7,
    5
  };
  private static readonly Vector3[] boxUnitVertices = new Vector3[8]
  {
    new Vector3(-1f, -1f, -1f),
    new Vector3(-1f, -1f, 1f),
    new Vector3(1f, -1f, -1f),
    new Vector3(1f, -1f, 1f),
    new Vector3(-1f, 1f, -1f),
    new Vector3(-1f, 1f, 1f),
    new Vector3(1f, 1f, -1f),
    new Vector3(1f, 1f, 1f)
  };
  private static Matrix4x4 boxScaleMatrix = Matrix4x4.identity;

  public static void SetSpriteColors(
    Color32[] dest,
    int offset,
    int numVertices,
    Color c,
    bool premulAlpha)
  {
    if (premulAlpha)
    {
      c.r *= c.a;
      c.g *= c.a;
      c.b *= c.a;
    }
    Color32 color32 = (Color32) c;
    for (int index = 0; index < numVertices; ++index)
      dest[offset + index] = color32;
  }

  public static Vector2 GetAnchorOffset(tk2dBaseSprite.Anchor anchor, float width, float height)
  {
    Vector2 zero = Vector2.zero;
    switch (anchor)
    {
      case tk2dBaseSprite.Anchor.LowerCenter:
      case tk2dBaseSprite.Anchor.MiddleCenter:
      case tk2dBaseSprite.Anchor.UpperCenter:
        zero.x = (float) (int) ((double) width / 2.0);
        break;
      case tk2dBaseSprite.Anchor.LowerRight:
      case tk2dBaseSprite.Anchor.MiddleRight:
      case tk2dBaseSprite.Anchor.UpperRight:
        zero.x = (float) (int) width;
        break;
    }
    switch (anchor)
    {
      case tk2dBaseSprite.Anchor.LowerLeft:
      case tk2dBaseSprite.Anchor.LowerCenter:
      case tk2dBaseSprite.Anchor.LowerRight:
        zero.y = (float) (int) height;
        break;
      case tk2dBaseSprite.Anchor.MiddleLeft:
      case tk2dBaseSprite.Anchor.MiddleCenter:
      case tk2dBaseSprite.Anchor.MiddleRight:
        zero.y = (float) (int) ((double) height / 2.0);
        break;
    }
    return zero;
  }

  public static void GetSpriteGeomDesc(
    out int numVertices,
    out int numIndices,
    tk2dSpriteDefinition spriteDef)
  {
    numVertices = spriteDef.positions.Length;
    numIndices = spriteDef.indices.Length;
  }

  public static void SetSpriteGeom(
    Vector3[] pos,
    Vector2[] uv,
    Vector3[] norm,
    Vector4[] tang,
    int offset,
    tk2dSpriteDefinition spriteDef,
    Vector3 scale)
  {
    for (int index = 0; index < spriteDef.positions.Length; ++index)
      pos[offset + index] = Vector3.Scale(spriteDef.positions[index], scale);
    for (int index = 0; index < spriteDef.uvs.Length; ++index)
      uv[offset + index] = spriteDef.uvs[index];
    if (norm != null && spriteDef.normals != null)
    {
      for (int index = 0; index < spriteDef.normals.Length; ++index)
        norm[offset + index] = spriteDef.normals[index];
    }
    if (tang == null || spriteDef.tangents == null)
      return;
    for (int index = 0; index < spriteDef.tangents.Length; ++index)
      tang[offset + index] = spriteDef.tangents[index];
  }

  public static void SetSpriteIndices(
    int[] indices,
    int offset,
    int vStart,
    tk2dSpriteDefinition spriteDef)
  {
    for (int index = 0; index < spriteDef.indices.Length; ++index)
      indices[offset + index] = vStart + spriteDef.indices[index];
  }

  public static void GetClippedSpriteGeomDesc(
    out int numVertices,
    out int numIndices,
    tk2dSpriteDefinition spriteDef)
  {
    if (spriteDef.positions.Length == 4)
    {
      numVertices = 4;
      numIndices = 6;
    }
    else
    {
      numVertices = 0;
      numIndices = 0;
    }
  }

  public static void SetClippedSpriteGeom(
    Vector3[] pos,
    Vector2[] uv,
    int offset,
    out Vector3 boundsCenter,
    out Vector3 boundsExtents,
    tk2dSpriteDefinition spriteDef,
    Vector3 scale,
    Vector2 clipBottomLeft,
    Vector2 clipTopRight,
    float colliderOffsetZ,
    float colliderExtentZ)
  {
    boundsCenter = Vector3.zero;
    boundsExtents = Vector3.zero;
    if (spriteDef.positions.Length != 4)
      return;
    Vector3 vector3_1 = spriteDef.untrimmedBoundsData[0] - spriteDef.untrimmedBoundsData[1] * 0.5f;
    Vector3 vector3_2 = spriteDef.untrimmedBoundsData[0] + spriteDef.untrimmedBoundsData[1] * 0.5f;
    float num1 = Mathf.Lerp(vector3_1.x, vector3_2.x, clipBottomLeft.x);
    float num2 = Mathf.Lerp(vector3_1.x, vector3_2.x, clipTopRight.x);
    float num3 = Mathf.Lerp(vector3_1.y, vector3_2.y, clipBottomLeft.y);
    double num4 = (double) Mathf.Lerp(vector3_1.y, vector3_2.y, clipTopRight.y);
    Vector3 vector3_3 = spriteDef.boundsData[1];
    Vector3 vector3_4 = spriteDef.boundsData[0] - vector3_3 * 0.5f;
    float num5 = (num1 - vector3_4.x) / vector3_3.x;
    float num6 = (num2 - vector3_4.x) / vector3_3.x;
    float num7 = (num3 - vector3_4.y) / vector3_3.y;
    double y = (double) vector3_4.y;
    float num8 = (float) (num4 - y) / vector3_3.y;
    Vector2 vector2_1 = new Vector2(Mathf.Clamp01(num5), Mathf.Clamp01(num7));
    Vector2 vector2_2 = new Vector2(Mathf.Clamp01(num6), Mathf.Clamp01(num8));
    Vector3 position1 = spriteDef.positions[0];
    Vector3 position2 = spriteDef.positions[3];
    Vector3 vector3_5 = new Vector3(Mathf.Lerp(position1.x, position2.x, vector2_1.x) * scale.x, Mathf.Lerp(position1.y, position2.y, vector2_1.y) * scale.y, position1.z * scale.z);
    Vector3 vector3_6 = new Vector3(Mathf.Lerp(position1.x, position2.x, vector2_2.x) * scale.x, Mathf.Lerp(position1.y, position2.y, vector2_2.y) * scale.y, position1.z * scale.z);
    boundsCenter.Set(vector3_5.x + (float) (((double) vector3_6.x - (double) vector3_5.x) * 0.5), vector3_5.y + (float) (((double) vector3_6.y - (double) vector3_5.y) * 0.5), colliderOffsetZ);
    boundsExtents.Set((float) (((double) vector3_6.x - (double) vector3_5.x) * 0.5), (float) (((double) vector3_6.y - (double) vector3_5.y) * 0.5), colliderExtentZ);
    pos[offset] = new Vector3(vector3_5.x, vector3_5.y, vector3_5.z);
    pos[offset + 1] = new Vector3(vector3_6.x, vector3_5.y, vector3_5.z);
    pos[offset + 2] = new Vector3(vector3_5.x, vector3_6.y, vector3_5.z);
    pos[offset + 3] = new Vector3(vector3_6.x, vector3_6.y, vector3_5.z);
    if (spriteDef.flipped == tk2dSpriteDefinition.FlipMode.Tk2d)
    {
      Vector2 vector2_3 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, vector2_1.y), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, vector2_1.x));
      Vector2 vector2_4 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, vector2_2.y), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, vector2_2.x));
      uv[offset] = new Vector2(vector2_3.x, vector2_3.y);
      uv[offset + 1] = new Vector2(vector2_3.x, vector2_4.y);
      uv[offset + 2] = new Vector2(vector2_4.x, vector2_3.y);
      uv[offset + 3] = new Vector2(vector2_4.x, vector2_4.y);
    }
    else if (spriteDef.flipped == tk2dSpriteDefinition.FlipMode.TPackerCW)
    {
      Vector2 vector2_5 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, vector2_1.y), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, vector2_1.x));
      Vector2 vector2_6 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, vector2_2.y), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, vector2_2.x));
      uv[offset] = new Vector2(vector2_5.x, vector2_5.y);
      uv[offset + 2] = new Vector2(vector2_6.x, vector2_5.y);
      uv[offset + 1] = new Vector2(vector2_5.x, vector2_6.y);
      uv[offset + 3] = new Vector2(vector2_6.x, vector2_6.y);
    }
    else
    {
      Vector2 vector2_7 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, vector2_1.x), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, vector2_1.y));
      Vector2 vector2_8 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, vector2_2.x), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, vector2_2.y));
      uv[offset] = new Vector2(vector2_7.x, vector2_7.y);
      uv[offset + 1] = new Vector2(vector2_8.x, vector2_7.y);
      uv[offset + 2] = new Vector2(vector2_7.x, vector2_8.y);
      uv[offset + 3] = new Vector2(vector2_8.x, vector2_8.y);
    }
  }

  public static void SetClippedSpriteIndices(
    int[] indices,
    int offset,
    int vStart,
    tk2dSpriteDefinition spriteDef)
  {
    if (spriteDef.positions.Length != 4)
      return;
    indices[offset] = vStart;
    indices[offset + 1] = vStart + 3;
    indices[offset + 2] = vStart + 1;
    indices[offset + 3] = vStart + 2;
    indices[offset + 4] = vStart + 3;
    indices[offset + 5] = vStart;
  }

  public static void GetSlicedSpriteGeomDesc(
    out int numVertices,
    out int numIndices,
    tk2dSpriteDefinition spriteDef,
    bool borderOnly)
  {
    if (spriteDef.positions.Length == 4)
    {
      numVertices = 16 /*0x10*/;
      numIndices = borderOnly ? 48 /*0x30*/ : 54;
    }
    else
    {
      numVertices = 0;
      numIndices = 0;
    }
  }

  public static void SetSlicedSpriteGeom(
    Vector3[] pos,
    Vector2[] uv,
    int offset,
    out Vector3 boundsCenter,
    out Vector3 boundsExtents,
    tk2dSpriteDefinition spriteDef,
    Vector3 scale,
    Vector2 dimensions,
    Vector2 borderBottomLeft,
    Vector2 borderTopRight,
    tk2dBaseSprite.Anchor anchor,
    float colliderOffsetZ,
    float colliderExtentZ)
  {
    boundsCenter = Vector3.zero;
    boundsExtents = Vector3.zero;
    if (spriteDef.positions.Length != 4)
      return;
    float x1 = spriteDef.texelSize.x;
    float y1 = spriteDef.texelSize.y;
    Vector3[] positions = spriteDef.positions;
    float num1 = positions[1].x - positions[0].x;
    float num2 = positions[2].y - positions[0].y;
    float num3 = borderTopRight.y * num2;
    float y2 = borderBottomLeft.y * num2;
    float num4 = borderTopRight.x * num1;
    float x2 = borderBottomLeft.x * num1;
    float x3 = dimensions.x * x1;
    float y3 = dimensions.y * y1;
    float num5 = 0.0f;
    float num6 = 0.0f;
    switch (anchor)
    {
      case tk2dBaseSprite.Anchor.LowerCenter:
      case tk2dBaseSprite.Anchor.MiddleCenter:
      case tk2dBaseSprite.Anchor.UpperCenter:
        num5 = (float) -(int) ((double) dimensions.x / 2.0);
        break;
      case tk2dBaseSprite.Anchor.LowerRight:
      case tk2dBaseSprite.Anchor.MiddleRight:
      case tk2dBaseSprite.Anchor.UpperRight:
        num5 = (float) -(int) dimensions.x;
        break;
    }
    switch (anchor)
    {
      case tk2dBaseSprite.Anchor.MiddleLeft:
      case tk2dBaseSprite.Anchor.MiddleCenter:
      case tk2dBaseSprite.Anchor.MiddleRight:
        num6 = (float) -(int) ((double) dimensions.y / 2.0);
        break;
      case tk2dBaseSprite.Anchor.UpperLeft:
      case tk2dBaseSprite.Anchor.UpperCenter:
      case tk2dBaseSprite.Anchor.UpperRight:
        num6 = (float) -(int) dimensions.y;
        break;
    }
    float x4 = num5 * x1;
    float y4 = num6 * y1;
    boundsCenter.Set(scale.x * (x3 * 0.5f + x4), scale.y * (y3 * 0.5f + y4), colliderOffsetZ);
    boundsExtents.Set(scale.x * (x3 * 0.5f), scale.y * (y3 * 0.5f), colliderExtentZ);
    Vector2[] uvs = spriteDef.uvs;
    Vector2 vector2_1 = uvs[1] - uvs[0];
    Vector2 vector2_2 = uvs[2] - uvs[0];
    Vector3 vector3 = new Vector3(x4, y4, 0.0f);
    Vector3[] vector3Array = new Vector3[4]
    {
      vector3,
      vector3 + new Vector3(0.0f, y2, 0.0f),
      vector3 + new Vector3(0.0f, y3 - num3, 0.0f),
      vector3 + new Vector3(0.0f, y3, 0.0f)
    };
    Vector2[] vector2Array = new Vector2[4]
    {
      uvs[0],
      uvs[0] + vector2_2 * borderBottomLeft.y,
      uvs[0] + vector2_2 * (1f - borderTopRight.y),
      uvs[0] + vector2_2
    };
    for (int index1 = 0; index1 < 4; ++index1)
    {
      pos[offset + index1 * 4] = vector3Array[index1];
      pos[offset + index1 * 4 + 1] = vector3Array[index1] + new Vector3(x2, 0.0f, 0.0f);
      pos[offset + index1 * 4 + 2] = vector3Array[index1] + new Vector3(x3 - num4, 0.0f, 0.0f);
      pos[offset + index1 * 4 + 3] = vector3Array[index1] + new Vector3(x3, 0.0f, 0.0f);
      for (int index2 = 0; index2 < 4; ++index2)
        pos[offset + index1 * 4 + index2] = Vector3.Scale(pos[offset + index1 * 4 + index2], scale);
      uv[offset + index1 * 4] = vector2Array[index1];
      uv[offset + index1 * 4 + 1] = vector2Array[index1] + vector2_1 * borderBottomLeft.x;
      uv[offset + index1 * 4 + 2] = vector2Array[index1] + vector2_1 * (1f - borderTopRight.x);
      uv[offset + index1 * 4 + 3] = vector2Array[index1] + vector2_1;
    }
  }

  public static void SetSlicedSpriteIndices(
    int[] indices,
    int offset,
    int vStart,
    tk2dSpriteDefinition spriteDef,
    bool borderOnly)
  {
    if (spriteDef.positions.Length != 4)
      return;
    int[] numArray = new int[54]
    {
      0,
      4,
      1,
      1,
      4,
      5,
      1,
      5,
      2,
      2,
      5,
      6,
      2,
      6,
      3,
      3,
      6,
      7,
      4,
      8,
      5,
      5,
      8,
      9,
      6,
      10,
      7,
      7,
      10,
      11,
      8,
      12,
      9,
      9,
      12,
      13,
      9,
      13,
      10,
      10,
      13,
      14,
      10,
      14,
      11,
      11,
      14,
      15,
      5,
      9,
      6,
      6,
      9,
      10
    };
    int length = numArray.Length;
    if (borderOnly)
      length -= 6;
    for (int index = 0; index < length; ++index)
      indices[offset + index] = vStart + numArray[index];
  }

  public static void GetTiledSpriteGeomDesc(
    out int numVertices,
    out int numIndices,
    tk2dSpriteDefinition spriteDef,
    Vector2 dimensions)
  {
    int num1 = (int) Mathf.Ceil(dimensions.x * spriteDef.texelSize.x / spriteDef.untrimmedBoundsData[1].x);
    int num2 = (int) Mathf.Ceil(dimensions.y * spriteDef.texelSize.y / spriteDef.untrimmedBoundsData[1].y);
    numVertices = num1 * num2 * 4;
    numIndices = num1 * num2 * 6;
  }

  public static void SetTiledSpriteGeom(
    Vector3[] pos,
    Vector2[] uv,
    int offset,
    out Vector3 boundsCenter,
    out Vector3 boundsExtents,
    tk2dSpriteDefinition spriteDef,
    Vector3 scale,
    Vector2 dimensions,
    tk2dBaseSprite.Anchor anchor,
    float colliderOffsetZ,
    float colliderExtentZ)
  {
    boundsCenter = Vector3.zero;
    boundsExtents = Vector3.zero;
    int num1 = (int) Mathf.Ceil(dimensions.x * spriteDef.texelSize.x / spriteDef.untrimmedBoundsData[1].x);
    int num2 = (int) Mathf.Ceil(dimensions.y * spriteDef.texelSize.y / spriteDef.untrimmedBoundsData[1].y);
    Vector2 vector2_1 = new Vector2(dimensions.x * spriteDef.texelSize.x * scale.x, dimensions.y * spriteDef.texelSize.y * scale.y);
    Vector2 vector2_2 = Vector2.Scale(spriteDef.texelSize, (Vector2) scale) * 0.1f;
    Vector3 zero1 = Vector3.zero;
    switch (anchor)
    {
      case tk2dBaseSprite.Anchor.LowerCenter:
      case tk2dBaseSprite.Anchor.MiddleCenter:
      case tk2dBaseSprite.Anchor.UpperCenter:
        zero1.x = (float) -((double) vector2_1.x / 2.0);
        break;
      case tk2dBaseSprite.Anchor.LowerRight:
      case tk2dBaseSprite.Anchor.MiddleRight:
      case tk2dBaseSprite.Anchor.UpperRight:
        zero1.x = -vector2_1.x;
        break;
    }
    switch (anchor)
    {
      case tk2dBaseSprite.Anchor.MiddleLeft:
      case tk2dBaseSprite.Anchor.MiddleCenter:
      case tk2dBaseSprite.Anchor.MiddleRight:
        zero1.y = (float) -((double) vector2_1.y / 2.0);
        break;
      case tk2dBaseSprite.Anchor.UpperLeft:
      case tk2dBaseSprite.Anchor.UpperCenter:
      case tk2dBaseSprite.Anchor.UpperRight:
        zero1.y = -vector2_1.y;
        break;
    }
    Vector3 vector3_1 = zero1;
    Vector3 vector3_2 = zero1 - Vector3.Scale(spriteDef.positions[0], scale);
    boundsCenter.Set(vector2_1.x * 0.5f + vector3_1.x, vector2_1.y * 0.5f + vector3_1.y, colliderOffsetZ);
    boundsExtents.Set(vector2_1.x * 0.5f, vector2_1.y * 0.5f, colliderExtentZ);
    int num3 = 0;
    Vector3 vector3_3 = Vector3.Scale(spriteDef.untrimmedBoundsData[1], scale);
    Vector3 zero2 = Vector3.zero;
    Vector3 vector3_4 = zero2;
    for (int index1 = 0; index1 < num2; ++index1)
    {
      vector3_4.x = zero2.x;
      for (int index2 = 0; index2 < num1; ++index2)
      {
        float x = 1f;
        float y = 1f;
        if ((double) Mathf.Abs(vector3_4.x + vector3_3.x) > (double) Mathf.Abs(vector2_1.x) + (double) vector2_2.x)
          x = vector2_1.x % vector3_3.x / vector3_3.x;
        if ((double) Mathf.Abs(vector3_4.y + vector3_3.y) > (double) Mathf.Abs(vector2_1.y) + (double) vector2_2.y)
          y = vector2_1.y % vector3_3.y / vector3_3.y;
        Vector3 vector3_5 = vector3_4 + vector3_2;
        if ((double) x != 1.0 || (double) y != 1.0)
        {
          Vector2 zero3 = Vector2.zero;
          Vector2 vector2_3 = new Vector2(x, y);
          Vector3 vector3_6 = new Vector3(Mathf.Lerp(spriteDef.positions[0].x, spriteDef.positions[3].x, zero3.x) * scale.x, Mathf.Lerp(spriteDef.positions[0].y, spriteDef.positions[3].y, zero3.y) * scale.y, spriteDef.positions[0].z * scale.z);
          Vector3 vector3_7 = new Vector3(Mathf.Lerp(spriteDef.positions[0].x, spriteDef.positions[3].x, vector2_3.x) * scale.x, Mathf.Lerp(spriteDef.positions[0].y, spriteDef.positions[3].y, vector2_3.y) * scale.y, spriteDef.positions[0].z * scale.z);
          pos[offset + num3] = vector3_5 + new Vector3(vector3_6.x, vector3_6.y, vector3_6.z);
          pos[offset + num3 + 1] = vector3_5 + new Vector3(vector3_7.x, vector3_6.y, vector3_6.z);
          pos[offset + num3 + 2] = vector3_5 + new Vector3(vector3_6.x, vector3_7.y, vector3_6.z);
          pos[offset + num3 + 3] = vector3_5 + new Vector3(vector3_7.x, vector3_7.y, vector3_6.z);
          if (spriteDef.flipped == tk2dSpriteDefinition.FlipMode.Tk2d)
          {
            Vector2 vector2_4 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, zero3.y), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, zero3.x));
            Vector2 vector2_5 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, vector2_3.y), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, vector2_3.x));
            uv[offset + num3] = new Vector2(vector2_4.x, vector2_4.y);
            uv[offset + num3 + 1] = new Vector2(vector2_4.x, vector2_5.y);
            uv[offset + num3 + 2] = new Vector2(vector2_5.x, vector2_4.y);
            uv[offset + num3 + 3] = new Vector2(vector2_5.x, vector2_5.y);
          }
          else if (spriteDef.flipped == tk2dSpriteDefinition.FlipMode.TPackerCW)
          {
            Vector2 vector2_6 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, zero3.y), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, zero3.x));
            Vector2 vector2_7 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, vector2_3.y), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, vector2_3.x));
            uv[offset + num3] = new Vector2(vector2_6.x, vector2_6.y);
            uv[offset + num3 + 2] = new Vector2(vector2_7.x, vector2_6.y);
            uv[offset + num3 + 1] = new Vector2(vector2_6.x, vector2_7.y);
            uv[offset + num3 + 3] = new Vector2(vector2_7.x, vector2_7.y);
          }
          else
          {
            Vector2 vector2_8 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, zero3.x), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, zero3.y));
            Vector2 vector2_9 = new Vector2(Mathf.Lerp(spriteDef.uvs[0].x, spriteDef.uvs[3].x, vector2_3.x), Mathf.Lerp(spriteDef.uvs[0].y, spriteDef.uvs[3].y, vector2_3.y));
            uv[offset + num3] = new Vector2(vector2_8.x, vector2_8.y);
            uv[offset + num3 + 1] = new Vector2(vector2_9.x, vector2_8.y);
            uv[offset + num3 + 2] = new Vector2(vector2_8.x, vector2_9.y);
            uv[offset + num3 + 3] = new Vector2(vector2_9.x, vector2_9.y);
          }
        }
        else
        {
          pos[offset + num3] = vector3_5 + Vector3.Scale(spriteDef.positions[0], scale);
          pos[offset + num3 + 1] = vector3_5 + Vector3.Scale(spriteDef.positions[1], scale);
          pos[offset + num3 + 2] = vector3_5 + Vector3.Scale(spriteDef.positions[2], scale);
          pos[offset + num3 + 3] = vector3_5 + Vector3.Scale(spriteDef.positions[3], scale);
          uv[offset + num3] = spriteDef.uvs[0];
          uv[offset + num3 + 1] = spriteDef.uvs[1];
          uv[offset + num3 + 2] = spriteDef.uvs[2];
          uv[offset + num3 + 3] = spriteDef.uvs[3];
        }
        num3 += 4;
        vector3_4.x += vector3_3.x;
      }
      vector3_4.y += vector3_3.y;
    }
  }

  public static void SetTiledSpriteIndices(
    int[] indices,
    int offset,
    int vStart,
    tk2dSpriteDefinition spriteDef,
    Vector2 dimensions)
  {
    int numIndices;
    tk2dSpriteGeomGen.GetTiledSpriteGeomDesc(out int _, out numIndices, spriteDef, dimensions);
    int num = 0;
    for (int index = 0; index < numIndices; index += 6)
    {
      indices[offset + index] = vStart + spriteDef.indices[0] + num;
      indices[offset + index + 1] = vStart + spriteDef.indices[1] + num;
      indices[offset + index + 2] = vStart + spriteDef.indices[2] + num;
      indices[offset + index + 3] = vStart + spriteDef.indices[3] + num;
      indices[offset + index + 4] = vStart + spriteDef.indices[4] + num;
      indices[offset + index + 5] = vStart + spriteDef.indices[5] + num;
      num += 4;
    }
  }

  public static void SetBoxMeshData(
    Vector3[] pos,
    int[] indices,
    int posOffset,
    int indicesOffset,
    int vStart,
    Vector3 origin,
    Vector3 extents,
    Matrix4x4 mat,
    Vector3 baseScale)
  {
    tk2dSpriteGeomGen.boxScaleMatrix.m03 = origin.x * baseScale.x;
    tk2dSpriteGeomGen.boxScaleMatrix.m13 = origin.y * baseScale.y;
    tk2dSpriteGeomGen.boxScaleMatrix.m23 = origin.z * baseScale.z;
    tk2dSpriteGeomGen.boxScaleMatrix.m00 = extents.x * baseScale.x;
    tk2dSpriteGeomGen.boxScaleMatrix.m11 = extents.y * baseScale.y;
    tk2dSpriteGeomGen.boxScaleMatrix.m22 = extents.z * baseScale.z;
    Matrix4x4 matrix4x4 = mat * tk2dSpriteGeomGen.boxScaleMatrix;
    for (int index = 0; index < 8; ++index)
      pos[posOffset + index] = matrix4x4.MultiplyPoint(tk2dSpriteGeomGen.boxUnitVertices[index]);
    int[] numArray = (double) mat.m00 * (double) mat.m11 * (double) mat.m22 * (double) baseScale.x * (double) baseScale.y * (double) baseScale.z >= 0.0 ? tk2dSpriteGeomGen.boxIndicesFwd : tk2dSpriteGeomGen.boxIndicesBack;
    for (int index = 0; index < numArray.Length; ++index)
      indices[indicesOffset + index] = vStart + numArray[index];
  }

  public static void SetSpriteDefinitionMeshData(
    Vector3[] pos,
    int[] indices,
    int posOffset,
    int indicesOffset,
    int vStart,
    tk2dSpriteDefinition spriteDef,
    Matrix4x4 mat,
    Vector3 baseScale)
  {
    for (int index = 0; index < spriteDef.colliderVertices.Length; ++index)
    {
      Vector3 point = Vector3.Scale(spriteDef.colliderVertices[index], baseScale);
      Vector3 vector3 = mat.MultiplyPoint(point);
      pos[posOffset + index] = vector3;
    }
    int[] numArray = (double) mat.m00 * (double) mat.m11 * (double) mat.m22 >= 0.0 ? spriteDef.colliderIndicesFwd : spriteDef.colliderIndicesBack;
    for (int index = 0; index < numArray.Length; ++index)
      indices[indicesOffset + index] = vStart + numArray[index];
  }

  public static void SetSpriteVertexNormals(
    Vector3[] pos,
    Vector3 pMin,
    Vector3 pMax,
    Vector3[] spriteDefNormals,
    Vector4[] spriteDefTangents,
    Vector3[] normals,
    Vector4[] tangents)
  {
    Vector3 vector3 = pMax - pMin;
    int length = pos.Length;
    for (int index = 0; index < length; ++index)
    {
      Vector3 po = pos[index];
      float num1 = (po.x - pMin.x) / vector3.x;
      float num2 = (po.y - pMin.y) / vector3.y;
      float num3 = (float) ((1.0 - (double) num1) * (1.0 - (double) num2));
      float num4 = num1 * (1f - num2);
      float num5 = (1f - num1) * num2;
      float num6 = num1 * num2;
      if (spriteDefNormals != null && spriteDefNormals.Length == 4 && index < normals.Length)
        normals[index] = spriteDefNormals[0] * num3 + spriteDefNormals[1] * num4 + spriteDefNormals[2] * num5 + spriteDefNormals[3] * num6;
      if (spriteDefTangents != null && spriteDefTangents.Length == 4 && index < tangents.Length)
        tangents[index] = spriteDefTangents[0] * num3 + spriteDefTangents[1] * num4 + spriteDefTangents[2] * num5 + spriteDefTangents[3] * num6;
    }
  }
}
