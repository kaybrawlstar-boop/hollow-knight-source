// Decompiled with JetBrains decompiler
// Type: tk2dBaseSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using tk2dRuntime;
using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/Backend/tk2dBaseSprite")]
public abstract class tk2dBaseSprite : MonoBehaviour, ISpriteCollectionForceBuild
{
  [SerializeField]
  private tk2dSpriteCollectionData collection;
  protected tk2dSpriteCollectionData collectionInst;
  [SerializeField]
  protected Color _color = Color.white;
  [SerializeField]
  protected Vector3 _scale = new Vector3(1f, 1f, 1f);
  [SerializeField]
  protected int _spriteId;
  public BoxCollider2D boxCollider2D;
  public List<PolygonCollider2D> polygonCollider2D = new List<PolygonCollider2D>(1);
  public List<EdgeCollider2D> edgeCollider2D = new List<EdgeCollider2D>(1);
  public BoxCollider boxCollider;
  public MeshCollider meshCollider;
  public Vector3[] meshColliderPositions;
  public Mesh meshColliderMesh;
  private Renderer _cachedRenderer;
  [SerializeField]
  protected int renderLayer;

  public tk2dSpriteCollectionData Collection
  {
    get => this.collection;
    set
    {
      this.collection = value;
      this.collectionInst = this.collection.inst;
    }
  }

  public event Action<tk2dBaseSprite> SpriteChanged;

  private void InitInstance()
  {
    if (!((UnityEngine.Object) this.collectionInst == (UnityEngine.Object) null) || !((UnityEngine.Object) this.collection != (UnityEngine.Object) null))
      return;
    this.collectionInst = this.collection.inst;
  }

  public Color color
  {
    get => this._color;
    set
    {
      if (!(value != this._color))
        return;
      this._color = value;
      this.InitInstance();
      this.UpdateColors();
    }
  }

  public Vector3 scale
  {
    get => this._scale;
    set
    {
      if (!(value != this._scale))
        return;
      this._scale = value;
      this.InitInstance();
      this.UpdateVertices();
      this.UpdateCollider();
      if (this.SpriteChanged == null)
        return;
      this.SpriteChanged(this);
    }
  }

  private Renderer CachedRenderer
  {
    get
    {
      if ((UnityEngine.Object) this._cachedRenderer == (UnityEngine.Object) null)
        this._cachedRenderer = this.GetComponent<Renderer>();
      return this._cachedRenderer;
    }
  }

  public int SortingOrder
  {
    get => this.CachedRenderer.sortingOrder;
    set
    {
      if (this.CachedRenderer.sortingOrder == value)
        return;
      this.renderLayer = value;
      this.CachedRenderer.sortingOrder = value;
    }
  }

  public bool FlipX
  {
    get => (double) this._scale.x < 0.0;
    set
    {
      this.scale = new Vector3(Mathf.Abs(this._scale.x) * (value ? -1f : 1f), this._scale.y, this._scale.z);
    }
  }

  public bool FlipY
  {
    get => (double) this._scale.y < 0.0;
    set
    {
      this.scale = new Vector3(this._scale.x, Mathf.Abs(this._scale.y) * (value ? -1f : 1f), this._scale.z);
    }
  }

  public int spriteId
  {
    get => this._spriteId;
    set
    {
      if (value == this._spriteId)
        return;
      this.InitInstance();
      value = Mathf.Clamp(value, 0, this.collectionInst.spriteDefinitions.Length - 1);
      if (this._spriteId < 0 || this._spriteId >= this.collectionInst.spriteDefinitions.Length || this.GetCurrentVertexCount() != this.collectionInst.spriteDefinitions[value].positions.Length || this.collectionInst.spriteDefinitions[this._spriteId].complexGeometry != this.collectionInst.spriteDefinitions[value].complexGeometry)
      {
        this._spriteId = value;
        this.UpdateGeometry();
      }
      else
      {
        this._spriteId = value;
        this.UpdateVertices();
      }
      this.UpdateMaterial();
      this.UpdateCollider();
      if (this.SpriteChanged == null)
        return;
      this.SpriteChanged(this);
    }
  }

  public void SetSprite(int newSpriteId) => this.spriteId = newSpriteId;

  public bool SetSprite(string spriteName)
  {
    int spriteIdByName = this.collection.GetSpriteIdByName(spriteName, -1);
    if (spriteIdByName != -1)
      this.SetSprite(spriteIdByName);
    else
      Debug.LogError((object) ("SetSprite - Sprite not found in collection: " + spriteName));
    return spriteIdByName != -1;
  }

  public void SetSprite(tk2dSpriteCollectionData newCollection, int newSpriteId)
  {
    bool flag = false;
    if ((UnityEngine.Object) this.Collection != (UnityEngine.Object) newCollection)
    {
      this.collection = newCollection;
      this.collectionInst = this.collection.inst;
      this._spriteId = -1;
      flag = true;
    }
    this.spriteId = newSpriteId;
    if (!flag)
      return;
    this.UpdateMaterial();
  }

  public bool SetSprite(tk2dSpriteCollectionData newCollection, string spriteName)
  {
    int spriteIdByName = newCollection.GetSpriteIdByName(spriteName, -1);
    if (spriteIdByName != -1)
      this.SetSprite(newCollection, spriteIdByName);
    else
      Debug.LogError((object) ("SetSprite - Sprite not found in collection: " + spriteName));
    return spriteIdByName != -1;
  }

  public void MakePixelPerfect()
  {
    float num1 = 1f;
    tk2dCamera tk2dCamera = tk2dCamera.CameraForLayer(this.gameObject.layer);
    if ((UnityEngine.Object) tk2dCamera != (UnityEngine.Object) null)
    {
      if (this.Collection.version < 2)
        Debug.LogError((object) "Need to rebuild sprite collection.");
      float distance = this.transform.position.z - tk2dCamera.transform.position.z;
      float num2 = this.Collection.invOrthoSize * this.Collection.halfTargetHeight;
      num1 = tk2dCamera.GetSizeAtDistance(distance) * num2;
    }
    else if ((bool) (UnityEngine.Object) Camera.main)
      num1 = (!Camera.main.orthographic ? tk2dPixelPerfectHelper.CalculateScaleForPerspectiveCamera(Camera.main.fieldOfView, this.transform.position.z - Camera.main.transform.position.z) : Camera.main.orthographicSize) * this.Collection.invOrthoSize;
    else
      Debug.LogError((object) "Main camera not found.");
    this.scale = new Vector3(Mathf.Sign(this.scale.x) * num1, Mathf.Sign(this.scale.y) * num1, Mathf.Sign(this.scale.z) * num1);
  }

  protected abstract void UpdateMaterial();

  protected abstract void UpdateColors();

  protected abstract void UpdateVertices();

  protected abstract void UpdateGeometry();

  protected abstract int GetCurrentVertexCount();

  public abstract void Build();

  public int GetSpriteIdByName(string name)
  {
    this.InitInstance();
    return this.collectionInst.GetSpriteIdByName(name);
  }

  public static T AddComponent<T>(
    GameObject go,
    tk2dSpriteCollectionData spriteCollection,
    int spriteId)
    where T : tk2dBaseSprite
  {
    T obj = go.AddComponent<T>();
    obj._spriteId = -1;
    obj.SetSprite(spriteCollection, spriteId);
    obj.Build();
    return obj;
  }

  public static T AddComponent<T>(
    GameObject go,
    tk2dSpriteCollectionData spriteCollection,
    string spriteName)
    where T : tk2dBaseSprite
  {
    int spriteIdByName = spriteCollection.GetSpriteIdByName(spriteName, -1);
    if (spriteIdByName != -1)
      return tk2dBaseSprite.AddComponent<T>(go, spriteCollection, spriteIdByName);
    Debug.LogError((object) $"Unable to find sprite named {spriteName} in sprite collection {spriteCollection.spriteCollectionName}");
    return default (T);
  }

  protected int GetNumVertices()
  {
    this.InitInstance();
    return this.collectionInst.spriteDefinitions[this.spriteId].positions.Length;
  }

  protected int GetNumIndices()
  {
    this.InitInstance();
    return this.collectionInst.spriteDefinitions[this.spriteId].indices.Length;
  }

  protected void SetPositions(Vector3[] positions, Vector3[] normals, Vector4[] tangents)
  {
    tk2dSpriteDefinition spriteDefinition = this.collectionInst.spriteDefinitions[this.spriteId];
    int numVertices = this.GetNumVertices();
    for (int index = 0; index < numVertices; ++index)
    {
      positions[index].x = spriteDefinition.positions[index].x * this._scale.x;
      positions[index].y = spriteDefinition.positions[index].y * this._scale.y;
      positions[index].z = spriteDefinition.positions[index].z * this._scale.z;
    }
    int length1 = spriteDefinition.normals.Length;
    if (normals.Length == length1)
    {
      for (int index = 0; index < length1; ++index)
        normals[index] = spriteDefinition.normals[index];
    }
    int length2 = spriteDefinition.tangents.Length;
    if (tangents.Length != length2)
      return;
    for (int index = 0; index < length2; ++index)
      tangents[index] = spriteDefinition.tangents[index];
  }

  protected void SetColors(Color32[] dest)
  {
    Color color = this._color;
    if (this.collectionInst.premultipliedAlpha)
    {
      color.r *= color.a;
      color.g *= color.a;
      color.b *= color.a;
    }
    Color32 color32 = (Color32) color;
    int numVertices = this.GetNumVertices();
    for (int index = 0; index < numVertices; ++index)
      dest[index] = color32;
  }

  public Bounds GetBounds()
  {
    this.InitInstance();
    tk2dSpriteDefinition spriteDefinition = this.collectionInst.spriteDefinitions[this._spriteId];
    return new Bounds(new Vector3(spriteDefinition.boundsData[0].x * this._scale.x, spriteDefinition.boundsData[0].y * this._scale.y, spriteDefinition.boundsData[0].z * this._scale.z), new Vector3(spriteDefinition.boundsData[1].x * Mathf.Abs(this._scale.x), spriteDefinition.boundsData[1].y * Mathf.Abs(this._scale.y), spriteDefinition.boundsData[1].z * Mathf.Abs(this._scale.z)));
  }

  public Bounds GetUntrimmedBounds()
  {
    this.InitInstance();
    tk2dSpriteDefinition spriteDefinition = this.collectionInst.spriteDefinitions[this._spriteId];
    return new Bounds(new Vector3(spriteDefinition.untrimmedBoundsData[0].x * this._scale.x, spriteDefinition.untrimmedBoundsData[0].y * this._scale.y, spriteDefinition.untrimmedBoundsData[0].z * this._scale.z), new Vector3(spriteDefinition.untrimmedBoundsData[1].x * Mathf.Abs(this._scale.x), spriteDefinition.untrimmedBoundsData[1].y * Mathf.Abs(this._scale.y), spriteDefinition.untrimmedBoundsData[1].z * Mathf.Abs(this._scale.z)));
  }

  public static Bounds AdjustedMeshBounds(Bounds bounds, int renderLayer)
  {
    Vector3 center = bounds.center with
    {
      z = (float) -renderLayer * 0.01f
    };
    bounds.center = center;
    return bounds;
  }

  public tk2dSpriteDefinition GetCurrentSpriteDef()
  {
    this.InitInstance();
    return !((UnityEngine.Object) this.collectionInst == (UnityEngine.Object) null) ? this.collectionInst.spriteDefinitions[this._spriteId] : (tk2dSpriteDefinition) null;
  }

  public tk2dSpriteDefinition CurrentSprite
  {
    get
    {
      this.InitInstance();
      return !((UnityEngine.Object) this.collectionInst == (UnityEngine.Object) null) ? this.collectionInst.spriteDefinitions[this._spriteId] : (tk2dSpriteDefinition) null;
    }
  }

  public virtual void ReshapeBounds(Vector3 dMin, Vector3 dMax)
  {
  }

  protected virtual bool NeedBoxCollider() => false;

  protected virtual void UpdateCollider()
  {
    tk2dSpriteDefinition spriteDefinition = this.collectionInst.spriteDefinitions[this._spriteId];
    if (spriteDefinition.physicsEngine == tk2dSpriteDefinition.PhysicsEngine.Physics3D)
    {
      if (spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Box && (UnityEngine.Object) this.boxCollider == (UnityEngine.Object) null)
      {
        this.boxCollider = this.gameObject.GetComponent<BoxCollider>();
        if ((UnityEngine.Object) this.boxCollider == (UnityEngine.Object) null)
          this.boxCollider = this.gameObject.AddComponent<BoxCollider>();
      }
      if (!((UnityEngine.Object) this.boxCollider != (UnityEngine.Object) null))
        return;
      if (spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Box)
      {
        this.boxCollider.center = new Vector3(spriteDefinition.colliderVertices[0].x * this._scale.x, spriteDefinition.colliderVertices[0].y * this._scale.y, spriteDefinition.colliderVertices[0].z * this._scale.z);
        this.boxCollider.size = new Vector3(2f * spriteDefinition.colliderVertices[1].x * this._scale.x, 2f * spriteDefinition.colliderVertices[1].y * this._scale.y, 2f * spriteDefinition.colliderVertices[1].z * this._scale.z);
      }
      else
      {
        if (spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Unset || !((UnityEngine.Object) this.boxCollider != (UnityEngine.Object) null))
          return;
        this.boxCollider.center = new Vector3(0.0f, 0.0f, -100000f);
        this.boxCollider.size = Vector3.zero;
      }
    }
    else
    {
      if (spriteDefinition.physicsEngine != tk2dSpriteDefinition.PhysicsEngine.Physics2D)
        return;
      if (spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Box)
      {
        if ((UnityEngine.Object) this.boxCollider2D == (UnityEngine.Object) null)
        {
          this.boxCollider2D = this.gameObject.GetComponent<BoxCollider2D>();
          if ((UnityEngine.Object) this.boxCollider2D == (UnityEngine.Object) null)
            this.boxCollider2D = this.gameObject.AddComponent<BoxCollider2D>();
        }
        if (this.polygonCollider2D.Count > 0)
        {
          foreach (PolygonCollider2D polygonCollider2D in this.polygonCollider2D)
          {
            if ((UnityEngine.Object) polygonCollider2D != (UnityEngine.Object) null && polygonCollider2D.enabled)
              polygonCollider2D.enabled = false;
          }
        }
        if (this.edgeCollider2D.Count > 0)
        {
          foreach (EdgeCollider2D edgeCollider2D in this.edgeCollider2D)
          {
            if ((UnityEngine.Object) edgeCollider2D != (UnityEngine.Object) null && edgeCollider2D.enabled)
              edgeCollider2D.enabled = false;
          }
        }
        if (!this.boxCollider2D.enabled)
          this.boxCollider2D.enabled = true;
        this.boxCollider2D.offset = new Vector2(spriteDefinition.colliderVertices[0].x * this._scale.x, spriteDefinition.colliderVertices[0].y * this._scale.y);
        this.boxCollider2D.size = new Vector2(Mathf.Abs(2f * spriteDefinition.colliderVertices[1].x * this._scale.x), Mathf.Abs(2f * spriteDefinition.colliderVertices[1].y * this._scale.y));
      }
      else if (spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Mesh)
      {
        if ((UnityEngine.Object) this.boxCollider2D != (UnityEngine.Object) null && this.boxCollider2D.enabled)
          this.boxCollider2D.enabled = false;
        int length1 = spriteDefinition.polygonCollider2D.Length;
        for (int index = 0; index < this.polygonCollider2D.Count; ++index)
        {
          if ((UnityEngine.Object) this.polygonCollider2D[index] == (UnityEngine.Object) null)
            this.polygonCollider2D[index] = this.gameObject.AddComponent<PolygonCollider2D>();
        }
        while (this.polygonCollider2D.Count < length1)
          this.polygonCollider2D.Add(this.gameObject.AddComponent<PolygonCollider2D>());
        for (int index1 = 0; index1 < length1; ++index1)
        {
          if (!this.polygonCollider2D[index1].enabled)
            this.polygonCollider2D[index1].enabled = true;
          if ((double) this._scale.x != 1.0 || (double) this._scale.y != 1.0)
          {
            Vector2[] points = spriteDefinition.polygonCollider2D[index1].points;
            Vector2[] vector2Array = new Vector2[points.Length];
            for (int index2 = 0; index2 < points.Length; ++index2)
              vector2Array[index2] = Vector2.Scale(points[index2], (Vector2) this._scale);
            this.polygonCollider2D[index1].points = vector2Array;
          }
          else
            this.polygonCollider2D[index1].points = spriteDefinition.polygonCollider2D[index1].points;
        }
        for (int index = length1; index < this.polygonCollider2D.Count; ++index)
        {
          if (this.polygonCollider2D[index].enabled)
            this.polygonCollider2D[index].enabled = false;
        }
        int length2 = spriteDefinition.edgeCollider2D.Length;
        for (int index = 0; index < this.edgeCollider2D.Count; ++index)
        {
          if ((UnityEngine.Object) this.edgeCollider2D[index] == (UnityEngine.Object) null)
            this.edgeCollider2D[index] = this.gameObject.AddComponent<EdgeCollider2D>();
        }
        while (this.edgeCollider2D.Count < length2)
          this.edgeCollider2D.Add(this.gameObject.AddComponent<EdgeCollider2D>());
        for (int index3 = 0; index3 < length2; ++index3)
        {
          if (!this.edgeCollider2D[index3].enabled)
            this.edgeCollider2D[index3].enabled = true;
          if ((double) this._scale.x != 1.0 || (double) this._scale.y != 1.0)
          {
            Vector2[] points = spriteDefinition.edgeCollider2D[index3].points;
            Vector2[] vector2Array = new Vector2[points.Length];
            for (int index4 = 0; index4 < points.Length; ++index4)
              vector2Array[index4] = Vector2.Scale(points[index4], (Vector2) this._scale);
            this.edgeCollider2D[index3].points = vector2Array;
          }
          else
            this.edgeCollider2D[index3].points = spriteDefinition.edgeCollider2D[index3].points;
        }
        for (int index = length2; index < this.edgeCollider2D.Count; ++index)
        {
          if (this.edgeCollider2D[index].enabled)
            this.edgeCollider2D[index].enabled = false;
        }
      }
      else
      {
        if (spriteDefinition.colliderType != tk2dSpriteDefinition.ColliderType.None)
          return;
        if ((UnityEngine.Object) this.boxCollider2D != (UnityEngine.Object) null && this.boxCollider2D.enabled)
          this.boxCollider2D.enabled = false;
        if (this.polygonCollider2D.Count > 0)
        {
          foreach (PolygonCollider2D polygonCollider2D in this.polygonCollider2D)
          {
            if ((UnityEngine.Object) polygonCollider2D != (UnityEngine.Object) null && polygonCollider2D.enabled)
              polygonCollider2D.enabled = false;
          }
        }
        if (this.edgeCollider2D.Count <= 0)
          return;
        foreach (EdgeCollider2D edgeCollider2D in this.edgeCollider2D)
        {
          if ((UnityEngine.Object) edgeCollider2D != (UnityEngine.Object) null && edgeCollider2D.enabled)
            edgeCollider2D.enabled = false;
        }
      }
    }
  }

  protected virtual void CreateCollider()
  {
    tk2dSpriteDefinition spriteDefinition = this.collectionInst.spriteDefinitions[this._spriteId];
    if (spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Unset)
      return;
    if (spriteDefinition.physicsEngine == tk2dSpriteDefinition.PhysicsEngine.Physics3D)
    {
      if ((UnityEngine.Object) this.GetComponent<Collider>() != (UnityEngine.Object) null)
      {
        this.boxCollider = this.GetComponent<BoxCollider>();
        this.meshCollider = this.GetComponent<MeshCollider>();
      }
      if ((this.NeedBoxCollider() || spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Box) && (UnityEngine.Object) this.meshCollider == (UnityEngine.Object) null)
      {
        if ((UnityEngine.Object) this.boxCollider == (UnityEngine.Object) null)
          this.boxCollider = this.gameObject.AddComponent<BoxCollider>();
      }
      else if (spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Mesh && (UnityEngine.Object) this.boxCollider == (UnityEngine.Object) null)
      {
        if ((UnityEngine.Object) this.meshCollider == (UnityEngine.Object) null)
          this.meshCollider = this.gameObject.AddComponent<MeshCollider>();
        if ((UnityEngine.Object) this.meshColliderMesh == (UnityEngine.Object) null)
          this.meshColliderMesh = new Mesh();
        this.meshColliderMesh.Clear();
        this.meshColliderPositions = new Vector3[spriteDefinition.colliderVertices.Length];
        for (int index = 0; index < this.meshColliderPositions.Length; ++index)
          this.meshColliderPositions[index] = new Vector3(spriteDefinition.colliderVertices[index].x * this._scale.x, spriteDefinition.colliderVertices[index].y * this._scale.y, spriteDefinition.colliderVertices[index].z * this._scale.z);
        this.meshColliderMesh.vertices = this.meshColliderPositions;
        this.meshColliderMesh.triangles = (double) (this._scale.x * this._scale.y * this._scale.z) >= 0.0 ? spriteDefinition.colliderIndicesFwd : spriteDefinition.colliderIndicesBack;
        this.meshCollider.sharedMesh = this.meshColliderMesh;
        this.meshCollider.convex = spriteDefinition.colliderConvex;
        if ((bool) (UnityEngine.Object) this.GetComponent<Rigidbody>())
          this.GetComponent<Rigidbody>().centerOfMass = Vector3.zero;
      }
      else if (spriteDefinition.colliderType != tk2dSpriteDefinition.ColliderType.None && Application.isPlaying)
        Debug.LogError((object) $"Invalid mesh collider on sprite '{this.name}', please remove and try again.");
      this.UpdateCollider();
    }
    else
    {
      if (spriteDefinition.physicsEngine != tk2dSpriteDefinition.PhysicsEngine.Physics2D)
        return;
      this.UpdateCollider();
    }
  }

  protected void Awake()
  {
    if ((UnityEngine.Object) this.collection != (UnityEngine.Object) null)
      this.collectionInst = this.collection.inst;
    this.CachedRenderer.sortingOrder = this.renderLayer;
  }

  public void CreateSimpleBoxCollider()
  {
    if (this.CurrentSprite == null)
      return;
    if (this.CurrentSprite.physicsEngine == tk2dSpriteDefinition.PhysicsEngine.Physics3D)
    {
      this.boxCollider2D = this.GetComponent<BoxCollider2D>();
      if ((UnityEngine.Object) this.boxCollider2D != (UnityEngine.Object) null)
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.boxCollider2D, true);
      this.boxCollider = this.GetComponent<BoxCollider>();
      if (!((UnityEngine.Object) this.boxCollider == (UnityEngine.Object) null))
        return;
      this.boxCollider = this.gameObject.AddComponent<BoxCollider>();
    }
    else
    {
      if (this.CurrentSprite.physicsEngine != tk2dSpriteDefinition.PhysicsEngine.Physics2D)
        return;
      this.boxCollider = this.GetComponent<BoxCollider>();
      if ((UnityEngine.Object) this.boxCollider != (UnityEngine.Object) null)
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.boxCollider, true);
      this.boxCollider2D = this.GetComponent<BoxCollider2D>();
      if (!((UnityEngine.Object) this.boxCollider2D == (UnityEngine.Object) null))
        return;
      this.boxCollider2D = this.gameObject.AddComponent<BoxCollider2D>();
    }
  }

  public bool UsesSpriteCollection(tk2dSpriteCollectionData spriteCollection)
  {
    return (UnityEngine.Object) this.Collection == (UnityEngine.Object) spriteCollection;
  }

  public virtual void ForceBuild()
  {
    if ((UnityEngine.Object) this.collection == (UnityEngine.Object) null)
      return;
    this.collectionInst = this.collection.inst;
    if (this.spriteId < 0 || this.spriteId >= this.collectionInst.spriteDefinitions.Length)
      this.spriteId = 0;
    this.Build();
    if (this.SpriteChanged == null)
      return;
    this.SpriteChanged(this);
  }

  public static GameObject CreateFromTexture<T>(
    Texture texture,
    tk2dSpriteCollectionSize size,
    Rect region,
    Vector2 anchor)
    where T : tk2dBaseSprite
  {
    tk2dSpriteCollectionData fromTexture = SpriteCollectionGenerator.CreateFromTexture(texture, size, region, anchor);
    if ((UnityEngine.Object) fromTexture == (UnityEngine.Object) null)
      return (GameObject) null;
    GameObject go = new GameObject();
    tk2dBaseSprite.AddComponent<T>(go, fromTexture, 0);
    return go;
  }

  public enum Anchor
  {
    LowerLeft,
    LowerCenter,
    LowerRight,
    MiddleLeft,
    MiddleCenter,
    MiddleRight,
    UpperLeft,
    UpperCenter,
    UpperRight,
  }
}
