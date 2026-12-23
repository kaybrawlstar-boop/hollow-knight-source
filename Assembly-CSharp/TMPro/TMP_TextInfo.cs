// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_TextInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace TMPro;

[Serializable]
public class TMP_TextInfo
{
  private static Vector2 k_InfinityVectorPositive = new Vector2(1000000f, 1000000f);
  private static Vector2 k_InfinityVectorNegative = new Vector2(-1000000f, -1000000f);
  public TMP_Text textComponent;
  public int characterCount;
  public int spriteCount;
  public int spaceCount;
  public int wordCount;
  public int linkCount;
  public int lineCount;
  public int pageCount;
  public int materialCount;
  public TMP_CharacterInfo[] characterInfo;
  public TMP_WordInfo[] wordInfo;
  public TMP_LinkInfo[] linkInfo;
  public TMP_LineInfo[] lineInfo;
  public TMP_PageInfo[] pageInfo;
  public TMP_MeshInfo[] meshInfo;
  private TMP_MeshInfo[] m_CachedMeshInfo;

  public TMP_TextInfo()
  {
    this.characterInfo = new TMP_CharacterInfo[8];
    this.wordInfo = new TMP_WordInfo[16 /*0x10*/];
    this.linkInfo = new TMP_LinkInfo[0];
    this.lineInfo = new TMP_LineInfo[2];
    this.pageInfo = new TMP_PageInfo[16 /*0x10*/];
    this.meshInfo = new TMP_MeshInfo[1];
  }

  public TMP_TextInfo(TMP_Text textComponent)
  {
    this.textComponent = textComponent;
    this.characterInfo = new TMP_CharacterInfo[8];
    this.wordInfo = new TMP_WordInfo[4];
    this.linkInfo = new TMP_LinkInfo[0];
    this.lineInfo = new TMP_LineInfo[2];
    this.pageInfo = new TMP_PageInfo[16 /*0x10*/];
    this.meshInfo = new TMP_MeshInfo[1];
    this.meshInfo[0].mesh = textComponent.mesh;
    this.materialCount = 1;
  }

  public void Clear()
  {
    this.characterCount = 0;
    this.spaceCount = 0;
    this.wordCount = 0;
    this.linkCount = 0;
    this.lineCount = 0;
    this.pageCount = 0;
    this.spriteCount = 0;
    for (int index = 0; index < this.meshInfo.Length; ++index)
      this.meshInfo[index].vertexCount = 0;
  }

  public void ClearMeshInfo(bool updateMesh)
  {
    for (int index = 0; index < this.meshInfo.Length; ++index)
      this.meshInfo[index].Clear(updateMesh);
  }

  public void ClearAllMeshInfo()
  {
    for (int index = 0; index < this.meshInfo.Length; ++index)
      this.meshInfo[index].Clear(true);
  }

  public void ResetVertexLayout(bool isVolumetric)
  {
    for (int index = 0; index < this.meshInfo.Length; ++index)
      this.meshInfo[index].ResizeMeshInfo(0, isVolumetric);
  }

  public void ClearUnusedVertices(MaterialReference[] materials)
  {
    for (int index = 0; index < this.meshInfo.Length; ++index)
    {
      int startIndex = 0;
      this.meshInfo[index].ClearUnusedVertices(startIndex);
    }
  }

  public void ClearLineInfo()
  {
    if (this.lineInfo == null)
      this.lineInfo = new TMP_LineInfo[2];
    for (int index = 0; index < this.lineInfo.Length; ++index)
    {
      this.lineInfo[index].characterCount = 0;
      this.lineInfo[index].spaceCount = 0;
      this.lineInfo[index].width = 0.0f;
      this.lineInfo[index].ascender = TMP_TextInfo.k_InfinityVectorNegative.x;
      this.lineInfo[index].descender = TMP_TextInfo.k_InfinityVectorPositive.x;
      this.lineInfo[index].lineExtents.min = TMP_TextInfo.k_InfinityVectorPositive;
      this.lineInfo[index].lineExtents.max = TMP_TextInfo.k_InfinityVectorNegative;
      this.lineInfo[index].maxAdvance = 0.0f;
    }
  }

  public TMP_MeshInfo[] CopyMeshInfoVertexData()
  {
    if (this.m_CachedMeshInfo == null || this.m_CachedMeshInfo.Length != this.meshInfo.Length)
    {
      this.m_CachedMeshInfo = new TMP_MeshInfo[this.meshInfo.Length];
      for (int index = 0; index < this.m_CachedMeshInfo.Length; ++index)
      {
        int length = this.meshInfo[index].vertices.Length;
        this.m_CachedMeshInfo[index].vertices = new Vector3[length];
        this.m_CachedMeshInfo[index].uvs0 = new Vector2[length];
        this.m_CachedMeshInfo[index].uvs2 = new Vector2[length];
        this.m_CachedMeshInfo[index].colors32 = new Color32[length];
      }
    }
    for (int index = 0; index < this.m_CachedMeshInfo.Length; ++index)
    {
      int length = this.meshInfo[index].vertices.Length;
      if (this.m_CachedMeshInfo[index].vertices.Length != length)
      {
        this.m_CachedMeshInfo[index].vertices = new Vector3[length];
        this.m_CachedMeshInfo[index].uvs0 = new Vector2[length];
        this.m_CachedMeshInfo[index].uvs2 = new Vector2[length];
        this.m_CachedMeshInfo[index].colors32 = new Color32[length];
      }
      Array.Copy((Array) this.meshInfo[index].vertices, (Array) this.m_CachedMeshInfo[index].vertices, length);
      Array.Copy((Array) this.meshInfo[index].uvs0, (Array) this.m_CachedMeshInfo[index].uvs0, length);
      Array.Copy((Array) this.meshInfo[index].uvs2, (Array) this.m_CachedMeshInfo[index].uvs2, length);
      Array.Copy((Array) this.meshInfo[index].colors32, (Array) this.m_CachedMeshInfo[index].colors32, length);
    }
    return this.m_CachedMeshInfo;
  }

  public static void Resize<T>(ref T[] array, int size)
  {
    int newSize = size > 1024 /*0x0400*/ ? size + 256 /*0x0100*/ : Mathf.NextPowerOfTwo(size);
    Array.Resize<T>(ref array, newSize);
  }

  public static void Resize<T>(ref T[] array, int size, bool isBlockAllocated)
  {
    if (isBlockAllocated)
      size = size > 1024 /*0x0400*/ ? size + 256 /*0x0100*/ : Mathf.NextPowerOfTwo(size);
    if (size == array.Length)
      return;
    Array.Resize<T>(ref array, size);
  }
}
