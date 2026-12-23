// Decompiled with JetBrains decompiler
// Type: tk2dSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/Sprite/tk2dSprite")]
[RequireComponent(typeof (MeshRenderer))]
[RequireComponent(typeof (MeshFilter))]
[ExecuteInEditMode]
public class tk2dSprite : tk2dBaseSprite
{
  private Mesh mesh;
  private Vector3[] meshVertices;
  private Vector3[] meshNormals;
  private Vector4[] meshTangents;
  private Color32[] meshColors;

  private new void Awake()
  {
    base.Awake();
    this.mesh = new Mesh();
    this.mesh.MarkDynamic();
    this.mesh.hideFlags = HideFlags.DontSave;
    this.GetComponent<MeshFilter>().mesh = this.mesh;
    if (!(bool) (Object) this.Collection)
      return;
    if (this._spriteId < 0 || this._spriteId >= this.Collection.Count)
      this._spriteId = 0;
    this.Build();
  }

  protected void OnDestroy()
  {
    if ((bool) (Object) this.mesh)
      Object.Destroy((Object) this.mesh);
    if (!(bool) (Object) this.meshColliderMesh)
      return;
    Object.Destroy((Object) this.meshColliderMesh);
  }

  public override void Build()
  {
    tk2dSpriteDefinition spriteDefinition = this.collectionInst.spriteDefinitions[this.spriteId];
    this.meshVertices = new Vector3[spriteDefinition.positions.Length];
    this.meshColors = new Color32[spriteDefinition.positions.Length];
    this.meshNormals = new Vector3[0];
    this.meshTangents = new Vector4[0];
    if (spriteDefinition.normals != null && spriteDefinition.normals.Length != 0)
      this.meshNormals = new Vector3[spriteDefinition.normals.Length];
    if (spriteDefinition.tangents != null && spriteDefinition.tangents.Length != 0)
      this.meshTangents = new Vector4[spriteDefinition.tangents.Length];
    this.SetPositions(this.meshVertices, this.meshNormals, this.meshTangents);
    this.SetColors(this.meshColors);
    if ((Object) this.mesh == (Object) null)
    {
      this.mesh = new Mesh();
      this.mesh.MarkDynamic();
      this.mesh.hideFlags = HideFlags.DontSave;
      this.GetComponent<MeshFilter>().mesh = this.mesh;
    }
    this.mesh.Clear();
    this.mesh.vertices = this.meshVertices;
    this.mesh.normals = this.meshNormals;
    this.mesh.tangents = this.meshTangents;
    this.mesh.colors32 = this.meshColors;
    this.mesh.uv = spriteDefinition.uvs;
    this.mesh.triangles = spriteDefinition.indices;
    this.mesh.bounds = tk2dBaseSprite.AdjustedMeshBounds(this.GetBounds(), this.renderLayer);
    this.UpdateMaterial();
    this.CreateCollider();
  }

  public static tk2dSprite AddComponent(
    GameObject go,
    tk2dSpriteCollectionData spriteCollection,
    int spriteId)
  {
    return tk2dBaseSprite.AddComponent<tk2dSprite>(go, spriteCollection, spriteId);
  }

  public static tk2dSprite AddComponent(
    GameObject go,
    tk2dSpriteCollectionData spriteCollection,
    string spriteName)
  {
    return tk2dBaseSprite.AddComponent<tk2dSprite>(go, spriteCollection, spriteName);
  }

  public static GameObject CreateFromTexture(
    Texture texture,
    tk2dSpriteCollectionSize size,
    Rect region,
    Vector2 anchor)
  {
    return tk2dBaseSprite.CreateFromTexture<tk2dSprite>(texture, size, region, anchor);
  }

  protected override void UpdateGeometry() => this.UpdateGeometryImpl();

  protected override void UpdateColors() => this.UpdateColorsImpl();

  protected override void UpdateVertices() => this.UpdateVerticesImpl();

  protected void UpdateColorsImpl()
  {
    if ((Object) this.mesh == (Object) null || this.meshColors == null || this.meshColors.Length == 0)
      return;
    this.SetColors(this.meshColors);
    this.mesh.colors32 = this.meshColors;
  }

  protected void UpdateVerticesImpl()
  {
    tk2dSpriteDefinition spriteDefinition = this.collectionInst.spriteDefinitions[this.spriteId];
    if ((Object) this.mesh == (Object) null || this.meshVertices == null || this.meshVertices.Length == 0)
      return;
    if (spriteDefinition.normals.Length != this.meshNormals.Length)
      this.meshNormals = spriteDefinition.normals == null || spriteDefinition.normals.Length == 0 ? new Vector3[0] : new Vector3[spriteDefinition.normals.Length];
    if (spriteDefinition.tangents.Length != this.meshTangents.Length)
      this.meshTangents = spriteDefinition.tangents == null || spriteDefinition.tangents.Length == 0 ? new Vector4[0] : new Vector4[spriteDefinition.tangents.Length];
    this.SetPositions(this.meshVertices, this.meshNormals, this.meshTangents);
    this.mesh.vertices = this.meshVertices;
    this.mesh.normals = this.meshNormals;
    this.mesh.tangents = this.meshTangents;
    this.mesh.uv = spriteDefinition.uvs;
    this.mesh.bounds = tk2dBaseSprite.AdjustedMeshBounds(this.GetBounds(), this.renderLayer);
  }

  protected void UpdateGeometryImpl()
  {
    if ((Object) this.mesh == (Object) null)
      return;
    tk2dSpriteDefinition spriteDefinition = this.collectionInst.spriteDefinitions[this.spriteId];
    if (this.meshVertices == null || this.meshVertices.Length != spriteDefinition.positions.Length)
    {
      this.meshVertices = new Vector3[spriteDefinition.positions.Length];
      this.meshColors = new Color32[spriteDefinition.positions.Length];
    }
    if (this.meshNormals == null || spriteDefinition.normals != null && this.meshNormals.Length != spriteDefinition.normals.Length)
      this.meshNormals = new Vector3[spriteDefinition.normals.Length];
    else if (spriteDefinition.normals == null)
      this.meshNormals = new Vector3[0];
    if (this.meshTangents == null || spriteDefinition.tangents != null && this.meshTangents.Length != spriteDefinition.tangents.Length)
      this.meshTangents = new Vector4[spriteDefinition.tangents.Length];
    else if (spriteDefinition.tangents == null)
      this.meshTangents = new Vector4[0];
    this.SetPositions(this.meshVertices, this.meshNormals, this.meshTangents);
    this.SetColors(this.meshColors);
    this.mesh.Clear();
    this.mesh.vertices = this.meshVertices;
    this.mesh.normals = this.meshNormals;
    this.mesh.tangents = this.meshTangents;
    this.mesh.colors32 = this.meshColors;
    this.mesh.uv = spriteDefinition.uvs;
    this.mesh.bounds = tk2dBaseSprite.AdjustedMeshBounds(this.GetBounds(), this.renderLayer);
    this.mesh.triangles = spriteDefinition.indices;
  }

  protected override void UpdateMaterial()
  {
    Renderer component = this.GetComponent<Renderer>();
    if (!((Object) component.sharedMaterial != (Object) this.collectionInst.spriteDefinitions[this.spriteId].materialInst))
      return;
    component.material = this.collectionInst.spriteDefinitions[this.spriteId].materialInst;
  }

  protected override int GetCurrentVertexCount()
  {
    return this.meshVertices == null ? 0 : this.meshVertices.Length;
  }

  public override void ForceBuild()
  {
    base.ForceBuild();
    this.GetComponent<MeshFilter>().mesh = this.mesh;
  }

  public override void ReshapeBounds(Vector3 dMin, Vector3 dMax)
  {
    float num = 0.1f;
    tk2dSpriteDefinition currentSprite = this.CurrentSprite;
    Vector3 b = new Vector3(Mathf.Abs(this._scale.x), Mathf.Abs(this._scale.y), Mathf.Abs(this._scale.z));
    Vector3 vector3_1 = Vector3.Scale(currentSprite.untrimmedBoundsData[0], this._scale) - 0.5f * Vector3.Scale(currentSprite.untrimmedBoundsData[1], b);
    Vector3 vector3_2 = Vector3.Scale(currentSprite.untrimmedBoundsData[1], b) + dMax - dMin;
    vector3_2.x /= currentSprite.untrimmedBoundsData[1].x;
    vector3_2.y /= currentSprite.untrimmedBoundsData[1].y;
    if ((double) currentSprite.untrimmedBoundsData[1].x * (double) vector3_2.x < (double) currentSprite.texelSize.x * (double) num && (double) vector3_2.x < (double) b.x)
    {
      dMin.x = 0.0f;
      vector3_2.x = b.x;
    }
    if ((double) currentSprite.untrimmedBoundsData[1].y * (double) vector3_2.y < (double) currentSprite.texelSize.y * (double) num && (double) vector3_2.y < (double) b.y)
    {
      dMin.y = 0.0f;
      vector3_2.y = b.y;
    }
    Vector2 vector2 = (Vector2) new Vector3(Mathf.Approximately(b.x, 0.0f) ? 0.0f : vector3_2.x / b.x, Mathf.Approximately(b.y, 0.0f) ? 0.0f : vector3_2.y / b.y);
    Vector3 vector3_3 = new Vector3(vector3_1.x * vector2.x, vector3_1.y * vector2.y);
    this.transform.position = this.transform.TransformPoint((dMin + vector3_1 - vector3_3) with
    {
      z = 0.0f
    });
    this.scale = new Vector3(this._scale.x * vector2.x, this._scale.y * vector2.y, this._scale.z);
  }
}
