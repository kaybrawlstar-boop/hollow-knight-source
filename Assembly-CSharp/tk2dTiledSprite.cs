// Decompiled with JetBrains decompiler
// Type: tk2dTiledSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/Sprite/tk2dTiledSprite")]
[RequireComponent(typeof (MeshRenderer))]
[RequireComponent(typeof (MeshFilter))]
[ExecuteInEditMode]
public class tk2dTiledSprite : tk2dBaseSprite
{
  private Mesh mesh;
  private Vector2[] meshUvs;
  private Vector3[] meshVertices;
  private Color32[] meshColors;
  private Vector3[] meshNormals;
  private Vector4[] meshTangents;
  private int[] meshIndices;
  [SerializeField]
  private Vector2 _dimensions = new Vector2(50f, 50f);
  [SerializeField]
  private tk2dBaseSprite.Anchor _anchor;
  [SerializeField]
  protected bool _createBoxCollider;
  private Vector3 boundsCenter = Vector3.zero;
  private Vector3 boundsExtents = Vector3.zero;

  public Vector2 dimensions
  {
    get => this._dimensions;
    set
    {
      if (!(value != this._dimensions))
        return;
      this._dimensions = value;
      this.UpdateVertices();
      this.UpdateCollider();
    }
  }

  public tk2dBaseSprite.Anchor anchor
  {
    get => this._anchor;
    set
    {
      if (value == this._anchor)
        return;
      this._anchor = value;
      this.UpdateVertices();
      this.UpdateCollider();
    }
  }

  public bool CreateBoxCollider
  {
    get => this._createBoxCollider;
    set
    {
      if (this._createBoxCollider == value)
        return;
      this._createBoxCollider = value;
      this.UpdateCollider();
    }
  }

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
    if ((Object) this.boxCollider == (Object) null)
      this.boxCollider = this.GetComponent<BoxCollider>();
    if (!((Object) this.boxCollider2D == (Object) null))
      return;
    this.boxCollider2D = this.GetComponent<BoxCollider2D>();
  }

  protected void OnDestroy()
  {
    if (!(bool) (Object) this.mesh)
      return;
    Object.Destroy((Object) this.mesh);
  }

  protected new void SetColors(Color32[] dest)
  {
    int numVertices;
    tk2dSpriteGeomGen.GetTiledSpriteGeomDesc(out numVertices, out int _, this.CurrentSprite, this.dimensions);
    tk2dSpriteGeomGen.SetSpriteColors(dest, 0, numVertices, this._color, this.collectionInst.premultipliedAlpha);
  }

  public override void Build()
  {
    tk2dSpriteDefinition currentSprite = this.CurrentSprite;
    int numVertices;
    int numIndices;
    tk2dSpriteGeomGen.GetTiledSpriteGeomDesc(out numVertices, out numIndices, currentSprite, this.dimensions);
    if (this.meshUvs == null || this.meshUvs.Length != numVertices)
    {
      this.meshUvs = new Vector2[numVertices];
      this.meshVertices = new Vector3[numVertices];
      this.meshColors = new Color32[numVertices];
    }
    if (this.meshIndices == null || this.meshIndices.Length != numIndices)
      this.meshIndices = new int[numIndices];
    this.meshNormals = new Vector3[0];
    this.meshTangents = new Vector4[0];
    if (currentSprite.normals != null && currentSprite.normals.Length != 0)
      this.meshNormals = new Vector3[numVertices];
    if (currentSprite.tangents != null && currentSprite.tangents.Length != 0)
      this.meshTangents = new Vector4[numVertices];
    float colliderOffsetZ = (Object) this.boxCollider != (Object) null ? this.boxCollider.center.z : 0.0f;
    float colliderExtentZ = (Object) this.boxCollider != (Object) null ? this.boxCollider.size.z * 0.5f : 0.5f;
    tk2dSpriteGeomGen.SetTiledSpriteGeom(this.meshVertices, this.meshUvs, 0, out this.boundsCenter, out this.boundsExtents, currentSprite, this._scale, this.dimensions, this.anchor, colliderOffsetZ, colliderExtentZ);
    tk2dSpriteGeomGen.SetTiledSpriteIndices(this.meshIndices, 0, 0, currentSprite, this.dimensions);
    if (this.meshNormals.Length != 0 || this.meshTangents.Length != 0)
      tk2dSpriteGeomGen.SetSpriteVertexNormals(this.meshVertices, new Vector3(currentSprite.positions[0].x * this.dimensions.x * currentSprite.texelSize.x * this.scale.x, currentSprite.positions[0].y * this.dimensions.y * currentSprite.texelSize.y * this.scale.y), new Vector3(currentSprite.positions[3].x * this.dimensions.x * currentSprite.texelSize.x * this.scale.x, currentSprite.positions[3].y * this.dimensions.y * currentSprite.texelSize.y * this.scale.y), currentSprite.normals, currentSprite.tangents, this.meshNormals, this.meshTangents);
    this.SetColors(this.meshColors);
    if ((Object) this.mesh == (Object) null)
    {
      this.mesh = new Mesh();
      this.mesh.MarkDynamic();
      this.mesh.hideFlags = HideFlags.DontSave;
    }
    else
      this.mesh.Clear();
    this.mesh.vertices = this.meshVertices;
    this.mesh.colors32 = this.meshColors;
    this.mesh.uv = this.meshUvs;
    this.mesh.normals = this.meshNormals;
    this.mesh.tangents = this.meshTangents;
    this.mesh.triangles = this.meshIndices;
    this.mesh.RecalculateBounds();
    this.mesh.bounds = tk2dBaseSprite.AdjustedMeshBounds(this.mesh.bounds, this.renderLayer);
    this.GetComponent<MeshFilter>().mesh = this.mesh;
    this.UpdateCollider();
    this.UpdateMaterial();
  }

  protected override void UpdateGeometry() => this.UpdateGeometryImpl();

  protected override void UpdateColors() => this.UpdateColorsImpl();

  protected override void UpdateVertices() => this.UpdateGeometryImpl();

  protected void UpdateColorsImpl()
  {
    if (this.meshColors == null || this.meshColors.Length == 0)
    {
      this.Build();
    }
    else
    {
      this.SetColors(this.meshColors);
      this.mesh.colors32 = this.meshColors;
    }
  }

  protected void UpdateGeometryImpl() => this.Build();

  protected override void UpdateCollider()
  {
    if (!this.CreateBoxCollider)
      return;
    if (this.CurrentSprite.physicsEngine == tk2dSpriteDefinition.PhysicsEngine.Physics3D)
    {
      if (!((Object) this.boxCollider != (Object) null))
        return;
      this.boxCollider.size = 2f * this.boundsExtents;
      this.boxCollider.center = this.boundsCenter;
    }
    else
    {
      if (this.CurrentSprite.physicsEngine != tk2dSpriteDefinition.PhysicsEngine.Physics2D || !((Object) this.boxCollider2D != (Object) null))
        return;
      this.boxCollider2D.size = (Vector2) (2f * this.boundsExtents);
      this.boxCollider2D.offset = (Vector2) this.boundsCenter;
    }
  }

  protected override void CreateCollider() => this.UpdateCollider();

  protected override void UpdateMaterial()
  {
    Renderer component = this.GetComponent<Renderer>();
    if (!((Object) component.sharedMaterial != (Object) this.collectionInst.spriteDefinitions[this.spriteId].materialInst))
      return;
    component.material = this.collectionInst.spriteDefinitions[this.spriteId].materialInst;
  }

  protected override int GetCurrentVertexCount() => 16 /*0x10*/;

  public override void ReshapeBounds(Vector3 dMin, Vector3 dMax)
  {
    float num = 0.1f;
    tk2dSpriteDefinition currentSprite = this.CurrentSprite;
    Vector2 vector2_1 = new Vector2(this._dimensions.x * currentSprite.texelSize.x, this._dimensions.y * currentSprite.texelSize.y);
    Vector3 b = new Vector3(vector2_1.x * this._scale.x, vector2_1.y * this._scale.y);
    Vector3 zero = Vector3.zero;
    switch (this._anchor)
    {
      case tk2dBaseSprite.Anchor.LowerLeft:
        zero.Set(0.0f, 0.0f, 0.0f);
        break;
      case tk2dBaseSprite.Anchor.LowerCenter:
        zero.Set(0.5f, 0.0f, 0.0f);
        break;
      case tk2dBaseSprite.Anchor.LowerRight:
        zero.Set(1f, 0.0f, 0.0f);
        break;
      case tk2dBaseSprite.Anchor.MiddleLeft:
        zero.Set(0.0f, 0.5f, 0.0f);
        break;
      case tk2dBaseSprite.Anchor.MiddleCenter:
        zero.Set(0.5f, 0.5f, 0.0f);
        break;
      case tk2dBaseSprite.Anchor.MiddleRight:
        zero.Set(1f, 0.5f, 0.0f);
        break;
      case tk2dBaseSprite.Anchor.UpperLeft:
        zero.Set(0.0f, 1f, 0.0f);
        break;
      case tk2dBaseSprite.Anchor.UpperCenter:
        zero.Set(0.5f, 1f, 0.0f);
        break;
      case tk2dBaseSprite.Anchor.UpperRight:
        zero.Set(1f, 1f, 0.0f);
        break;
    }
    Vector3 vector3_1 = Vector3.Scale(zero, b) * -1f;
    Vector3 vector3_2 = b + dMax - dMin;
    vector3_2.x /= vector2_1.x;
    vector3_2.y /= vector2_1.y;
    if ((double) Mathf.Abs(vector2_1.x * vector3_2.x) < (double) currentSprite.texelSize.x * (double) num && (double) Mathf.Abs(vector3_2.x) < (double) Mathf.Abs(this._scale.x))
    {
      dMin.x = 0.0f;
      vector3_2.x = this._scale.x;
    }
    if ((double) Mathf.Abs(vector2_1.y * vector3_2.y) < (double) currentSprite.texelSize.y * (double) num && (double) Mathf.Abs(vector3_2.y) < (double) Mathf.Abs(this._scale.y))
    {
      dMin.y = 0.0f;
      vector3_2.y = this._scale.y;
    }
    Vector2 vector2_2 = (Vector2) new Vector3(Mathf.Approximately(this._scale.x, 0.0f) ? 0.0f : vector3_2.x / this._scale.x, Mathf.Approximately(this._scale.y, 0.0f) ? 0.0f : vector3_2.y / this._scale.y);
    Vector3 vector3_3 = new Vector3(vector3_1.x * vector2_2.x, vector3_1.y * vector2_2.y);
    this.transform.position = this.transform.TransformPoint((dMin + vector3_1 - vector3_3) with
    {
      z = 0.0f
    });
    this.dimensions = new Vector2(this._dimensions.x * vector2_2.x, this._dimensions.y * vector2_2.y);
  }
}
