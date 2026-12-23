// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_MeshInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TMPro;

public struct TMP_MeshInfo
{
  private static readonly Color32 s_DefaultColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  private static readonly Vector3 s_DefaultNormal = new Vector3(0.0f, 0.0f, -1f);
  private static readonly Vector4 s_DefaultTangent = new Vector4(-1f, 0.0f, 0.0f, 1f);
  public Mesh mesh;
  public int vertexCount;
  public Vector3[] vertices;
  public Vector3[] normals;
  public Vector4[] tangents;
  public Vector2[] uvs0;
  public Vector2[] uvs2;
  public Color32[] colors32;
  public int[] triangles;

  public TMP_MeshInfo(Mesh mesh, int size)
  {
    if ((UnityEngine.Object) mesh == (UnityEngine.Object) null)
      mesh = new Mesh();
    else
      mesh.Clear();
    this.mesh = mesh;
    size = Mathf.Min(size, 16383 /*0x3FFF*/);
    int length1 = size * 4;
    int length2 = size * 6;
    this.vertexCount = 0;
    this.vertices = new Vector3[length1];
    this.uvs0 = new Vector2[length1];
    this.uvs2 = new Vector2[length1];
    this.colors32 = new Color32[length1];
    this.normals = new Vector3[length1];
    this.tangents = new Vector4[length1];
    this.triangles = new int[length2];
    int index1 = 0;
    int num = 0;
    while (num / 4 < size)
    {
      for (int index2 = 0; index2 < 4; ++index2)
      {
        this.vertices[num + index2] = Vector3.zero;
        this.uvs0[num + index2] = Vector2.zero;
        this.uvs2[num + index2] = Vector2.zero;
        this.colors32[num + index2] = TMP_MeshInfo.s_DefaultColor;
        this.normals[num + index2] = TMP_MeshInfo.s_DefaultNormal;
        this.tangents[num + index2] = TMP_MeshInfo.s_DefaultTangent;
      }
      this.triangles[index1] = num;
      this.triangles[index1 + 1] = num + 1;
      this.triangles[index1 + 2] = num + 2;
      this.triangles[index1 + 3] = num + 2;
      this.triangles[index1 + 4] = num + 3;
      this.triangles[index1 + 5] = num;
      num += 4;
      index1 += 6;
    }
    this.mesh.vertices = this.vertices;
    this.mesh.normals = this.normals;
    this.mesh.tangents = this.tangents;
    this.mesh.triangles = this.triangles;
    this.mesh.bounds = new Bounds(Vector3.zero, new Vector3(3840f, 2160f, 0.0f));
  }

  public TMP_MeshInfo(Mesh mesh, int size, bool isVolumetric)
  {
    if ((UnityEngine.Object) mesh == (UnityEngine.Object) null)
      mesh = new Mesh();
    else
      mesh.Clear();
    this.mesh = mesh;
    int num1 = !isVolumetric ? 4 : 8;
    int num2 = !isVolumetric ? 6 : 36;
    size = Mathf.Min(size, 65532 / num1);
    int length1 = size * num1;
    int length2 = size * num2;
    this.vertexCount = 0;
    this.vertices = new Vector3[length1];
    this.uvs0 = new Vector2[length1];
    this.uvs2 = new Vector2[length1];
    this.colors32 = new Color32[length1];
    this.normals = new Vector3[length1];
    this.tangents = new Vector4[length1];
    this.triangles = new int[length2];
    int num3 = 0;
    int index1 = 0;
    while (num3 / num1 < size)
    {
      for (int index2 = 0; index2 < num1; ++index2)
      {
        this.vertices[num3 + index2] = Vector3.zero;
        this.uvs0[num3 + index2] = Vector2.zero;
        this.uvs2[num3 + index2] = Vector2.zero;
        this.colors32[num3 + index2] = TMP_MeshInfo.s_DefaultColor;
        this.normals[num3 + index2] = TMP_MeshInfo.s_DefaultNormal;
        this.tangents[num3 + index2] = TMP_MeshInfo.s_DefaultTangent;
      }
      this.triangles[index1] = num3;
      this.triangles[index1 + 1] = num3 + 1;
      this.triangles[index1 + 2] = num3 + 2;
      this.triangles[index1 + 3] = num3 + 2;
      this.triangles[index1 + 4] = num3 + 3;
      this.triangles[index1 + 5] = num3;
      if (isVolumetric)
      {
        this.triangles[index1 + 6] = num3 + 4;
        this.triangles[index1 + 7] = num3 + 5;
        this.triangles[index1 + 8] = num3 + 1;
        this.triangles[index1 + 9] = num3 + 1;
        this.triangles[index1 + 10] = num3;
        this.triangles[index1 + 11] = num3 + 4;
        this.triangles[index1 + 12] = num3 + 3;
        this.triangles[index1 + 13] = num3 + 2;
        this.triangles[index1 + 14] = num3 + 6;
        this.triangles[index1 + 15] = num3 + 6;
        this.triangles[index1 + 16 /*0x10*/] = num3 + 7;
        this.triangles[index1 + 17] = num3 + 3;
        this.triangles[index1 + 18] = num3 + 1;
        this.triangles[index1 + 19] = num3 + 5;
        this.triangles[index1 + 20] = num3 + 6;
        this.triangles[index1 + 21] = num3 + 6;
        this.triangles[index1 + 22] = num3 + 2;
        this.triangles[index1 + 23] = num3 + 1;
        this.triangles[index1 + 24] = num3 + 4;
        this.triangles[index1 + 25] = num3;
        this.triangles[index1 + 26] = num3 + 3;
        this.triangles[index1 + 27] = num3 + 3;
        this.triangles[index1 + 28] = num3 + 7;
        this.triangles[index1 + 29] = num3 + 4;
        this.triangles[index1 + 30] = num3 + 7;
        this.triangles[index1 + 31 /*0x1F*/] = num3 + 6;
        this.triangles[index1 + 32 /*0x20*/] = num3 + 5;
        this.triangles[index1 + 33] = num3 + 5;
        this.triangles[index1 + 34] = num3 + 4;
        this.triangles[index1 + 35] = num3 + 7;
      }
      num3 += num1;
      index1 += num2;
    }
    this.mesh.vertices = this.vertices;
    this.mesh.normals = this.normals;
    this.mesh.tangents = this.tangents;
    this.mesh.triangles = this.triangles;
    this.mesh.bounds = new Bounds(Vector3.zero, new Vector3(3840f, 2160f, 64f));
  }

  public void ResizeMeshInfo(int size)
  {
    size = Mathf.Min(size, 16383 /*0x3FFF*/);
    int newSize1 = size * 4;
    int newSize2 = size * 6;
    int num = this.vertices.Length / 4;
    Array.Resize<Vector3>(ref this.vertices, newSize1);
    Array.Resize<Vector3>(ref this.normals, newSize1);
    Array.Resize<Vector4>(ref this.tangents, newSize1);
    Array.Resize<Vector2>(ref this.uvs0, newSize1);
    Array.Resize<Vector2>(ref this.uvs2, newSize1);
    Array.Resize<Color32>(ref this.colors32, newSize1);
    Array.Resize<int>(ref this.triangles, newSize2);
    if (size <= num)
    {
      this.mesh.triangles = this.triangles;
      this.mesh.vertices = this.vertices;
      this.mesh.normals = this.normals;
      this.mesh.tangents = this.tangents;
    }
    else
    {
      for (int index1 = num; index1 < size; ++index1)
      {
        int index2 = index1 * 4;
        int index3 = index1 * 6;
        this.normals[index2] = TMP_MeshInfo.s_DefaultNormal;
        this.normals[1 + index2] = TMP_MeshInfo.s_DefaultNormal;
        this.normals[2 + index2] = TMP_MeshInfo.s_DefaultNormal;
        this.normals[3 + index2] = TMP_MeshInfo.s_DefaultNormal;
        this.tangents[index2] = TMP_MeshInfo.s_DefaultTangent;
        this.tangents[1 + index2] = TMP_MeshInfo.s_DefaultTangent;
        this.tangents[2 + index2] = TMP_MeshInfo.s_DefaultTangent;
        this.tangents[3 + index2] = TMP_MeshInfo.s_DefaultTangent;
        this.triangles[index3] = index2;
        this.triangles[1 + index3] = 1 + index2;
        this.triangles[2 + index3] = 2 + index2;
        this.triangles[3 + index3] = 2 + index2;
        this.triangles[4 + index3] = 3 + index2;
        this.triangles[5 + index3] = index2;
      }
      this.mesh.vertices = this.vertices;
      this.mesh.normals = this.normals;
      this.mesh.tangents = this.tangents;
      this.mesh.triangles = this.triangles;
    }
  }

  public void ResizeMeshInfo(int size, bool isVolumetric)
  {
    int num1 = !isVolumetric ? 4 : 8;
    int num2 = !isVolumetric ? 6 : 36;
    size = Mathf.Min(size, 65532 / num1);
    int newSize1 = size * num1;
    int newSize2 = size * num2;
    int num3 = this.vertices.Length / num1;
    Array.Resize<Vector3>(ref this.vertices, newSize1);
    Array.Resize<Vector3>(ref this.normals, newSize1);
    Array.Resize<Vector4>(ref this.tangents, newSize1);
    Array.Resize<Vector2>(ref this.uvs0, newSize1);
    Array.Resize<Vector2>(ref this.uvs2, newSize1);
    Array.Resize<Color32>(ref this.colors32, newSize1);
    Array.Resize<int>(ref this.triangles, newSize2);
    if (size <= num3)
    {
      this.mesh.triangles = this.triangles;
      this.mesh.vertices = this.vertices;
      this.mesh.normals = this.normals;
      this.mesh.tangents = this.tangents;
    }
    else
    {
      for (int index1 = num3; index1 < size; ++index1)
      {
        int index2 = index1 * num1;
        int index3 = index1 * num2;
        this.normals[index2] = TMP_MeshInfo.s_DefaultNormal;
        this.normals[1 + index2] = TMP_MeshInfo.s_DefaultNormal;
        this.normals[2 + index2] = TMP_MeshInfo.s_DefaultNormal;
        this.normals[3 + index2] = TMP_MeshInfo.s_DefaultNormal;
        this.tangents[index2] = TMP_MeshInfo.s_DefaultTangent;
        this.tangents[1 + index2] = TMP_MeshInfo.s_DefaultTangent;
        this.tangents[2 + index2] = TMP_MeshInfo.s_DefaultTangent;
        this.tangents[3 + index2] = TMP_MeshInfo.s_DefaultTangent;
        if (isVolumetric)
        {
          this.normals[4 + index2] = TMP_MeshInfo.s_DefaultNormal;
          this.normals[5 + index2] = TMP_MeshInfo.s_DefaultNormal;
          this.normals[6 + index2] = TMP_MeshInfo.s_DefaultNormal;
          this.normals[7 + index2] = TMP_MeshInfo.s_DefaultNormal;
          this.tangents[4 + index2] = TMP_MeshInfo.s_DefaultTangent;
          this.tangents[5 + index2] = TMP_MeshInfo.s_DefaultTangent;
          this.tangents[6 + index2] = TMP_MeshInfo.s_DefaultTangent;
          this.tangents[7 + index2] = TMP_MeshInfo.s_DefaultTangent;
        }
        this.triangles[index3] = index2;
        this.triangles[1 + index3] = 1 + index2;
        this.triangles[2 + index3] = 2 + index2;
        this.triangles[3 + index3] = 2 + index2;
        this.triangles[4 + index3] = 3 + index2;
        this.triangles[5 + index3] = index2;
        if (isVolumetric)
        {
          this.triangles[index3 + 6] = index2 + 4;
          this.triangles[index3 + 7] = index2 + 5;
          this.triangles[index3 + 8] = index2 + 1;
          this.triangles[index3 + 9] = index2 + 1;
          this.triangles[index3 + 10] = index2;
          this.triangles[index3 + 11] = index2 + 4;
          this.triangles[index3 + 12] = index2 + 3;
          this.triangles[index3 + 13] = index2 + 2;
          this.triangles[index3 + 14] = index2 + 6;
          this.triangles[index3 + 15] = index2 + 6;
          this.triangles[index3 + 16 /*0x10*/] = index2 + 7;
          this.triangles[index3 + 17] = index2 + 3;
          this.triangles[index3 + 18] = index2 + 1;
          this.triangles[index3 + 19] = index2 + 5;
          this.triangles[index3 + 20] = index2 + 6;
          this.triangles[index3 + 21] = index2 + 6;
          this.triangles[index3 + 22] = index2 + 2;
          this.triangles[index3 + 23] = index2 + 1;
          this.triangles[index3 + 24] = index2 + 4;
          this.triangles[index3 + 25] = index2;
          this.triangles[index3 + 26] = index2 + 3;
          this.triangles[index3 + 27] = index2 + 3;
          this.triangles[index3 + 28] = index2 + 7;
          this.triangles[index3 + 29] = index2 + 4;
          this.triangles[index3 + 30] = index2 + 7;
          this.triangles[index3 + 31 /*0x1F*/] = index2 + 6;
          this.triangles[index3 + 32 /*0x20*/] = index2 + 5;
          this.triangles[index3 + 33] = index2 + 5;
          this.triangles[index3 + 34] = index2 + 4;
          this.triangles[index3 + 35] = index2 + 7;
        }
      }
      this.mesh.vertices = this.vertices;
      this.mesh.normals = this.normals;
      this.mesh.tangents = this.tangents;
      this.mesh.triangles = this.triangles;
    }
  }

  public void Clear()
  {
    if (this.vertices == null)
      return;
    Array.Clear((Array) this.vertices, 0, this.vertices.Length);
    this.vertexCount = 0;
    if (!((UnityEngine.Object) this.mesh != (UnityEngine.Object) null))
      return;
    this.mesh.vertices = this.vertices;
  }

  public void Clear(bool uploadChanges)
  {
    if (this.vertices == null)
      return;
    Array.Clear((Array) this.vertices, 0, this.vertices.Length);
    this.vertexCount = 0;
    if (!uploadChanges || !((UnityEngine.Object) this.mesh != (UnityEngine.Object) null))
      return;
    this.mesh.vertices = this.vertices;
  }

  public void ClearUnusedVertices()
  {
    int length = this.vertices.Length - this.vertexCount;
    if (length <= 0)
      return;
    Array.Clear((Array) this.vertices, this.vertexCount, length);
  }

  public void ClearUnusedVertices(int startIndex)
  {
    int length = this.vertices.Length - startIndex;
    if (length <= 0)
      return;
    Array.Clear((Array) this.vertices, startIndex, length);
  }

  public void ClearUnusedVertices(int startIndex, bool updateMesh)
  {
    int length = this.vertices.Length - startIndex;
    if (length > 0)
      Array.Clear((Array) this.vertices, startIndex, length);
    if (!updateMesh || !((UnityEngine.Object) this.mesh != (UnityEngine.Object) null))
      return;
    this.mesh.vertices = this.vertices;
  }

  public void SortGeometry(VertexSortingOrder order)
  {
    switch (order)
    {
    }
  }

  public void SortGeometry(IList<int> sortingOrder)
  {
    int count = sortingOrder.Count;
    if (count * 4 > this.vertices.Length)
      return;
    for (int index1 = 0; index1 < count; ++index1)
    {
      int index2 = sortingOrder[index1];
      while (index2 < index1)
        index2 = sortingOrder[index2];
      if (index2 != index1)
        this.SwapVertexData(index2 * 4, index1 * 4);
    }
  }

  public void SwapVertexData(int src, int dst)
  {
    int index1 = src;
    int index2 = dst;
    Vector3 vertex1 = this.vertices[index2];
    this.vertices[index2] = this.vertices[index1];
    this.vertices[index1] = vertex1;
    Vector3 vertex2 = this.vertices[index2 + 1];
    this.vertices[index2 + 1] = this.vertices[index1 + 1];
    this.vertices[index1 + 1] = vertex2;
    Vector3 vertex3 = this.vertices[index2 + 2];
    this.vertices[index2 + 2] = this.vertices[index1 + 2];
    this.vertices[index1 + 2] = vertex3;
    Vector3 vertex4 = this.vertices[index2 + 3];
    this.vertices[index2 + 3] = this.vertices[index1 + 3];
    this.vertices[index1 + 3] = vertex4;
    Vector2 vector2_1 = this.uvs0[index2];
    this.uvs0[index2] = this.uvs0[index1];
    this.uvs0[index1] = vector2_1;
    Vector2 vector2_2 = this.uvs0[index2 + 1];
    this.uvs0[index2 + 1] = this.uvs0[index1 + 1];
    this.uvs0[index1 + 1] = vector2_2;
    Vector2 vector2_3 = this.uvs0[index2 + 2];
    this.uvs0[index2 + 2] = this.uvs0[index1 + 2];
    this.uvs0[index1 + 2] = vector2_3;
    Vector2 vector2_4 = this.uvs0[index2 + 3];
    this.uvs0[index2 + 3] = this.uvs0[index1 + 3];
    this.uvs0[index1 + 3] = vector2_4;
    Vector2 vector2_5 = this.uvs2[index2];
    this.uvs2[index2] = this.uvs2[index1];
    this.uvs2[index1] = vector2_5;
    Vector2 vector2_6 = this.uvs2[index2 + 1];
    this.uvs2[index2 + 1] = this.uvs2[index1 + 1];
    this.uvs2[index1 + 1] = vector2_6;
    Vector2 vector2_7 = this.uvs2[index2 + 2];
    this.uvs2[index2 + 2] = this.uvs2[index1 + 2];
    this.uvs2[index1 + 2] = vector2_7;
    Vector2 vector2_8 = this.uvs2[index2 + 3];
    this.uvs2[index2 + 3] = this.uvs2[index1 + 3];
    this.uvs2[index1 + 3] = vector2_8;
    Color32 color32_1 = this.colors32[index2];
    this.colors32[index2] = this.colors32[index1];
    this.colors32[index1] = color32_1;
    Color32 color32_2 = this.colors32[index2 + 1];
    this.colors32[index2 + 1] = this.colors32[index1 + 1];
    this.colors32[index1 + 1] = color32_2;
    Color32 color32_3 = this.colors32[index2 + 2];
    this.colors32[index2 + 2] = this.colors32[index1 + 2];
    this.colors32[index1 + 2] = color32_3;
    Color32 color32_4 = this.colors32[index2 + 3];
    this.colors32[index2 + 3] = this.colors32[index1 + 3];
    this.colors32[index1 + 3] = color32_4;
  }
}
