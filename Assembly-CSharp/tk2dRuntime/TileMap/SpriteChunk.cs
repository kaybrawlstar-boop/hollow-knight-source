// Decompiled with JetBrains decompiler
// Type: tk2dRuntime.TileMap.SpriteChunk
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace tk2dRuntime.TileMap;

[Serializable]
public class SpriteChunk
{
  private bool dirty;
  public int[] spriteIds;
  public GameObject gameObject;
  public Mesh mesh;
  public MeshCollider meshCollider;
  public Mesh colliderMesh;
  public List<EdgeCollider2D> edgeColliders = new List<EdgeCollider2D>();

  public SpriteChunk() => this.spriteIds = new int[0];

  public bool Dirty
  {
    get => this.dirty;
    set => this.dirty = value;
  }

  public bool IsEmpty => this.spriteIds.Length == 0;

  public bool HasGameData
  {
    get
    {
      return (UnityEngine.Object) this.gameObject != (UnityEngine.Object) null || (UnityEngine.Object) this.mesh != (UnityEngine.Object) null || (UnityEngine.Object) this.meshCollider != (UnityEngine.Object) null || (UnityEngine.Object) this.colliderMesh != (UnityEngine.Object) null || this.edgeColliders.Count > 0;
    }
  }

  public void DestroyGameData(tk2dTileMap tileMap)
  {
    if ((UnityEngine.Object) this.mesh != (UnityEngine.Object) null)
      tileMap.DestroyMesh(this.mesh);
    if ((UnityEngine.Object) this.gameObject != (UnityEngine.Object) null)
      tk2dUtil.DestroyImmediate((UnityEngine.Object) this.gameObject);
    this.gameObject = (GameObject) null;
    this.mesh = (Mesh) null;
    this.DestroyColliderData(tileMap);
  }

  public void DestroyColliderData(tk2dTileMap tileMap)
  {
    if ((UnityEngine.Object) this.colliderMesh != (UnityEngine.Object) null)
      tileMap.DestroyMesh(this.colliderMesh);
    if ((UnityEngine.Object) this.meshCollider != (UnityEngine.Object) null && (UnityEngine.Object) this.meshCollider.sharedMesh != (UnityEngine.Object) null && (UnityEngine.Object) this.meshCollider.sharedMesh != (UnityEngine.Object) this.colliderMesh)
      tileMap.DestroyMesh(this.meshCollider.sharedMesh);
    if ((UnityEngine.Object) this.meshCollider != (UnityEngine.Object) null)
      tk2dUtil.DestroyImmediate((UnityEngine.Object) this.meshCollider);
    this.meshCollider = (MeshCollider) null;
    this.colliderMesh = (Mesh) null;
    if (this.edgeColliders.Count <= 0)
      return;
    for (int index = 0; index < this.edgeColliders.Count; ++index)
      tk2dUtil.DestroyImmediate((UnityEngine.Object) this.edgeColliders[index]);
    this.edgeColliders.Clear();
  }
}
