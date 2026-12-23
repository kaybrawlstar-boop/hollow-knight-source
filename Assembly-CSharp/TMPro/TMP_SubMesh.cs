// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_SubMesh
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace TMPro;

[ExecuteInEditMode]
[RequireComponent(typeof (MeshRenderer))]
[RequireComponent(typeof (MeshFilter))]
public class TMP_SubMesh : MonoBehaviour
{
  [SerializeField]
  private TMP_FontAsset m_fontAsset;
  [SerializeField]
  private TMP_SpriteAsset m_spriteAsset;
  [SerializeField]
  private Material m_material;
  [SerializeField]
  private Material m_sharedMaterial;
  private Material m_fallbackMaterial;
  private Material m_fallbackSourceMaterial;
  [SerializeField]
  private bool m_isDefaultMaterial;
  [SerializeField]
  private float m_padding;
  [SerializeField]
  private Renderer m_renderer;
  [SerializeField]
  private MeshFilter m_meshFilter;
  private Mesh m_mesh;
  [SerializeField]
  private TextMeshPro m_TextComponent;
  [NonSerialized]
  private bool m_isRegisteredForEvents;

  public TMP_FontAsset fontAsset
  {
    get => this.m_fontAsset;
    set => this.m_fontAsset = value;
  }

  public TMP_SpriteAsset spriteAsset
  {
    get => this.m_spriteAsset;
    set => this.m_spriteAsset = value;
  }

  public Material material
  {
    get => this.GetMaterial(this.m_sharedMaterial);
    set
    {
      if (this.m_sharedMaterial.GetInstanceID() == value.GetInstanceID())
        return;
      this.m_sharedMaterial = this.m_material = value;
      this.m_padding = this.GetPaddingForMaterial();
      this.SetVerticesDirty();
      this.SetMaterialDirty();
    }
  }

  public Material sharedMaterial
  {
    get => this.m_sharedMaterial;
    set => this.SetSharedMaterial(value);
  }

  public Material fallbackMaterial
  {
    get => this.m_fallbackMaterial;
    set
    {
      if ((UnityEngine.Object) this.m_fallbackMaterial == (UnityEngine.Object) value)
        return;
      if ((UnityEngine.Object) this.m_fallbackMaterial != (UnityEngine.Object) null && (UnityEngine.Object) this.m_fallbackMaterial != (UnityEngine.Object) value)
        TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
      this.m_fallbackMaterial = value;
      TMP_MaterialManager.AddFallbackMaterialReference(this.m_fallbackMaterial);
      this.SetSharedMaterial(this.m_fallbackMaterial);
    }
  }

  public Material fallbackSourceMaterial
  {
    get => this.m_fallbackSourceMaterial;
    set => this.m_fallbackSourceMaterial = value;
  }

  public bool isDefaultMaterial
  {
    get => this.m_isDefaultMaterial;
    set => this.m_isDefaultMaterial = value;
  }

  public float padding
  {
    get => this.m_padding;
    set => this.m_padding = value;
  }

  public Renderer renderer
  {
    get
    {
      if ((UnityEngine.Object) this.m_renderer == (UnityEngine.Object) null)
        this.m_renderer = this.GetComponent<Renderer>();
      return this.m_renderer;
    }
  }

  public MeshFilter meshFilter
  {
    get
    {
      if ((UnityEngine.Object) this.m_meshFilter == (UnityEngine.Object) null)
        this.m_meshFilter = this.GetComponent<MeshFilter>();
      return this.m_meshFilter;
    }
  }

  public Mesh mesh
  {
    get
    {
      if ((UnityEngine.Object) this.m_mesh == (UnityEngine.Object) null)
      {
        this.m_mesh = new Mesh();
        this.m_mesh.hideFlags = HideFlags.HideAndDontSave;
        this.meshFilter.mesh = this.m_mesh;
      }
      return this.m_mesh;
    }
    set => this.m_mesh = value;
  }

  private void OnEnable()
  {
    if (!this.m_isRegisteredForEvents)
      this.m_isRegisteredForEvents = true;
    this.meshFilter.sharedMesh = this.mesh;
    if (!((UnityEngine.Object) this.m_sharedMaterial != (UnityEngine.Object) null))
      return;
    this.m_sharedMaterial.SetVector(ShaderUtilities.ID_ClipRect, new Vector4(-10000f, -10000f, 10000f, 10000f));
  }

  private void OnDisable()
  {
    this.m_meshFilter.sharedMesh = (Mesh) null;
    if (!((UnityEngine.Object) this.m_fallbackMaterial != (UnityEngine.Object) null))
      return;
    TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
    this.m_fallbackMaterial = (Material) null;
  }

  private void OnDestroy()
  {
    if ((UnityEngine.Object) this.m_mesh != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.m_mesh);
    if ((UnityEngine.Object) this.m_fallbackMaterial != (UnityEngine.Object) null)
    {
      TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
      this.m_fallbackMaterial = (Material) null;
    }
    this.m_isRegisteredForEvents = false;
  }

  public static TMP_SubMesh AddSubTextObject(
    TextMeshPro textComponent,
    MaterialReference materialReference)
  {
    GameObject gameObject = new GameObject($"TMP SubMesh [{materialReference.material.name}]");
    TMP_SubMesh tmpSubMesh = gameObject.AddComponent<TMP_SubMesh>();
    gameObject.transform.SetParent(textComponent.transform, false);
    gameObject.transform.localPosition = Vector3.zero;
    gameObject.transform.localRotation = Quaternion.identity;
    gameObject.transform.localScale = Vector3.one;
    gameObject.layer = textComponent.gameObject.layer;
    tmpSubMesh.m_meshFilter = gameObject.GetComponent<MeshFilter>();
    tmpSubMesh.m_TextComponent = textComponent;
    tmpSubMesh.m_fontAsset = materialReference.fontAsset;
    tmpSubMesh.m_spriteAsset = materialReference.spriteAsset;
    tmpSubMesh.m_isDefaultMaterial = materialReference.isDefaultMaterial;
    tmpSubMesh.SetSharedMaterial(materialReference.material);
    tmpSubMesh.renderer.sortingLayerID = textComponent.renderer.sortingLayerID;
    tmpSubMesh.renderer.sortingOrder = textComponent.renderer.sortingOrder;
    LinkRendererState linkRendererState = tmpSubMesh.gameObject.AddComponent<LinkRendererState>();
    linkRendererState.parent = textComponent.renderer;
    linkRendererState.child = tmpSubMesh.renderer;
    return tmpSubMesh;
  }

  public void DestroySelf() => UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject, 1f);

  private Material GetMaterial(Material mat)
  {
    if ((UnityEngine.Object) this.m_renderer == (UnityEngine.Object) null)
      this.m_renderer = this.GetComponent<Renderer>();
    if ((UnityEngine.Object) this.m_material == (UnityEngine.Object) null || this.m_material.GetInstanceID() != mat.GetInstanceID())
      this.m_material = this.CreateMaterialInstance(mat);
    this.m_sharedMaterial = this.m_material;
    this.m_padding = this.GetPaddingForMaterial();
    this.SetVerticesDirty();
    this.SetMaterialDirty();
    return this.m_sharedMaterial;
  }

  private Material CreateMaterialInstance(Material source)
  {
    Material materialInstance = new Material(source);
    materialInstance.shaderKeywords = source.shaderKeywords;
    materialInstance.name += " (Instance)";
    return materialInstance;
  }

  private Material GetSharedMaterial()
  {
    if ((UnityEngine.Object) this.m_renderer == (UnityEngine.Object) null)
      this.m_renderer = this.GetComponent<Renderer>();
    return this.m_renderer.sharedMaterial;
  }

  private void SetSharedMaterial(Material mat)
  {
    this.m_sharedMaterial = mat;
    this.m_padding = this.GetPaddingForMaterial();
    this.SetMaterialDirty();
  }

  public float GetPaddingForMaterial()
  {
    return ShaderUtilities.GetPadding(this.m_sharedMaterial, this.m_TextComponent.extraPadding, this.m_TextComponent.isUsingBold);
  }

  public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold)
  {
    this.m_padding = ShaderUtilities.GetPadding(this.m_sharedMaterial, isExtraPadding, isUsingBold);
  }

  public void SetVerticesDirty()
  {
    if (!this.enabled || !((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null))
      return;
    this.m_TextComponent.havePropertiesChanged = true;
    this.m_TextComponent.SetVerticesDirty();
  }

  public void SetMaterialDirty() => this.UpdateMaterial();

  protected void UpdateMaterial()
  {
    if ((UnityEngine.Object) this.m_renderer == (UnityEngine.Object) null)
      this.m_renderer = this.renderer;
    this.m_renderer.sharedMaterial = this.m_sharedMaterial;
  }
}
