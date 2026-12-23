// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_SubMeshUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TMPro;

[ExecuteInEditMode]
public class TMP_SubMeshUI : MaskableGraphic, ITextElement, IClippable, IMaskable, IMaterialModifier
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
  private CanvasRenderer m_canvasRenderer;
  private Mesh m_mesh;
  [SerializeField]
  private TextMeshProUGUI m_TextComponent;
  [NonSerialized]
  private bool m_isRegisteredForEvents;
  private bool m_materialDirty;
  [SerializeField]
  private int m_materialReferenceIndex;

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

  public override Texture mainTexture
  {
    get
    {
      return (UnityEngine.Object) this.sharedMaterial != (UnityEngine.Object) null ? this.sharedMaterial.mainTexture : (Texture) null;
    }
  }

  public override Material material
  {
    get => this.GetMaterial(this.m_sharedMaterial);
    set
    {
      if ((UnityEngine.Object) this.m_sharedMaterial != (UnityEngine.Object) null && this.m_sharedMaterial.GetInstanceID() == value.GetInstanceID())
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

  public override Material materialForRendering
  {
    get
    {
      return (UnityEngine.Object) this.m_sharedMaterial == (UnityEngine.Object) null ? (Material) null : this.GetModifiedMaterial(this.m_sharedMaterial);
    }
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

  public new CanvasRenderer canvasRenderer
  {
    get
    {
      if ((UnityEngine.Object) this.m_canvasRenderer == (UnityEngine.Object) null)
        this.m_canvasRenderer = this.GetComponent<CanvasRenderer>();
      return this.m_canvasRenderer;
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
      }
      return this.m_mesh;
    }
    set => this.m_mesh = value;
  }

  public static TMP_SubMeshUI AddSubTextObject(
    TextMeshProUGUI textComponent,
    MaterialReference materialReference)
  {
    GameObject gameObject = new GameObject($"TMP UI SubObject [{materialReference.material.name}]");
    gameObject.transform.SetParent(textComponent.transform, false);
    gameObject.layer = textComponent.gameObject.layer;
    RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
    rectTransform.anchorMin = Vector2.zero;
    rectTransform.anchorMax = Vector2.one;
    rectTransform.sizeDelta = Vector2.zero;
    rectTransform.pivot = textComponent.rectTransform.pivot;
    TMP_SubMeshUI tmpSubMeshUi = gameObject.AddComponent<TMP_SubMeshUI>();
    tmpSubMeshUi.m_canvasRenderer = tmpSubMeshUi.canvasRenderer;
    tmpSubMeshUi.m_TextComponent = textComponent;
    tmpSubMeshUi.m_materialReferenceIndex = materialReference.index;
    tmpSubMeshUi.m_fontAsset = materialReference.fontAsset;
    tmpSubMeshUi.m_spriteAsset = materialReference.spriteAsset;
    tmpSubMeshUi.m_isDefaultMaterial = materialReference.isDefaultMaterial;
    tmpSubMeshUi.SetSharedMaterial(materialReference.material);
    return tmpSubMeshUi;
  }

  protected override void OnEnable()
  {
    if (!this.m_isRegisteredForEvents)
      this.m_isRegisteredForEvents = true;
    this.m_ShouldRecalculateStencil = true;
    this.RecalculateClipping();
    this.RecalculateMasking();
  }

  protected override void OnDisable()
  {
    TMP_UpdateRegistry.UnRegisterCanvasElementForRebuild((ICanvasElement) this);
    if ((UnityEngine.Object) this.m_MaskMaterial != (UnityEngine.Object) null)
    {
      TMP_MaterialManager.ReleaseStencilMaterial(this.m_MaskMaterial);
      this.m_MaskMaterial = (Material) null;
    }
    if ((UnityEngine.Object) this.m_fallbackMaterial != (UnityEngine.Object) null)
    {
      TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
      this.m_fallbackMaterial = (Material) null;
    }
    base.OnDisable();
  }

  protected override void OnDestroy()
  {
    if ((UnityEngine.Object) this.m_mesh != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.m_mesh);
    if ((UnityEngine.Object) this.m_MaskMaterial != (UnityEngine.Object) null)
      TMP_MaterialManager.ReleaseStencilMaterial(this.m_MaskMaterial);
    if ((UnityEngine.Object) this.m_fallbackMaterial != (UnityEngine.Object) null)
    {
      TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
      this.m_fallbackMaterial = (Material) null;
    }
    this.m_isRegisteredForEvents = false;
    this.RecalculateClipping();
  }

  protected override void OnTransformParentChanged()
  {
    if (!this.IsActive())
      return;
    this.m_ShouldRecalculateStencil = true;
    this.RecalculateClipping();
    this.RecalculateMasking();
  }

  public override Material GetModifiedMaterial(Material baseMaterial)
  {
    Material modifiedMaterial = baseMaterial;
    if (this.m_ShouldRecalculateStencil)
    {
      this.m_StencilValue = TMP_MaterialManager.GetStencilID(this.gameObject);
      this.m_ShouldRecalculateStencil = false;
    }
    if (this.m_StencilValue > 0)
    {
      modifiedMaterial = TMP_MaterialManager.GetStencilMaterial(baseMaterial, this.m_StencilValue);
      if ((UnityEngine.Object) this.m_MaskMaterial != (UnityEngine.Object) null)
        TMP_MaterialManager.ReleaseStencilMaterial(this.m_MaskMaterial);
      this.m_MaskMaterial = modifiedMaterial;
    }
    return modifiedMaterial;
  }

  public float GetPaddingForMaterial()
  {
    return ShaderUtilities.GetPadding(this.m_sharedMaterial, this.m_TextComponent.extraPadding, this.m_TextComponent.isUsingBold);
  }

  public float GetPaddingForMaterial(Material mat)
  {
    return ShaderUtilities.GetPadding(mat, this.m_TextComponent.extraPadding, this.m_TextComponent.isUsingBold);
  }

  public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold)
  {
    this.m_padding = ShaderUtilities.GetPadding(this.m_sharedMaterial, isExtraPadding, isUsingBold);
  }

  public override void SetAllDirty()
  {
  }

  public override void SetVerticesDirty()
  {
    if (!this.IsActive() || !((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null))
      return;
    this.m_TextComponent.havePropertiesChanged = true;
    this.m_TextComponent.SetVerticesDirty();
  }

  public override void SetLayoutDirty()
  {
  }

  public override void SetMaterialDirty()
  {
    this.m_materialDirty = true;
    this.UpdateMaterial();
  }

  public void SetPivotDirty()
  {
    if (!this.IsActive())
      return;
    this.rectTransform.pivot = this.m_TextComponent.rectTransform.pivot;
  }

  protected override void UpdateGeometry()
  {
  }

  public override void Rebuild(CanvasUpdate update)
  {
    if (update != CanvasUpdate.PreRender || !this.m_materialDirty)
      return;
    this.UpdateMaterial();
    this.m_materialDirty = false;
  }

  public void RefreshMaterial() => this.UpdateMaterial();

  protected override void UpdateMaterial()
  {
    if ((UnityEngine.Object) this.m_canvasRenderer == (UnityEngine.Object) null)
      this.m_canvasRenderer = this.canvasRenderer;
    this.m_canvasRenderer.materialCount = 1;
    this.m_canvasRenderer.SetMaterial(this.materialForRendering, 0);
    this.m_canvasRenderer.SetTexture(this.mainTexture);
  }

  public override void RecalculateClipping() => base.RecalculateClipping();

  public override void RecalculateMasking()
  {
    this.m_ShouldRecalculateStencil = true;
    this.SetMaterialDirty();
  }

  private Material GetMaterial() => this.m_sharedMaterial;

  private Material GetMaterial(Material mat)
  {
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
    if ((UnityEngine.Object) this.m_canvasRenderer == (UnityEngine.Object) null)
      this.m_canvasRenderer = this.GetComponent<CanvasRenderer>();
    return this.m_canvasRenderer.GetMaterial();
  }

  private void SetSharedMaterial(Material mat)
  {
    this.m_sharedMaterial = mat;
    this.m_Material = this.m_sharedMaterial;
    this.m_padding = this.GetPaddingForMaterial();
    this.SetMaterialDirty();
  }

  int ITextElement.GetInstanceID() => this.GetInstanceID();
}
