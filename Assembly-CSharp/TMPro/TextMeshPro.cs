// Decompiled with JetBrains decompiler
// Type: TMPro.TextMeshPro
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

#nullable disable
namespace TMPro;

[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof (TextContainer))]
[RequireComponent(typeof (MeshRenderer))]
[RequireComponent(typeof (MeshFilter))]
[AddComponentMenu("Mesh/TextMeshPro - Text")]
[SelectionBase]
public class TextMeshPro : TMP_Text, ILayoutElement
{
  [SerializeField]
  private Vector2 m_uvOffset = Vector2.zero;
  [SerializeField]
  private float m_uvLineOffset;
  [SerializeField]
  private bool m_hasFontAssetChanged;
  private float m_previousLossyScaleY = -1f;
  [SerializeField]
  private Renderer m_renderer;
  private MeshFilter m_meshFilter;
  private bool m_isFirstAllocation;
  private int m_max_characters = 8;
  private int m_max_numberOfLines = 4;
  private WordWrapState m_SavedWordWrapState;
  private WordWrapState m_SavedLineState;
  private Bounds m_default_bounds = new Bounds(Vector3.zero, new Vector3(1000f, 1000f, 0.0f));
  [SerializeField]
  protected TMP_SubMesh[] m_subTextObjects = new TMP_SubMesh[16 /*0x10*/];
  private bool m_isMaskingEnabled;
  private bool isMaskUpdateRequired;
  [SerializeField]
  private MaskingTypes m_maskType;
  private Matrix4x4 m_EnvMapMatrix;
  private TextContainer m_textContainer;
  [NonSerialized]
  private bool m_isRegisteredForEvents;
  private int m_recursiveCount;
  private int loopCountA;
  [SerializeField]
  private float m_lineLength;
  [SerializeField]
  private TMP_Compatibility.AnchorPositions m_anchor = TMP_Compatibility.AnchorPositions.None;
  private bool m_autoSizeTextContainer;
  private bool m_currentAutoSizeMode;

  protected override void Awake()
  {
    if (this.m_fontColor == Color.white && (Color) this.m_fontColor32 != Color.white)
    {
      Debug.LogWarning((object) "Converting Vertex Colors from Color32 to Color.", (UnityEngine.Object) this);
      this.m_fontColor = (Color) this.m_fontColor32;
    }
    this.m_textContainer = this.GetComponent<TextContainer>();
    if ((UnityEngine.Object) this.m_textContainer == (UnityEngine.Object) null)
      this.m_textContainer = this.gameObject.AddComponent<TextContainer>();
    this.m_renderer = this.GetComponent<Renderer>();
    if ((UnityEngine.Object) this.m_renderer == (UnityEngine.Object) null)
      this.m_renderer = this.gameObject.AddComponent<Renderer>();
    if ((UnityEngine.Object) this.canvasRenderer != (UnityEngine.Object) null)
      this.canvasRenderer.hideFlags = HideFlags.HideInInspector;
    else
      this.gameObject.AddComponent<CanvasRenderer>().hideFlags = HideFlags.HideInInspector;
    this.m_rectTransform = this.rectTransform;
    this.m_transform = this.transform;
    this.m_meshFilter = this.GetComponent<MeshFilter>();
    if ((UnityEngine.Object) this.m_meshFilter == (UnityEngine.Object) null)
      this.m_meshFilter = this.gameObject.AddComponent<MeshFilter>();
    if ((UnityEngine.Object) this.m_mesh == (UnityEngine.Object) null)
    {
      this.m_mesh = new Mesh();
      this.m_mesh.hideFlags = HideFlags.HideAndDontSave;
      this.m_meshFilter.mesh = this.m_mesh;
    }
    this.m_meshFilter.hideFlags = HideFlags.HideInInspector;
    if (this.m_text == null)
    {
      this.m_enableWordWrapping = TMP_Settings.enableWordWrapping;
      this.m_enableKerning = TMP_Settings.enableKerning;
      this.m_enableExtraPadding = TMP_Settings.enableExtraPadding;
      this.m_tintAllSprites = TMP_Settings.enableTintAllSprites;
      this.m_parseCtrlCharacters = TMP_Settings.enableParseEscapeCharacters;
      this.m_fontSize = this.m_fontSizeBase = TMP_Settings.defaultFontSize;
    }
    this.LoadFontAsset();
    TMP_StyleSheet.LoadDefaultStyleSheet();
    this.m_char_buffer = new int[this.m_max_characters];
    this.m_cached_TextElement = (TMP_TextElement) new TMP_Glyph();
    this.m_isFirstAllocation = true;
    if (this.m_textInfo == null)
      this.m_textInfo = new TMP_TextInfo((TMP_Text) this);
    if ((UnityEngine.Object) this.m_fontAsset == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) $"Please assign a Font Asset to this {this.transform.name} gameobject.", (UnityEngine.Object) this);
    }
    else
    {
      if ((double) this.m_fontSizeMin == 0.0)
        this.m_fontSizeMin = this.m_fontSize / 2f;
      if ((double) this.m_fontSizeMax == 0.0)
        this.m_fontSizeMax = this.m_fontSize * 2f;
      this.m_isInputParsingRequired = true;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.m_isAwake = true;
    }
  }

  protected override void OnEnable()
  {
    if (!this.m_isRegisteredForEvents)
      this.m_isRegisteredForEvents = true;
    this.meshFilter.sharedMesh = this.mesh;
    this.SetActiveSubMeshes(true);
    this.ComputeMarginSize();
    this.m_isInputParsingRequired = true;
    this.m_havePropertiesChanged = true;
    this.m_verticesAlreadyDirty = false;
    this.SetVerticesDirty();
  }

  protected override void OnDisable()
  {
    TMP_UpdateManager.UnRegisterTextElementForRebuild((TMP_Text) this);
    this.m_meshFilter.sharedMesh = (Mesh) null;
    this.SetActiveSubMeshes(false);
  }

  protected override void OnDestroy()
  {
    if ((UnityEngine.Object) this.m_mesh != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.m_mesh);
    this.m_isRegisteredForEvents = false;
    TMP_UpdateManager.UnRegisterTextElementForRebuild((TMP_Text) this);
  }

  protected override void LoadFontAsset()
  {
    ShaderUtilities.GetShaderPropertyIDs();
    if ((UnityEngine.Object) this.m_fontAsset == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) TMP_Settings.defaultFontAsset != (UnityEngine.Object) null)
        this.m_fontAsset = TMP_Settings.defaultFontAsset;
      else
        this.m_fontAsset = UnityEngine.Resources.Load("Fonts & Materials/ARIAL SDF", (System.Type) typeof (TMP_FontAsset)) as TMP_FontAsset;
      if ((UnityEngine.Object) this.m_fontAsset == (UnityEngine.Object) null)
      {
        Debug.LogWarning((object) $"The ARIAL SDF Font Asset was not found. There is no Font Asset assigned to {this.gameObject.name}.", (UnityEngine.Object) this);
        return;
      }
      if (this.m_fontAsset.characterDictionary == null)
        Debug.Log((object) "Dictionary is Null!");
      this.m_renderer.sharedMaterial = this.m_fontAsset.material;
      this.m_sharedMaterial = this.m_fontAsset.material;
      this.m_sharedMaterial.SetFloat("_CullMode", 0.0f);
      this.m_sharedMaterial.SetFloat(ShaderUtilities.ShaderTag_ZTestMode, 4f);
      this.m_renderer.receiveShadows = false;
      this.m_renderer.shadowCastingMode = ShadowCastingMode.Off;
    }
    else
    {
      if (this.m_fontAsset.characterDictionary == null)
        this.m_fontAsset.ReadFontDefinition();
      if ((UnityEngine.Object) this.m_renderer.sharedMaterial == (UnityEngine.Object) null || (UnityEngine.Object) this.m_renderer.sharedMaterial.mainTexture == (UnityEngine.Object) null || this.m_fontAsset.atlas.GetInstanceID() != this.m_renderer.sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
      {
        this.m_renderer.sharedMaterial = this.m_fontAsset.material;
        this.m_sharedMaterial = this.m_fontAsset.material;
      }
      else
        this.m_sharedMaterial = this.m_renderer.sharedMaterial;
      this.m_sharedMaterial.SetFloat(ShaderUtilities.ShaderTag_ZTestMode, 4f);
      if (this.m_sharedMaterial.passCount == 1)
      {
        this.m_renderer.receiveShadows = false;
        this.m_renderer.shadowCastingMode = ShadowCastingMode.Off;
      }
    }
    this.m_padding = this.GetPaddingForMaterial();
    this.m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(this.m_sharedMaterial);
    this.GetSpecialCharacters(this.m_fontAsset);
  }

  private void UpdateEnvMapMatrix()
  {
    if (!this.m_sharedMaterial.HasProperty(ShaderUtilities.ID_EnvMap) || (UnityEngine.Object) this.m_sharedMaterial.GetTexture(ShaderUtilities.ID_EnvMap) == (UnityEngine.Object) null)
      return;
    this.m_EnvMapMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler((Vector3) this.m_sharedMaterial.GetVector(ShaderUtilities.ID_EnvMatrixRotation)), Vector3.one);
    this.m_sharedMaterial.SetMatrix(ShaderUtilities.ID_EnvMatrix, this.m_EnvMapMatrix);
  }

  private void SetMask(MaskingTypes maskType)
  {
    switch (maskType)
    {
      case MaskingTypes.MaskOff:
        this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_SOFT);
        this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_HARD);
        this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_TEX);
        break;
      case MaskingTypes.MaskHard:
        this.m_sharedMaterial.EnableKeyword(ShaderUtilities.Keyword_MASK_HARD);
        this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_SOFT);
        this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_TEX);
        break;
      case MaskingTypes.MaskSoft:
        this.m_sharedMaterial.EnableKeyword(ShaderUtilities.Keyword_MASK_SOFT);
        this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_HARD);
        this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_TEX);
        break;
    }
  }

  private void SetMaskCoordinates(Vector4 coords)
  {
    this.m_sharedMaterial.SetVector(ShaderUtilities.ID_ClipRect, coords);
  }

  private void SetMaskCoordinates(Vector4 coords, float softX, float softY)
  {
    this.m_sharedMaterial.SetVector(ShaderUtilities.ID_ClipRect, coords);
    this.m_sharedMaterial.SetFloat(ShaderUtilities.ID_MaskSoftnessX, softX);
    this.m_sharedMaterial.SetFloat(ShaderUtilities.ID_MaskSoftnessY, softY);
  }

  private void EnableMasking()
  {
    if (!this.m_sharedMaterial.HasProperty(ShaderUtilities.ID_ClipRect))
      return;
    this.m_sharedMaterial.EnableKeyword(ShaderUtilities.Keyword_MASK_SOFT);
    this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_HARD);
    this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_TEX);
    this.m_isMaskingEnabled = true;
    this.UpdateMask();
  }

  private void DisableMasking()
  {
    if (!this.m_sharedMaterial.HasProperty(ShaderUtilities.ID_ClipRect))
      return;
    this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_SOFT);
    this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_HARD);
    this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_TEX);
    this.m_isMaskingEnabled = false;
    this.UpdateMask();
  }

  private void UpdateMask()
  {
    if (!this.m_isMaskingEnabled)
      return;
    if (this.m_isMaskingEnabled && (UnityEngine.Object) this.m_fontMaterial == (UnityEngine.Object) null)
      this.CreateMaterialInstance();
    float num1 = Mathf.Min(Mathf.Min(this.m_textContainer.margins.x, this.m_textContainer.margins.z), this.m_sharedMaterial.GetFloat(ShaderUtilities.ID_MaskSoftnessX));
    float num2 = Mathf.Min(Mathf.Min(this.m_textContainer.margins.y, this.m_textContainer.margins.w), this.m_sharedMaterial.GetFloat(ShaderUtilities.ID_MaskSoftnessY));
    float num3 = (double) num1 > 0.0 ? num1 : 0.0f;
    float num4 = (double) num2 > 0.0 ? num2 : 0.0f;
    float z = (float) (((double) this.m_textContainer.width - (double) Mathf.Max(this.m_textContainer.margins.x, 0.0f) - (double) Mathf.Max(this.m_textContainer.margins.z, 0.0f)) / 2.0) + num3;
    float w = (float) (((double) this.m_textContainer.height - (double) Mathf.Max(this.m_textContainer.margins.y, 0.0f) - (double) Mathf.Max(this.m_textContainer.margins.w, 0.0f)) / 2.0) + num4;
    Vector2 vector2 = new Vector2((float) ((0.5 - (double) this.m_textContainer.pivot.x) * (double) this.m_textContainer.width + ((double) Mathf.Max(this.m_textContainer.margins.x, 0.0f) - (double) Mathf.Max(this.m_textContainer.margins.z, 0.0f)) / 2.0), (float) ((0.5 - (double) this.m_textContainer.pivot.y) * (double) this.m_textContainer.height + (-(double) Mathf.Max(this.m_textContainer.margins.y, 0.0f) + (double) Mathf.Max(this.m_textContainer.margins.w, 0.0f)) / 2.0));
    Vector4 vector4 = new Vector4(vector2.x, vector2.y, z, w);
    this.m_fontMaterial.SetVector(ShaderUtilities.ID_ClipRect, vector4);
    this.m_fontMaterial.SetFloat(ShaderUtilities.ID_MaskSoftnessX, num3);
    this.m_fontMaterial.SetFloat(ShaderUtilities.ID_MaskSoftnessY, num4);
  }

  protected override Material GetMaterial(Material mat)
  {
    if ((UnityEngine.Object) this.m_fontMaterial == (UnityEngine.Object) null || this.m_fontMaterial.GetInstanceID() != mat.GetInstanceID())
      this.m_fontMaterial = this.CreateMaterialInstance(mat);
    this.m_sharedMaterial = this.m_fontMaterial;
    this.m_padding = this.GetPaddingForMaterial();
    this.SetVerticesDirty();
    this.SetMaterialDirty();
    return this.m_sharedMaterial;
  }

  protected override Material[] GetMaterials(Material[] mats)
  {
    int materialCount = this.m_textInfo.materialCount;
    if (this.m_fontMaterials == null)
      this.m_fontMaterials = new Material[materialCount];
    else if (this.m_fontMaterials.Length != materialCount)
      TMP_TextInfo.Resize<Material>(ref this.m_fontMaterials, materialCount, false);
    for (int index = 0; index < materialCount; ++index)
    {
      if (index == 0)
        this.m_fontMaterials[index] = this.fontMaterial;
      else
        this.m_fontMaterials[index] = this.m_subTextObjects[index].material;
    }
    this.m_fontSharedMaterials = this.m_fontMaterials;
    return this.m_fontMaterials;
  }

  protected override void SetSharedMaterial(Material mat)
  {
    this.m_sharedMaterial = mat;
    this.m_padding = this.GetPaddingForMaterial();
    this.SetMaterialDirty();
  }

  protected override Material[] GetSharedMaterials()
  {
    int materialCount = this.m_textInfo.materialCount;
    if (this.m_fontSharedMaterials == null)
      this.m_fontSharedMaterials = new Material[materialCount];
    else if (this.m_fontSharedMaterials.Length != materialCount)
      TMP_TextInfo.Resize<Material>(ref this.m_fontSharedMaterials, materialCount, false);
    for (int index = 0; index < materialCount; ++index)
    {
      if (index == 0)
        this.m_fontSharedMaterials[index] = this.m_sharedMaterial;
      else
        this.m_fontSharedMaterials[index] = this.m_subTextObjects[index].sharedMaterial;
    }
    return this.m_fontSharedMaterials;
  }

  protected override void SetSharedMaterials(Material[] materials)
  {
    int materialCount = this.m_textInfo.materialCount;
    if (this.m_fontSharedMaterials == null)
      this.m_fontSharedMaterials = new Material[materialCount];
    else if (this.m_fontSharedMaterials.Length != materialCount)
      TMP_TextInfo.Resize<Material>(ref this.m_fontSharedMaterials, materialCount, false);
    for (int index = 0; index < materialCount; ++index)
    {
      if (index == 0)
      {
        if (!((UnityEngine.Object) materials[index].mainTexture == (UnityEngine.Object) null) && materials[index].mainTexture.GetInstanceID() == this.m_sharedMaterial.mainTexture.GetInstanceID())
        {
          this.m_sharedMaterial = this.m_fontSharedMaterials[index] = materials[index];
          this.m_padding = this.GetPaddingForMaterial(this.m_sharedMaterial);
        }
      }
      else if (!((UnityEngine.Object) materials[index].mainTexture == (UnityEngine.Object) null) && materials[index].mainTexture.GetInstanceID() == this.m_subTextObjects[index].sharedMaterial.mainTexture.GetInstanceID() && this.m_subTextObjects[index].isDefaultMaterial)
        this.m_subTextObjects[index].sharedMaterial = this.m_fontSharedMaterials[index] = materials[index];
    }
  }

  protected override void SetOutlineThickness(float thickness)
  {
    thickness = Mathf.Clamp01(thickness);
    this.m_renderer.material.SetFloat(ShaderUtilities.ID_OutlineWidth, thickness);
    if ((UnityEngine.Object) this.m_fontMaterial == (UnityEngine.Object) null)
      this.m_fontMaterial = this.m_renderer.material;
    this.m_fontMaterial = this.m_renderer.material;
    this.m_sharedMaterial = this.m_fontMaterial;
    this.m_padding = this.GetPaddingForMaterial();
  }

  protected override void SetFaceColor(Color32 color)
  {
    this.m_renderer.material.SetColor(ShaderUtilities.ID_FaceColor, (Color) color);
    if ((UnityEngine.Object) this.m_fontMaterial == (UnityEngine.Object) null)
      this.m_fontMaterial = this.m_renderer.material;
    this.m_sharedMaterial = this.m_fontMaterial;
  }

  protected override void SetOutlineColor(Color32 color)
  {
    this.m_renderer.material.SetColor(ShaderUtilities.ID_OutlineColor, (Color) color);
    if ((UnityEngine.Object) this.m_fontMaterial == (UnityEngine.Object) null)
      this.m_fontMaterial = this.m_renderer.material;
    this.m_sharedMaterial = this.m_fontMaterial;
  }

  private void CreateMaterialInstance()
  {
    Material material = new Material(this.m_sharedMaterial);
    material.shaderKeywords = this.m_sharedMaterial.shaderKeywords;
    material.name += " Instance";
    this.m_fontMaterial = material;
  }

  protected override void SetShaderDepth()
  {
    if (this.m_isOverlay)
    {
      this.m_sharedMaterial.SetFloat(ShaderUtilities.ShaderTag_ZTestMode, 0.0f);
      this.m_renderer.material.renderQueue = 4000;
      this.m_sharedMaterial = this.m_renderer.material;
    }
    else
    {
      this.m_sharedMaterial.SetFloat(ShaderUtilities.ShaderTag_ZTestMode, 4f);
      this.m_renderer.material.renderQueue = -1;
      this.m_sharedMaterial = this.m_renderer.material;
    }
  }

  protected override void SetCulling()
  {
    if (this.m_isCullingEnabled)
      this.m_renderer.material.SetFloat("_CullMode", 2f);
    else
      this.m_renderer.material.SetFloat("_CullMode", 0.0f);
  }

  private void SetPerspectiveCorrection()
  {
    if (this.m_isOrthographic)
      this.m_sharedMaterial.SetFloat(ShaderUtilities.ID_PerspectiveFilter, 0.0f);
    else
      this.m_sharedMaterial.SetFloat(ShaderUtilities.ID_PerspectiveFilter, 0.875f);
  }

  protected override float GetPaddingForMaterial(Material mat)
  {
    this.m_padding = ShaderUtilities.GetPadding(mat, this.m_enableExtraPadding, this.m_isUsingBold);
    this.m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(this.m_sharedMaterial);
    this.m_isSDFShader = mat.HasProperty(ShaderUtilities.ID_WeightNormal);
    return this.m_padding;
  }

  protected override float GetPaddingForMaterial()
  {
    ShaderUtilities.GetShaderPropertyIDs();
    if ((UnityEngine.Object) this.m_sharedMaterial == (UnityEngine.Object) null)
      return 0.0f;
    this.m_padding = ShaderUtilities.GetPadding(this.m_sharedMaterial, this.m_enableExtraPadding, this.m_isUsingBold);
    this.m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(this.m_sharedMaterial);
    this.m_isSDFShader = this.m_sharedMaterial.HasProperty(ShaderUtilities.ID_WeightNormal);
    return this.m_padding;
  }

  protected override int SetArraySizes(int[] chars)
  {
    int endIndex = 0;
    int num1 = 0;
    this.m_totalCharacterCount = 0;
    this.m_isUsingBold = false;
    this.m_isParsingText = false;
    this.tag_NoParsing = false;
    this.m_style = this.m_fontStyle;
    this.m_fontWeightInternal = (this.m_style & FontStyles.Bold) == FontStyles.Bold ? 700 : this.m_fontWeight;
    this.m_fontWeightStack.SetDefault(this.m_fontWeightInternal);
    this.m_currentFontAsset = this.m_fontAsset;
    this.m_currentMaterial = this.m_sharedMaterial;
    this.m_currentMaterialIndex = 0;
    this.m_materialReferenceStack.SetDefault(new MaterialReference(0, this.m_currentFontAsset, (TMP_SpriteAsset) null, this.m_currentMaterial, this.m_padding));
    this.m_materialReferenceIndexLookup.Clear();
    MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
    if (this.m_textInfo == null)
      this.m_textInfo = new TMP_TextInfo();
    this.m_textElementType = TMP_TextElementType.Character;
    for (int index1 = 0; chars[index1] != 0; ++index1)
    {
      if (this.m_textInfo.characterInfo == null || this.m_totalCharacterCount >= this.m_textInfo.characterInfo.Length)
        TMP_TextInfo.Resize<TMP_CharacterInfo>(ref this.m_textInfo.characterInfo, this.m_totalCharacterCount + 1, true);
      int num2 = chars[index1];
      if (this.m_isRichText && num2 == 60)
      {
        int currentMaterialIndex = this.m_currentMaterialIndex;
        if (this.ValidateHtmlTag(chars, index1 + 1, out endIndex))
        {
          index1 = endIndex;
          if ((this.m_style & FontStyles.Bold) == FontStyles.Bold)
            this.m_isUsingBold = true;
          if (this.m_textElementType == TMP_TextElementType.Sprite)
          {
            ++this.m_materialReferences[this.m_currentMaterialIndex].referenceCount;
            this.m_textInfo.characterInfo[this.m_totalCharacterCount].character = (char) (57344 /*0xE000*/ + this.m_spriteIndex);
            this.m_textInfo.characterInfo[this.m_totalCharacterCount].fontAsset = this.m_currentFontAsset;
            this.m_textInfo.characterInfo[this.m_totalCharacterCount].materialReferenceIndex = this.m_currentMaterialIndex;
            this.m_textElementType = TMP_TextElementType.Character;
            this.m_currentMaterialIndex = currentMaterialIndex;
            ++num1;
            ++this.m_totalCharacterCount;
            continue;
          }
          continue;
        }
      }
      bool flag1 = false;
      bool flag2 = false;
      TMP_FontAsset currentFontAsset = this.m_currentFontAsset;
      Material currentMaterial = this.m_currentMaterial;
      int currentMaterialIndex1 = this.m_currentMaterialIndex;
      if (this.m_textElementType == TMP_TextElementType.Character)
      {
        if ((this.m_style & FontStyles.UpperCase) == FontStyles.UpperCase)
        {
          if (char.IsLower((char) num2))
            num2 = (int) char.ToUpper((char) num2);
        }
        else if ((this.m_style & FontStyles.LowerCase) == FontStyles.LowerCase)
        {
          if (char.IsUpper((char) num2))
            num2 = (int) char.ToLower((char) num2);
        }
        else if (((this.m_fontStyle & FontStyles.SmallCaps) == FontStyles.SmallCaps || (this.m_style & FontStyles.SmallCaps) == FontStyles.SmallCaps) && char.IsLower((char) num2))
          num2 = (int) char.ToUpper((char) num2);
      }
      TMP_FontAsset fontAssetForWeight = this.GetFontAssetForWeight(this.m_fontWeightInternal);
      if ((UnityEngine.Object) fontAssetForWeight != (UnityEngine.Object) null)
      {
        flag1 = true;
        flag2 = true;
        this.m_currentFontAsset = fontAssetForWeight;
      }
      TMP_Glyph tmpGlyph;
      if (!this.m_currentFontAsset.characterDictionary.TryGetValue(num2, out tmpGlyph))
      {
        if (this.m_currentFontAsset.fallbackFontAssets != null && this.m_currentFontAsset.fallbackFontAssets.Count > 0)
        {
          for (int index2 = 0; index2 < this.m_currentFontAsset.fallbackFontAssets.Count; ++index2)
          {
            TMP_FontAsset fallbackFontAsset = this.m_currentFontAsset.fallbackFontAssets[index2];
            if (!((UnityEngine.Object) fallbackFontAsset == (UnityEngine.Object) null) && fallbackFontAsset.characterDictionary.TryGetValue(num2, out tmpGlyph))
            {
              flag1 = true;
              this.m_currentFontAsset = fallbackFontAsset;
              break;
            }
          }
        }
        if (tmpGlyph == null && TMP_Settings.fallbackFontAssets != null && TMP_Settings.fallbackFontAssets.Count > 0)
        {
          for (int index3 = 0; index3 < TMP_Settings.fallbackFontAssets.Count; ++index3)
          {
            TMP_FontAsset fallbackFontAsset = TMP_Settings.fallbackFontAssets[index3];
            if (!((UnityEngine.Object) fallbackFontAsset == (UnityEngine.Object) null) && fallbackFontAsset.characterDictionary.TryGetValue(num2, out tmpGlyph))
            {
              flag1 = true;
              this.m_currentFontAsset = fallbackFontAsset;
              break;
            }
          }
        }
        if (tmpGlyph == null)
        {
          if (char.IsLower((char) num2))
          {
            if (this.m_currentFontAsset.characterDictionary.TryGetValue((int) char.ToUpper((char) num2), out tmpGlyph))
              num2 = chars[index1] = (int) char.ToUpper((char) num2);
          }
          else if (char.IsUpper((char) num2) && this.m_currentFontAsset.characterDictionary.TryGetValue((int) char.ToLower((char) num2), out tmpGlyph))
            num2 = chars[index1] = (int) char.ToLower((char) num2);
        }
        if (tmpGlyph == null)
        {
          int key = TMP_Settings.missingGlyphCharacter == 0 ? 9633 : TMP_Settings.missingGlyphCharacter;
          if (this.m_currentFontAsset.characterDictionary.TryGetValue(key, out tmpGlyph))
          {
            if (!TMP_Settings.warningsDisabled)
              Debug.LogWarning((object) $"Character with ASCII value of {num2.ToString()} was not found in the Font Asset Glyph Table.", (UnityEngine.Object) this);
            num2 = chars[index1] = key;
          }
          else
          {
            if (TMP_Settings.fallbackFontAssets != null && TMP_Settings.fallbackFontAssets.Count > 0)
            {
              for (int index4 = 0; index4 < TMP_Settings.fallbackFontAssets.Count; ++index4)
              {
                TMP_FontAsset fallbackFontAsset = TMP_Settings.fallbackFontAssets[index4];
                if (!((UnityEngine.Object) fallbackFontAsset == (UnityEngine.Object) null) && fallbackFontAsset.characterDictionary.TryGetValue(key, out tmpGlyph))
                {
                  if (!TMP_Settings.warningsDisabled)
                    Debug.LogWarning((object) $"Character with ASCII value of {num2.ToString()} was not found in the Font Asset Glyph Table.", (UnityEngine.Object) this);
                  num2 = chars[index1] = key;
                  flag1 = true;
                  this.m_currentFontAsset = fallbackFontAsset;
                  break;
                }
              }
            }
            if (tmpGlyph == null)
            {
              TMP_FontAsset fontAsset = TMP_Settings.GetFontAsset();
              if ((UnityEngine.Object) fontAsset != (UnityEngine.Object) null && fontAsset.characterDictionary.TryGetValue(key, out tmpGlyph))
              {
                if (!TMP_Settings.warningsDisabled)
                  Debug.LogWarning((object) $"Character with ASCII value of {num2.ToString()} was not found in the Font Asset Glyph Table.", (UnityEngine.Object) this);
                num2 = chars[index1] = key;
                flag1 = true;
                this.m_currentFontAsset = fontAsset;
              }
              else
              {
                TMP_FontAsset defaultFontAsset = TMP_FontAsset.defaultFontAsset;
                if ((UnityEngine.Object) defaultFontAsset != (UnityEngine.Object) null && defaultFontAsset.characterDictionary.TryGetValue(key, out tmpGlyph))
                {
                  if (!TMP_Settings.warningsDisabled)
                    Debug.LogWarning((object) $"Character with ASCII value of {num2.ToString()} was not found in the Font Asset Glyph Table.", (UnityEngine.Object) this);
                  num2 = chars[index1] = key;
                  flag1 = true;
                  this.m_currentFontAsset = defaultFontAsset;
                }
                else if (this.m_currentFontAsset.characterDictionary.TryGetValue(32 /*0x20*/, out tmpGlyph))
                {
                  if (!TMP_Settings.warningsDisabled)
                    Debug.LogWarning((object) $"Character with ASCII value of {num2.ToString()} was not found in the Font Asset Glyph Table. It was replaced by a space.", (UnityEngine.Object) this);
                  num2 = chars[index1] = 32 /*0x20*/;
                }
              }
            }
          }
        }
      }
      this.m_textInfo.characterInfo[this.m_totalCharacterCount].textElement = (TMP_TextElement) tmpGlyph;
      this.m_textInfo.characterInfo[this.m_totalCharacterCount].isUsingAlternateTypeface = flag2;
      this.m_textInfo.characterInfo[this.m_totalCharacterCount].character = (char) num2;
      this.m_textInfo.characterInfo[this.m_totalCharacterCount].fontAsset = this.m_currentFontAsset;
      if (flag1)
      {
        if (TMP_Settings.matchMaterialPreset)
          this.m_currentMaterial = TMP_MaterialManager.GetFallbackMaterial(this.m_currentMaterial, this.m_currentFontAsset.material);
        else
          this.m_currentMaterial = this.m_currentFontAsset.material;
        this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
      }
      if (!char.IsWhiteSpace((char) num2))
      {
        if (this.m_materialReferences[this.m_currentMaterialIndex].referenceCount < 16383 /*0x3FFF*/)
        {
          ++this.m_materialReferences[this.m_currentMaterialIndex].referenceCount;
        }
        else
        {
          this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(new Material(this.m_currentMaterial), this.m_currentFontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
          ++this.m_materialReferences[this.m_currentMaterialIndex].referenceCount;
        }
      }
      this.m_textInfo.characterInfo[this.m_totalCharacterCount].material = this.m_currentMaterial;
      this.m_textInfo.characterInfo[this.m_totalCharacterCount].materialReferenceIndex = this.m_currentMaterialIndex;
      this.m_materialReferences[this.m_currentMaterialIndex].isFallbackMaterial = flag1;
      if (flag1)
      {
        this.m_materialReferences[this.m_currentMaterialIndex].fallbackMaterial = currentMaterial;
        this.m_currentFontAsset = currentFontAsset;
        this.m_currentMaterial = currentMaterial;
        this.m_currentMaterialIndex = currentMaterialIndex1;
      }
      ++this.m_totalCharacterCount;
    }
    if (this.m_isCalculatingPreferredValues)
    {
      this.m_isCalculatingPreferredValues = false;
      this.m_isInputParsingRequired = true;
      return this.m_totalCharacterCount;
    }
    this.m_textInfo.spriteCount = num1;
    int size = this.m_textInfo.materialCount = this.m_materialReferenceIndexLookup.Count;
    if (size > this.m_textInfo.meshInfo.Length)
      TMP_TextInfo.Resize<TMP_MeshInfo>(ref this.m_textInfo.meshInfo, size, false);
    if (this.m_textInfo.characterInfo.Length - this.m_totalCharacterCount > 256 /*0x0100*/)
      TMP_TextInfo.Resize<TMP_CharacterInfo>(ref this.m_textInfo.characterInfo, Mathf.Max(this.m_totalCharacterCount + 1, 256 /*0x0100*/), true);
    for (int index = 0; index < size; ++index)
    {
      if (index > 0)
      {
        if ((UnityEngine.Object) this.m_subTextObjects[index] == (UnityEngine.Object) null)
        {
          this.m_subTextObjects[index] = TMP_SubMesh.AddSubTextObject(this, this.m_materialReferences[index]);
          this.m_textInfo.meshInfo[index].vertices = (Vector3[]) null;
        }
        if ((UnityEngine.Object) this.m_subTextObjects[index].sharedMaterial == (UnityEngine.Object) null || this.m_subTextObjects[index].sharedMaterial.GetInstanceID() != this.m_materialReferences[index].material.GetInstanceID())
        {
          bool isDefaultMaterial = this.m_materialReferences[index].isDefaultMaterial;
          this.m_subTextObjects[index].isDefaultMaterial = isDefaultMaterial;
          if (!isDefaultMaterial || (UnityEngine.Object) this.m_subTextObjects[index].sharedMaterial == (UnityEngine.Object) null || this.m_subTextObjects[index].sharedMaterial.mainTexture.GetInstanceID() != this.m_materialReferences[index].material.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
          {
            this.m_subTextObjects[index].sharedMaterial = this.m_materialReferences[index].material;
            this.m_subTextObjects[index].fontAsset = this.m_materialReferences[index].fontAsset;
            this.m_subTextObjects[index].spriteAsset = this.m_materialReferences[index].spriteAsset;
          }
        }
        if (this.m_materialReferences[index].isFallbackMaterial)
        {
          this.m_subTextObjects[index].fallbackMaterial = this.m_materialReferences[index].material;
          this.m_subTextObjects[index].fallbackSourceMaterial = this.m_materialReferences[index].fallbackMaterial;
        }
      }
      int referenceCount = this.m_materialReferences[index].referenceCount;
      if (this.m_textInfo.meshInfo[index].vertices == null || this.m_textInfo.meshInfo[index].vertices.Length < referenceCount * (!this.m_isVolumetricText ? 4 : 8))
      {
        if (this.m_textInfo.meshInfo[index].vertices == null)
        {
          if (index == 0)
            this.m_textInfo.meshInfo[index] = new TMP_MeshInfo(this.m_mesh, referenceCount + 1, this.m_isVolumetricText);
          else
            this.m_textInfo.meshInfo[index] = new TMP_MeshInfo(this.m_subTextObjects[index].mesh, referenceCount + 1, this.m_isVolumetricText);
        }
        else
          this.m_textInfo.meshInfo[index].ResizeMeshInfo(referenceCount > 1024 /*0x0400*/ ? referenceCount + 256 /*0x0100*/ : Mathf.NextPowerOfTwo(referenceCount), this.m_isVolumetricText);
      }
      else if (this.m_textInfo.meshInfo[index].vertices.Length - referenceCount * (!this.m_isVolumetricText ? 4 : 8) > 1024 /*0x0400*/)
        this.m_textInfo.meshInfo[index].ResizeMeshInfo(referenceCount > 1024 /*0x0400*/ ? referenceCount + 256 /*0x0100*/ : Mathf.Max(Mathf.NextPowerOfTwo(referenceCount), 256 /*0x0100*/), this.m_isVolumetricText);
    }
    for (int index = size; index < this.m_subTextObjects.Length && (UnityEngine.Object) this.m_subTextObjects[index] != (UnityEngine.Object) null; ++index)
    {
      if (index < this.m_textInfo.meshInfo.Length)
        this.m_textInfo.meshInfo[index].ClearUnusedVertices(0, true);
    }
    return this.m_totalCharacterCount;
  }

  protected override void ComputeMarginSize()
  {
    if (!((UnityEngine.Object) this.m_textContainer != (UnityEngine.Object) null))
      return;
    Vector4 margins = this.m_textContainer.margins;
    Rect rect = this.m_textContainer.rect;
    this.m_marginWidth = rect.width - margins.z - margins.x;
    rect = this.m_textContainer.rect;
    this.m_marginHeight = rect.height - margins.y - margins.w;
  }

  protected override void OnDidApplyAnimationProperties()
  {
    this.m_havePropertiesChanged = true;
    this.isMaskUpdateRequired = true;
    this.SetVerticesDirty();
  }

  protected override void OnTransformParentChanged()
  {
    this.SetVerticesDirty();
    this.SetLayoutDirty();
  }

  protected override void OnRectTransformDimensionsChange()
  {
    this.ComputeMarginSize();
    this.SetVerticesDirty();
    this.SetLayoutDirty();
  }

  private void LateUpdate()
  {
    if (this.m_rectTransform.hasChanged)
    {
      float y = this.m_rectTransform.lossyScale.y;
      if (!this.m_havePropertiesChanged && (double) y != (double) this.m_previousLossyScaleY && this.m_text != string.Empty && this.m_text != null)
      {
        this.UpdateSDFScale(y);
        this.m_previousLossyScaleY = y;
      }
    }
    if (!this.m_isUsingLegacyAnimationComponent)
      return;
    this.m_havePropertiesChanged = true;
    this.OnPreRenderObject();
  }

  private void OnPreRenderObject()
  {
    if (!this.m_isAwake || !this.m_ignoreActiveState && !this.IsActive())
      return;
    this.loopCountA = 0;
    if (this.m_transform.hasChanged)
    {
      this.m_transform.hasChanged = false;
      if ((UnityEngine.Object) this.m_textContainer != (UnityEngine.Object) null && this.m_textContainer.hasChanged)
      {
        this.ComputeMarginSize();
        this.isMaskUpdateRequired = true;
        this.m_textContainer.hasChanged = false;
        this.m_havePropertiesChanged = true;
      }
    }
    if (!this.m_havePropertiesChanged && !this.m_isLayoutDirty)
      return;
    if (this.isMaskUpdateRequired)
    {
      this.UpdateMask();
      this.isMaskUpdateRequired = false;
    }
    if (this.checkPaddingRequired)
      this.UpdateMeshPadding();
    if (this.m_isInputParsingRequired || this.m_isTextTruncated)
      this.ParseInputText();
    if (this.m_enableAutoSizing)
      this.m_fontSize = Mathf.Clamp(this.m_fontSize, this.m_fontSizeMin, this.m_fontSizeMax);
    this.m_maxFontSize = this.m_fontSizeMax;
    this.m_minFontSize = this.m_fontSizeMin;
    this.m_lineSpacingDelta = 0.0f;
    this.m_charWidthAdjDelta = 0.0f;
    this.m_recursiveCount = 0;
    this.m_isCharacterWrappingEnabled = false;
    this.m_isTextTruncated = false;
    this.m_havePropertiesChanged = false;
    this.m_isLayoutDirty = false;
    this.m_ignoreActiveState = false;
    this.GenerateTextMesh();
  }

  protected override void GenerateTextMesh()
  {
    if ((UnityEngine.Object) this.m_fontAsset == (UnityEngine.Object) null || this.m_fontAsset.characterDictionary == null)
    {
      Debug.LogWarning((object) ("Can't Generate Mesh! No Font Asset has been assigned to Object ID: " + this.GetInstanceID().ToString()));
    }
    else
    {
      if (this.m_textInfo != null)
        this.m_textInfo.Clear();
      if (this.m_char_buffer == null || this.m_char_buffer.Length == 0 || this.m_char_buffer[0] == 0)
      {
        this.ClearMesh(true);
        this.m_preferredWidth = 0.0f;
        this.m_preferredHeight = 0.0f;
        TMPro_EventManager.ON_TEXT_CHANGED((UnityEngine.Object) this);
      }
      else
      {
        this.m_currentFontAsset = this.m_fontAsset;
        this.m_currentMaterial = this.m_sharedMaterial;
        this.m_currentMaterialIndex = 0;
        this.m_materialReferenceStack.SetDefault(new MaterialReference(0, this.m_currentFontAsset, (TMP_SpriteAsset) null, this.m_currentMaterial, this.m_padding));
        this.m_currentSpriteAsset = this.m_spriteAsset;
        int totalCharacterCount = this.m_totalCharacterCount;
        this.m_fontScale = (float) ((double) this.m_fontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
        float num1 = (float) ((double) this.m_fontSize / (double) this.m_fontAsset.fontInfo.PointSize * (double) this.m_fontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
        float num2 = this.m_fontScale;
        this.m_fontScaleMultiplier = 1f;
        this.m_currentFontSize = this.m_fontSize;
        this.m_sizeStack.SetDefault(this.m_currentFontSize);
        this.m_style = this.m_fontStyle;
        this.m_fontWeightInternal = (this.m_style & FontStyles.Bold) == FontStyles.Bold ? 700 : this.m_fontWeight;
        this.m_fontWeightStack.SetDefault(this.m_fontWeightInternal);
        this.m_lineJustification = this.m_textAlignment;
        float padding = 0.0f;
        float num3 = 1f;
        this.m_baselineOffset = 0.0f;
        bool flag1 = false;
        Vector3 start1 = Vector3.zero;
        Vector3 end1 = Vector3.zero;
        bool flag2 = false;
        Vector3 start2 = Vector3.zero;
        Vector3 end2 = Vector3.zero;
        this.m_fontColor32 = (Color32) this.m_fontColor;
        this.m_htmlColor = this.m_fontColor32;
        this.m_colorStack.SetDefault(this.m_htmlColor);
        this.m_styleStack.Clear();
        this.m_actionStack.Clear();
        this.m_lineOffset = 0.0f;
        this.m_lineHeight = 0.0f;
        float num4 = this.m_currentFontAsset.fontInfo.LineHeight - (this.m_currentFontAsset.fontInfo.Ascender - this.m_currentFontAsset.fontInfo.Descender);
        this.m_cSpacing = 0.0f;
        this.m_monoSpacing = 0.0f;
        this.m_xAdvance = 0.0f;
        this.tag_LineIndent = 0.0f;
        this.tag_Indent = 0.0f;
        this.m_indentStack.SetDefault(0.0f);
        this.tag_NoParsing = false;
        this.m_characterCount = 0;
        this.m_firstCharacterOfLine = 0;
        this.m_lastCharacterOfLine = 0;
        this.m_firstVisibleCharacterOfLine = 0;
        this.m_lastVisibleCharacterOfLine = 0;
        this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
        this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
        this.m_lineNumber = 0;
        this.m_lineVisibleCharacterCount = 0;
        bool flag3 = true;
        this.m_pageNumber = 0;
        int index1 = Mathf.Clamp(this.m_pageToDisplay - 1, 0, this.m_textInfo.pageInfo.Length - 1);
        int index2 = 0;
        Vector4 margin = this.m_margin;
        float marginWidth = this.m_marginWidth;
        float marginHeight = this.m_marginHeight;
        this.m_marginLeft = 0.0f;
        this.m_marginRight = 0.0f;
        this.m_width = -1f;
        float num5 = marginWidth + 0.0001f - this.m_marginLeft - this.m_marginRight;
        this.m_meshExtents.min = TMP_Text.k_LargePositiveVector2;
        this.m_meshExtents.max = TMP_Text.k_LargeNegativeVector2;
        this.m_textInfo.ClearLineInfo();
        this.m_maxCapHeight = 0.0f;
        this.m_maxAscender = 0.0f;
        this.m_maxDescender = 0.0f;
        float num6 = 0.0f;
        float num7 = 0.0f;
        bool flag4 = false;
        this.m_isNewPage = false;
        bool flag5 = true;
        bool flag6 = false;
        int num8 = 0;
        ++this.loopCountA;
        int endIndex = 0;
        for (int index3 = 0; this.m_char_buffer[index3] != 0; ++index3)
        {
          int num9 = this.m_char_buffer[index3];
          this.m_textElementType = TMP_TextElementType.Character;
          this.m_currentMaterialIndex = this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex;
          this.m_currentFontAsset = this.m_materialReferences[this.m_currentMaterialIndex].fontAsset;
          int currentMaterialIndex = this.m_currentMaterialIndex;
          if (this.m_isRichText && num9 == 60)
          {
            this.m_isParsingText = true;
            if (this.ValidateHtmlTag(this.m_char_buffer, index3 + 1, out endIndex))
            {
              index3 = endIndex;
              if (this.m_textElementType == TMP_TextElementType.Character)
                continue;
            }
          }
          this.m_isParsingText = false;
          bool alternateTypeface = this.m_textInfo.characterInfo[this.m_characterCount].isUsingAlternateTypeface;
          float num10 = 1f;
          if (this.m_textElementType == TMP_TextElementType.Character)
          {
            if ((this.m_style & FontStyles.UpperCase) == FontStyles.UpperCase)
            {
              if (char.IsLower((char) num9))
                num9 = (int) char.ToUpper((char) num9);
            }
            else if ((this.m_style & FontStyles.LowerCase) == FontStyles.LowerCase)
            {
              if (char.IsUpper((char) num9))
                num9 = (int) char.ToLower((char) num9);
            }
            else if (((this.m_fontStyle & FontStyles.SmallCaps) == FontStyles.SmallCaps || (this.m_style & FontStyles.SmallCaps) == FontStyles.SmallCaps) && char.IsLower((char) num9))
            {
              num10 = 0.8f;
              num9 = (int) char.ToUpper((char) num9);
            }
          }
          if (this.m_textElementType == TMP_TextElementType.Sprite)
          {
            TMP_Sprite spriteInfo = this.m_currentSpriteAsset.spriteInfoList[this.m_spriteIndex];
            if (spriteInfo != null)
            {
              num9 = 57344 /*0xE000*/ + this.m_spriteIndex;
              this.m_currentFontAsset = this.m_fontAsset;
              float num11 = (float) ((double) this.m_currentFontSize / (double) this.m_fontAsset.fontInfo.PointSize * (double) this.m_fontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
              num2 = this.m_fontAsset.fontInfo.Ascender / spriteInfo.height * spriteInfo.scale * num11;
              this.m_cached_TextElement = (TMP_TextElement) spriteInfo;
              this.m_textInfo.characterInfo[this.m_characterCount].elementType = TMP_TextElementType.Sprite;
              this.m_textInfo.characterInfo[this.m_characterCount].scale = num11;
              this.m_textInfo.characterInfo[this.m_characterCount].spriteAsset = this.m_currentSpriteAsset;
              this.m_textInfo.characterInfo[this.m_characterCount].fontAsset = this.m_currentFontAsset;
              this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex = this.m_currentMaterialIndex;
              this.m_currentMaterialIndex = currentMaterialIndex;
              padding = 0.0f;
            }
            else
              continue;
          }
          else if (this.m_textElementType == TMP_TextElementType.Character)
          {
            this.m_cached_TextElement = this.m_textInfo.characterInfo[this.m_characterCount].textElement;
            if (this.m_cached_TextElement != null)
            {
              this.m_currentFontAsset = this.m_textInfo.characterInfo[this.m_characterCount].fontAsset;
              this.m_currentMaterial = this.m_textInfo.characterInfo[this.m_characterCount].material;
              this.m_currentMaterialIndex = this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex;
              this.m_fontScale = (float) ((double) this.m_currentFontSize * (double) num10 / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
              num2 = this.m_fontScale * this.m_fontScaleMultiplier * this.m_cached_TextElement.scale;
              this.m_textInfo.characterInfo[this.m_characterCount].elementType = TMP_TextElementType.Character;
              this.m_textInfo.characterInfo[this.m_characterCount].scale = num2;
              padding = this.m_currentMaterialIndex == 0 ? this.m_padding : this.m_subTextObjects[this.m_currentMaterialIndex].padding;
            }
            else
              continue;
          }
          float num12 = num2;
          if (num9 == 173)
            num2 = 0.0f;
          if (this.m_isRightToLeft)
            this.m_xAdvance -= (float) ((((double) this.m_cached_TextElement.xAdvance * (double) num3 + (double) this.m_characterSpacing + (double) this.m_currentFontAsset.normalSpacingOffset) * (double) num2 + (double) this.m_cSpacing) * (1.0 - (double) this.m_charWidthAdjDelta));
          this.m_textInfo.characterInfo[this.m_characterCount].character = (char) num9;
          this.m_textInfo.characterInfo[this.m_characterCount].pointSize = this.m_currentFontSize;
          this.m_textInfo.characterInfo[this.m_characterCount].color = this.m_htmlColor;
          this.m_textInfo.characterInfo[this.m_characterCount].style = this.m_style;
          this.m_textInfo.characterInfo[this.m_characterCount].index = (short) index3;
          if (this.m_enableKerning && this.m_characterCount >= 1)
          {
            KerningPair kerningPair;
            this.m_currentFontAsset.kerningDictionary.TryGetValue(new KerningPairKey((int) this.m_textInfo.characterInfo[this.m_characterCount - 1].character, num9).key, out kerningPair);
            if (kerningPair != null)
              this.m_xAdvance += kerningPair.XadvanceOffset * num2;
          }
          float num13 = 0.0f;
          if ((double) this.m_monoSpacing != 0.0)
          {
            num13 = (float) (((double) this.m_monoSpacing / 2.0 - ((double) this.m_cached_TextElement.width / 2.0 + (double) this.m_cached_TextElement.xOffset) * (double) num2) * (1.0 - (double) this.m_charWidthAdjDelta));
            this.m_xAdvance += num13;
          }
          float style_padding;
          if (this.m_textElementType == TMP_TextElementType.Character && !alternateTypeface && ((this.m_style & FontStyles.Bold) == FontStyles.Bold || (this.m_fontStyle & FontStyles.Bold) == FontStyles.Bold))
          {
            style_padding = this.m_currentFontAsset.boldStyle * 2f;
            num3 = (float) (1.0 + (double) this.m_currentFontAsset.boldSpacing * 0.0099999997764825821);
          }
          else
          {
            style_padding = this.m_currentFontAsset.normalStyle * 2f;
            num3 = 1f;
          }
          float baseline = this.m_currentFontAsset.fontInfo.Baseline;
          Vector3 vector3_1 = new Vector3((float) (0.0 + (double) this.m_xAdvance + ((double) this.m_cached_TextElement.xOffset - (double) padding - (double) style_padding) * (double) num2 * (1.0 - (double) this.m_charWidthAdjDelta)), (baseline + this.m_cached_TextElement.yOffset + padding) * num2 - this.m_lineOffset + this.m_baselineOffset, 0.0f);
          Vector3 vector3_2 = new Vector3(vector3_1.x, vector3_1.y - (this.m_cached_TextElement.height + padding * 2f) * num2, 0.0f);
          Vector3 vector3_3 = new Vector3(vector3_2.x + (float) (((double) this.m_cached_TextElement.width + (double) padding * 2.0 + (double) style_padding * 2.0) * (double) num2 * (1.0 - (double) this.m_charWidthAdjDelta)), vector3_1.y, 0.0f);
          Vector3 vector3_4 = new Vector3(vector3_3.x, vector3_2.y, 0.0f);
          if (this.m_textElementType == TMP_TextElementType.Character && !alternateTypeface && ((this.m_style & FontStyles.Italic) == FontStyles.Italic || (this.m_fontStyle & FontStyles.Italic) == FontStyles.Italic))
          {
            float num14 = (float) this.m_currentFontAsset.italicStyle * 0.01f;
            Vector3 vector3_5 = new Vector3(num14 * ((this.m_cached_TextElement.yOffset + padding + style_padding) * num2), 0.0f, 0.0f);
            Vector3 vector3_6 = new Vector3(num14 * ((this.m_cached_TextElement.yOffset - this.m_cached_TextElement.height - padding - style_padding) * num2), 0.0f, 0.0f);
            vector3_1 += vector3_5;
            vector3_2 += vector3_6;
            vector3_3 += vector3_5;
            vector3_4 += vector3_6;
          }
          this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft = vector3_2;
          this.m_textInfo.characterInfo[this.m_characterCount].topLeft = vector3_1;
          this.m_textInfo.characterInfo[this.m_characterCount].topRight = vector3_3;
          this.m_textInfo.characterInfo[this.m_characterCount].bottomRight = vector3_4;
          this.m_textInfo.characterInfo[this.m_characterCount].origin = this.m_xAdvance;
          this.m_textInfo.characterInfo[this.m_characterCount].baseLine = 0.0f - this.m_lineOffset + this.m_baselineOffset;
          this.m_textInfo.characterInfo[this.m_characterCount].aspectRatio = (float) (((double) vector3_3.x - (double) vector3_2.x) / ((double) vector3_1.y - (double) vector3_2.y));
          float num15 = this.m_currentFontAsset.fontInfo.Ascender * (this.m_textElementType == TMP_TextElementType.Character ? num2 : this.m_textInfo.characterInfo[this.m_characterCount].scale) + this.m_baselineOffset;
          this.m_textInfo.characterInfo[this.m_characterCount].ascender = num15 - this.m_lineOffset;
          this.m_maxLineAscender = (double) num15 > (double) this.m_maxLineAscender ? num15 : this.m_maxLineAscender;
          float num16 = this.m_currentFontAsset.fontInfo.Descender * (this.m_textElementType == TMP_TextElementType.Character ? num2 : this.m_textInfo.characterInfo[this.m_characterCount].scale) + this.m_baselineOffset;
          float num17 = this.m_textInfo.characterInfo[this.m_characterCount].descender = num16 - this.m_lineOffset;
          this.m_maxLineDescender = (double) num16 < (double) this.m_maxLineDescender ? num16 : this.m_maxLineDescender;
          if ((this.m_style & FontStyles.Subscript) == FontStyles.Subscript || (this.m_style & FontStyles.Superscript) == FontStyles.Superscript)
          {
            float num18 = (num15 - this.m_baselineOffset) / this.m_currentFontAsset.fontInfo.SubSize;
            num15 = this.m_maxLineAscender;
            this.m_maxLineAscender = (double) num18 > (double) this.m_maxLineAscender ? num18 : this.m_maxLineAscender;
            float num19 = (num16 - this.m_baselineOffset) / this.m_currentFontAsset.fontInfo.SubSize;
            num16 = this.m_maxLineDescender;
            this.m_maxLineDescender = (double) num19 < (double) this.m_maxLineDescender ? num19 : this.m_maxLineDescender;
          }
          if (this.m_lineNumber == 0)
          {
            this.m_maxAscender = (double) this.m_maxAscender > (double) num15 ? this.m_maxAscender : num15;
            this.m_maxCapHeight = Mathf.Max(this.m_maxCapHeight, this.m_currentFontAsset.fontInfo.CapHeight * num2);
          }
          if ((double) this.m_lineOffset == 0.0)
            num6 = (double) num6 > (double) num15 ? num6 : num15;
          this.m_textInfo.characterInfo[this.m_characterCount].isVisible = false;
          if (num9 == 9 || !char.IsWhiteSpace((char) num9) || this.m_textElementType == TMP_TextElementType.Sprite)
          {
            this.m_textInfo.characterInfo[this.m_characterCount].isVisible = true;
            num5 = (double) this.m_width != -1.0 ? Mathf.Min(marginWidth + 0.0001f - this.m_marginLeft - this.m_marginRight, this.m_width) : marginWidth + 0.0001f - this.m_marginLeft - this.m_marginRight;
            this.m_textInfo.lineInfo[this.m_lineNumber].marginLeft = this.m_marginLeft;
            if ((double) Mathf.Abs(this.m_xAdvance) + (!this.m_isRightToLeft ? (double) this.m_cached_TextElement.xAdvance : 0.0) * (1.0 - (double) this.m_charWidthAdjDelta) * (num9 != 173 ? (double) num2 : (double) num12) > (double) num5)
            {
              index2 = this.m_characterCount - 1;
              if (this.enableWordWrapping && this.m_characterCount != this.m_firstCharacterOfLine)
              {
                if (num8 == this.m_SavedWordWrapState.previous_WordBreak | flag5)
                {
                  if (this.m_enableAutoSizing && (double) this.m_fontSize > (double) this.m_fontSizeMin)
                  {
                    if ((double) this.m_charWidthAdjDelta < (double) this.m_charWidthMaxAdj / 100.0)
                    {
                      this.loopCountA = 0;
                      this.m_charWidthAdjDelta += 0.01f;
                      this.GenerateTextMesh();
                      return;
                    }
                    this.m_maxFontSize = this.m_fontSize;
                    this.m_fontSize -= Mathf.Max((float) (((double) this.m_fontSize - (double) this.m_minFontSize) / 2.0), 0.05f);
                    this.m_fontSize = (float) (int) ((double) Mathf.Max(this.m_fontSize, this.m_fontSizeMin) * 20.0 + 0.5) / 20f;
                    if (this.loopCountA > 20)
                      return;
                    this.GenerateTextMesh();
                    return;
                  }
                  if (!this.m_isCharacterWrappingEnabled)
                    this.m_isCharacterWrappingEnabled = true;
                  else
                    flag6 = true;
                  ++this.m_recursiveCount;
                  if (this.m_recursiveCount > 20)
                    continue;
                }
                index3 = this.RestoreWordWrappingState(ref this.m_SavedWordWrapState);
                num8 = index3;
                if (this.m_char_buffer[index3] == 173)
                {
                  this.m_isTextTruncated = true;
                  this.m_char_buffer[index3] = 45;
                  this.GenerateTextMesh();
                  return;
                }
                if (this.m_lineNumber > 0 && !TMP_Math.Approximately(this.m_maxLineAscender, this.m_startOfLineAscender) && (double) this.m_lineHeight == 0.0 && !this.m_isNewPage)
                {
                  float offset = this.m_maxLineAscender - this.m_startOfLineAscender;
                  this.AdjustLineOffset(this.m_firstCharacterOfLine, this.m_characterCount, offset);
                  this.m_lineOffset += offset;
                  this.m_SavedWordWrapState.lineOffset = this.m_lineOffset;
                  this.m_SavedWordWrapState.previousLineAscender = this.m_maxLineAscender;
                }
                this.m_isNewPage = false;
                float y1 = this.m_maxLineAscender - this.m_lineOffset;
                float y2 = this.m_maxLineDescender - this.m_lineOffset;
                this.m_maxDescender = (double) this.m_maxDescender < (double) y2 ? this.m_maxDescender : y2;
                if (!flag4)
                  num7 = this.m_maxDescender;
                if (this.m_useMaxVisibleDescender && (this.m_characterCount >= this.m_maxVisibleCharacters || this.m_lineNumber >= this.m_maxVisibleLines))
                  flag4 = true;
                this.m_textInfo.lineInfo[this.m_lineNumber].firstCharacterIndex = this.m_firstCharacterOfLine;
                this.m_textInfo.lineInfo[this.m_lineNumber].firstVisibleCharacterIndex = this.m_firstVisibleCharacterOfLine = this.m_firstCharacterOfLine > this.m_firstVisibleCharacterOfLine ? this.m_firstCharacterOfLine : this.m_firstVisibleCharacterOfLine;
                this.m_textInfo.lineInfo[this.m_lineNumber].lastCharacterIndex = this.m_lastCharacterOfLine = this.m_characterCount - 1 > 0 ? this.m_characterCount - 1 : 0;
                this.m_textInfo.lineInfo[this.m_lineNumber].lastVisibleCharacterIndex = this.m_lastVisibleCharacterOfLine = this.m_lastVisibleCharacterOfLine < this.m_firstVisibleCharacterOfLine ? this.m_firstVisibleCharacterOfLine : this.m_lastVisibleCharacterOfLine;
                this.m_textInfo.lineInfo[this.m_lineNumber].characterCount = this.m_textInfo.lineInfo[this.m_lineNumber].lastCharacterIndex - this.m_textInfo.lineInfo[this.m_lineNumber].firstCharacterIndex + 1;
                this.m_textInfo.lineInfo[this.m_lineNumber].visibleCharacterCount = this.m_lineVisibleCharacterCount;
                this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.min = new Vector2(this.m_textInfo.characterInfo[this.m_firstVisibleCharacterOfLine].bottomLeft.x, y2);
                this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.max = new Vector2(this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].topRight.x, y1);
                this.m_textInfo.lineInfo[this.m_lineNumber].length = this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.max.x;
                this.m_textInfo.lineInfo[this.m_lineNumber].width = num5;
                this.m_textInfo.lineInfo[this.m_lineNumber].maxAdvance = this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].xAdvance - (this.m_characterSpacing + this.m_currentFontAsset.normalSpacingOffset) * num2 - this.m_cSpacing;
                this.m_textInfo.lineInfo[this.m_lineNumber].baseline = 0.0f - this.m_lineOffset;
                this.m_textInfo.lineInfo[this.m_lineNumber].ascender = y1;
                this.m_textInfo.lineInfo[this.m_lineNumber].descender = y2;
                this.m_textInfo.lineInfo[this.m_lineNumber].lineHeight = (float) ((double) y1 - (double) y2 + (double) num4 * (double) num1);
                this.m_firstCharacterOfLine = this.m_characterCount;
                this.m_lineVisibleCharacterCount = 0;
                this.SaveWordWrappingState(ref this.m_SavedLineState, index3, this.m_characterCount - 1);
                ++this.m_lineNumber;
                flag3 = true;
                if (this.m_lineNumber >= this.m_textInfo.lineInfo.Length)
                  this.ResizeLineExtents(this.m_lineNumber);
                if ((double) this.m_lineHeight == 0.0)
                {
                  float num20 = this.m_textInfo.characterInfo[this.m_characterCount].ascender - this.m_textInfo.characterInfo[this.m_characterCount].baseLine;
                  this.m_lineOffset += (float) (0.0 - (double) this.m_maxLineDescender + (double) num20 + ((double) num4 + (double) this.m_lineSpacing + (double) this.m_lineSpacingDelta) * (double) num1);
                  this.m_startOfLineAscender = num20;
                }
                else
                  this.m_lineOffset += this.m_lineHeight + this.m_lineSpacing * num1;
                this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
                this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
                this.m_xAdvance = 0.0f + this.tag_Indent;
                continue;
              }
              if (this.m_enableAutoSizing && (double) this.m_fontSize > (double) this.m_fontSizeMin)
              {
                if ((double) this.m_charWidthAdjDelta < (double) this.m_charWidthMaxAdj / 100.0)
                {
                  this.loopCountA = 0;
                  this.m_charWidthAdjDelta += 0.01f;
                  this.GenerateTextMesh();
                  return;
                }
                this.m_maxFontSize = this.m_fontSize;
                this.m_fontSize -= Mathf.Max((float) (((double) this.m_fontSize - (double) this.m_minFontSize) / 2.0), 0.05f);
                this.m_fontSize = (float) (int) ((double) Mathf.Max(this.m_fontSize, this.m_fontSizeMin) * 20.0 + 0.5) / 20f;
                this.m_recursiveCount = 0;
                if (this.loopCountA > 20)
                  return;
                this.GenerateTextMesh();
                return;
              }
              switch (this.m_overflowMode)
              {
                case TextOverflowModes.Overflow:
                  if (this.m_isMaskingEnabled)
                  {
                    this.DisableMasking();
                    break;
                  }
                  break;
                case TextOverflowModes.Ellipsis:
                  if (this.m_isMaskingEnabled)
                    this.DisableMasking();
                  this.m_isTextTruncated = true;
                  if (this.m_characterCount < 1)
                  {
                    this.m_textInfo.characterInfo[this.m_characterCount].isVisible = false;
                    break;
                  }
                  this.m_char_buffer[index3 - 1] = 8230;
                  this.m_char_buffer[index3] = 0;
                  if (this.m_cached_Ellipsis_GlyphInfo != null)
                  {
                    this.m_textInfo.characterInfo[index2].character = '…';
                    this.m_textInfo.characterInfo[index2].textElement = (TMP_TextElement) this.m_cached_Ellipsis_GlyphInfo;
                    this.m_textInfo.characterInfo[index2].fontAsset = this.m_materialReferences[0].fontAsset;
                    this.m_textInfo.characterInfo[index2].material = this.m_materialReferences[0].material;
                    this.m_textInfo.characterInfo[index2].materialReferenceIndex = 0;
                  }
                  else
                    Debug.LogWarning((object) $"Unable to use Ellipsis character since it wasn't found in the current Font Asset [{this.m_fontAsset.name}]. Consider regenerating this font asset to include the Ellipsis character (u+2026).\nNote: Warnings can be disabled in the TMP Settings file.", (UnityEngine.Object) this);
                  this.m_totalCharacterCount = index2 + 1;
                  this.GenerateTextMesh();
                  return;
                case TextOverflowModes.Masking:
                  if (!this.m_isMaskingEnabled)
                  {
                    this.EnableMasking();
                    break;
                  }
                  break;
                case TextOverflowModes.Truncate:
                  if (this.m_isMaskingEnabled)
                    this.DisableMasking();
                  this.m_textInfo.characterInfo[this.m_characterCount].isVisible = false;
                  break;
                case TextOverflowModes.ScrollRect:
                  if (!this.m_isMaskingEnabled)
                  {
                    this.EnableMasking();
                    break;
                  }
                  break;
              }
            }
            if (num9 != 9)
            {
              Color32 vertexColor = !this.m_overrideHtmlColors ? this.m_htmlColor : this.m_fontColor32;
              if (this.m_textElementType == TMP_TextElementType.Character)
                this.SaveGlyphVertexInfo(padding, style_padding, vertexColor);
              else if (this.m_textElementType == TMP_TextElementType.Sprite)
                this.SaveSpriteVertexInfo(vertexColor);
            }
            else
            {
              this.m_textInfo.characterInfo[this.m_characterCount].isVisible = false;
              this.m_lastVisibleCharacterOfLine = this.m_characterCount;
              ++this.m_textInfo.lineInfo[this.m_lineNumber].spaceCount;
              ++this.m_textInfo.spaceCount;
            }
            if (this.m_textInfo.characterInfo[this.m_characterCount].isVisible && num9 != 173)
            {
              if (flag3)
              {
                flag3 = false;
                this.m_firstVisibleCharacterOfLine = this.m_characterCount;
              }
              ++this.m_lineVisibleCharacterCount;
              this.m_lastVisibleCharacterOfLine = this.m_characterCount;
            }
          }
          else if ((num9 == 10 || char.IsSeparator((char) num9)) && num9 != 173 && num9 != 8203 && num9 != 8288)
          {
            ++this.m_textInfo.lineInfo[this.m_lineNumber].spaceCount;
            ++this.m_textInfo.spaceCount;
          }
          if (this.m_lineNumber > 0 && !TMP_Math.Approximately(this.m_maxLineAscender, this.m_startOfLineAscender) && (double) this.m_lineHeight == 0.0 && !this.m_isNewPage)
          {
            float offset = this.m_maxLineAscender - this.m_startOfLineAscender;
            this.AdjustLineOffset(this.m_firstCharacterOfLine, this.m_characterCount, offset);
            num17 -= offset;
            this.m_lineOffset += offset;
            this.m_startOfLineAscender += offset;
            this.m_SavedWordWrapState.lineOffset = this.m_lineOffset;
            this.m_SavedWordWrapState.previousLineAscender = this.m_startOfLineAscender;
          }
          this.m_textInfo.characterInfo[this.m_characterCount].lineNumber = (short) this.m_lineNumber;
          this.m_textInfo.characterInfo[this.m_characterCount].pageNumber = (short) this.m_pageNumber;
          if (num9 != 10 && num9 != 13 && num9 != 8230 || this.m_textInfo.lineInfo[this.m_lineNumber].characterCount == 1)
            this.m_textInfo.lineInfo[this.m_lineNumber].alignment = this.m_lineJustification;
          if ((double) this.m_maxAscender - (double) num17 > (double) marginHeight + 9.9999997473787516E-05)
          {
            if (this.m_enableAutoSizing && (double) this.m_lineSpacingDelta > (double) this.m_lineSpacingMax && this.m_lineNumber > 0)
            {
              this.loopCountA = 0;
              --this.m_lineSpacingDelta;
              this.GenerateTextMesh();
              return;
            }
            if (this.m_enableAutoSizing && (double) this.m_fontSize > (double) this.m_fontSizeMin)
            {
              this.m_maxFontSize = this.m_fontSize;
              this.m_fontSize -= Mathf.Max((float) (((double) this.m_fontSize - (double) this.m_minFontSize) / 2.0), 0.05f);
              this.m_fontSize = (float) (int) ((double) Mathf.Max(this.m_fontSize, this.m_fontSizeMin) * 20.0 + 0.5) / 20f;
              this.m_recursiveCount = 0;
              if (this.loopCountA > 20)
                return;
              this.GenerateTextMesh();
              return;
            }
            switch (this.m_overflowMode)
            {
              case TextOverflowModes.Overflow:
                if (this.m_isMaskingEnabled)
                {
                  this.DisableMasking();
                  break;
                }
                break;
              case TextOverflowModes.Ellipsis:
                if (this.m_isMaskingEnabled)
                  this.DisableMasking();
                if (this.m_lineNumber > 0)
                {
                  this.m_char_buffer[(int) this.m_textInfo.characterInfo[index2].index] = 8230;
                  this.m_char_buffer[(int) this.m_textInfo.characterInfo[index2].index + 1] = 0;
                  if (this.m_cached_Ellipsis_GlyphInfo != null)
                  {
                    this.m_textInfo.characterInfo[index2].character = '…';
                    this.m_textInfo.characterInfo[index2].textElement = (TMP_TextElement) this.m_cached_Ellipsis_GlyphInfo;
                    this.m_textInfo.characterInfo[index2].fontAsset = this.m_materialReferences[0].fontAsset;
                    this.m_textInfo.characterInfo[index2].material = this.m_materialReferences[0].material;
                    this.m_textInfo.characterInfo[index2].materialReferenceIndex = 0;
                  }
                  else
                    Debug.LogWarning((object) $"Unable to use Ellipsis character since it wasn't found in the current Font Asset [{this.m_fontAsset.name}]. Consider regenerating this font asset to include the Ellipsis character (u+2026).\nNote: Warnings can be disabled in the TMP Settings file.", (UnityEngine.Object) this);
                  this.m_totalCharacterCount = index2 + 1;
                  this.GenerateTextMesh();
                  this.m_isTextTruncated = true;
                  return;
                }
                this.ClearMesh(false);
                return;
              case TextOverflowModes.Masking:
                if (!this.m_isMaskingEnabled)
                {
                  this.EnableMasking();
                  break;
                }
                break;
              case TextOverflowModes.Truncate:
                if (this.m_isMaskingEnabled)
                  this.DisableMasking();
                if (this.m_lineNumber > 0)
                {
                  this.m_char_buffer[(int) this.m_textInfo.characterInfo[index2].index + 1] = 0;
                  this.m_totalCharacterCount = index2 + 1;
                  this.GenerateTextMesh();
                  this.m_isTextTruncated = true;
                  return;
                }
                this.ClearMesh(false);
                return;
              case TextOverflowModes.ScrollRect:
                if (!this.m_isMaskingEnabled)
                {
                  this.EnableMasking();
                  break;
                }
                break;
              case TextOverflowModes.Page:
                if (this.m_isMaskingEnabled)
                  this.DisableMasking();
                if (num9 != 13 && num9 != 10)
                {
                  index3 = this.RestoreWordWrappingState(ref this.m_SavedLineState);
                  if (index3 == 0)
                  {
                    this.ClearMesh(false);
                    return;
                  }
                  this.m_isNewPage = true;
                  this.m_xAdvance = 0.0f + this.tag_Indent;
                  this.m_lineOffset = 0.0f;
                  ++this.m_lineNumber;
                  ++this.m_pageNumber;
                  continue;
                }
                break;
            }
          }
          if (num9 == 9)
          {
            float num21 = this.m_currentFontAsset.fontInfo.TabWidth * num2;
            float num22 = Mathf.Ceil(this.m_xAdvance / num21) * num21;
            this.m_xAdvance = (double) num22 > (double) this.m_xAdvance ? num22 : this.m_xAdvance + num21;
          }
          else if ((double) this.m_monoSpacing != 0.0)
            this.m_xAdvance += (float) (((double) this.m_monoSpacing - (double) num13 + ((double) this.m_characterSpacing + (double) this.m_currentFontAsset.normalSpacingOffset) * (double) num2 + (double) this.m_cSpacing) * (1.0 - (double) this.m_charWidthAdjDelta));
          else if (!this.m_isRightToLeft)
            this.m_xAdvance += (float) ((((double) this.m_cached_TextElement.xAdvance * (double) num3 + (double) this.m_characterSpacing + (double) this.m_currentFontAsset.normalSpacingOffset) * (double) num2 + (double) this.m_cSpacing) * (1.0 - (double) this.m_charWidthAdjDelta));
          this.m_textInfo.characterInfo[this.m_characterCount].xAdvance = this.m_xAdvance;
          if (num9 == 13)
            this.m_xAdvance = 0.0f + this.tag_Indent;
          if (num9 == 10 || this.m_characterCount == totalCharacterCount - 1)
          {
            if (this.m_lineNumber > 0 && !TMP_Math.Approximately(this.m_maxLineAscender, this.m_startOfLineAscender) && (double) this.m_lineHeight == 0.0 && !this.m_isNewPage)
            {
              float offset = this.m_maxLineAscender - this.m_startOfLineAscender;
              this.AdjustLineOffset(this.m_firstCharacterOfLine, this.m_characterCount, offset);
              float num23 = num17 - offset;
              this.m_lineOffset += offset;
            }
            this.m_isNewPage = false;
            float y3 = this.m_maxLineAscender - this.m_lineOffset;
            float y4 = this.m_maxLineDescender - this.m_lineOffset;
            this.m_maxDescender = (double) this.m_maxDescender < (double) y4 ? this.m_maxDescender : y4;
            if (!flag4)
              num7 = this.m_maxDescender;
            if (this.m_useMaxVisibleDescender && (this.m_characterCount >= this.m_maxVisibleCharacters || this.m_lineNumber >= this.m_maxVisibleLines))
              flag4 = true;
            this.m_textInfo.lineInfo[this.m_lineNumber].firstCharacterIndex = this.m_firstCharacterOfLine;
            this.m_textInfo.lineInfo[this.m_lineNumber].firstVisibleCharacterIndex = this.m_firstVisibleCharacterOfLine = this.m_firstCharacterOfLine > this.m_firstVisibleCharacterOfLine ? this.m_firstCharacterOfLine : this.m_firstVisibleCharacterOfLine;
            this.m_textInfo.lineInfo[this.m_lineNumber].lastCharacterIndex = this.m_lastCharacterOfLine = this.m_characterCount;
            this.m_textInfo.lineInfo[this.m_lineNumber].lastVisibleCharacterIndex = this.m_lastVisibleCharacterOfLine = this.m_lastVisibleCharacterOfLine < this.m_firstVisibleCharacterOfLine ? this.m_firstVisibleCharacterOfLine : this.m_lastVisibleCharacterOfLine;
            this.m_textInfo.lineInfo[this.m_lineNumber].characterCount = this.m_textInfo.lineInfo[this.m_lineNumber].lastCharacterIndex - this.m_textInfo.lineInfo[this.m_lineNumber].firstCharacterIndex + 1;
            this.m_textInfo.lineInfo[this.m_lineNumber].visibleCharacterCount = this.m_lineVisibleCharacterCount;
            this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.min = new Vector2(this.m_textInfo.characterInfo[this.m_firstVisibleCharacterOfLine].bottomLeft.x, y4);
            this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.max = new Vector2(this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].topRight.x, y3);
            this.m_textInfo.lineInfo[this.m_lineNumber].length = this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.max.x - padding * num2;
            this.m_textInfo.lineInfo[this.m_lineNumber].width = num5;
            if (this.m_textInfo.lineInfo[this.m_lineNumber].characterCount == 1)
              this.m_textInfo.lineInfo[this.m_lineNumber].alignment = this.m_lineJustification;
            if (this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].isVisible)
              this.m_textInfo.lineInfo[this.m_lineNumber].maxAdvance = this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].xAdvance - (this.m_characterSpacing + this.m_currentFontAsset.normalSpacingOffset) * num2 - this.m_cSpacing;
            else
              this.m_textInfo.lineInfo[this.m_lineNumber].maxAdvance = this.m_textInfo.characterInfo[this.m_lastCharacterOfLine].xAdvance - (this.m_characterSpacing + this.m_currentFontAsset.normalSpacingOffset) * num2 - this.m_cSpacing;
            this.m_textInfo.lineInfo[this.m_lineNumber].baseline = 0.0f - this.m_lineOffset;
            this.m_textInfo.lineInfo[this.m_lineNumber].ascender = y3;
            this.m_textInfo.lineInfo[this.m_lineNumber].descender = y4;
            this.m_textInfo.lineInfo[this.m_lineNumber].lineHeight = (float) ((double) y3 - (double) y4 + (double) num4 * (double) num1);
            this.m_firstCharacterOfLine = this.m_characterCount + 1;
            this.m_lineVisibleCharacterCount = 0;
            if (num9 == 10)
            {
              this.SaveWordWrappingState(ref this.m_SavedLineState, index3, this.m_characterCount);
              this.SaveWordWrappingState(ref this.m_SavedWordWrapState, index3, this.m_characterCount);
              ++this.m_lineNumber;
              flag3 = true;
              if (this.m_lineNumber >= this.m_textInfo.lineInfo.Length)
                this.ResizeLineExtents(this.m_lineNumber);
              if ((double) this.m_lineHeight == 0.0)
                this.m_lineOffset += (float) (0.0 - (double) this.m_maxLineDescender + (double) num15 + ((double) num4 + (double) this.m_lineSpacing + (double) this.m_paragraphSpacing + (double) this.m_lineSpacingDelta) * (double) num1);
              else
                this.m_lineOffset += this.m_lineHeight + (this.m_lineSpacing + this.m_paragraphSpacing) * num1;
              this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
              this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
              this.m_startOfLineAscender = num15;
              this.m_xAdvance = 0.0f + this.tag_LineIndent + this.tag_Indent;
              index2 = this.m_characterCount - 1;
              ++this.m_characterCount;
              continue;
            }
          }
          if (this.m_textInfo.characterInfo[this.m_characterCount].isVisible)
          {
            this.m_meshExtents.min.x = Mathf.Min(this.m_meshExtents.min.x, this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft.x);
            this.m_meshExtents.min.y = Mathf.Min(this.m_meshExtents.min.y, this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft.y);
            this.m_meshExtents.max.x = Mathf.Max(this.m_meshExtents.max.x, this.m_textInfo.characterInfo[this.m_characterCount].topRight.x);
            this.m_meshExtents.max.y = Mathf.Max(this.m_meshExtents.max.y, this.m_textInfo.characterInfo[this.m_characterCount].topRight.y);
          }
          if (this.m_overflowMode == TextOverflowModes.Page && num9 != 13 && num9 != 10 && this.m_pageNumber < 16 /*0x10*/)
          {
            this.m_textInfo.pageInfo[this.m_pageNumber].ascender = num6;
            this.m_textInfo.pageInfo[this.m_pageNumber].descender = (double) num16 < (double) this.m_textInfo.pageInfo[this.m_pageNumber].descender ? num16 : this.m_textInfo.pageInfo[this.m_pageNumber].descender;
            if (this.m_pageNumber == 0 && this.m_characterCount == 0)
              this.m_textInfo.pageInfo[this.m_pageNumber].firstCharacterIndex = this.m_characterCount;
            else if (this.m_characterCount > 0 && this.m_pageNumber != (int) this.m_textInfo.characterInfo[this.m_characterCount - 1].pageNumber)
            {
              this.m_textInfo.pageInfo[this.m_pageNumber - 1].lastCharacterIndex = this.m_characterCount - 1;
              this.m_textInfo.pageInfo[this.m_pageNumber].firstCharacterIndex = this.m_characterCount;
            }
            else if (this.m_characterCount == totalCharacterCount - 1)
              this.m_textInfo.pageInfo[this.m_pageNumber].lastCharacterIndex = this.m_characterCount;
          }
          if (this.m_enableWordWrapping || this.m_overflowMode == TextOverflowModes.Truncate || this.m_overflowMode == TextOverflowModes.Ellipsis)
          {
            if ((char.IsWhiteSpace((char) num9) || num9 == 45 || num9 == 173) && !this.m_isNonBreakingSpace && num9 != 160 /*0xA0*/ && num9 != 8209 && num9 != 8239 && num9 != 8288)
            {
              this.SaveWordWrappingState(ref this.m_SavedWordWrapState, index3, this.m_characterCount);
              this.m_isCharacterWrappingEnabled = false;
              flag5 = false;
            }
            else if ((num9 > 4352 && num9 < 4607 || num9 > 11904 && num9 < 40959 /*0x9FFF*/ || num9 > 43360 && num9 < 43391 || num9 > 44032 && num9 < 55295 || num9 > 63744 && num9 < 64255 || num9 > 65072 && num9 < 65103 || num9 > 65280 && num9 < 65519) && !this.m_isNonBreakingSpace)
            {
              if (flag5 | flag6 || !TMP_Settings.linebreakingRules.leadingCharacters.ContainsKey(num9) && this.m_characterCount < totalCharacterCount - 1 && !TMP_Settings.linebreakingRules.followingCharacters.ContainsKey((int) this.m_textInfo.characterInfo[this.m_characterCount + 1].character))
              {
                this.SaveWordWrappingState(ref this.m_SavedWordWrapState, index3, this.m_characterCount);
                this.m_isCharacterWrappingEnabled = false;
                flag5 = false;
              }
            }
            else if (((flag5 ? 1 : (this.m_isCharacterWrappingEnabled ? 1 : 0)) | (flag6 ? 1 : 0)) != 0)
              this.SaveWordWrappingState(ref this.m_SavedWordWrapState, index3, this.m_characterCount);
          }
          ++this.m_characterCount;
        }
        float num24 = this.m_maxFontSize - this.m_minFontSize;
        if ((!this.m_textContainer.isDefaultWidth || !this.m_textContainer.isDefaultHeight) && !this.m_isCharacterWrappingEnabled && this.m_enableAutoSizing && (double) num24 > 0.050999999046325684 && (double) this.m_fontSize < (double) this.m_fontSizeMax)
        {
          this.m_minFontSize = this.m_fontSize;
          this.m_fontSize += Mathf.Max((float) (((double) this.m_maxFontSize - (double) this.m_fontSize) / 2.0), 0.05f);
          this.m_fontSize = (float) (int) ((double) Mathf.Min(this.m_fontSize, this.m_fontSizeMax) * 20.0 + 0.5) / 20f;
          if (this.loopCountA > 20)
            return;
          this.GenerateTextMesh();
        }
        else
        {
          this.m_isCharacterWrappingEnabled = false;
          if (this.m_characterCount == 0)
          {
            this.ClearMesh(true);
            TMPro_EventManager.ON_TEXT_CHANGED((UnityEngine.Object) this);
          }
          else
          {
            int index4 = this.m_materialReferences[0].referenceCount * (!this.m_isVolumetricText ? 4 : 8);
            this.m_textInfo.meshInfo[0].Clear(false);
            Vector3 vector3_7 = Vector3.zero;
            Vector3[] containerLocalCorners = this.GetTextContainerLocalCorners();
            switch (this.m_textAlignment)
            {
              case TextAlignmentOptions.TopLeft:
              case TextAlignmentOptions.Top:
              case TextAlignmentOptions.TopRight:
              case TextAlignmentOptions.TopJustified:
                vector3_7 = this.m_overflowMode == TextOverflowModes.Page ? containerLocalCorners[1] + new Vector3(0.0f + margin.x, 0.0f - this.m_textInfo.pageInfo[index1].ascender - margin.y, 0.0f) : containerLocalCorners[1] + new Vector3(0.0f + margin.x, 0.0f - this.m_maxAscender - margin.y, 0.0f);
                break;
              case TextAlignmentOptions.Left:
              case TextAlignmentOptions.Center:
              case TextAlignmentOptions.Right:
              case TextAlignmentOptions.Justified:
                vector3_7 = this.m_overflowMode == TextOverflowModes.Page ? (containerLocalCorners[0] + containerLocalCorners[1]) / 2f + new Vector3(0.0f + margin.x, (float) (0.0 - ((double) this.m_textInfo.pageInfo[index1].ascender + (double) margin.y + (double) this.m_textInfo.pageInfo[index1].descender - (double) margin.w) / 2.0), 0.0f) : (containerLocalCorners[0] + containerLocalCorners[1]) / 2f + new Vector3(0.0f + margin.x, (float) (0.0 - ((double) this.m_maxAscender + (double) margin.y + (double) num7 - (double) margin.w) / 2.0), 0.0f);
                break;
              case TextAlignmentOptions.BottomLeft:
              case TextAlignmentOptions.Bottom:
              case TextAlignmentOptions.BottomRight:
              case TextAlignmentOptions.BottomJustified:
                vector3_7 = this.m_overflowMode == TextOverflowModes.Page ? containerLocalCorners[0] + new Vector3(0.0f + margin.x, 0.0f - this.m_textInfo.pageInfo[index1].descender + margin.w, 0.0f) : containerLocalCorners[0] + new Vector3(0.0f + margin.x, 0.0f - num7 + margin.w, 0.0f);
                break;
              case TextAlignmentOptions.BaselineLeft:
              case TextAlignmentOptions.Baseline:
              case TextAlignmentOptions.BaselineRight:
              case TextAlignmentOptions.BaselineJustified:
                vector3_7 = (containerLocalCorners[0] + containerLocalCorners[1]) / 2f + new Vector3(0.0f + margin.x, 0.0f, 0.0f);
                break;
              case TextAlignmentOptions.MidlineLeft:
              case TextAlignmentOptions.Midline:
              case TextAlignmentOptions.MidlineRight:
              case TextAlignmentOptions.MidlineJustified:
                vector3_7 = (containerLocalCorners[0] + containerLocalCorners[1]) / 2f + new Vector3(0.0f + margin.x, (float) (0.0 - ((double) this.m_meshExtents.max.y + (double) margin.y + (double) this.m_meshExtents.min.y - (double) margin.w) / 2.0), 0.0f);
                break;
              case TextAlignmentOptions.CaplineLeft:
              case TextAlignmentOptions.Capline:
              case TextAlignmentOptions.CaplineRight:
              case TextAlignmentOptions.CaplineJustified:
                vector3_7 = (containerLocalCorners[0] + containerLocalCorners[1]) / 2f + new Vector3(0.0f + margin.x, (float) (0.0 - ((double) this.m_maxCapHeight - (double) margin.y - (double) margin.w) / 2.0), 0.0f);
                break;
            }
            Vector3 vector3_8 = Vector3.zero;
            Vector3 zero = Vector3.zero;
            int index_X4_1 = 0;
            int index_X4_2 = 0;
            int num25 = 0;
            int num26 = 0;
            int index5 = 0;
            bool flag7 = false;
            int num27 = 0;
            float num28 = this.m_previousLossyScaleY = this.transform.lossyScale.y;
            Color32 underlineColor1 = (Color32) Color.white;
            Color32 underlineColor2 = (Color32) Color.white;
            float sdfScale = 0.0f;
            float startScale = 0.0f;
            float num29 = 0.0f;
            float y5 = TMP_Text.k_LargePositiveFloat;
            int num30 = 0;
            float num31 = 0.0f;
            float num32 = 0.0f;
            float b = 0.0f;
            TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
            for (int i = 0; i < this.m_characterCount; ++i)
            {
              char character = characterInfo[i].character;
              int lineNumber = (int) characterInfo[i].lineNumber;
              TMP_LineInfo tmpLineInfo = this.m_textInfo.lineInfo[lineNumber];
              num26 = lineNumber + 1;
              switch (tmpLineInfo.alignment)
              {
                case TextAlignmentOptions.TopLeft:
                case TextAlignmentOptions.Left:
                case TextAlignmentOptions.BottomLeft:
                case TextAlignmentOptions.BaselineLeft:
                case TextAlignmentOptions.MidlineLeft:
                case TextAlignmentOptions.CaplineLeft:
                  vector3_8 = this.m_isRightToLeft ? new Vector3(0.0f - tmpLineInfo.maxAdvance, 0.0f, 0.0f) : new Vector3(0.0f + tmpLineInfo.marginLeft, 0.0f, 0.0f);
                  break;
                case TextAlignmentOptions.Top:
                case TextAlignmentOptions.Center:
                case TextAlignmentOptions.Bottom:
                case TextAlignmentOptions.Baseline:
                case TextAlignmentOptions.Midline:
                case TextAlignmentOptions.Capline:
                  vector3_8 = new Vector3((float) ((double) tmpLineInfo.marginLeft + (double) tmpLineInfo.width / 2.0 - (double) tmpLineInfo.maxAdvance / 2.0), 0.0f, 0.0f);
                  break;
                case TextAlignmentOptions.TopRight:
                case TextAlignmentOptions.Right:
                case TextAlignmentOptions.BottomRight:
                case TextAlignmentOptions.BaselineRight:
                case TextAlignmentOptions.MidlineRight:
                case TextAlignmentOptions.CaplineRight:
                  vector3_8 = this.m_isRightToLeft ? new Vector3(tmpLineInfo.marginLeft + tmpLineInfo.width, 0.0f, 0.0f) : new Vector3(tmpLineInfo.marginLeft + tmpLineInfo.width - tmpLineInfo.maxAdvance, 0.0f, 0.0f);
                  break;
                case TextAlignmentOptions.TopJustified:
                case TextAlignmentOptions.Justified:
                case TextAlignmentOptions.BottomJustified:
                case TextAlignmentOptions.BaselineJustified:
                case TextAlignmentOptions.MidlineJustified:
                case TextAlignmentOptions.CaplineJustified:
                  if (character != '\u00AD' && character != '\u200B' && character != '\u2060')
                  {
                    if (!char.IsControl(characterInfo[tmpLineInfo.lastCharacterIndex].character) && lineNumber < this.m_lineNumber)
                    {
                      float num33 = !this.m_isRightToLeft ? tmpLineInfo.width - tmpLineInfo.maxAdvance : tmpLineInfo.width + tmpLineInfo.maxAdvance;
                      float num34 = tmpLineInfo.spaceCount > 2 ? this.m_wordWrappingRatios : 1f;
                      if (lineNumber != index5 || i == 0)
                      {
                        vector3_8 = this.m_isRightToLeft ? new Vector3(tmpLineInfo.marginLeft + tmpLineInfo.width, 0.0f, 0.0f) : new Vector3(tmpLineInfo.marginLeft, 0.0f, 0.0f);
                        break;
                      }
                      if (character == '\t' || char.IsSeparator(character))
                      {
                        int num35 = characterInfo[tmpLineInfo.lastCharacterIndex].isVisible ? tmpLineInfo.spaceCount : tmpLineInfo.spaceCount - 1;
                        if (num35 < 1)
                          num35 = 1;
                        if (!this.m_isRightToLeft)
                        {
                          vector3_8 += new Vector3(num33 * (1f - num34) / (float) num35, 0.0f, 0.0f);
                          break;
                        }
                        vector3_8 -= new Vector3(num33 * (1f - num34) / (float) num35, 0.0f, 0.0f);
                        break;
                      }
                      if (!this.m_isRightToLeft)
                      {
                        vector3_8 += new Vector3(num33 * num34 / (float) (tmpLineInfo.visibleCharacterCount - 1), 0.0f, 0.0f);
                        break;
                      }
                      vector3_8 -= new Vector3(num33 * num34 / (float) (tmpLineInfo.visibleCharacterCount - 1), 0.0f, 0.0f);
                      break;
                    }
                    vector3_8 = this.m_isRightToLeft ? new Vector3(tmpLineInfo.marginLeft + tmpLineInfo.width, 0.0f, 0.0f) : new Vector3(tmpLineInfo.marginLeft, 0.0f, 0.0f);
                    break;
                  }
                  break;
              }
              Vector3 vector3_9 = vector3_7 + vector3_8;
              bool isVisible = characterInfo[i].isVisible;
              if (isVisible)
              {
                TMP_TextElementType elementType = characterInfo[i].elementType;
                switch (elementType)
                {
                  case TMP_TextElementType.Character:
                    Extents lineExtents = tmpLineInfo.lineExtents;
                    float num36 = (float) ((double) this.m_uvLineOffset * (double) lineNumber % 1.0) + this.m_uvOffset.x;
                    switch (this.m_horizontalMapping)
                    {
                      case TextureMappingOptions.Character:
                        characterInfo[i].vertex_BL.uv2.x = 0.0f + this.m_uvOffset.x;
                        characterInfo[i].vertex_TL.uv2.x = 0.0f + this.m_uvOffset.x;
                        characterInfo[i].vertex_TR.uv2.x = 1f + this.m_uvOffset.x;
                        characterInfo[i].vertex_BR.uv2.x = 1f + this.m_uvOffset.x;
                        break;
                      case TextureMappingOptions.Line:
                        if (this.m_textAlignment != TextAlignmentOptions.Justified)
                        {
                          characterInfo[i].vertex_BL.uv2.x = (float) (((double) characterInfo[i].vertex_BL.position.x - (double) lineExtents.min.x) / ((double) lineExtents.max.x - (double) lineExtents.min.x)) + num36;
                          characterInfo[i].vertex_TL.uv2.x = (float) (((double) characterInfo[i].vertex_TL.position.x - (double) lineExtents.min.x) / ((double) lineExtents.max.x - (double) lineExtents.min.x)) + num36;
                          characterInfo[i].vertex_TR.uv2.x = (float) (((double) characterInfo[i].vertex_TR.position.x - (double) lineExtents.min.x) / ((double) lineExtents.max.x - (double) lineExtents.min.x)) + num36;
                          characterInfo[i].vertex_BR.uv2.x = (float) (((double) characterInfo[i].vertex_BR.position.x - (double) lineExtents.min.x) / ((double) lineExtents.max.x - (double) lineExtents.min.x)) + num36;
                          break;
                        }
                        characterInfo[i].vertex_BL.uv2.x = (float) (((double) characterInfo[i].vertex_BL.position.x + (double) vector3_8.x - (double) this.m_meshExtents.min.x) / ((double) this.m_meshExtents.max.x - (double) this.m_meshExtents.min.x)) + num36;
                        characterInfo[i].vertex_TL.uv2.x = (float) (((double) characterInfo[i].vertex_TL.position.x + (double) vector3_8.x - (double) this.m_meshExtents.min.x) / ((double) this.m_meshExtents.max.x - (double) this.m_meshExtents.min.x)) + num36;
                        characterInfo[i].vertex_TR.uv2.x = (float) (((double) characterInfo[i].vertex_TR.position.x + (double) vector3_8.x - (double) this.m_meshExtents.min.x) / ((double) this.m_meshExtents.max.x - (double) this.m_meshExtents.min.x)) + num36;
                        characterInfo[i].vertex_BR.uv2.x = (float) (((double) characterInfo[i].vertex_BR.position.x + (double) vector3_8.x - (double) this.m_meshExtents.min.x) / ((double) this.m_meshExtents.max.x - (double) this.m_meshExtents.min.x)) + num36;
                        break;
                      case TextureMappingOptions.Paragraph:
                        characterInfo[i].vertex_BL.uv2.x = (float) (((double) characterInfo[i].vertex_BL.position.x + (double) vector3_8.x - (double) this.m_meshExtents.min.x) / ((double) this.m_meshExtents.max.x - (double) this.m_meshExtents.min.x)) + num36;
                        characterInfo[i].vertex_TL.uv2.x = (float) (((double) characterInfo[i].vertex_TL.position.x + (double) vector3_8.x - (double) this.m_meshExtents.min.x) / ((double) this.m_meshExtents.max.x - (double) this.m_meshExtents.min.x)) + num36;
                        characterInfo[i].vertex_TR.uv2.x = (float) (((double) characterInfo[i].vertex_TR.position.x + (double) vector3_8.x - (double) this.m_meshExtents.min.x) / ((double) this.m_meshExtents.max.x - (double) this.m_meshExtents.min.x)) + num36;
                        characterInfo[i].vertex_BR.uv2.x = (float) (((double) characterInfo[i].vertex_BR.position.x + (double) vector3_8.x - (double) this.m_meshExtents.min.x) / ((double) this.m_meshExtents.max.x - (double) this.m_meshExtents.min.x)) + num36;
                        break;
                      case TextureMappingOptions.MatchAspect:
                        switch (this.m_verticalMapping)
                        {
                          case TextureMappingOptions.Character:
                            characterInfo[i].vertex_BL.uv2.y = 0.0f + this.m_uvOffset.y;
                            characterInfo[i].vertex_TL.uv2.y = 1f + this.m_uvOffset.y;
                            characterInfo[i].vertex_TR.uv2.y = 0.0f + this.m_uvOffset.y;
                            characterInfo[i].vertex_BR.uv2.y = 1f + this.m_uvOffset.y;
                            break;
                          case TextureMappingOptions.Line:
                            characterInfo[i].vertex_BL.uv2.y = (float) (((double) characterInfo[i].vertex_BL.position.y - (double) lineExtents.min.y) / ((double) lineExtents.max.y - (double) lineExtents.min.y)) + num36;
                            characterInfo[i].vertex_TL.uv2.y = (float) (((double) characterInfo[i].vertex_TL.position.y - (double) lineExtents.min.y) / ((double) lineExtents.max.y - (double) lineExtents.min.y)) + num36;
                            characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
                            characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
                            break;
                          case TextureMappingOptions.Paragraph:
                            characterInfo[i].vertex_BL.uv2.y = (float) (((double) characterInfo[i].vertex_BL.position.y - (double) this.m_meshExtents.min.y) / ((double) this.m_meshExtents.max.y - (double) this.m_meshExtents.min.y)) + num36;
                            characterInfo[i].vertex_TL.uv2.y = (float) (((double) characterInfo[i].vertex_TL.position.y - (double) this.m_meshExtents.min.y) / ((double) this.m_meshExtents.max.y - (double) this.m_meshExtents.min.y)) + num36;
                            characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
                            characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
                            break;
                          case TextureMappingOptions.MatchAspect:
                            Debug.Log((object) "ERROR: Cannot Match both Vertical & Horizontal.");
                            break;
                        }
                        float num37 = (float) ((1.0 - ((double) characterInfo[i].vertex_BL.uv2.y + (double) characterInfo[i].vertex_TL.uv2.y) * (double) characterInfo[i].aspectRatio) / 2.0);
                        characterInfo[i].vertex_BL.uv2.x = characterInfo[i].vertex_BL.uv2.y * characterInfo[i].aspectRatio + num37 + num36;
                        characterInfo[i].vertex_TL.uv2.x = characterInfo[i].vertex_BL.uv2.x;
                        characterInfo[i].vertex_TR.uv2.x = characterInfo[i].vertex_TL.uv2.y * characterInfo[i].aspectRatio + num37 + num36;
                        characterInfo[i].vertex_BR.uv2.x = characterInfo[i].vertex_TR.uv2.x;
                        break;
                    }
                    switch (this.m_verticalMapping)
                    {
                      case TextureMappingOptions.Character:
                        characterInfo[i].vertex_BL.uv2.y = 0.0f + this.m_uvOffset.y;
                        characterInfo[i].vertex_TL.uv2.y = 1f + this.m_uvOffset.y;
                        characterInfo[i].vertex_TR.uv2.y = 1f + this.m_uvOffset.y;
                        characterInfo[i].vertex_BR.uv2.y = 0.0f + this.m_uvOffset.y;
                        break;
                      case TextureMappingOptions.Line:
                        characterInfo[i].vertex_BL.uv2.y = (float) (((double) characterInfo[i].vertex_BL.position.y - (double) tmpLineInfo.descender) / ((double) tmpLineInfo.ascender - (double) tmpLineInfo.descender)) + this.m_uvOffset.y;
                        characterInfo[i].vertex_TL.uv2.y = (float) (((double) characterInfo[i].vertex_TL.position.y - (double) tmpLineInfo.descender) / ((double) tmpLineInfo.ascender - (double) tmpLineInfo.descender)) + this.m_uvOffset.y;
                        characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
                        characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
                        break;
                      case TextureMappingOptions.Paragraph:
                        characterInfo[i].vertex_BL.uv2.y = (float) (((double) characterInfo[i].vertex_BL.position.y - (double) this.m_meshExtents.min.y) / ((double) this.m_meshExtents.max.y - (double) this.m_meshExtents.min.y)) + this.m_uvOffset.y;
                        characterInfo[i].vertex_TL.uv2.y = (float) (((double) characterInfo[i].vertex_TL.position.y - (double) this.m_meshExtents.min.y) / ((double) this.m_meshExtents.max.y - (double) this.m_meshExtents.min.y)) + this.m_uvOffset.y;
                        characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
                        characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
                        break;
                      case TextureMappingOptions.MatchAspect:
                        float num38 = (float) ((1.0 - ((double) characterInfo[i].vertex_BL.uv2.x + (double) characterInfo[i].vertex_TR.uv2.x) / (double) characterInfo[i].aspectRatio) / 2.0);
                        characterInfo[i].vertex_BL.uv2.y = num38 + characterInfo[i].vertex_BL.uv2.x / characterInfo[i].aspectRatio + this.m_uvOffset.y;
                        characterInfo[i].vertex_TL.uv2.y = num38 + characterInfo[i].vertex_TR.uv2.x / characterInfo[i].aspectRatio + this.m_uvOffset.y;
                        characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
                        characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
                        break;
                    }
                    sdfScale = (float) ((double) characterInfo[i].scale * (double) num28 * (1.0 - (double) this.m_charWidthAdjDelta));
                    if (!characterInfo[i].isUsingAlternateTypeface && (characterInfo[i].style & FontStyles.Bold) == FontStyles.Bold)
                      sdfScale *= -1f;
                    float x1 = characterInfo[i].vertex_BL.uv2.x;
                    float y6 = characterInfo[i].vertex_BL.uv2.y;
                    float x2 = characterInfo[i].vertex_TR.uv2.x;
                    float y7 = characterInfo[i].vertex_TR.uv2.y;
                    float num39 = Mathf.Floor(x1);
                    float num40 = Mathf.Floor(y6);
                    float x3 = x1 - num39;
                    float x4 = x2 - num39;
                    float y8 = y6 - num40;
                    float y9 = y7 - num40;
                    characterInfo[i].vertex_BL.uv2.x = this.PackUV(x3, y8);
                    characterInfo[i].vertex_BL.uv2.y = sdfScale;
                    characterInfo[i].vertex_TL.uv2.x = this.PackUV(x3, y9);
                    characterInfo[i].vertex_TL.uv2.y = sdfScale;
                    characterInfo[i].vertex_TR.uv2.x = this.PackUV(x4, y9);
                    characterInfo[i].vertex_TR.uv2.y = sdfScale;
                    characterInfo[i].vertex_BR.uv2.x = this.PackUV(x4, y8);
                    characterInfo[i].vertex_BR.uv2.y = sdfScale;
                    break;
                }
                if (i < this.m_maxVisibleCharacters && lineNumber < this.m_maxVisibleLines && this.m_overflowMode != TextOverflowModes.Page)
                {
                  characterInfo[i].vertex_BL.position += vector3_9;
                  characterInfo[i].vertex_TL.position += vector3_9;
                  characterInfo[i].vertex_TR.position += vector3_9;
                  characterInfo[i].vertex_BR.position += vector3_9;
                }
                else if (i < this.m_maxVisibleCharacters && lineNumber < this.m_maxVisibleLines && this.m_overflowMode == TextOverflowModes.Page && (int) characterInfo[i].pageNumber == index1)
                {
                  characterInfo[i].vertex_BL.position += vector3_9;
                  characterInfo[i].vertex_TL.position += vector3_9;
                  characterInfo[i].vertex_TR.position += vector3_9;
                  characterInfo[i].vertex_BR.position += vector3_9;
                }
                else
                {
                  characterInfo[i].vertex_BL.position = Vector3.zero;
                  characterInfo[i].vertex_TL.position = Vector3.zero;
                  characterInfo[i].vertex_TR.position = Vector3.zero;
                  characterInfo[i].vertex_BR.position = Vector3.zero;
                }
                switch (elementType)
                {
                  case TMP_TextElementType.Character:
                    this.FillCharacterVertexBuffers(i, index_X4_1, this.m_isVolumetricText);
                    break;
                  case TMP_TextElementType.Sprite:
                    this.FillSpriteVertexBuffers(i, index_X4_2);
                    break;
                }
              }
              this.m_textInfo.characterInfo[i].bottomLeft += vector3_9;
              this.m_textInfo.characterInfo[i].topLeft += vector3_9;
              this.m_textInfo.characterInfo[i].topRight += vector3_9;
              this.m_textInfo.characterInfo[i].bottomRight += vector3_9;
              this.m_textInfo.characterInfo[i].origin += vector3_9.x;
              this.m_textInfo.characterInfo[i].xAdvance += vector3_9.x;
              this.m_textInfo.characterInfo[i].ascender += vector3_9.y;
              this.m_textInfo.characterInfo[i].descender += vector3_9.y;
              this.m_textInfo.characterInfo[i].baseLine += vector3_9.y;
              int num41 = isVisible ? 1 : 0;
              if (lineNumber != index5 || i == this.m_characterCount - 1)
              {
                if (lineNumber != index5)
                {
                  this.m_textInfo.lineInfo[index5].baseline += vector3_9.y;
                  this.m_textInfo.lineInfo[index5].ascender += vector3_9.y;
                  this.m_textInfo.lineInfo[index5].descender += vector3_9.y;
                  this.m_textInfo.lineInfo[index5].lineExtents.min = new Vector2(this.m_textInfo.characterInfo[this.m_textInfo.lineInfo[index5].firstCharacterIndex].bottomLeft.x, this.m_textInfo.lineInfo[index5].descender);
                  this.m_textInfo.lineInfo[index5].lineExtents.max = new Vector2(this.m_textInfo.characterInfo[this.m_textInfo.lineInfo[index5].lastVisibleCharacterIndex].topRight.x, this.m_textInfo.lineInfo[index5].ascender);
                }
                if (i == this.m_characterCount - 1)
                {
                  this.m_textInfo.lineInfo[lineNumber].baseline += vector3_9.y;
                  this.m_textInfo.lineInfo[lineNumber].ascender += vector3_9.y;
                  this.m_textInfo.lineInfo[lineNumber].descender += vector3_9.y;
                  this.m_textInfo.lineInfo[lineNumber].lineExtents.min = new Vector2(this.m_textInfo.characterInfo[this.m_textInfo.lineInfo[lineNumber].firstCharacterIndex].bottomLeft.x, this.m_textInfo.lineInfo[lineNumber].descender);
                  this.m_textInfo.lineInfo[lineNumber].lineExtents.max = new Vector2(this.m_textInfo.characterInfo[this.m_textInfo.lineInfo[lineNumber].lastVisibleCharacterIndex].topRight.x, this.m_textInfo.lineInfo[lineNumber].ascender);
                }
              }
              if (char.IsLetterOrDigit(character) || character == '-' || character == '\u00AD' || character == '‐' || character == '‑')
              {
                if (!flag7)
                {
                  flag7 = true;
                  num27 = i;
                }
                if (flag7 && i == this.m_characterCount - 1)
                {
                  int length = this.m_textInfo.wordInfo.Length;
                  int wordCount = this.m_textInfo.wordCount;
                  if (this.m_textInfo.wordCount + 1 > length)
                    TMP_TextInfo.Resize<TMP_WordInfo>(ref this.m_textInfo.wordInfo, length + 1);
                  int num42 = i;
                  this.m_textInfo.wordInfo[wordCount].firstCharacterIndex = num27;
                  this.m_textInfo.wordInfo[wordCount].lastCharacterIndex = num42;
                  this.m_textInfo.wordInfo[wordCount].characterCount = num42 - num27 + 1;
                  this.m_textInfo.wordInfo[wordCount].textComponent = (TMP_Text) this;
                  ++num25;
                  ++this.m_textInfo.wordCount;
                  ++this.m_textInfo.lineInfo[lineNumber].wordCount;
                }
              }
              else if ((flag7 || i == 0 && (!char.IsPunctuation(character) || char.IsWhiteSpace(character) || i == this.m_characterCount - 1)) && (i <= 0 || i >= characterInfo.Length - 1 || i >= this.m_characterCount || character != '\'' && character != '’' || !char.IsLetterOrDigit(characterInfo[i - 1].character) || !char.IsLetterOrDigit(characterInfo[i + 1].character)))
              {
                int num43 = i != this.m_characterCount - 1 || !char.IsLetterOrDigit(character) ? i - 1 : i;
                flag7 = false;
                int length = this.m_textInfo.wordInfo.Length;
                int wordCount = this.m_textInfo.wordCount;
                if (this.m_textInfo.wordCount + 1 > length)
                  TMP_TextInfo.Resize<TMP_WordInfo>(ref this.m_textInfo.wordInfo, length + 1);
                this.m_textInfo.wordInfo[wordCount].firstCharacterIndex = num27;
                this.m_textInfo.wordInfo[wordCount].lastCharacterIndex = num43;
                this.m_textInfo.wordInfo[wordCount].characterCount = num43 - num27 + 1;
                this.m_textInfo.wordInfo[wordCount].textComponent = (TMP_Text) this;
                ++num25;
                ++this.m_textInfo.wordCount;
                ++this.m_textInfo.lineInfo[lineNumber].wordCount;
              }
              if ((this.m_textInfo.characterInfo[i].style & FontStyles.Underline) == FontStyles.Underline)
              {
                bool flag8 = true;
                int pageNumber = (int) this.m_textInfo.characterInfo[i].pageNumber;
                if (i > this.m_maxVisibleCharacters || lineNumber > this.m_maxVisibleLines || this.m_overflowMode == TextOverflowModes.Page && pageNumber + 1 != this.m_pageToDisplay)
                  flag8 = false;
                if (!char.IsWhiteSpace(character))
                {
                  num29 = Mathf.Max(num29, this.m_textInfo.characterInfo[i].scale);
                  y5 = Mathf.Min(pageNumber == num30 ? y5 : TMP_Text.k_LargePositiveFloat, this.m_textInfo.characterInfo[i].baseLine + this.font.fontInfo.Underline * num29);
                  num30 = pageNumber;
                }
                if (!flag1 && flag8 && i <= tmpLineInfo.lastVisibleCharacterIndex && character != '\n' && character != '\r' && (i != tmpLineInfo.lastVisibleCharacterIndex || !char.IsSeparator(character)))
                {
                  flag1 = true;
                  startScale = this.m_textInfo.characterInfo[i].scale;
                  if ((double) num29 == 0.0)
                    num29 = startScale;
                  start1 = new Vector3(this.m_textInfo.characterInfo[i].bottomLeft.x, y5, 0.0f);
                  underlineColor1 = this.m_textInfo.characterInfo[i].color;
                }
                if (flag1 && this.m_characterCount == 1)
                {
                  flag1 = false;
                  end1 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, y5, 0.0f);
                  float scale = this.m_textInfo.characterInfo[i].scale;
                  this.DrawUnderlineMesh(start1, end1, ref index4, startScale, scale, num29, sdfScale, underlineColor1);
                  num29 = 0.0f;
                  y5 = TMP_Text.k_LargePositiveFloat;
                }
                else if (flag1 && (i == tmpLineInfo.lastCharacterIndex || i >= tmpLineInfo.lastVisibleCharacterIndex))
                {
                  float scale;
                  if (char.IsWhiteSpace(character))
                  {
                    int visibleCharacterIndex = tmpLineInfo.lastVisibleCharacterIndex;
                    end1 = new Vector3(this.m_textInfo.characterInfo[visibleCharacterIndex].topRight.x, y5, 0.0f);
                    scale = this.m_textInfo.characterInfo[visibleCharacterIndex].scale;
                  }
                  else
                  {
                    end1 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, y5, 0.0f);
                    scale = this.m_textInfo.characterInfo[i].scale;
                  }
                  flag1 = false;
                  this.DrawUnderlineMesh(start1, end1, ref index4, startScale, scale, num29, sdfScale, underlineColor1);
                  num29 = 0.0f;
                  y5 = TMP_Text.k_LargePositiveFloat;
                }
                else if (flag1 && !flag8)
                {
                  flag1 = false;
                  end1 = new Vector3(this.m_textInfo.characterInfo[i - 1].topRight.x, y5, 0.0f);
                  float scale = this.m_textInfo.characterInfo[i - 1].scale;
                  this.DrawUnderlineMesh(start1, end1, ref index4, startScale, scale, num29, sdfScale, underlineColor1);
                  num29 = 0.0f;
                  y5 = TMP_Text.k_LargePositiveFloat;
                }
              }
              else if (flag1)
              {
                flag1 = false;
                end1 = new Vector3(this.m_textInfo.characterInfo[i - 1].topRight.x, y5, 0.0f);
                float scale = this.m_textInfo.characterInfo[i - 1].scale;
                this.DrawUnderlineMesh(start1, end1, ref index4, startScale, scale, num29, sdfScale, underlineColor1);
                num29 = 0.0f;
                y5 = TMP_Text.k_LargePositiveFloat;
              }
              if ((this.m_textInfo.characterInfo[i].style & FontStyles.Strikethrough) == FontStyles.Strikethrough)
              {
                bool flag9 = true;
                if (i > this.m_maxVisibleCharacters || lineNumber > this.m_maxVisibleLines || this.m_overflowMode == TextOverflowModes.Page && (int) this.m_textInfo.characterInfo[i].pageNumber + 1 != this.m_pageToDisplay)
                  flag9 = false;
                if (!flag2 & flag9 && i <= tmpLineInfo.lastVisibleCharacterIndex && character != '\n' && character != '\r' && (i != tmpLineInfo.lastVisibleCharacterIndex || !char.IsSeparator(character)))
                {
                  flag2 = true;
                  num31 = this.m_textInfo.characterInfo[i].pointSize;
                  num32 = this.m_textInfo.characterInfo[i].scale;
                  start2 = new Vector3(this.m_textInfo.characterInfo[i].bottomLeft.x, this.m_textInfo.characterInfo[i].baseLine + (float) (((double) this.font.fontInfo.Ascender + (double) this.font.fontInfo.Descender) / 2.75) * num32, 0.0f);
                  underlineColor2 = this.m_textInfo.characterInfo[i].color;
                  b = this.m_textInfo.characterInfo[i].baseLine;
                }
                if (flag2 && this.m_characterCount == 1)
                {
                  flag2 = false;
                  end2 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, this.m_textInfo.characterInfo[i].baseLine + (float) (((double) this.font.fontInfo.Ascender + (double) this.font.fontInfo.Descender) / 2.0) * num32, 0.0f);
                  this.DrawUnderlineMesh(start2, end2, ref index4, num32, num32, num32, sdfScale, underlineColor2);
                }
                else if (flag2 && i == tmpLineInfo.lastCharacterIndex)
                {
                  if (char.IsWhiteSpace(character))
                  {
                    int visibleCharacterIndex = tmpLineInfo.lastVisibleCharacterIndex;
                    end2 = new Vector3(this.m_textInfo.characterInfo[visibleCharacterIndex].topRight.x, this.m_textInfo.characterInfo[visibleCharacterIndex].baseLine + (float) (((double) this.font.fontInfo.Ascender + (double) this.font.fontInfo.Descender) / 2.0) * num32, 0.0f);
                  }
                  else
                    end2 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, this.m_textInfo.characterInfo[i].baseLine + (float) (((double) this.font.fontInfo.Ascender + (double) this.font.fontInfo.Descender) / 2.0) * num32, 0.0f);
                  flag2 = false;
                  this.DrawUnderlineMesh(start2, end2, ref index4, num32, num32, num32, sdfScale, underlineColor2);
                }
                else if (flag2 && i < this.m_characterCount && ((double) this.m_textInfo.characterInfo[i + 1].pointSize != (double) num31 || !TMP_Math.Approximately(this.m_textInfo.characterInfo[i + 1].baseLine + vector3_9.y, b)))
                {
                  flag2 = false;
                  int visibleCharacterIndex = tmpLineInfo.lastVisibleCharacterIndex;
                  end2 = i <= visibleCharacterIndex ? new Vector3(this.m_textInfo.characterInfo[i].topRight.x, this.m_textInfo.characterInfo[i].baseLine + (float) (((double) this.font.fontInfo.Ascender + (double) this.font.fontInfo.Descender) / 2.0) * num32, 0.0f) : new Vector3(this.m_textInfo.characterInfo[visibleCharacterIndex].topRight.x, this.m_textInfo.characterInfo[visibleCharacterIndex].baseLine + (float) (((double) this.font.fontInfo.Ascender + (double) this.font.fontInfo.Descender) / 2.0) * num32, 0.0f);
                  this.DrawUnderlineMesh(start2, end2, ref index4, num32, num32, num32, sdfScale, underlineColor2);
                }
                else if (flag2 && !flag9)
                {
                  flag2 = false;
                  end2 = new Vector3(this.m_textInfo.characterInfo[i - 1].topRight.x, this.m_textInfo.characterInfo[i - 1].baseLine + (float) (((double) this.font.fontInfo.Ascender + (double) this.font.fontInfo.Descender) / 2.0) * num32, 0.0f);
                  this.DrawUnderlineMesh(start2, end2, ref index4, num32, num32, num32, sdfScale, underlineColor2);
                }
              }
              else if (flag2)
              {
                flag2 = false;
                end2 = new Vector3(this.m_textInfo.characterInfo[i - 1].topRight.x, this.m_textInfo.characterInfo[i - 1].baseLine + (float) (((double) this.font.fontInfo.Ascender + (double) this.font.fontInfo.Descender) / 2.0) * num32, 0.0f);
                this.DrawUnderlineMesh(start2, end2, ref index4, num32, num32, num32, sdfScale, underlineColor2);
              }
              index5 = lineNumber;
            }
            this.m_textInfo.characterCount = (int) (short) this.m_characterCount;
            this.m_textInfo.spriteCount = this.m_spriteCount;
            this.m_textInfo.lineCount = (int) (short) num26;
            this.m_textInfo.wordCount = num25 == 0 || this.m_characterCount <= 0 ? 1 : (int) (short) num25;
            this.m_textInfo.pageCount = this.m_pageNumber + 1;
            if (this.m_renderMode == TextRenderFlags.Render)
            {
              this.m_mesh.MarkDynamic();
              this.m_mesh.vertices = this.m_textInfo.meshInfo[0].vertices;
              this.m_mesh.uv = this.m_textInfo.meshInfo[0].uvs0;
              this.m_mesh.uv2 = this.m_textInfo.meshInfo[0].uvs2;
              this.m_mesh.colors32 = this.m_textInfo.meshInfo[0].colors32;
              this.m_mesh.RecalculateBounds();
              for (int index6 = 1; index6 < this.m_textInfo.materialCount; ++index6)
              {
                this.m_textInfo.meshInfo[index6].ClearUnusedVertices();
                if (!((UnityEngine.Object) this.m_subTextObjects[index6] == (UnityEngine.Object) null))
                {
                  this.m_subTextObjects[index6].mesh.vertices = this.m_textInfo.meshInfo[index6].vertices;
                  this.m_subTextObjects[index6].mesh.uv = this.m_textInfo.meshInfo[index6].uvs0;
                  this.m_subTextObjects[index6].mesh.uv2 = this.m_textInfo.meshInfo[index6].uvs2;
                  this.m_subTextObjects[index6].mesh.colors32 = this.m_textInfo.meshInfo[index6].colors32;
                  this.m_subTextObjects[index6].mesh.RecalculateBounds();
                }
              }
            }
            TMPro_EventManager.ON_TEXT_CHANGED((UnityEngine.Object) this);
          }
        }
      }
    }
  }

  protected override Vector3[] GetTextContainerLocalCorners() => this.textContainer.corners;

  private void ClearMesh(bool updateMesh)
  {
    if ((UnityEngine.Object) this.m_textInfo.meshInfo[0].mesh == (UnityEngine.Object) null)
      this.m_textInfo.meshInfo[0].mesh = this.m_mesh;
    this.m_textInfo.ClearMeshInfo(updateMesh);
  }

  private void SetMeshFilters(bool state)
  {
    if ((UnityEngine.Object) this.m_meshFilter != (UnityEngine.Object) null)
      this.m_meshFilter.sharedMesh = !state ? (Mesh) null : this.m_mesh;
    for (int index = 1; index < this.m_subTextObjects.Length && (UnityEngine.Object) this.m_subTextObjects[index] != (UnityEngine.Object) null; ++index)
    {
      if ((UnityEngine.Object) this.m_subTextObjects[index].meshFilter != (UnityEngine.Object) null)
        this.m_subTextObjects[index].meshFilter.sharedMesh = !state ? (Mesh) null : this.m_subTextObjects[index].mesh;
    }
  }

  protected override void SetActiveSubMeshes(bool state)
  {
    for (int index = 1; index < this.m_subTextObjects.Length && (UnityEngine.Object) this.m_subTextObjects[index] != (UnityEngine.Object) null; ++index)
    {
      if (this.m_subTextObjects[index].enabled != state)
        this.m_subTextObjects[index].enabled = state;
    }
  }

  protected override Bounds GetCompoundBounds()
  {
    Bounds bounds1 = this.m_mesh.bounds;
    Vector2 min = (Vector2) bounds1.min;
    Vector2 max = (Vector2) bounds1.max;
    for (int index = 1; index < this.m_subTextObjects.Length && (UnityEngine.Object) this.m_subTextObjects[index] != (UnityEngine.Object) null; ++index)
    {
      Bounds bounds2 = this.m_subTextObjects[index].mesh.bounds;
      min.x = (double) min.x < (double) bounds2.min.x ? min.x : bounds2.min.x;
      min.y = (double) min.y < (double) bounds2.min.y ? min.y : bounds2.min.y;
      max.x = (double) max.x > (double) bounds2.max.x ? max.x : bounds2.max.x;
      max.y = (double) max.y > (double) bounds2.max.y ? max.y : bounds2.max.y;
    }
    return new Bounds((Vector3) ((min + max) / 2f), (Vector3) (max - min));
  }

  private void UpdateSDFScale(float lossyScale)
  {
    for (int index = 0; index < this.m_textInfo.characterCount; ++index)
    {
      if (this.m_textInfo.characterInfo[index].isVisible && this.m_textInfo.characterInfo[index].elementType == TMP_TextElementType.Character)
      {
        float num = (float) ((double) lossyScale * (double) this.m_textInfo.characterInfo[index].scale * (1.0 - (double) this.m_charWidthAdjDelta));
        if (!this.m_textInfo.characterInfo[index].isUsingAlternateTypeface && (this.m_textInfo.characterInfo[index].style & FontStyles.Bold) == FontStyles.Bold)
          num *= -1f;
        int materialReferenceIndex = this.m_textInfo.characterInfo[index].materialReferenceIndex;
        int vertexIndex = this.m_textInfo.characterInfo[index].vertexIndex;
        this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexIndex].y = num;
        this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexIndex + 1].y = num;
        this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexIndex + 2].y = num;
        this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexIndex + 3].y = num;
      }
    }
    for (int index = 0; index < this.m_textInfo.meshInfo.Length; ++index)
    {
      if (index == 0)
        this.m_mesh.uv2 = this.m_textInfo.meshInfo[0].uvs2;
      else
        this.m_subTextObjects[index].mesh.uv2 = this.m_textInfo.meshInfo[index].uvs2;
    }
  }

  protected override void AdjustLineOffset(int startIndex, int endIndex, float offset)
  {
    Vector3 vector3 = new Vector3(0.0f, offset, 0.0f);
    for (int index = startIndex; index <= endIndex; ++index)
    {
      this.m_textInfo.characterInfo[index].bottomLeft -= vector3;
      this.m_textInfo.characterInfo[index].topLeft -= vector3;
      this.m_textInfo.characterInfo[index].topRight -= vector3;
      this.m_textInfo.characterInfo[index].bottomRight -= vector3;
      this.m_textInfo.characterInfo[index].descender -= vector3.y;
      this.m_textInfo.characterInfo[index].baseLine -= vector3.y;
      this.m_textInfo.characterInfo[index].ascender -= vector3.y;
      if (this.m_textInfo.characterInfo[index].isVisible)
      {
        this.m_textInfo.characterInfo[index].vertex_BL.position -= vector3;
        this.m_textInfo.characterInfo[index].vertex_TL.position -= vector3;
        this.m_textInfo.characterInfo[index].vertex_TR.position -= vector3;
        this.m_textInfo.characterInfo[index].vertex_BR.position -= vector3;
      }
    }
  }

  [Obsolete("The length of the line is now controlled by the size of the text container and margins.")]
  public float lineLength
  {
    get => this.m_lineLength;
    set => Debug.Log((object) "lineLength set called.");
  }

  [Obsolete("The length of the line is now controlled by the size of the text container and margins.")]
  public TMP_Compatibility.AnchorPositions anchor
  {
    get => this.m_anchor;
    set => this.m_anchor = value;
  }

  public override Vector4 margin
  {
    get => this.m_margin;
    set
    {
      if (this.m_margin == value)
        return;
      this.m_margin = value;
      this.textContainer.margins = this.m_margin;
      this.ComputeMarginSize();
      this.m_havePropertiesChanged = true;
      this.SetVerticesDirty();
    }
  }

  public int sortingLayerID
  {
    get => this.m_renderer.sortingLayerID;
    set => this.m_renderer.sortingLayerID = value;
  }

  public int sortingOrder
  {
    get => this.m_renderer.sortingOrder;
    set => this.m_renderer.sortingOrder = value;
  }

  public override bool autoSizeTextContainer
  {
    get => this.m_autoSizeTextContainer;
    set
    {
      if (this.m_autoSizeTextContainer == value)
        return;
      this.m_autoSizeTextContainer = value;
      if (!this.m_autoSizeTextContainer)
        return;
      TMP_UpdateManager.RegisterTextElementForLayoutRebuild((TMP_Text) this);
      this.SetLayoutDirty();
    }
  }

  public TextContainer textContainer
  {
    get
    {
      if ((UnityEngine.Object) this.m_textContainer == (UnityEngine.Object) null)
        this.m_textContainer = this.GetComponent<TextContainer>();
      return this.m_textContainer;
    }
  }

  public new Transform transform
  {
    get
    {
      if ((UnityEngine.Object) this.m_transform == (UnityEngine.Object) null)
        this.m_transform = this.GetComponent<Transform>();
      return this.m_transform;
    }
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

  public override Mesh mesh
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

  public MaskingTypes maskType
  {
    get => this.m_maskType;
    set
    {
      this.m_maskType = value;
      this.SetMask(this.m_maskType);
    }
  }

  public void SetMask(MaskingTypes type, Vector4 maskCoords)
  {
    this.SetMask(type);
    this.SetMaskCoordinates(maskCoords);
  }

  public void SetMask(MaskingTypes type, Vector4 maskCoords, float softnessX, float softnessY)
  {
    this.SetMask(type);
    this.SetMaskCoordinates(maskCoords, softnessX, softnessY);
  }

  public override void SetVerticesDirty()
  {
    if (this.m_verticesAlreadyDirty || (UnityEngine.Object) this == (UnityEngine.Object) null || !this.IsActive())
      return;
    TMP_UpdateManager.RegisterTextElementForGraphicRebuild((TMP_Text) this);
    this.m_verticesAlreadyDirty = true;
  }

  public override void SetLayoutDirty()
  {
    if (this.m_layoutAlreadyDirty || (UnityEngine.Object) this == (UnityEngine.Object) null || !this.IsActive())
      return;
    this.m_layoutAlreadyDirty = true;
    this.m_isLayoutDirty = true;
  }

  public override void SetMaterialDirty() => this.UpdateMaterial();

  public override void SetAllDirty()
  {
    this.SetLayoutDirty();
    this.SetVerticesDirty();
    this.SetMaterialDirty();
  }

  public override void Rebuild(CanvasUpdate update)
  {
    if ((UnityEngine.Object) this == (UnityEngine.Object) null)
      return;
    switch (update)
    {
      case CanvasUpdate.Prelayout:
        if (!this.m_autoSizeTextContainer)
          break;
        this.CalculateLayoutInputHorizontal();
        if (this.m_textContainer.isDefaultWidth)
          this.m_textContainer.width = this.m_preferredWidth;
        this.CalculateLayoutInputVertical();
        if (!this.m_textContainer.isDefaultHeight)
          break;
        this.m_textContainer.height = this.m_preferredHeight;
        break;
      case CanvasUpdate.PreRender:
        this.OnPreRenderObject();
        this.m_verticesAlreadyDirty = false;
        this.m_layoutAlreadyDirty = false;
        if (!this.m_isMaterialDirty)
          break;
        this.UpdateMaterial();
        this.m_isMaterialDirty = false;
        break;
    }
  }

  protected override void UpdateMaterial()
  {
    if ((UnityEngine.Object) this.m_renderer == (UnityEngine.Object) null)
      this.m_renderer = this.renderer;
    this.m_renderer.sharedMaterial = this.m_sharedMaterial;
  }

  public override void UpdateMeshPadding()
  {
    this.m_padding = ShaderUtilities.GetPadding(this.m_sharedMaterial, this.m_enableExtraPadding, this.m_isUsingBold);
    this.m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(this.m_sharedMaterial);
    this.m_havePropertiesChanged = true;
    this.checkPaddingRequired = false;
    for (int index = 1; index < this.m_textInfo.materialCount; ++index)
      this.m_subTextObjects[index].UpdateMeshPadding(this.m_enableExtraPadding, this.m_isUsingBold);
  }

  public override void ForceMeshUpdate()
  {
    this.m_havePropertiesChanged = true;
    this.OnPreRenderObject();
  }

  public override void ForceMeshUpdate(bool ignoreInactive)
  {
    this.m_havePropertiesChanged = true;
    this.m_ignoreActiveState = true;
    this.OnPreRenderObject();
  }

  public override TMP_TextInfo GetTextInfo(string text)
  {
    this.StringToCharArray(text, ref this.m_char_buffer);
    this.SetArraySizes(this.m_char_buffer);
    this.m_renderMode = TextRenderFlags.DontRender;
    this.ComputeMarginSize();
    this.GenerateTextMesh();
    this.m_renderMode = TextRenderFlags.Render;
    return this.textInfo;
  }

  public override void UpdateGeometry(Mesh mesh, int index) => mesh.RecalculateBounds();

  public override void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
  {
    int materialCount = this.m_textInfo.materialCount;
    for (int index = 0; index < materialCount; ++index)
    {
      Mesh mesh = index != 0 ? this.m_subTextObjects[index].mesh : this.m_mesh;
      if ((flags & TMP_VertexDataUpdateFlags.Vertices) == TMP_VertexDataUpdateFlags.Vertices)
        mesh.vertices = this.m_textInfo.meshInfo[index].vertices;
      if ((flags & TMP_VertexDataUpdateFlags.Uv0) == TMP_VertexDataUpdateFlags.Uv0)
        mesh.uv = this.m_textInfo.meshInfo[index].uvs0;
      if ((flags & TMP_VertexDataUpdateFlags.Uv2) == TMP_VertexDataUpdateFlags.Uv2)
        mesh.uv2 = this.m_textInfo.meshInfo[index].uvs2;
      if ((flags & TMP_VertexDataUpdateFlags.Colors32) == TMP_VertexDataUpdateFlags.Colors32)
        mesh.colors32 = this.m_textInfo.meshInfo[index].colors32;
      mesh.RecalculateBounds();
    }
  }

  public override void UpdateVertexData()
  {
    int materialCount = this.m_textInfo.materialCount;
    for (int index = 0; index < materialCount; ++index)
    {
      Mesh mesh = index != 0 ? this.m_subTextObjects[index].mesh : this.m_mesh;
      mesh.vertices = this.m_textInfo.meshInfo[index].vertices;
      mesh.uv = this.m_textInfo.meshInfo[index].uvs0;
      mesh.uv2 = this.m_textInfo.meshInfo[index].uvs2;
      mesh.colors32 = this.m_textInfo.meshInfo[index].colors32;
      mesh.RecalculateBounds();
    }
  }

  public void UpdateFontAsset() => this.LoadFontAsset();

  public void CalculateLayoutInputHorizontal()
  {
    if (!this.gameObject.activeInHierarchy)
      return;
    this.m_currentAutoSizeMode = this.m_enableAutoSizing;
    if (!this.m_isCalculateSizeRequired && !this.m_rectTransform.hasChanged)
      return;
    this.m_minWidth = 0.0f;
    this.m_flexibleWidth = 0.0f;
    if (this.m_enableAutoSizing)
      this.m_fontSize = this.m_fontSizeMax;
    this.m_marginWidth = TMP_Text.k_LargePositiveFloat;
    this.m_marginHeight = TMP_Text.k_LargePositiveFloat;
    if (this.m_isInputParsingRequired || this.m_isTextTruncated)
      this.ParseInputText();
    this.GenerateTextMesh();
    this.m_renderMode = TextRenderFlags.Render;
    this.ComputeMarginSize();
    this.m_isLayoutDirty = true;
  }

  public void CalculateLayoutInputVertical()
  {
    if (!this.gameObject.activeInHierarchy)
      return;
    if (this.m_isCalculateSizeRequired || this.m_rectTransform.hasChanged)
    {
      this.m_minHeight = 0.0f;
      this.m_flexibleHeight = 0.0f;
      if (this.m_enableAutoSizing)
      {
        this.m_currentAutoSizeMode = true;
        this.m_enableAutoSizing = false;
      }
      this.m_marginHeight = TMP_Text.k_LargePositiveFloat;
      this.GenerateTextMesh();
      this.m_enableAutoSizing = this.m_currentAutoSizeMode;
      this.m_renderMode = TextRenderFlags.Render;
      this.ComputeMarginSize();
      this.m_isLayoutDirty = true;
    }
    this.m_isCalculateSizeRequired = false;
  }
}
