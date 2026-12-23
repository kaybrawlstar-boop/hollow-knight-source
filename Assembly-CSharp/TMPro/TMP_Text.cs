// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_Text
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

#nullable disable
namespace TMPro;

public class TMP_Text : MaskableGraphic
{
  [SerializeField]
  protected string m_text;
  [SerializeField]
  protected bool m_isRightToLeft;
  [SerializeField]
  protected TMP_FontAsset m_fontAsset;
  protected TMP_FontAsset m_currentFontAsset;
  protected bool m_isSDFShader;
  [SerializeField]
  protected Material m_sharedMaterial;
  protected Material m_currentMaterial;
  protected MaterialReference[] m_materialReferences = new MaterialReference[32 /*0x20*/];
  protected Dictionary<int, int> m_materialReferenceIndexLookup = new Dictionary<int, int>();
  protected TMP_XmlTagStack<MaterialReference> m_materialReferenceStack = new TMP_XmlTagStack<MaterialReference>(new MaterialReference[16 /*0x10*/]);
  protected int m_currentMaterialIndex;
  [SerializeField]
  protected Material[] m_fontSharedMaterials;
  [SerializeField]
  protected Material m_fontMaterial;
  [SerializeField]
  protected Material[] m_fontMaterials;
  protected bool m_isMaterialDirty;
  [FormerlySerializedAs("m_fontColor")]
  [SerializeField]
  protected Color32 m_fontColor32 = (Color32) Color.white;
  [SerializeField]
  protected Color m_fontColor = Color.white;
  protected static Color32 s_colorWhite = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  [SerializeField]
  protected bool m_enableVertexGradient;
  [SerializeField]
  protected VertexGradient m_fontColorGradient = new VertexGradient(Color.white);
  [SerializeField]
  protected TMP_ColorGradient m_fontColorGradientPreset;
  protected TMP_SpriteAsset m_spriteAsset;
  [SerializeField]
  protected bool m_tintAllSprites;
  protected bool m_tintSprite;
  protected Color32 m_spriteColor;
  [SerializeField]
  protected bool m_overrideHtmlColors;
  [SerializeField]
  protected Color32 m_faceColor = (Color32) Color.white;
  [SerializeField]
  protected Color32 m_outlineColor = (Color32) Color.black;
  protected float m_outlineWidth;
  [SerializeField]
  protected float m_fontSize = 36f;
  protected float m_currentFontSize;
  [SerializeField]
  protected float m_fontSizeBase = 36f;
  protected TMP_XmlTagStack<float> m_sizeStack = new TMP_XmlTagStack<float>(new float[16 /*0x10*/]);
  [SerializeField]
  protected int m_fontWeight = 400;
  protected int m_fontWeightInternal;
  protected TMP_XmlTagStack<int> m_fontWeightStack = new TMP_XmlTagStack<int>(new int[16 /*0x10*/]);
  [SerializeField]
  protected bool m_enableAutoSizing;
  protected float m_maxFontSize;
  protected float m_minFontSize;
  [SerializeField]
  protected float m_fontSizeMin;
  [SerializeField]
  protected float m_fontSizeMax;
  [SerializeField]
  protected FontStyles m_fontStyle;
  protected FontStyles m_style;
  protected bool m_isUsingBold;
  [SerializeField]
  [FormerlySerializedAs("m_lineJustification")]
  protected TextAlignmentOptions m_textAlignment;
  protected TextAlignmentOptions m_lineJustification;
  protected Vector3[] m_textContainerLocalCorners = new Vector3[4];
  [SerializeField]
  protected float m_characterSpacing;
  protected float m_cSpacing;
  protected float m_monoSpacing;
  [SerializeField]
  protected float m_lineSpacing;
  protected float m_lineSpacingDelta;
  protected float m_lineHeight;
  [SerializeField]
  protected float m_lineSpacingMax;
  [SerializeField]
  protected float m_paragraphSpacing;
  [SerializeField]
  protected float m_charWidthMaxAdj;
  protected float m_charWidthAdjDelta;
  [SerializeField]
  protected bool m_enableWordWrapping;
  protected bool m_isCharacterWrappingEnabled;
  protected bool m_isNonBreakingSpace;
  protected bool m_isIgnoringAlignment;
  [SerializeField]
  protected float m_wordWrappingRatios = 0.4f;
  [SerializeField]
  protected bool m_enableAdaptiveJustification;
  protected float m_adaptiveJustificationThreshold = 10f;
  [SerializeField]
  protected TextOverflowModes m_overflowMode;
  protected bool m_isTextTruncated;
  [SerializeField]
  protected bool m_enableKerning;
  [SerializeField]
  protected bool m_enableExtraPadding;
  [SerializeField]
  protected bool checkPaddingRequired;
  [SerializeField]
  protected bool m_isRichText = true;
  [SerializeField]
  protected bool m_parseCtrlCharacters = true;
  protected bool m_isOverlay;
  [SerializeField]
  protected bool m_isOrthographic;
  [SerializeField]
  protected bool m_isCullingEnabled;
  [SerializeField]
  protected bool m_ignoreCulling = true;
  [SerializeField]
  protected TextureMappingOptions m_horizontalMapping;
  [SerializeField]
  protected TextureMappingOptions m_verticalMapping;
  protected TextRenderFlags m_renderMode = TextRenderFlags.Render;
  protected int m_maxVisibleCharacters = 99999;
  protected int m_maxVisibleWords = 99999;
  protected int m_maxVisibleLines = 99999;
  [SerializeField]
  protected bool m_useMaxVisibleDescender = true;
  [SerializeField]
  protected int m_pageToDisplay = 1;
  protected bool m_isNewPage;
  [SerializeField]
  protected Vector4 m_margin = new Vector4(0.0f, 0.0f, 0.0f, 0.0f);
  protected float m_marginLeft;
  protected float m_marginRight;
  protected float m_marginWidth;
  protected float m_marginHeight;
  protected float m_width = -1f;
  [SerializeField]
  protected TMP_TextInfo m_textInfo;
  [SerializeField]
  protected bool m_havePropertiesChanged;
  [SerializeField]
  protected bool m_isUsingLegacyAnimationComponent;
  protected Transform m_transform;
  protected RectTransform m_rectTransform;
  protected Mesh m_mesh;
  [SerializeField]
  protected bool m_isVolumetricText;
  protected float m_flexibleHeight = -1f;
  protected float m_flexibleWidth = -1f;
  protected float m_minHeight;
  protected float m_minWidth;
  protected float m_preferredWidth;
  protected float m_renderedWidth;
  protected bool m_isPreferredWidthDirty;
  protected float m_preferredHeight;
  protected float m_renderedHeight;
  protected bool m_isPreferredHeightDirty;
  protected bool m_isCalculatingPreferredValues;
  protected int m_layoutPriority;
  protected bool m_isCalculateSizeRequired;
  protected bool m_isLayoutDirty;
  protected bool m_verticesAlreadyDirty;
  protected bool m_layoutAlreadyDirty;
  protected bool m_isAwake;
  [SerializeField]
  protected bool m_isInputParsingRequired;
  [SerializeField]
  protected TMP_Text.TextInputSources m_inputSource;
  protected string old_text;
  protected float old_arg0;
  protected float old_arg1;
  protected float old_arg2;
  protected float m_fontScale;
  protected float m_fontScaleMultiplier;
  protected char[] m_htmlTag = new char[128 /*0x80*/];
  protected XML_TagAttribute[] m_xmlAttribute = new XML_TagAttribute[8];
  protected float tag_LineIndent;
  protected float tag_Indent;
  protected TMP_XmlTagStack<float> m_indentStack = new TMP_XmlTagStack<float>(new float[16 /*0x10*/]);
  protected bool tag_NoParsing;
  protected bool m_isParsingText;
  protected int[] m_char_buffer;
  private TMP_CharacterInfo[] m_internalCharacterInfo;
  protected char[] m_input_CharArray = new char[256 /*0x0100*/];
  private int m_charArray_Length;
  protected int m_totalCharacterCount;
  protected int m_characterCount;
  protected int m_firstCharacterOfLine;
  protected int m_firstVisibleCharacterOfLine;
  protected int m_lastCharacterOfLine;
  protected int m_lastVisibleCharacterOfLine;
  protected int m_lineNumber;
  protected int m_lineVisibleCharacterCount;
  protected int m_pageNumber;
  protected float m_maxAscender;
  protected float m_maxCapHeight;
  protected float m_maxDescender;
  protected float m_maxLineAscender;
  protected float m_maxLineDescender;
  protected float m_startOfLineAscender;
  protected float m_lineOffset;
  protected Extents m_meshExtents;
  protected Color32 m_htmlColor = (Color32) new Color((float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue, 128f);
  protected TMP_XmlTagStack<Color32> m_colorStack = new TMP_XmlTagStack<Color32>(new Color32[16 /*0x10*/]);
  protected float m_tabSpacing;
  protected float m_spacing;
  protected TMP_XmlTagStack<int> m_styleStack = new TMP_XmlTagStack<int>(new int[16 /*0x10*/]);
  protected TMP_XmlTagStack<int> m_actionStack = new TMP_XmlTagStack<int>(new int[16 /*0x10*/]);
  protected float m_padding;
  protected float m_baselineOffset;
  protected float m_xAdvance;
  protected TMP_TextElementType m_textElementType;
  protected TMP_TextElement m_cached_TextElement;
  protected TMP_Glyph m_cached_Underline_GlyphInfo;
  protected TMP_Glyph m_cached_Ellipsis_GlyphInfo;
  protected TMP_SpriteAsset m_defaultSpriteAsset;
  protected TMP_SpriteAsset m_currentSpriteAsset;
  protected int m_spriteCount;
  protected int m_spriteIndex;
  protected InlineGraphicManager m_inlineGraphics;
  protected bool m_ignoreActiveState;
  private readonly float[] k_Power = new float[10]
  {
    0.5f,
    0.05f,
    0.005f,
    0.0005f,
    5E-05f,
    5E-06f,
    5E-07f,
    5E-08f,
    5E-09f,
    5E-10f
  };
  protected static Vector2 k_LargePositiveVector2 = new Vector2((float) int.MaxValue, (float) int.MaxValue);
  protected static Vector2 k_LargeNegativeVector2 = new Vector2((float) int.MinValue, (float) int.MinValue);
  protected static float k_LargePositiveFloat = 32768f;
  protected static float k_LargeNegativeFloat = (float) short.MinValue;
  protected static int k_LargePositiveInt = int.MaxValue;
  protected static int k_LargeNegativeInt = -2147483647 /*0x80000001*/;

  public string text
  {
    get => this.m_text;
    set
    {
      if (this.m_text == value)
        return;
      this.m_text = value;
      this.m_inputSource = TMP_Text.TextInputSources.String;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.m_isInputParsingRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public bool isRightToLeftText
  {
    get => this.m_isRightToLeft;
    set
    {
      if (this.m_isRightToLeft == value)
        return;
      this.m_isRightToLeft = value;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.m_isInputParsingRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public TMP_FontAsset font
  {
    get => this.m_fontAsset;
    set
    {
      if ((UnityEngine.Object) this.m_fontAsset == (UnityEngine.Object) value)
        return;
      this.m_fontAsset = value;
      this.LoadFontAsset();
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.m_isInputParsingRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public virtual Material fontSharedMaterial
  {
    get => this.m_sharedMaterial;
    set
    {
      if ((UnityEngine.Object) this.m_sharedMaterial == (UnityEngine.Object) value)
        return;
      this.SetSharedMaterial(value);
      this.m_havePropertiesChanged = true;
      this.m_isInputParsingRequired = true;
      this.SetVerticesDirty();
      this.SetMaterialDirty();
    }
  }

  public virtual Material[] fontSharedMaterials
  {
    get => this.GetSharedMaterials();
    set
    {
      this.SetSharedMaterials(value);
      this.m_havePropertiesChanged = true;
      this.m_isInputParsingRequired = true;
      this.SetVerticesDirty();
      this.SetMaterialDirty();
    }
  }

  public Material fontMaterial
  {
    get => this.GetMaterial(this.m_sharedMaterial);
    set
    {
      if ((UnityEngine.Object) this.m_sharedMaterial != (UnityEngine.Object) null && this.m_sharedMaterial.GetInstanceID() == value.GetInstanceID())
        return;
      this.m_sharedMaterial = value;
      this.m_padding = this.GetPaddingForMaterial();
      this.m_havePropertiesChanged = true;
      this.m_isInputParsingRequired = true;
      this.SetVerticesDirty();
      this.SetMaterialDirty();
    }
  }

  public virtual Material[] fontMaterials
  {
    get => this.GetMaterials(this.m_fontSharedMaterials);
    set
    {
      this.SetSharedMaterials(value);
      this.m_havePropertiesChanged = true;
      this.m_isInputParsingRequired = true;
      this.SetVerticesDirty();
      this.SetMaterialDirty();
    }
  }

  public override Color color
  {
    get => this.m_fontColor;
    set
    {
      if (this.m_fontColor == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_fontColor = value;
      this.SetVerticesDirty();
    }
  }

  public float alpha
  {
    get => this.m_fontColor.a;
    set
    {
      if ((double) this.m_fontColor.a == (double) value)
        return;
      this.m_fontColor.a = value;
      this.m_havePropertiesChanged = true;
      this.SetVerticesDirty();
    }
  }

  public bool enableVertexGradient
  {
    get => this.m_enableVertexGradient;
    set
    {
      if (this.m_enableVertexGradient == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_enableVertexGradient = value;
      this.SetVerticesDirty();
    }
  }

  public VertexGradient colorGradient
  {
    get => this.m_fontColorGradient;
    set
    {
      this.m_havePropertiesChanged = true;
      this.m_fontColorGradient = value;
      this.SetVerticesDirty();
    }
  }

  public TMP_ColorGradient colorGradientPreset
  {
    get => this.m_fontColorGradientPreset;
    set
    {
      this.m_havePropertiesChanged = true;
      this.m_fontColorGradientPreset = value;
      this.SetVerticesDirty();
    }
  }

  public TMP_SpriteAsset spriteAsset
  {
    get => this.m_spriteAsset;
    set => this.m_spriteAsset = value;
  }

  public bool tintAllSprites
  {
    get => this.m_tintAllSprites;
    set
    {
      if (this.m_tintAllSprites == value)
        return;
      this.m_tintAllSprites = value;
      this.m_havePropertiesChanged = true;
      this.SetVerticesDirty();
    }
  }

  public bool overrideColorTags
  {
    get => this.m_overrideHtmlColors;
    set
    {
      if (this.m_overrideHtmlColors == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_overrideHtmlColors = value;
      this.SetVerticesDirty();
    }
  }

  public Color32 faceColor
  {
    get
    {
      if ((UnityEngine.Object) this.m_sharedMaterial == (UnityEngine.Object) null)
        return this.m_faceColor;
      this.m_faceColor = (Color32) this.m_sharedMaterial.GetColor(ShaderUtilities.ID_FaceColor);
      return this.m_faceColor;
    }
    set
    {
      if (this.m_faceColor.Compare(value))
        return;
      this.SetFaceColor(value);
      this.m_havePropertiesChanged = true;
      this.m_faceColor = value;
      this.SetVerticesDirty();
      this.SetMaterialDirty();
    }
  }

  public Color32 outlineColor
  {
    get
    {
      if ((UnityEngine.Object) this.m_sharedMaterial == (UnityEngine.Object) null)
        return this.m_outlineColor;
      this.m_outlineColor = (Color32) this.m_sharedMaterial.GetColor(ShaderUtilities.ID_OutlineColor);
      return this.m_outlineColor;
    }
    set
    {
      if (this.m_outlineColor.Compare(value))
        return;
      this.SetOutlineColor(value);
      this.m_havePropertiesChanged = true;
      this.m_outlineColor = value;
      this.SetVerticesDirty();
    }
  }

  public float outlineWidth
  {
    get
    {
      if ((UnityEngine.Object) this.m_sharedMaterial == (UnityEngine.Object) null)
        return this.m_outlineWidth;
      this.m_outlineWidth = this.m_sharedMaterial.GetFloat(ShaderUtilities.ID_OutlineWidth);
      return this.m_outlineWidth;
    }
    set
    {
      if ((double) this.m_outlineWidth == (double) value)
        return;
      this.SetOutlineThickness(value);
      this.m_havePropertiesChanged = true;
      this.m_outlineWidth = value;
      this.SetVerticesDirty();
    }
  }

  public float fontSize
  {
    get => this.m_fontSize;
    set
    {
      if ((double) this.m_fontSize == (double) value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
      this.m_fontSize = value;
      if (this.m_enableAutoSizing)
        return;
      this.m_fontSizeBase = this.m_fontSize;
    }
  }

  public float fontScale => this.m_fontScale;

  public int fontWeight
  {
    get => this.m_fontWeight;
    set
    {
      if (this.m_fontWeight == value)
        return;
      this.m_fontWeight = value;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public float pixelsPerUnit
  {
    get
    {
      Canvas canvas = this.canvas;
      if (!(bool) (UnityEngine.Object) canvas)
        return 1f;
      if (!(bool) (UnityEngine.Object) this.font)
        return canvas.scaleFactor;
      return (UnityEngine.Object) this.m_currentFontAsset == (UnityEngine.Object) null || (double) this.m_currentFontAsset.fontInfo.PointSize <= 0.0 || (double) this.m_fontSize <= 0.0 ? 1f : this.m_fontSize / this.m_currentFontAsset.fontInfo.PointSize;
    }
  }

  public bool enableAutoSizing
  {
    get => this.m_enableAutoSizing;
    set
    {
      if (this.m_enableAutoSizing == value)
        return;
      this.m_enableAutoSizing = value;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public float fontSizeMin
  {
    get => this.m_fontSizeMin;
    set
    {
      if ((double) this.m_fontSizeMin == (double) value)
        return;
      this.m_fontSizeMin = value;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public float fontSizeMax
  {
    get => this.m_fontSizeMax;
    set
    {
      if ((double) this.m_fontSizeMax == (double) value)
        return;
      this.m_fontSizeMax = value;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public FontStyles fontStyle
  {
    get => this.m_fontStyle;
    set
    {
      if (this.m_fontStyle == value)
        return;
      this.m_fontStyle = value;
      this.m_havePropertiesChanged = true;
      this.checkPaddingRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public bool isUsingBold => this.m_isUsingBold;

  public TextAlignmentOptions alignment
  {
    get => this.m_textAlignment;
    set
    {
      if (this.m_textAlignment == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_textAlignment = value;
      this.SetVerticesDirty();
    }
  }

  public float characterSpacing
  {
    get => this.m_characterSpacing;
    set
    {
      if ((double) this.m_characterSpacing == (double) value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
      this.m_characterSpacing = value;
    }
  }

  public float lineSpacing
  {
    get => this.m_lineSpacing;
    set
    {
      if ((double) this.m_lineSpacing == (double) value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
      this.m_lineSpacing = value;
    }
  }

  public float paragraphSpacing
  {
    get => this.m_paragraphSpacing;
    set
    {
      if ((double) this.m_paragraphSpacing == (double) value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
      this.m_paragraphSpacing = value;
    }
  }

  public float characterWidthAdjustment
  {
    get => this.m_charWidthMaxAdj;
    set
    {
      if ((double) this.m_charWidthMaxAdj == (double) value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
      this.m_charWidthMaxAdj = value;
    }
  }

  public bool enableWordWrapping
  {
    get => this.m_enableWordWrapping;
    set
    {
      if (this.m_enableWordWrapping == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isInputParsingRequired = true;
      this.m_isCalculateSizeRequired = true;
      this.m_enableWordWrapping = value;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public float wordWrappingRatios
  {
    get => this.m_wordWrappingRatios;
    set
    {
      if ((double) this.m_wordWrappingRatios == (double) value)
        return;
      this.m_wordWrappingRatios = value;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public bool enableAdaptiveJustification
  {
    get => this.m_enableAdaptiveJustification;
    set
    {
      if (this.m_enableAdaptiveJustification == value)
        return;
      this.m_enableAdaptiveJustification = value;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public TextOverflowModes OverflowMode
  {
    get => this.m_overflowMode;
    set
    {
      if (this.m_overflowMode == value)
        return;
      this.m_overflowMode = value;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public bool enableKerning
  {
    get => this.m_enableKerning;
    set
    {
      if (this.m_enableKerning == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
      this.m_enableKerning = value;
    }
  }

  public bool extraPadding
  {
    get => this.m_enableExtraPadding;
    set
    {
      if (this.m_enableExtraPadding == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_enableExtraPadding = value;
      this.UpdateMeshPadding();
      this.SetVerticesDirty();
    }
  }

  public bool richText
  {
    get => this.m_isRichText;
    set
    {
      if (this.m_isRichText == value)
        return;
      this.m_isRichText = value;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
      this.m_isInputParsingRequired = true;
    }
  }

  public bool parseCtrlCharacters
  {
    get => this.m_parseCtrlCharacters;
    set
    {
      if (this.m_parseCtrlCharacters == value)
        return;
      this.m_parseCtrlCharacters = value;
      this.m_havePropertiesChanged = true;
      this.m_isCalculateSizeRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
      this.m_isInputParsingRequired = true;
    }
  }

  public bool isOverlay
  {
    get => this.m_isOverlay;
    set
    {
      if (this.m_isOverlay == value)
        return;
      this.m_isOverlay = value;
      this.SetShaderDepth();
      this.m_havePropertiesChanged = true;
      this.SetVerticesDirty();
    }
  }

  public bool isOrthographic
  {
    get => this.m_isOrthographic;
    set
    {
      if (this.m_isOrthographic == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isOrthographic = value;
      this.SetVerticesDirty();
    }
  }

  public bool enableCulling
  {
    get => this.m_isCullingEnabled;
    set
    {
      if (this.m_isCullingEnabled == value)
        return;
      this.m_isCullingEnabled = value;
      this.SetCulling();
      this.m_havePropertiesChanged = true;
    }
  }

  public bool ignoreVisibility
  {
    get => this.m_ignoreCulling;
    set
    {
      if (this.m_ignoreCulling == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_ignoreCulling = value;
    }
  }

  public TextureMappingOptions horizontalMapping
  {
    get => this.m_horizontalMapping;
    set
    {
      if (this.m_horizontalMapping == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_horizontalMapping = value;
      this.SetVerticesDirty();
    }
  }

  public TextureMappingOptions verticalMapping
  {
    get => this.m_verticalMapping;
    set
    {
      if (this.m_verticalMapping == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_verticalMapping = value;
      this.SetVerticesDirty();
    }
  }

  public TextRenderFlags renderMode
  {
    get => this.m_renderMode;
    set
    {
      if (this.m_renderMode == value)
        return;
      this.m_renderMode = value;
      this.m_havePropertiesChanged = true;
    }
  }

  public int maxVisibleCharacters
  {
    get => this.m_maxVisibleCharacters;
    set
    {
      if (this.m_maxVisibleCharacters == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_maxVisibleCharacters = value;
      this.SetVerticesDirty();
    }
  }

  public int maxVisibleWords
  {
    get => this.m_maxVisibleWords;
    set
    {
      if (this.m_maxVisibleWords == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_maxVisibleWords = value;
      this.SetVerticesDirty();
    }
  }

  public int maxVisibleLines
  {
    get => this.m_maxVisibleLines;
    set
    {
      if (this.m_maxVisibleLines == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isInputParsingRequired = true;
      this.m_maxVisibleLines = value;
      this.SetVerticesDirty();
    }
  }

  public bool useMaxVisibleDescender
  {
    get => this.m_useMaxVisibleDescender;
    set
    {
      if (this.m_useMaxVisibleDescender == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_isInputParsingRequired = true;
      this.SetVerticesDirty();
    }
  }

  public int pageToDisplay
  {
    get => this.m_pageToDisplay;
    set
    {
      if (this.m_pageToDisplay == value)
        return;
      this.m_havePropertiesChanged = true;
      this.m_pageToDisplay = value;
      this.SetVerticesDirty();
    }
  }

  public virtual Vector4 margin
  {
    get => this.m_margin;
    set
    {
      if (this.m_margin == value)
        return;
      this.m_margin = value;
      this.ComputeMarginSize();
      this.m_havePropertiesChanged = true;
      this.SetVerticesDirty();
    }
  }

  public TMP_TextInfo textInfo => this.m_textInfo;

  public bool havePropertiesChanged
  {
    get => this.m_havePropertiesChanged;
    set
    {
      if (this.m_havePropertiesChanged == value)
        return;
      this.m_havePropertiesChanged = value;
      this.m_isInputParsingRequired = true;
      this.SetAllDirty();
    }
  }

  public bool isUsingLegacyAnimationComponent
  {
    get => this.m_isUsingLegacyAnimationComponent;
    set => this.m_isUsingLegacyAnimationComponent = value;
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

  public new RectTransform rectTransform
  {
    get
    {
      if ((UnityEngine.Object) this.m_rectTransform == (UnityEngine.Object) null)
        this.m_rectTransform = this.GetComponent<RectTransform>();
      return this.m_rectTransform;
    }
  }

  public virtual bool autoSizeTextContainer { get; set; }

  public virtual Mesh mesh => this.m_mesh;

  public bool isVolumetricText
  {
    get => this.m_isVolumetricText;
    set
    {
      if (this.m_isVolumetricText == value)
        return;
      this.m_havePropertiesChanged = value;
      this.m_textInfo.ResetVertexLayout(value);
      this.m_isInputParsingRequired = true;
      this.SetVerticesDirty();
      this.SetLayoutDirty();
    }
  }

  public Bounds bounds
  {
    get => (UnityEngine.Object) this.m_mesh == (UnityEngine.Object) null ? new Bounds() : this.GetCompoundBounds();
  }

  public Bounds textBounds => this.m_textInfo == null ? new Bounds() : this.GetTextBounds();

  public float flexibleHeight => this.m_flexibleHeight;

  public float flexibleWidth => this.m_flexibleWidth;

  public float minHeight => this.m_minHeight;

  public float minWidth => this.m_minWidth;

  public virtual float preferredWidth
  {
    get
    {
      if (!this.m_isPreferredWidthDirty)
        return this.m_preferredWidth;
      this.m_preferredWidth = this.GetPreferredWidth();
      return this.m_preferredWidth;
    }
  }

  public virtual float preferredHeight
  {
    get
    {
      if (!this.m_isPreferredHeightDirty)
        return this.m_preferredHeight;
      this.m_preferredHeight = this.GetPreferredHeight();
      return this.m_preferredHeight;
    }
  }

  public virtual float renderedWidth => this.GetRenderedWidth();

  public virtual float renderedHeight => this.GetRenderedHeight();

  public int layoutPriority => this.m_layoutPriority;

  protected virtual void LoadFontAsset()
  {
  }

  protected virtual void SetSharedMaterial(Material mat)
  {
  }

  protected virtual Material GetMaterial(Material mat) => (Material) null;

  protected virtual void SetFontBaseMaterial(Material mat)
  {
  }

  protected virtual Material[] GetSharedMaterials() => (Material[]) null;

  protected virtual void SetSharedMaterials(Material[] materials)
  {
  }

  protected virtual Material[] GetMaterials(Material[] mats) => (Material[]) null;

  protected virtual Material CreateMaterialInstance(Material source)
  {
    Material materialInstance = new Material(source);
    materialInstance.shaderKeywords = source.shaderKeywords;
    materialInstance.name += " (Instance)";
    return materialInstance;
  }

  protected void SetVertexColorGradient(TMP_ColorGradient gradient)
  {
    if ((UnityEngine.Object) gradient == (UnityEngine.Object) null)
      return;
    this.m_fontColorGradient.bottomLeft = gradient.bottomLeft;
    this.m_fontColorGradient.bottomRight = gradient.bottomRight;
    this.m_fontColorGradient.topLeft = gradient.topLeft;
    this.m_fontColorGradient.topRight = gradient.topRight;
    this.SetVerticesDirty();
  }

  protected virtual void SetFaceColor(Color32 color)
  {
  }

  protected virtual void SetOutlineColor(Color32 color)
  {
  }

  protected virtual void SetOutlineThickness(float thickness)
  {
  }

  protected virtual void SetShaderDepth()
  {
  }

  protected virtual void SetCulling()
  {
  }

  protected virtual float GetPaddingForMaterial() => 0.0f;

  protected virtual float GetPaddingForMaterial(Material mat) => 0.0f;

  protected virtual Vector3[] GetTextContainerLocalCorners() => (Vector3[]) null;

  public virtual void ForceMeshUpdate()
  {
  }

  public virtual void ForceMeshUpdate(bool ignoreActiveState)
  {
  }

  internal void SetTextInternal(string text)
  {
    this.m_text = text;
    this.m_renderMode = TextRenderFlags.DontRender;
    this.m_isInputParsingRequired = true;
    this.ForceMeshUpdate();
    this.m_renderMode = TextRenderFlags.Render;
  }

  public virtual void UpdateGeometry(Mesh mesh, int index)
  {
  }

  public virtual void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
  {
  }

  public virtual void UpdateVertexData()
  {
  }

  public virtual void SetVertices(Vector3[] vertices)
  {
  }

  public virtual void UpdateMeshPadding()
  {
  }

  public new void CrossFadeColor(
    Color targetColor,
    float duration,
    bool ignoreTimeScale,
    bool useAlpha)
  {
    base.CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
    this.InternalCrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
  }

  public new void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
  {
    base.CrossFadeAlpha(alpha, duration, ignoreTimeScale);
    this.InternalCrossFadeAlpha(alpha, duration, ignoreTimeScale);
  }

  protected virtual void InternalCrossFadeColor(
    Color targetColor,
    float duration,
    bool ignoreTimeScale,
    bool useAlpha)
  {
  }

  protected virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
  {
  }

  protected void ParseInputText()
  {
    this.m_isInputParsingRequired = false;
    switch (this.m_inputSource)
    {
      case TMP_Text.TextInputSources.Text:
      case TMP_Text.TextInputSources.String:
        this.StringToCharArray(this.m_text, ref this.m_char_buffer);
        break;
      case TMP_Text.TextInputSources.SetText:
        this.SetTextArrayToCharArray(this.m_input_CharArray, ref this.m_char_buffer);
        break;
    }
    this.SetArraySizes(this.m_char_buffer);
  }

  public void SetText(string text)
  {
    this.m_inputSource = TMP_Text.TextInputSources.SetCharArray;
    this.StringToCharArray(text, ref this.m_char_buffer);
    this.m_isInputParsingRequired = true;
    this.m_havePropertiesChanged = true;
    this.m_isCalculateSizeRequired = true;
    this.SetVerticesDirty();
    this.SetLayoutDirty();
  }

  public void SetText(string text, float arg0)
  {
    this.SetText(text, arg0, (float) byte.MaxValue, (float) byte.MaxValue);
  }

  public void SetText(string text, float arg0, float arg1)
  {
    this.SetText(text, arg0, arg1, (float) byte.MaxValue);
  }

  public void SetText(string text, float arg0, float arg1, float arg2)
  {
    if (text == this.old_text && (double) arg0 == (double) this.old_arg0 && (double) arg1 == (double) this.old_arg1 && (double) arg2 == (double) this.old_arg2)
      return;
    this.old_text = text;
    this.old_arg1 = (float) byte.MaxValue;
    this.old_arg2 = (float) byte.MaxValue;
    int precision = 0;
    int index1 = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      char ch = text[index2];
      if (ch == '{')
      {
        if (text[index2 + 2] == ':')
          precision = (int) text[index2 + 3] - 48 /*0x30*/;
        switch (text[index2 + 1])
        {
          case '0':
            this.old_arg0 = arg0;
            this.AddFloatToCharArray(arg0, ref index1, precision);
            break;
          case '1':
            this.old_arg1 = arg1;
            this.AddFloatToCharArray(arg1, ref index1, precision);
            break;
          case '2':
            this.old_arg2 = arg2;
            this.AddFloatToCharArray(arg2, ref index1, precision);
            break;
        }
        if (text[index2 + 2] == ':')
          index2 += 4;
        else
          index2 += 2;
      }
      else
      {
        this.m_input_CharArray[index1] = ch;
        ++index1;
      }
    }
    this.m_input_CharArray[index1] = char.MinValue;
    this.m_charArray_Length = index1;
    this.m_inputSource = TMP_Text.TextInputSources.SetText;
    this.m_isInputParsingRequired = true;
    this.m_havePropertiesChanged = true;
    this.m_isCalculateSizeRequired = true;
    this.SetVerticesDirty();
    this.SetLayoutDirty();
  }

  public void SetText(StringBuilder text)
  {
    this.m_inputSource = TMP_Text.TextInputSources.SetCharArray;
    this.StringBuilderToIntArray(text, ref this.m_char_buffer);
    this.m_isInputParsingRequired = true;
    this.m_havePropertiesChanged = true;
    this.m_isCalculateSizeRequired = true;
    this.SetVerticesDirty();
    this.SetLayoutDirty();
  }

  public void SetCharArray(char[] charArray)
  {
    if (charArray == null || charArray.Length == 0)
      return;
    if (this.m_char_buffer.Length <= charArray.Length)
      this.m_char_buffer = new int[Mathf.NextPowerOfTwo(charArray.Length + 1)];
    int index1 = 0;
    for (int index2 = 0; index2 < charArray.Length; ++index2)
    {
      if (charArray[index2] == '\\' && index2 < charArray.Length - 1)
      {
        switch (charArray[index2 + 1])
        {
          case 'n':
            this.m_char_buffer[index1] = 10;
            ++index2;
            ++index1;
            continue;
          case 'r':
            this.m_char_buffer[index1] = 13;
            ++index2;
            ++index1;
            continue;
          case 't':
            this.m_char_buffer[index1] = 9;
            ++index2;
            ++index1;
            continue;
        }
      }
      this.m_char_buffer[index1] = (int) charArray[index2];
      ++index1;
    }
    this.m_char_buffer[index1] = 0;
    this.m_inputSource = TMP_Text.TextInputSources.SetCharArray;
    this.m_havePropertiesChanged = true;
    this.m_isInputParsingRequired = true;
  }

  protected void SetTextArrayToCharArray(char[] charArray, ref int[] charBuffer)
  {
    if (charArray == null || this.m_charArray_Length == 0)
      return;
    if (charBuffer.Length <= this.m_charArray_Length)
    {
      int length = this.m_charArray_Length > 1024 /*0x0400*/ ? this.m_charArray_Length + 256 /*0x0100*/ : Mathf.NextPowerOfTwo(this.m_charArray_Length + 1);
      charBuffer = new int[length];
    }
    int index1 = 0;
    for (int index2 = 0; index2 < this.m_charArray_Length; ++index2)
    {
      if (char.IsHighSurrogate(charArray[index2]) && char.IsLowSurrogate(charArray[index2 + 1]))
      {
        charBuffer[index1] = char.ConvertToUtf32(charArray[index2], charArray[index2 + 1]);
        ++index2;
        ++index1;
      }
      else
      {
        charBuffer[index1] = (int) charArray[index2];
        ++index1;
      }
    }
    charBuffer[index1] = 0;
  }

  protected void StringToCharArray(string text, ref int[] chars)
  {
    if (text == null)
    {
      chars[0] = 0;
    }
    else
    {
      if (chars == null || chars.Length <= text.Length)
      {
        int length = text.Length > 1024 /*0x0400*/ ? text.Length + 256 /*0x0100*/ : Mathf.NextPowerOfTwo(text.Length + 1);
        chars = new int[length];
      }
      int index1 = 0;
      for (int index2 = 0; index2 < text.Length; ++index2)
      {
        if (this.m_inputSource == TMP_Text.TextInputSources.Text && text[index2] == '\\' && text.Length > index2 + 1)
        {
          switch (text[index2 + 1])
          {
            case 'U':
              if (text.Length > index2 + 9)
              {
                chars[index1] = this.GetUTF32(index2 + 2);
                index2 += 9;
                ++index1;
                continue;
              }
              break;
            case '\\':
              if (this.m_parseCtrlCharacters && text.Length > index2 + 2)
              {
                chars[index1] = (int) text[index2 + 1];
                chars[index1 + 1] = (int) text[index2 + 2];
                index2 += 2;
                index1 += 2;
                continue;
              }
              break;
            case 'n':
              if (this.m_parseCtrlCharacters)
              {
                chars[index1] = 10;
                ++index2;
                ++index1;
                continue;
              }
              break;
            case 'r':
              if (this.m_parseCtrlCharacters)
              {
                chars[index1] = 13;
                ++index2;
                ++index1;
                continue;
              }
              break;
            case 't':
              if (this.m_parseCtrlCharacters)
              {
                chars[index1] = 9;
                ++index2;
                ++index1;
                continue;
              }
              break;
            case 'u':
              if (text.Length > index2 + 5)
              {
                chars[index1] = (int) (ushort) this.GetUTF16(index2 + 2);
                index2 += 5;
                ++index1;
                continue;
              }
              break;
          }
        }
        if (char.IsHighSurrogate(text[index2]) && char.IsLowSurrogate(text[index2 + 1]))
        {
          chars[index1] = char.ConvertToUtf32(text[index2], text[index2 + 1]);
          ++index2;
          ++index1;
        }
        else
        {
          chars[index1] = (int) text[index2];
          ++index1;
        }
      }
      chars[index1] = 0;
    }
  }

  protected void StringBuilderToIntArray(StringBuilder text, ref int[] chars)
  {
    if (text == null)
    {
      chars[0] = 0;
    }
    else
    {
      if (chars == null || chars.Length <= text.Length)
      {
        int length = text.Length > 1024 /*0x0400*/ ? text.Length + 256 /*0x0100*/ : Mathf.NextPowerOfTwo(text.Length + 1);
        chars = new int[length];
      }
      int index1 = 0;
      for (int index2 = 0; index2 < text.Length; ++index2)
      {
        if (this.m_parseCtrlCharacters && text[index2] == '\\' && text.Length > index2 + 1)
        {
          switch (text[index2 + 1])
          {
            case 'U':
              if (text.Length > index2 + 9)
              {
                chars[index1] = this.GetUTF32(index2 + 2);
                index2 += 9;
                ++index1;
                continue;
              }
              break;
            case '\\':
              if (text.Length > index2 + 2)
              {
                chars[index1] = (int) text[index2 + 1];
                chars[index1 + 1] = (int) text[index2 + 2];
                index2 += 2;
                index1 += 2;
                continue;
              }
              break;
            case 'n':
              chars[index1] = 10;
              ++index2;
              ++index1;
              continue;
            case 'r':
              chars[index1] = 13;
              ++index2;
              ++index1;
              continue;
            case 't':
              chars[index1] = 9;
              ++index2;
              ++index1;
              continue;
            case 'u':
              if (text.Length > index2 + 5)
              {
                chars[index1] = (int) (ushort) this.GetUTF16(index2 + 2);
                index2 += 5;
                ++index1;
                continue;
              }
              break;
          }
        }
        if (char.IsHighSurrogate(text[index2]) && char.IsLowSurrogate(text[index2 + 1]))
        {
          chars[index1] = char.ConvertToUtf32(text[index2], text[index2 + 1]);
          ++index2;
          ++index1;
        }
        else
        {
          chars[index1] = (int) text[index2];
          ++index1;
        }
      }
      chars[index1] = 0;
    }
  }

  protected void AddFloatToCharArray(float number, ref int index, int precision)
  {
    if ((double) number < 0.0)
    {
      this.m_input_CharArray[index++] = '-';
      number = -number;
    }
    number += this.k_Power[Mathf.Min(9, precision)];
    int number1 = (int) number;
    this.AddIntToCharArray(number1, ref index, precision);
    if (precision <= 0)
      return;
    this.m_input_CharArray[index++] = '.';
    number -= (float) number1;
    for (int index1 = 0; index1 < precision; ++index1)
    {
      number *= 10f;
      int num = (int) number;
      this.m_input_CharArray[index++] = (char) (num + 48 /*0x30*/);
      number -= (float) num;
    }
  }

  protected void AddIntToCharArray(int number, ref int index, int precision)
  {
    if (number < 0)
    {
      this.m_input_CharArray[index++] = '-';
      number = -number;
    }
    int index1 = index;
    do
    {
      this.m_input_CharArray[index1++] = (char) (number % 10 + 48 /*0x30*/);
      number /= 10;
    }
    while (number > 0);
    int num = index1;
    while (index + 1 < index1)
    {
      --index1;
      char inputChar = this.m_input_CharArray[index];
      this.m_input_CharArray[index] = this.m_input_CharArray[index1];
      this.m_input_CharArray[index1] = inputChar;
      ++index;
    }
    index = num;
  }

  protected virtual int SetArraySizes(int[] chars) => 0;

  protected virtual void GenerateTextMesh()
  {
  }

  public Vector2 GetPreferredValues()
  {
    if (this.m_isInputParsingRequired || this.m_isTextTruncated)
    {
      this.m_isCalculatingPreferredValues = true;
      this.ParseInputText();
    }
    return new Vector2(this.GetPreferredWidth(), this.GetPreferredHeight());
  }

  public Vector2 GetPreferredValues(float width, float height)
  {
    if (this.m_isInputParsingRequired || this.m_isTextTruncated)
    {
      this.m_isCalculatingPreferredValues = true;
      this.ParseInputText();
    }
    Vector2 margin = new Vector2(width, height);
    return new Vector2(this.GetPreferredWidth(margin), this.GetPreferredHeight(margin));
  }

  public Vector2 GetPreferredValues(string text)
  {
    this.m_isCalculatingPreferredValues = true;
    this.StringToCharArray(text, ref this.m_char_buffer);
    this.SetArraySizes(this.m_char_buffer);
    Vector2 largePositiveVector2 = TMP_Text.k_LargePositiveVector2;
    return new Vector2(this.GetPreferredWidth(largePositiveVector2), this.GetPreferredHeight(largePositiveVector2));
  }

  public Vector2 GetPreferredValues(string text, float width, float height)
  {
    this.m_isCalculatingPreferredValues = true;
    this.StringToCharArray(text, ref this.m_char_buffer);
    this.SetArraySizes(this.m_char_buffer);
    Vector2 margin = new Vector2(width, height);
    return new Vector2(this.GetPreferredWidth(margin), this.GetPreferredHeight(margin));
  }

  protected float GetPreferredWidth()
  {
    float defaultFontSize = this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize;
    Vector2 largePositiveVector2 = TMP_Text.k_LargePositiveVector2;
    if (this.m_isInputParsingRequired || this.m_isTextTruncated)
    {
      this.m_isCalculatingPreferredValues = true;
      this.ParseInputText();
    }
    double x = (double) this.CalculatePreferredValues(defaultFontSize, largePositiveVector2).x;
    this.m_isPreferredWidthDirty = false;
    return (float) x;
  }

  protected float GetPreferredWidth(Vector2 margin)
  {
    return this.CalculatePreferredValues(this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize, margin).x;
  }

  protected float GetPreferredHeight()
  {
    float defaultFontSize = this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize;
    Vector2 marginSize = new Vector2((double) this.m_marginWidth != 0.0 ? this.m_marginWidth : TMP_Text.k_LargePositiveFloat, TMP_Text.k_LargePositiveFloat);
    if (this.m_isInputParsingRequired || this.m_isTextTruncated)
    {
      this.m_isCalculatingPreferredValues = true;
      this.ParseInputText();
    }
    double y = (double) this.CalculatePreferredValues(defaultFontSize, marginSize).y;
    this.m_isPreferredHeightDirty = false;
    return (float) y;
  }

  protected float GetPreferredHeight(Vector2 margin)
  {
    return this.CalculatePreferredValues(this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize, margin).y;
  }

  public Vector2 GetRenderedValues() => (Vector2) this.GetTextBounds().size;

  protected float GetRenderedWidth() => this.GetRenderedValues().x;

  protected float GetRenderedHeight() => this.GetRenderedValues().y;

  protected virtual Vector2 CalculatePreferredValues(float defaultFontSize, Vector2 marginSize)
  {
    if ((UnityEngine.Object) this.m_fontAsset == (UnityEngine.Object) null || this.m_fontAsset.characterDictionary == null)
    {
      Debug.LogWarning((object) ("Can't Generate Mesh! No Font Asset has been assigned to Object ID: " + this.GetInstanceID().ToString()));
      return Vector2.zero;
    }
    if (this.m_char_buffer == null || this.m_char_buffer.Length == 0 || this.m_char_buffer[0] == 0)
      return Vector2.zero;
    this.m_currentFontAsset = this.m_fontAsset;
    this.m_currentMaterial = this.m_sharedMaterial;
    this.m_currentMaterialIndex = 0;
    this.m_materialReferenceStack.SetDefault(new MaterialReference(0, this.m_currentFontAsset, (TMP_SpriteAsset) null, this.m_currentMaterial, this.m_padding));
    int totalCharacterCount = this.m_totalCharacterCount;
    if (this.m_internalCharacterInfo == null || totalCharacterCount > this.m_internalCharacterInfo.Length)
      this.m_internalCharacterInfo = new TMP_CharacterInfo[totalCharacterCount > 1024 /*0x0400*/ ? totalCharacterCount + 256 /*0x0100*/ : Mathf.NextPowerOfTwo(totalCharacterCount)];
    this.m_fontScale = (float) ((double) defaultFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
    this.m_fontScaleMultiplier = 1f;
    float num1 = (float) ((double) defaultFontSize / (double) this.m_fontAsset.fontInfo.PointSize * (double) this.m_fontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
    float num2 = this.m_fontScale;
    this.m_currentFontSize = defaultFontSize;
    this.m_sizeStack.SetDefault(this.m_currentFontSize);
    this.m_style = this.m_fontStyle;
    this.m_baselineOffset = 0.0f;
    this.m_styleStack.Clear();
    this.m_lineOffset = 0.0f;
    this.m_lineHeight = 0.0f;
    float num3 = this.m_currentFontAsset.fontInfo.LineHeight - (this.m_currentFontAsset.fontInfo.Ascender - this.m_currentFontAsset.fontInfo.Descender);
    this.m_cSpacing = 0.0f;
    this.m_monoSpacing = 0.0f;
    this.m_xAdvance = 0.0f;
    float a1 = 0.0f;
    this.tag_LineIndent = 0.0f;
    this.tag_Indent = 0.0f;
    this.m_indentStack.SetDefault(0.0f);
    this.tag_NoParsing = false;
    this.m_characterCount = 0;
    this.m_firstCharacterOfLine = 0;
    this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
    this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
    this.m_lineNumber = 0;
    float x = marginSize.x;
    this.m_marginLeft = 0.0f;
    this.m_marginRight = 0.0f;
    this.m_width = -1f;
    float num4 = 0.0f;
    float a2 = 0.0f;
    float num5 = 0.0f;
    this.m_maxAscender = 0.0f;
    this.m_maxDescender = 0.0f;
    bool flag1 = true;
    bool flag2 = false;
    WordWrapState state1 = new WordWrapState();
    this.SaveWordWrappingState(ref state1, 0, 0);
    WordWrapState state2 = new WordWrapState();
    int num6 = 0;
    int endIndex = 0;
    for (int index = 0; this.m_char_buffer[index] != 0; ++index)
    {
      int num7 = this.m_char_buffer[index];
      this.m_textElementType = TMP_TextElementType.Character;
      this.m_currentMaterialIndex = this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex;
      this.m_currentFontAsset = this.m_materialReferences[this.m_currentMaterialIndex].fontAsset;
      int currentMaterialIndex = this.m_currentMaterialIndex;
      if (this.m_isRichText && num7 == 60)
      {
        this.m_isParsingText = true;
        if (this.ValidateHtmlTag(this.m_char_buffer, index + 1, out endIndex))
        {
          index = endIndex;
          if (this.m_textElementType == TMP_TextElementType.Character)
            continue;
        }
      }
      this.m_isParsingText = false;
      bool alternateTypeface = this.m_textInfo.characterInfo[this.m_characterCount].isUsingAlternateTypeface;
      float num8 = 1f;
      if (this.m_textElementType == TMP_TextElementType.Character)
      {
        if ((this.m_style & FontStyles.UpperCase) == FontStyles.UpperCase)
        {
          if (char.IsLower((char) num7))
            num7 = (int) char.ToUpper((char) num7);
        }
        else if ((this.m_style & FontStyles.LowerCase) == FontStyles.LowerCase)
        {
          if (char.IsUpper((char) num7))
            num7 = (int) char.ToLower((char) num7);
        }
        else if (((this.m_fontStyle & FontStyles.SmallCaps) == FontStyles.SmallCaps || (this.m_style & FontStyles.SmallCaps) == FontStyles.SmallCaps) && char.IsLower((char) num7))
        {
          num8 = 0.8f;
          num7 = (int) char.ToUpper((char) num7);
        }
      }
      if (this.m_textElementType == TMP_TextElementType.Sprite)
      {
        TMP_Sprite spriteInfo = this.m_currentSpriteAsset.spriteInfoList[this.m_spriteIndex];
        if (spriteInfo != null)
        {
          num7 = 57344 /*0xE000*/ + this.m_spriteIndex;
          this.m_currentFontAsset = this.m_fontAsset;
          float num9 = (float) ((double) this.m_currentFontSize / (double) this.m_fontAsset.fontInfo.PointSize * (double) this.m_fontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
          num2 = this.m_fontAsset.fontInfo.Ascender / spriteInfo.height * spriteInfo.scale * num9;
          this.m_cached_TextElement = (TMP_TextElement) spriteInfo;
          this.m_internalCharacterInfo[this.m_characterCount].elementType = TMP_TextElementType.Sprite;
          this.m_currentMaterialIndex = currentMaterialIndex;
        }
        else
          continue;
      }
      else if (this.m_textElementType == TMP_TextElementType.Character)
      {
        this.m_cached_TextElement = this.m_textInfo.characterInfo[this.m_characterCount].textElement;
        if (this.m_cached_TextElement != null)
        {
          this.m_currentMaterialIndex = this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex;
          this.m_fontScale = (float) ((double) this.m_currentFontSize * (double) num8 / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
          num2 = this.m_fontScale * this.m_fontScaleMultiplier * this.m_cached_TextElement.scale;
          this.m_internalCharacterInfo[this.m_characterCount].elementType = TMP_TextElementType.Character;
        }
        else
          continue;
      }
      float num10 = num2;
      if (num7 == 173)
        num2 = 0.0f;
      this.m_internalCharacterInfo[this.m_characterCount].character = (char) num7;
      if (this.m_enableKerning && this.m_characterCount >= 1)
      {
        KerningPair kerningPair;
        this.m_currentFontAsset.kerningDictionary.TryGetValue(new KerningPairKey((int) this.m_internalCharacterInfo[this.m_characterCount - 1].character, num7).key, out kerningPair);
        if (kerningPair != null)
          this.m_xAdvance += kerningPair.XadvanceOffset * num2;
      }
      float num11 = 0.0f;
      if ((double) this.m_monoSpacing != 0.0)
      {
        num11 = (float) ((double) this.m_monoSpacing / 2.0 - ((double) this.m_cached_TextElement.width / 2.0 + (double) this.m_cached_TextElement.xOffset) * (double) num2);
        this.m_xAdvance += num11;
      }
      float num12 = this.m_textElementType != TMP_TextElementType.Character || alternateTypeface || (this.m_style & FontStyles.Bold) != FontStyles.Bold && (this.m_fontStyle & FontStyles.Bold) != FontStyles.Bold ? 1f : (float) (1.0 + (double) this.m_currentFontAsset.boldSpacing * 0.0099999997764825821);
      this.m_internalCharacterInfo[this.m_characterCount].baseLine = 0.0f - this.m_lineOffset + this.m_baselineOffset;
      float num13 = this.m_currentFontAsset.fontInfo.Ascender * (this.m_textElementType == TMP_TextElementType.Character ? num2 : this.m_internalCharacterInfo[this.m_characterCount].scale) + this.m_baselineOffset;
      this.m_internalCharacterInfo[this.m_characterCount].ascender = num13 - this.m_lineOffset;
      this.m_maxLineAscender = (double) num13 > (double) this.m_maxLineAscender ? num13 : this.m_maxLineAscender;
      float num14 = this.m_currentFontAsset.fontInfo.Descender * (this.m_textElementType == TMP_TextElementType.Character ? num2 : this.m_internalCharacterInfo[this.m_characterCount].scale) + this.m_baselineOffset;
      float num15 = this.m_internalCharacterInfo[this.m_characterCount].descender = num14 - this.m_lineOffset;
      this.m_maxLineDescender = (double) num14 < (double) this.m_maxLineDescender ? num14 : this.m_maxLineDescender;
      if ((this.m_style & FontStyles.Subscript) == FontStyles.Subscript || (this.m_style & FontStyles.Superscript) == FontStyles.Superscript)
      {
        float num16 = (num13 - this.m_baselineOffset) / this.m_currentFontAsset.fontInfo.SubSize;
        num13 = this.m_maxLineAscender;
        this.m_maxLineAscender = (double) num16 > (double) this.m_maxLineAscender ? num16 : this.m_maxLineAscender;
        float num17 = (num14 - this.m_baselineOffset) / this.m_currentFontAsset.fontInfo.SubSize;
        float maxLineDescender = this.m_maxLineDescender;
        this.m_maxLineDescender = (double) num17 < (double) this.m_maxLineDescender ? num17 : this.m_maxLineDescender;
      }
      if (this.m_lineNumber == 0)
        this.m_maxAscender = (double) this.m_maxAscender > (double) num13 ? this.m_maxAscender : num13;
      if (num7 == 9 || !char.IsWhiteSpace((char) num7) || this.m_textElementType == TMP_TextElementType.Sprite)
      {
        float num18 = (double) this.m_width != -1.0 ? Mathf.Min(x + 0.0001f - this.m_marginLeft - this.m_marginRight, this.m_width) : x + 0.0001f - this.m_marginLeft - this.m_marginRight;
        num5 = this.m_xAdvance + this.m_cached_TextElement.xAdvance * (num7 != 173 ? num2 : num10);
        if ((double) num5 > (double) num18 && this.enableWordWrapping && this.m_characterCount != this.m_firstCharacterOfLine)
        {
          if (num6 == state2.previous_WordBreak | flag1)
          {
            if (!this.m_isCharacterWrappingEnabled)
              this.m_isCharacterWrappingEnabled = true;
            else
              flag2 = true;
          }
          index = this.RestoreWordWrappingState(ref state2);
          num6 = index;
          if (this.m_char_buffer[index] == 173)
          {
            this.m_isTextTruncated = true;
            this.m_char_buffer[index] = 45;
            this.CalculatePreferredValues(defaultFontSize, marginSize);
            return Vector2.zero;
          }
          if (this.m_lineNumber > 0 && !TMP_Math.Approximately(this.m_maxLineAscender, this.m_startOfLineAscender) && (double) this.m_lineHeight == 0.0)
          {
            this.m_lineOffset += this.m_maxLineAscender - this.m_startOfLineAscender;
            state2.lineOffset = this.m_lineOffset;
            state2.previousLineAscender = this.m_maxLineAscender;
          }
          float num19 = this.m_maxLineAscender - this.m_lineOffset;
          float num20 = this.m_maxLineDescender - this.m_lineOffset;
          this.m_maxDescender = (double) this.m_maxDescender < (double) num20 ? this.m_maxDescender : num20;
          this.m_firstCharacterOfLine = this.m_characterCount;
          num4 += this.m_xAdvance;
          a2 = !this.m_enableWordWrapping ? Mathf.Max(a2, num19 - num20) : this.m_maxAscender - this.m_maxDescender;
          this.SaveWordWrappingState(ref state1, index, this.m_characterCount - 1);
          ++this.m_lineNumber;
          if ((double) this.m_lineHeight == 0.0)
          {
            float num21 = this.m_internalCharacterInfo[this.m_characterCount].ascender - this.m_internalCharacterInfo[this.m_characterCount].baseLine;
            this.m_lineOffset += (float) (0.0 - (double) this.m_maxLineDescender + (double) num21 + ((double) num3 + (double) this.m_lineSpacing + (double) this.m_lineSpacingDelta) * (double) num1);
            this.m_startOfLineAscender = num21;
          }
          else
            this.m_lineOffset += this.m_lineHeight + this.m_lineSpacing * num1;
          this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
          this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
          this.m_xAdvance = 0.0f + this.tag_Indent;
          continue;
        }
      }
      if (this.m_lineNumber > 0 && !TMP_Math.Approximately(this.m_maxLineAscender, this.m_startOfLineAscender) && (double) this.m_lineHeight == 0.0 && !this.m_isNewPage)
      {
        float num22 = this.m_maxLineAscender - this.m_startOfLineAscender;
        num15 -= num22;
        this.m_lineOffset += num22;
        this.m_startOfLineAscender += num22;
        state2.lineOffset = this.m_lineOffset;
        state2.previousLineAscender = this.m_startOfLineAscender;
      }
      if (num7 == 9)
      {
        float num23 = this.m_currentFontAsset.fontInfo.TabWidth * num2;
        float num24 = Mathf.Ceil(this.m_xAdvance / num23) * num23;
        this.m_xAdvance = (double) num24 > (double) this.m_xAdvance ? num24 : this.m_xAdvance + num23;
      }
      else if ((double) this.m_monoSpacing != 0.0)
        this.m_xAdvance += (float) ((double) this.m_monoSpacing - (double) num11 + ((double) this.m_characterSpacing + (double) this.m_currentFontAsset.normalSpacingOffset) * (double) num2) + this.m_cSpacing;
      else
        this.m_xAdvance += (this.m_cached_TextElement.xAdvance * num12 + this.m_characterSpacing + this.m_currentFontAsset.normalSpacingOffset) * num2 + this.m_cSpacing;
      if (num7 == 13)
      {
        a1 = Mathf.Max(a1, num4 + this.m_xAdvance);
        num4 = 0.0f;
        this.m_xAdvance = 0.0f + this.tag_Indent;
      }
      if (num7 == 10 || this.m_characterCount == totalCharacterCount - 1)
      {
        if (this.m_lineNumber > 0 && !TMP_Math.Approximately(this.m_maxLineAscender, this.m_startOfLineAscender) && (double) this.m_lineHeight == 0.0)
        {
          float num25 = this.m_maxLineAscender - this.m_startOfLineAscender;
          float num26 = num15 - num25;
          this.m_lineOffset += num25;
        }
        float num27 = this.m_maxLineDescender - this.m_lineOffset;
        this.m_maxDescender = (double) this.m_maxDescender < (double) num27 ? this.m_maxDescender : num27;
        this.m_firstCharacterOfLine = this.m_characterCount + 1;
        if (num7 == 10 && this.m_characterCount != totalCharacterCount - 1)
        {
          a1 = Mathf.Max(a1, num4 + num5);
          num4 = 0.0f;
        }
        else
          num4 = Mathf.Max(a1, num4 + num5);
        a2 = this.m_maxAscender - this.m_maxDescender;
        if (num7 == 10)
        {
          this.SaveWordWrappingState(ref state1, index, this.m_characterCount);
          this.SaveWordWrappingState(ref state2, index, this.m_characterCount);
          ++this.m_lineNumber;
          if ((double) this.m_lineHeight == 0.0)
            this.m_lineOffset += (float) (0.0 - (double) this.m_maxLineDescender + (double) num13 + ((double) num3 + (double) this.m_lineSpacing + (double) this.m_paragraphSpacing + (double) this.m_lineSpacingDelta) * (double) num1);
          else
            this.m_lineOffset += this.m_lineHeight + (this.m_lineSpacing + this.m_paragraphSpacing) * num1;
          this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
          this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
          this.m_startOfLineAscender = num13;
          this.m_xAdvance = 0.0f + this.tag_LineIndent + this.tag_Indent;
        }
      }
      if (this.m_enableWordWrapping || this.m_overflowMode == TextOverflowModes.Truncate || this.m_overflowMode == TextOverflowModes.Ellipsis)
      {
        if ((char.IsWhiteSpace((char) num7) || num7 == 45 || num7 == 173) && !this.m_isNonBreakingSpace && num7 != 160 /*0xA0*/ && num7 != 8209 && num7 != 8239 && num7 != 8288)
        {
          this.SaveWordWrappingState(ref state2, index, this.m_characterCount);
          this.m_isCharacterWrappingEnabled = false;
          flag1 = false;
        }
        else if ((num7 > 4352 && num7 < 4607 || num7 > 11904 && num7 < 40959 /*0x9FFF*/ || num7 > 43360 && num7 < 43391 || num7 > 44032 && num7 < 55295 || num7 > 63744 && num7 < 64255 || num7 > 65072 && num7 < 65103 || num7 > 65280 && num7 < 65519) && !this.m_isNonBreakingSpace)
        {
          if (flag1 | flag2 || !TMP_Settings.linebreakingRules.leadingCharacters.ContainsKey(num7) && this.m_characterCount < totalCharacterCount - 1 && !TMP_Settings.linebreakingRules.followingCharacters.ContainsKey((int) this.m_internalCharacterInfo[this.m_characterCount + 1].character))
          {
            this.SaveWordWrappingState(ref state2, index, this.m_characterCount);
            this.m_isCharacterWrappingEnabled = false;
            flag1 = false;
          }
        }
        else if (((flag1 ? 1 : (this.m_isCharacterWrappingEnabled ? 1 : 0)) | (flag2 ? 1 : 0)) != 0)
          this.SaveWordWrappingState(ref state2, index, this.m_characterCount);
      }
      ++this.m_characterCount;
    }
    this.m_isCharacterWrappingEnabled = false;
    return new Vector2((float) (int) (((double) num4 + ((double) this.m_margin.x > 0.0 ? (double) this.m_margin.x : 0.0) + ((double) this.m_margin.z > 0.0 ? (double) this.m_margin.z : 0.0)) * 100.0 + 1.0) / 100f, (float) (int) (((double) a2 + ((double) this.m_margin.y > 0.0 ? (double) this.m_margin.y : 0.0) + ((double) this.m_margin.w > 0.0 ? (double) this.m_margin.w : 0.0)) * 100.0 + 1.0) / 100f);
  }

  protected virtual Bounds GetCompoundBounds() => new Bounds();

  protected Bounds GetTextBounds()
  {
    if (this.m_textInfo == null)
      return new Bounds();
    Extents extents = new Extents(TMP_Text.k_LargePositiveVector2, TMP_Text.k_LargeNegativeVector2);
    for (int index = 0; index < this.m_textInfo.characterCount; ++index)
    {
      if (this.m_textInfo.characterInfo[index].isVisible)
      {
        extents.min.x = Mathf.Min(extents.min.x, this.m_textInfo.characterInfo[index].bottomLeft.x);
        extents.min.y = Mathf.Min(extents.min.y, this.m_textInfo.characterInfo[index].descender);
        extents.max.x = Mathf.Max(extents.max.x, this.m_textInfo.characterInfo[index].xAdvance);
        extents.max.y = Mathf.Max(extents.max.y, this.m_textInfo.characterInfo[index].ascender);
      }
    }
    Vector2 size;
    size.x = extents.max.x - extents.min.x;
    size.y = extents.max.y - extents.min.y;
    return new Bounds((Vector3) ((extents.min + extents.max) / 2f), (Vector3) size);
  }

  protected virtual void AdjustLineOffset(int startIndex, int endIndex, float offset)
  {
  }

  protected void ResizeLineExtents(int size)
  {
    size = size > 1024 /*0x0400*/ ? size + 256 /*0x0100*/ : Mathf.NextPowerOfTwo(size + 1);
    TMP_LineInfo[] tmpLineInfoArray = new TMP_LineInfo[size];
    for (int index = 0; index < size; ++index)
    {
      if (index < this.m_textInfo.lineInfo.Length)
      {
        tmpLineInfoArray[index] = this.m_textInfo.lineInfo[index];
      }
      else
      {
        tmpLineInfoArray[index].lineExtents.min = TMP_Text.k_LargePositiveVector2;
        tmpLineInfoArray[index].lineExtents.max = TMP_Text.k_LargeNegativeVector2;
        tmpLineInfoArray[index].ascender = TMP_Text.k_LargeNegativeFloat;
        tmpLineInfoArray[index].descender = TMP_Text.k_LargePositiveFloat;
      }
    }
    this.m_textInfo.lineInfo = tmpLineInfoArray;
  }

  public virtual TMP_TextInfo GetTextInfo(string text) => (TMP_TextInfo) null;

  protected virtual void ComputeMarginSize()
  {
  }

  protected int GetArraySizes(int[] chars)
  {
    int endIndex = 0;
    this.m_totalCharacterCount = 0;
    this.m_isUsingBold = false;
    this.m_isParsingText = false;
    for (int index = 0; chars[index] != 0; ++index)
    {
      int c = chars[index];
      if (this.m_isRichText && c == 60 && this.ValidateHtmlTag(chars, index + 1, out endIndex))
      {
        index = endIndex;
        if ((this.m_style & FontStyles.Bold) == FontStyles.Bold)
          this.m_isUsingBold = true;
      }
      else
      {
        char.IsWhiteSpace((char) c);
        ++this.m_totalCharacterCount;
      }
    }
    return this.m_totalCharacterCount;
  }

  protected void SaveWordWrappingState(ref WordWrapState state, int index, int count)
  {
    state.currentFontAsset = this.m_currentFontAsset;
    state.currentSpriteAsset = this.m_currentSpriteAsset;
    state.currentMaterial = this.m_currentMaterial;
    state.currentMaterialIndex = this.m_currentMaterialIndex;
    state.previous_WordBreak = index;
    state.total_CharacterCount = count;
    state.visible_CharacterCount = this.m_lineVisibleCharacterCount;
    state.visible_LinkCount = this.m_textInfo.linkCount;
    state.firstCharacterIndex = this.m_firstCharacterOfLine;
    state.firstVisibleCharacterIndex = this.m_firstVisibleCharacterOfLine;
    state.lastVisibleCharIndex = this.m_lastVisibleCharacterOfLine;
    state.fontStyle = this.m_style;
    state.fontScale = this.m_fontScale;
    state.fontScaleMultiplier = this.m_fontScaleMultiplier;
    state.currentFontSize = this.m_currentFontSize;
    state.xAdvance = this.m_xAdvance;
    state.maxCapHeight = this.m_maxCapHeight;
    state.maxAscender = this.m_maxAscender;
    state.maxDescender = this.m_maxDescender;
    state.maxLineAscender = this.m_maxLineAscender;
    state.maxLineDescender = this.m_maxLineDescender;
    state.previousLineAscender = this.m_startOfLineAscender;
    state.preferredWidth = this.m_preferredWidth;
    state.preferredHeight = this.m_preferredHeight;
    state.meshExtents = this.m_meshExtents;
    state.lineNumber = this.m_lineNumber;
    state.lineOffset = this.m_lineOffset;
    state.baselineOffset = this.m_baselineOffset;
    state.vertexColor = this.m_htmlColor;
    state.tagNoParsing = this.tag_NoParsing;
    state.colorStack = this.m_colorStack;
    state.sizeStack = this.m_sizeStack;
    state.fontWeightStack = this.m_fontWeightStack;
    state.styleStack = this.m_styleStack;
    state.actionStack = this.m_actionStack;
    state.materialReferenceStack = this.m_materialReferenceStack;
    if (this.m_lineNumber >= this.m_textInfo.lineInfo.Length)
      return;
    state.lineInfo = this.m_textInfo.lineInfo[this.m_lineNumber];
  }

  protected int RestoreWordWrappingState(ref WordWrapState state)
  {
    int previousWordBreak = state.previous_WordBreak;
    this.m_currentFontAsset = state.currentFontAsset;
    this.m_currentSpriteAsset = state.currentSpriteAsset;
    this.m_currentMaterial = state.currentMaterial;
    this.m_currentMaterialIndex = state.currentMaterialIndex;
    this.m_characterCount = state.total_CharacterCount + 1;
    this.m_lineVisibleCharacterCount = state.visible_CharacterCount;
    this.m_textInfo.linkCount = state.visible_LinkCount;
    this.m_firstCharacterOfLine = state.firstCharacterIndex;
    this.m_firstVisibleCharacterOfLine = state.firstVisibleCharacterIndex;
    this.m_lastVisibleCharacterOfLine = state.lastVisibleCharIndex;
    this.m_style = state.fontStyle;
    this.m_fontScale = state.fontScale;
    this.m_fontScaleMultiplier = state.fontScaleMultiplier;
    this.m_currentFontSize = state.currentFontSize;
    this.m_xAdvance = state.xAdvance;
    this.m_maxCapHeight = state.maxCapHeight;
    this.m_maxAscender = state.maxAscender;
    this.m_maxDescender = state.maxDescender;
    this.m_maxLineAscender = state.maxLineAscender;
    this.m_maxLineDescender = state.maxLineDescender;
    this.m_startOfLineAscender = state.previousLineAscender;
    this.m_preferredWidth = state.preferredWidth;
    this.m_preferredHeight = state.preferredHeight;
    this.m_meshExtents = state.meshExtents;
    this.m_lineNumber = state.lineNumber;
    this.m_lineOffset = state.lineOffset;
    this.m_baselineOffset = state.baselineOffset;
    this.m_htmlColor = state.vertexColor;
    this.tag_NoParsing = state.tagNoParsing;
    this.m_colorStack = state.colorStack;
    this.m_sizeStack = state.sizeStack;
    this.m_fontWeightStack = state.fontWeightStack;
    this.m_styleStack = state.styleStack;
    this.m_actionStack = state.actionStack;
    this.m_materialReferenceStack = state.materialReferenceStack;
    if (this.m_lineNumber >= this.m_textInfo.lineInfo.Length)
      return previousWordBreak;
    this.m_textInfo.lineInfo[this.m_lineNumber] = state.lineInfo;
    return previousWordBreak;
  }

  protected virtual void SaveGlyphVertexInfo(
    float padding,
    float style_padding,
    Color32 vertexColor)
  {
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.position = this.m_textInfo.characterInfo[this.m_characterCount].topLeft;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.position = this.m_textInfo.characterInfo[this.m_characterCount].topRight;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomRight;
    vertexColor.a = (int) this.m_fontColor32.a < (int) vertexColor.a ? this.m_fontColor32.a : vertexColor.a;
    if (!this.m_enableVertexGradient)
    {
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = vertexColor;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = vertexColor;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = vertexColor;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = vertexColor;
    }
    else if (!this.m_overrideHtmlColors && !this.m_htmlColor.CompareRGB(this.m_fontColor32))
    {
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = vertexColor;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = vertexColor;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = vertexColor;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = vertexColor;
    }
    else if ((UnityEngine.Object) this.m_fontColorGradientPreset != (UnityEngine.Object) null)
    {
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = (Color32) (this.m_fontColorGradientPreset.bottomLeft * (Color) vertexColor);
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = (Color32) (this.m_fontColorGradientPreset.topLeft * (Color) vertexColor);
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = (Color32) (this.m_fontColorGradientPreset.topRight * (Color) vertexColor);
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = (Color32) (this.m_fontColorGradientPreset.bottomRight * (Color) vertexColor);
    }
    else
    {
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = (Color32) (this.m_fontColorGradient.bottomLeft * (Color) vertexColor);
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = (Color32) (this.m_fontColorGradient.topLeft * (Color) vertexColor);
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = (Color32) (this.m_fontColorGradient.topRight * (Color) vertexColor);
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = (Color32) (this.m_fontColorGradient.bottomRight * (Color) vertexColor);
    }
    if (!this.m_isSDFShader)
      style_padding = 0.0f;
    FaceInfo fontInfo = this.m_currentFontAsset.fontInfo;
    Vector2 vector2_1;
    vector2_1.x = (this.m_cached_TextElement.x - padding - style_padding) / fontInfo.AtlasWidth;
    vector2_1.y = (float) (1.0 - ((double) this.m_cached_TextElement.y + (double) padding + (double) style_padding + (double) this.m_cached_TextElement.height) / (double) fontInfo.AtlasHeight);
    Vector2 vector2_2;
    vector2_2.x = vector2_1.x;
    vector2_2.y = (float) (1.0 - ((double) this.m_cached_TextElement.y - (double) padding - (double) style_padding) / (double) fontInfo.AtlasHeight);
    Vector2 vector2_3;
    vector2_3.x = (this.m_cached_TextElement.x + padding + style_padding + this.m_cached_TextElement.width) / fontInfo.AtlasWidth;
    vector2_3.y = vector2_2.y;
    Vector2 vector2_4;
    vector2_4.x = vector2_3.x;
    vector2_4.y = vector2_1.y;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.uv = vector2_1;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.uv = vector2_2;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.uv = vector2_3;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.uv = vector2_4;
  }

  protected virtual void SaveSpriteVertexInfo(Color32 vertexColor)
  {
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.position = this.m_textInfo.characterInfo[this.m_characterCount].topLeft;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.position = this.m_textInfo.characterInfo[this.m_characterCount].topRight;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomRight;
    if (this.m_tintAllSprites)
      this.m_tintSprite = true;
    Color32 c1 = this.m_tintSprite ? this.m_spriteColor.Multiply(vertexColor) : this.m_spriteColor;
    c1.a = (int) c1.a < (int) this.m_fontColor32.a ? (c1.a = (int) c1.a < (int) vertexColor.a ? c1.a : vertexColor.a) : this.m_fontColor32.a;
    if (!this.m_enableVertexGradient)
    {
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = c1;
    }
    else if (!this.m_overrideHtmlColors && !this.m_htmlColor.CompareRGB(this.m_fontColor32))
    {
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = c1;
    }
    else if ((UnityEngine.Object) this.m_fontColorGradientPreset != (UnityEngine.Object) null)
    {
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = this.m_tintSprite ? c1.Multiply((Color32) this.m_fontColorGradientPreset.bottomLeft) : c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = this.m_tintSprite ? c1.Multiply((Color32) this.m_fontColorGradientPreset.topLeft) : c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = this.m_tintSprite ? c1.Multiply((Color32) this.m_fontColorGradientPreset.topRight) : c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = this.m_tintSprite ? c1.Multiply((Color32) this.m_fontColorGradientPreset.bottomRight) : c1;
    }
    else
    {
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = this.m_tintSprite ? c1.Multiply((Color32) this.m_fontColorGradient.bottomLeft) : c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = this.m_tintSprite ? c1.Multiply((Color32) this.m_fontColorGradient.topLeft) : c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = this.m_tintSprite ? c1.Multiply((Color32) this.m_fontColorGradient.topRight) : c1;
      this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = this.m_tintSprite ? c1.Multiply((Color32) this.m_fontColorGradient.bottomRight) : c1;
    }
    Vector2 vector2_1 = new Vector2(this.m_cached_TextElement.x / (float) this.m_currentSpriteAsset.spriteSheet.width, this.m_cached_TextElement.y / (float) this.m_currentSpriteAsset.spriteSheet.height);
    Vector2 vector2_2 = new Vector2(vector2_1.x, (this.m_cached_TextElement.y + this.m_cached_TextElement.height) / (float) this.m_currentSpriteAsset.spriteSheet.height);
    Vector2 vector2_3 = new Vector2((this.m_cached_TextElement.x + this.m_cached_TextElement.width) / (float) this.m_currentSpriteAsset.spriteSheet.width, vector2_2.y);
    Vector2 vector2_4 = new Vector2(vector2_3.x, vector2_1.y);
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.uv = vector2_1;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.uv = vector2_2;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.uv = vector2_3;
    this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.uv = vector2_4;
  }

  protected virtual void FillCharacterVertexBuffers(int i, int index_X4)
  {
    int materialReferenceIndex = this.m_textInfo.characterInfo[i].materialReferenceIndex;
    index_X4 = this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount;
    TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
    this.m_textInfo.characterInfo[i].vertexIndex = index_X4;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[index_X4] = characterInfo[i].vertex_BL.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[1 + index_X4] = characterInfo[i].vertex_TL.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[2 + index_X4] = characterInfo[i].vertex_TR.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[3 + index_X4] = characterInfo[i].vertex_BR.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[index_X4] = characterInfo[i].vertex_BL.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[1 + index_X4] = characterInfo[i].vertex_TL.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[2 + index_X4] = characterInfo[i].vertex_TR.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[3 + index_X4] = characterInfo[i].vertex_BR.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[index_X4] = characterInfo[i].vertex_BL.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[1 + index_X4] = characterInfo[i].vertex_TL.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[2 + index_X4] = characterInfo[i].vertex_TR.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[3 + index_X4] = characterInfo[i].vertex_BR.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[index_X4] = characterInfo[i].vertex_BL.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[1 + index_X4] = characterInfo[i].vertex_TL.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[2 + index_X4] = characterInfo[i].vertex_TR.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[3 + index_X4] = characterInfo[i].vertex_BR.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount = index_X4 + 4;
  }

  protected virtual void FillCharacterVertexBuffers(int i, int index_X4, bool isVolumetric)
  {
    int materialReferenceIndex = this.m_textInfo.characterInfo[i].materialReferenceIndex;
    index_X4 = this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount;
    TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
    this.m_textInfo.characterInfo[i].vertexIndex = index_X4;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[index_X4] = characterInfo[i].vertex_BL.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[1 + index_X4] = characterInfo[i].vertex_TL.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[2 + index_X4] = characterInfo[i].vertex_TR.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[3 + index_X4] = characterInfo[i].vertex_BR.position;
    if (isVolumetric)
    {
      Vector3 vector3 = new Vector3(0.0f, 0.0f, this.m_fontSize * this.m_fontScale);
      this.m_textInfo.meshInfo[materialReferenceIndex].vertices[4 + index_X4] = characterInfo[i].vertex_BL.position + vector3;
      this.m_textInfo.meshInfo[materialReferenceIndex].vertices[5 + index_X4] = characterInfo[i].vertex_TL.position + vector3;
      this.m_textInfo.meshInfo[materialReferenceIndex].vertices[6 + index_X4] = characterInfo[i].vertex_TR.position + vector3;
      this.m_textInfo.meshInfo[materialReferenceIndex].vertices[7 + index_X4] = characterInfo[i].vertex_BR.position + vector3;
    }
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[index_X4] = characterInfo[i].vertex_BL.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[1 + index_X4] = characterInfo[i].vertex_TL.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[2 + index_X4] = characterInfo[i].vertex_TR.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[3 + index_X4] = characterInfo[i].vertex_BR.uv;
    if (isVolumetric)
    {
      this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[4 + index_X4] = characterInfo[i].vertex_BL.uv;
      this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[5 + index_X4] = characterInfo[i].vertex_TL.uv;
      this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[6 + index_X4] = characterInfo[i].vertex_TR.uv;
      this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[7 + index_X4] = characterInfo[i].vertex_BR.uv;
    }
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[index_X4] = characterInfo[i].vertex_BL.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[1 + index_X4] = characterInfo[i].vertex_TL.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[2 + index_X4] = characterInfo[i].vertex_TR.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[3 + index_X4] = characterInfo[i].vertex_BR.uv2;
    if (isVolumetric)
    {
      this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[4 + index_X4] = characterInfo[i].vertex_BL.uv2;
      this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[5 + index_X4] = characterInfo[i].vertex_TL.uv2;
      this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[6 + index_X4] = characterInfo[i].vertex_TR.uv2;
      this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[7 + index_X4] = characterInfo[i].vertex_BR.uv2;
    }
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[index_X4] = characterInfo[i].vertex_BL.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[1 + index_X4] = characterInfo[i].vertex_TL.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[2 + index_X4] = characterInfo[i].vertex_TR.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[3 + index_X4] = characterInfo[i].vertex_BR.color;
    if (isVolumetric)
    {
      Color32 color32 = new Color32(byte.MaxValue, byte.MaxValue, (byte) 128 /*0x80*/, byte.MaxValue);
      this.m_textInfo.meshInfo[materialReferenceIndex].colors32[4 + index_X4] = color32;
      this.m_textInfo.meshInfo[materialReferenceIndex].colors32[5 + index_X4] = color32;
      this.m_textInfo.meshInfo[materialReferenceIndex].colors32[6 + index_X4] = color32;
      this.m_textInfo.meshInfo[materialReferenceIndex].colors32[7 + index_X4] = color32;
    }
    this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount = index_X4 + (!isVolumetric ? 4 : 8);
  }

  protected virtual void FillSpriteVertexBuffers(int i, int index_X4)
  {
    int materialReferenceIndex = this.m_textInfo.characterInfo[i].materialReferenceIndex;
    index_X4 = this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount;
    TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
    this.m_textInfo.characterInfo[i].vertexIndex = index_X4;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[index_X4] = characterInfo[i].vertex_BL.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[1 + index_X4] = characterInfo[i].vertex_TL.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[2 + index_X4] = characterInfo[i].vertex_TR.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertices[3 + index_X4] = characterInfo[i].vertex_BR.position;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[index_X4] = characterInfo[i].vertex_BL.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[1 + index_X4] = characterInfo[i].vertex_TL.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[2 + index_X4] = characterInfo[i].vertex_TR.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[3 + index_X4] = characterInfo[i].vertex_BR.uv;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[index_X4] = characterInfo[i].vertex_BL.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[1 + index_X4] = characterInfo[i].vertex_TL.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[2 + index_X4] = characterInfo[i].vertex_TR.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[3 + index_X4] = characterInfo[i].vertex_BR.uv2;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[index_X4] = characterInfo[i].vertex_BL.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[1 + index_X4] = characterInfo[i].vertex_TL.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[2 + index_X4] = characterInfo[i].vertex_TR.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].colors32[3 + index_X4] = characterInfo[i].vertex_BR.color;
    this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount = index_X4 + 4;
  }

  protected virtual void DrawUnderlineMesh(
    Vector3 start,
    Vector3 end,
    ref int index,
    float startScale,
    float endScale,
    float maxScale,
    float sdfScale,
    Color32 underlineColor)
  {
    if (this.m_cached_Underline_GlyphInfo == null)
    {
      if (TMP_Settings.warningsDisabled)
        return;
      Debug.LogWarning((object) "Unable to add underline since the Font Asset doesn't contain the underline character.", (UnityEngine.Object) this);
    }
    else
    {
      int num1 = index + 12;
      if (num1 > this.m_textInfo.meshInfo[0].vertices.Length)
        this.m_textInfo.meshInfo[0].ResizeMeshInfo(num1 / 4);
      start.y = Mathf.Min(start.y, end.y);
      end.y = Mathf.Min(start.y, end.y);
      float x1 = this.m_cached_Underline_GlyphInfo.width / 2f * maxScale;
      if ((double) end.x - (double) start.x < (double) this.m_cached_Underline_GlyphInfo.width * (double) maxScale)
        x1 = (float) (((double) end.x - (double) start.x) / 2.0);
      float num2 = this.m_padding * startScale / maxScale;
      float num3 = this.m_padding * endScale / maxScale;
      float height = this.m_cached_Underline_GlyphInfo.height;
      Vector3[] vertices = this.m_textInfo.meshInfo[0].vertices;
      vertices[index] = start + new Vector3(0.0f, (float) (0.0 - ((double) height + (double) this.m_padding) * (double) maxScale), 0.0f);
      vertices[index + 1] = start + new Vector3(0.0f, this.m_padding * maxScale, 0.0f);
      vertices[index + 2] = vertices[index + 1] + new Vector3(x1, 0.0f, 0.0f);
      vertices[index + 3] = vertices[index] + new Vector3(x1, 0.0f, 0.0f);
      vertices[index + 4] = vertices[index + 3];
      vertices[index + 5] = vertices[index + 2];
      vertices[index + 6] = end + new Vector3(-x1, this.m_padding * maxScale, 0.0f);
      vertices[index + 7] = end + new Vector3(-x1, (float) -((double) height + (double) this.m_padding) * maxScale, 0.0f);
      vertices[index + 8] = vertices[index + 7];
      vertices[index + 9] = vertices[index + 6];
      vertices[index + 10] = end + new Vector3(0.0f, this.m_padding * maxScale, 0.0f);
      vertices[index + 11] = end + new Vector3(0.0f, (float) -((double) height + (double) this.m_padding) * maxScale, 0.0f);
      Vector2[] uvs0 = this.m_textInfo.meshInfo[0].uvs0;
      Vector2 vector2_1 = new Vector2((this.m_cached_Underline_GlyphInfo.x - num2) / this.m_fontAsset.fontInfo.AtlasWidth, (float) (1.0 - ((double) this.m_cached_Underline_GlyphInfo.y + (double) this.m_padding + (double) this.m_cached_Underline_GlyphInfo.height) / (double) this.m_fontAsset.fontInfo.AtlasHeight));
      Vector2 vector2_2 = new Vector2(vector2_1.x, (float) (1.0 - ((double) this.m_cached_Underline_GlyphInfo.y - (double) this.m_padding) / (double) this.m_fontAsset.fontInfo.AtlasHeight));
      Vector2 vector2_3 = new Vector2((float) ((double) this.m_cached_Underline_GlyphInfo.x - (double) num2 + (double) this.m_cached_Underline_GlyphInfo.width / 2.0) / this.m_fontAsset.fontInfo.AtlasWidth, vector2_2.y);
      Vector2 vector2_4 = new Vector2(vector2_3.x, vector2_1.y);
      Vector2 vector2_5 = new Vector2((float) ((double) this.m_cached_Underline_GlyphInfo.x + (double) num3 + (double) this.m_cached_Underline_GlyphInfo.width / 2.0) / this.m_fontAsset.fontInfo.AtlasWidth, vector2_2.y);
      Vector2 vector2_6 = new Vector2(vector2_5.x, vector2_1.y);
      Vector2 vector2_7 = new Vector2((this.m_cached_Underline_GlyphInfo.x + num3 + this.m_cached_Underline_GlyphInfo.width) / this.m_fontAsset.fontInfo.AtlasWidth, vector2_2.y);
      Vector2 vector2_8 = new Vector2(vector2_7.x, vector2_1.y);
      uvs0[index] = vector2_1;
      uvs0[1 + index] = vector2_2;
      uvs0[2 + index] = vector2_3;
      uvs0[3 + index] = vector2_4;
      uvs0[4 + index] = new Vector2(vector2_3.x - vector2_3.x * (1f / 1000f), vector2_1.y);
      uvs0[5 + index] = new Vector2(vector2_3.x - vector2_3.x * (1f / 1000f), vector2_2.y);
      uvs0[6 + index] = new Vector2(vector2_3.x + vector2_3.x * (1f / 1000f), vector2_2.y);
      uvs0[7 + index] = new Vector2(vector2_3.x + vector2_3.x * (1f / 1000f), vector2_1.y);
      uvs0[8 + index] = vector2_6;
      uvs0[9 + index] = vector2_5;
      uvs0[10 + index] = vector2_7;
      uvs0[11 + index] = vector2_8;
      float x2 = (float) (((double) vertices[index + 2].x - (double) start.x) / ((double) end.x - (double) start.x));
      float scale = Mathf.Abs(sdfScale);
      Vector2[] uvs2 = this.m_textInfo.meshInfo[0].uvs2;
      uvs2[index] = this.PackUV(0.0f, 0.0f, scale);
      uvs2[1 + index] = this.PackUV(0.0f, 1f, scale);
      uvs2[2 + index] = this.PackUV(x2, 1f, scale);
      uvs2[3 + index] = this.PackUV(x2, 0.0f, scale);
      float x3 = (float) (((double) vertices[index + 4].x - (double) start.x) / ((double) end.x - (double) start.x));
      float x4 = (float) (((double) vertices[index + 6].x - (double) start.x) / ((double) end.x - (double) start.x));
      uvs2[4 + index] = this.PackUV(x3, 0.0f, scale);
      uvs2[5 + index] = this.PackUV(x3, 1f, scale);
      uvs2[6 + index] = this.PackUV(x4, 1f, scale);
      uvs2[7 + index] = this.PackUV(x4, 0.0f, scale);
      float x5 = (float) (((double) vertices[index + 8].x - (double) start.x) / ((double) end.x - (double) start.x));
      float num4 = (float) (((double) vertices[index + 6].x - (double) start.x) / ((double) end.x - (double) start.x));
      uvs2[8 + index] = this.PackUV(x5, 0.0f, scale);
      uvs2[9 + index] = this.PackUV(x5, 1f, scale);
      uvs2[10 + index] = this.PackUV(1f, 1f, scale);
      uvs2[11 + index] = this.PackUV(1f, 0.0f, scale);
      Color32[] colors32 = this.m_textInfo.meshInfo[0].colors32;
      colors32[index] = underlineColor;
      colors32[1 + index] = underlineColor;
      colors32[2 + index] = underlineColor;
      colors32[3 + index] = underlineColor;
      colors32[4 + index] = underlineColor;
      colors32[5 + index] = underlineColor;
      colors32[6 + index] = underlineColor;
      colors32[7 + index] = underlineColor;
      colors32[8 + index] = underlineColor;
      colors32[9 + index] = underlineColor;
      colors32[10 + index] = underlineColor;
      colors32[11 + index] = underlineColor;
      index += 12;
    }
  }

  protected void GetSpecialCharacters(TMP_FontAsset fontAsset)
  {
    fontAsset.characterDictionary.TryGetValue(95, out this.m_cached_Underline_GlyphInfo);
    fontAsset.characterDictionary.TryGetValue(8230, out this.m_cached_Ellipsis_GlyphInfo);
  }

  protected TMP_FontAsset GetFontAssetForWeight(int fontWeight)
  {
    int num = (this.m_style & FontStyles.Italic) == FontStyles.Italic ? 1 : ((this.m_fontStyle & FontStyles.Italic) == FontStyles.Italic ? 1 : 0);
    int index = fontWeight / 100;
    return num == 0 ? this.m_currentFontAsset.fontWeights[index].regularTypeface : this.m_currentFontAsset.fontWeights[index].italicTypeface;
  }

  protected virtual void SetActiveSubMeshes(bool state)
  {
  }

  protected Vector2 PackUV(float x, float y, float scale)
  {
    Vector2 vector2;
    vector2.x = Mathf.Floor(x * 511f);
    vector2.y = Mathf.Floor(y * 511f);
    vector2.x = vector2.x * 4096f + vector2.y;
    vector2.y = scale;
    return vector2;
  }

  protected float PackUV(float x, float y)
  {
    return (float) (Math.Floor((double) x * 511.0) * 4096.0 + Math.Floor((double) y * 511.0));
  }

  protected int HexToInt(char hex)
  {
    switch (hex)
    {
      case '0':
        return 0;
      case '1':
        return 1;
      case '2':
        return 2;
      case '3':
        return 3;
      case '4':
        return 4;
      case '5':
        return 5;
      case '6':
        return 6;
      case '7':
        return 7;
      case '8':
        return 8;
      case '9':
        return 9;
      case 'A':
        return 10;
      case 'B':
        return 11;
      case 'C':
        return 12;
      case 'D':
        return 13;
      case 'E':
        return 14;
      case 'F':
        return 15;
      case 'a':
        return 10;
      case 'b':
        return 11;
      case 'c':
        return 12;
      case 'd':
        return 13;
      case 'e':
        return 14;
      case 'f':
        return 15;
      default:
        return 15;
    }
  }

  protected int GetUTF16(int i)
  {
    return this.HexToInt(this.m_text[i]) * 4096 /*0x1000*/ + this.HexToInt(this.m_text[i + 1]) * 256 /*0x0100*/ + this.HexToInt(this.m_text[i + 2]) * 16 /*0x10*/ + this.HexToInt(this.m_text[i + 3]);
  }

  protected int GetUTF32(int i)
  {
    return 0 + this.HexToInt(this.m_text[i]) * 268435456 /*0x10000000*/ + this.HexToInt(this.m_text[i + 1]) * 16777216 /*0x01000000*/ + this.HexToInt(this.m_text[i + 2]) * 1048576 /*0x100000*/ + this.HexToInt(this.m_text[i + 3]) * 65536 /*0x010000*/ + this.HexToInt(this.m_text[i + 4]) * 4096 /*0x1000*/ + this.HexToInt(this.m_text[i + 5]) * 256 /*0x0100*/ + this.HexToInt(this.m_text[i + 6]) * 16 /*0x10*/ + this.HexToInt(this.m_text[i + 7]);
  }

  protected Color32 HexCharsToColor(char[] hexChars, int tagCount)
  {
    switch (tagCount)
    {
      case 7:
        int r1 = (int) (byte) (this.HexToInt(hexChars[1]) * 16 /*0x10*/ + this.HexToInt(hexChars[2]));
        byte num1 = (byte) (this.HexToInt(hexChars[3]) * 16 /*0x10*/ + this.HexToInt(hexChars[4]));
        byte num2 = (byte) (this.HexToInt(hexChars[5]) * 16 /*0x10*/ + this.HexToInt(hexChars[6]));
        int g1 = (int) num1;
        int b1 = (int) num2;
        return new Color32((byte) r1, (byte) g1, (byte) b1, byte.MaxValue);
      case 9:
        int r2 = (int) (byte) (this.HexToInt(hexChars[1]) * 16 /*0x10*/ + this.HexToInt(hexChars[2]));
        byte num3 = (byte) (this.HexToInt(hexChars[3]) * 16 /*0x10*/ + this.HexToInt(hexChars[4]));
        byte num4 = (byte) (this.HexToInt(hexChars[5]) * 16 /*0x10*/ + this.HexToInt(hexChars[6]));
        byte num5 = (byte) (this.HexToInt(hexChars[7]) * 16 /*0x10*/ + this.HexToInt(hexChars[8]));
        int g2 = (int) num3;
        int b2 = (int) num4;
        int a1 = (int) num5;
        return new Color32((byte) r2, (byte) g2, (byte) b2, (byte) a1);
      case 13:
        int r3 = (int) (byte) (this.HexToInt(hexChars[7]) * 16 /*0x10*/ + this.HexToInt(hexChars[8]));
        byte num6 = (byte) (this.HexToInt(hexChars[9]) * 16 /*0x10*/ + this.HexToInt(hexChars[10]));
        byte num7 = (byte) (this.HexToInt(hexChars[11]) * 16 /*0x10*/ + this.HexToInt(hexChars[12]));
        int g3 = (int) num6;
        int b3 = (int) num7;
        return new Color32((byte) r3, (byte) g3, (byte) b3, byte.MaxValue);
      case 15:
        int r4 = (int) (byte) (this.HexToInt(hexChars[7]) * 16 /*0x10*/ + this.HexToInt(hexChars[8]));
        byte num8 = (byte) (this.HexToInt(hexChars[9]) * 16 /*0x10*/ + this.HexToInt(hexChars[10]));
        byte num9 = (byte) (this.HexToInt(hexChars[11]) * 16 /*0x10*/ + this.HexToInt(hexChars[12]));
        byte num10 = (byte) (this.HexToInt(hexChars[13]) * 16 /*0x10*/ + this.HexToInt(hexChars[14]));
        int g4 = (int) num8;
        int b4 = (int) num9;
        int a2 = (int) num10;
        return new Color32((byte) r4, (byte) g4, (byte) b4, (byte) a2);
      default:
        return new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
    }
  }

  protected Color32 HexCharsToColor(char[] hexChars, int startIndex, int length)
  {
    if (length == 7)
    {
      int r = (int) (byte) (this.HexToInt(hexChars[startIndex + 1]) * 16 /*0x10*/ + this.HexToInt(hexChars[startIndex + 2]));
      byte num1 = (byte) (this.HexToInt(hexChars[startIndex + 3]) * 16 /*0x10*/ + this.HexToInt(hexChars[startIndex + 4]));
      byte num2 = (byte) (this.HexToInt(hexChars[startIndex + 5]) * 16 /*0x10*/ + this.HexToInt(hexChars[startIndex + 6]));
      int g = (int) num1;
      int b = (int) num2;
      return new Color32((byte) r, (byte) g, (byte) b, byte.MaxValue);
    }
    if (length != 9)
      return new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
    int r1 = (int) (byte) (this.HexToInt(hexChars[startIndex + 1]) * 16 /*0x10*/ + this.HexToInt(hexChars[startIndex + 2]));
    byte num3 = (byte) (this.HexToInt(hexChars[startIndex + 3]) * 16 /*0x10*/ + this.HexToInt(hexChars[startIndex + 4]));
    byte num4 = (byte) (this.HexToInt(hexChars[startIndex + 5]) * 16 /*0x10*/ + this.HexToInt(hexChars[startIndex + 6]));
    byte num5 = (byte) (this.HexToInt(hexChars[startIndex + 7]) * 16 /*0x10*/ + this.HexToInt(hexChars[startIndex + 8]));
    int g1 = (int) num3;
    int b1 = (int) num4;
    int a = (int) num5;
    return new Color32((byte) r1, (byte) g1, (byte) b1, (byte) a);
  }

  protected float ConvertToFloat(char[] chars, int startIndex, int length, int decimalPointIndex)
  {
    if (startIndex == 0)
      return -9999f;
    int num1 = startIndex + length - 1;
    float num2 = 0.0f;
    float num3 = 1f;
    decimalPointIndex = decimalPointIndex > 0 ? decimalPointIndex : num1 + 1;
    if (chars[startIndex] == '-')
    {
      ++startIndex;
      num3 = -1f;
    }
    if (chars[startIndex] == '+' || chars[startIndex] == '%')
      ++startIndex;
    for (int index = startIndex; index < num1 + 1; ++index)
    {
      if (!char.IsDigit(chars[index]) && chars[index] != '.')
        return -9999f;
      switch (decimalPointIndex - index)
      {
        case -3:
          num2 += (float) ((int) chars[index] - 48 /*0x30*/) * (1f / 1000f);
          break;
        case -2:
          num2 += (float) ((int) chars[index] - 48 /*0x30*/) * 0.01f;
          break;
        case -1:
          num2 += (float) ((int) chars[index] - 48 /*0x30*/) * 0.1f;
          break;
        case 1:
          num2 += (float) ((int) chars[index] - 48 /*0x30*/);
          break;
        case 2:
          num2 += (float) (((int) chars[index] - 48 /*0x30*/) * 10);
          break;
        case 3:
          num2 += (float) (((int) chars[index] - 48 /*0x30*/) * 100);
          break;
        case 4:
          num2 += (float) (((int) chars[index] - 48 /*0x30*/) * 1000);
          break;
      }
    }
    return num2 * num3;
  }

  protected bool ValidateHtmlTag(int[] chars, int startIndex, out int endIndex)
  {
    int tagCount = 0;
    byte num1 = 0;
    TagUnits tagUnits = TagUnits.Pixels;
    TagType tagType = TagType.None;
    int index1 = 0;
    this.m_xmlAttribute[index1].nameHashCode = 0;
    this.m_xmlAttribute[index1].valueType = TagType.None;
    this.m_xmlAttribute[index1].valueHashCode = 0;
    this.m_xmlAttribute[index1].valueStartIndex = 0;
    this.m_xmlAttribute[index1].valueLength = 0;
    this.m_xmlAttribute[index1].valueDecimalIndex = 0;
    endIndex = startIndex;
    bool flag1 = false;
    bool flag2 = false;
    for (int index2 = startIndex; index2 < chars.Length && chars[index2] != 0 && tagCount < this.m_htmlTag.Length && chars[index2] != 60; ++index2)
    {
      if (chars[index2] == 62)
      {
        flag2 = true;
        endIndex = index2;
        this.m_htmlTag[tagCount] = char.MinValue;
        break;
      }
      this.m_htmlTag[tagCount] = (char) chars[index2];
      ++tagCount;
      if (num1 == (byte) 1)
      {
        switch (tagType)
        {
          case TagType.None:
            if (chars[index2] == 43 || chars[index2] == 45 || char.IsDigit((char) chars[index2]))
            {
              tagType = TagType.NumericalValue;
              this.m_xmlAttribute[index1].valueType = TagType.NumericalValue;
              this.m_xmlAttribute[index1].valueStartIndex = tagCount - 1;
              ++this.m_xmlAttribute[index1].valueLength;
              break;
            }
            if (chars[index2] == 35)
            {
              tagType = TagType.ColorValue;
              this.m_xmlAttribute[index1].valueType = TagType.ColorValue;
              this.m_xmlAttribute[index1].valueStartIndex = tagCount - 1;
              ++this.m_xmlAttribute[index1].valueLength;
              break;
            }
            if (chars[index2] == 34)
            {
              tagType = TagType.StringValue;
              this.m_xmlAttribute[index1].valueType = TagType.StringValue;
              this.m_xmlAttribute[index1].valueStartIndex = tagCount;
              break;
            }
            tagType = TagType.StringValue;
            this.m_xmlAttribute[index1].valueType = TagType.StringValue;
            this.m_xmlAttribute[index1].valueStartIndex = tagCount - 1;
            this.m_xmlAttribute[index1].valueHashCode = (this.m_xmlAttribute[index1].valueHashCode << 5) + this.m_xmlAttribute[index1].valueHashCode ^ chars[index2];
            ++this.m_xmlAttribute[index1].valueLength;
            break;
          case TagType.NumericalValue:
            if (chars[index2] == 46)
              this.m_xmlAttribute[index1].valueDecimalIndex = tagCount - 1;
            if (chars[index2] == 112 /*0x70*/ || chars[index2] == 101 || chars[index2] == 37 || chars[index2] == 32 /*0x20*/)
            {
              num1 = (byte) 2;
              tagType = TagType.None;
              ++index1;
              this.m_xmlAttribute[index1].nameHashCode = 0;
              this.m_xmlAttribute[index1].valueType = TagType.None;
              this.m_xmlAttribute[index1].valueHashCode = 0;
              this.m_xmlAttribute[index1].valueStartIndex = 0;
              this.m_xmlAttribute[index1].valueLength = 0;
              this.m_xmlAttribute[index1].valueDecimalIndex = 0;
              if (chars[index2] == 101)
              {
                tagUnits = TagUnits.FontUnits;
                break;
              }
              if (chars[index2] == 37)
              {
                tagUnits = TagUnits.Percentage;
                break;
              }
              break;
            }
            if (num1 != (byte) 2)
            {
              ++this.m_xmlAttribute[index1].valueLength;
              break;
            }
            break;
          case TagType.StringValue:
            if (chars[index2] != 34)
            {
              this.m_xmlAttribute[index1].valueHashCode = (this.m_xmlAttribute[index1].valueHashCode << 5) + this.m_xmlAttribute[index1].valueHashCode ^ chars[index2];
              ++this.m_xmlAttribute[index1].valueLength;
              break;
            }
            num1 = (byte) 2;
            tagType = TagType.None;
            ++index1;
            this.m_xmlAttribute[index1].nameHashCode = 0;
            this.m_xmlAttribute[index1].valueType = TagType.None;
            this.m_xmlAttribute[index1].valueHashCode = 0;
            this.m_xmlAttribute[index1].valueStartIndex = 0;
            this.m_xmlAttribute[index1].valueLength = 0;
            this.m_xmlAttribute[index1].valueDecimalIndex = 0;
            break;
          case TagType.ColorValue:
            if (chars[index2] != 32 /*0x20*/)
            {
              ++this.m_xmlAttribute[index1].valueLength;
              break;
            }
            num1 = (byte) 2;
            tagType = TagType.None;
            ++index1;
            this.m_xmlAttribute[index1].nameHashCode = 0;
            this.m_xmlAttribute[index1].valueType = TagType.None;
            this.m_xmlAttribute[index1].valueHashCode = 0;
            this.m_xmlAttribute[index1].valueStartIndex = 0;
            this.m_xmlAttribute[index1].valueLength = 0;
            this.m_xmlAttribute[index1].valueDecimalIndex = 0;
            break;
        }
      }
      if (chars[index2] == 61)
        num1 = (byte) 1;
      if (num1 == (byte) 0 && chars[index2] == 32 /*0x20*/)
      {
        if (flag1)
          return false;
        flag1 = true;
        num1 = (byte) 2;
        tagType = TagType.None;
        ++index1;
        this.m_xmlAttribute[index1].nameHashCode = 0;
        this.m_xmlAttribute[index1].valueType = TagType.None;
        this.m_xmlAttribute[index1].valueHashCode = 0;
        this.m_xmlAttribute[index1].valueStartIndex = 0;
        this.m_xmlAttribute[index1].valueLength = 0;
        this.m_xmlAttribute[index1].valueDecimalIndex = 0;
      }
      if (num1 == (byte) 0)
        this.m_xmlAttribute[index1].nameHashCode = (this.m_xmlAttribute[index1].nameHashCode << 3) - this.m_xmlAttribute[index1].nameHashCode + chars[index2];
      if (num1 == (byte) 2 && chars[index2] == 32 /*0x20*/)
        num1 = (byte) 0;
    }
    if (!flag2 || this.tag_NoParsing && this.m_xmlAttribute[0].nameHashCode != 53822163 && this.m_xmlAttribute[0].nameHashCode != 49429939)
      return false;
    if (this.m_xmlAttribute[0].nameHashCode == 53822163 || this.m_xmlAttribute[0].nameHashCode == 49429939)
    {
      this.tag_NoParsing = false;
      return true;
    }
    if (this.m_htmlTag[0] == '#' && tagCount == 7)
    {
      this.m_htmlColor = this.HexCharsToColor(this.m_htmlTag, tagCount);
      this.m_colorStack.Add(this.m_htmlColor);
      return true;
    }
    if (this.m_htmlTag[0] == '#' && tagCount == 9)
    {
      this.m_htmlColor = this.HexCharsToColor(this.m_htmlTag, tagCount);
      this.m_colorStack.Add(this.m_htmlColor);
      return true;
    }
    switch (this.m_xmlAttribute[0].nameHashCode)
    {
      case -1885698441:
      case 457225591:
        this.m_fontWeightInternal = this.m_fontWeightStack.Remove();
        if (this.m_fontWeightInternal == 400)
          this.m_style &= ~FontStyles.Bold;
        return true;
      case -1883544150:
      case -1668324918:
        this.m_style &= ~FontStyles.LowerCase;
        return true;
      case -1847322671:
      case -1632103439:
        this.m_style &= ~FontStyles.SmallCaps;
        return true;
      case -1831660941:
      case -1616441709:
      case 47840323:
      case 52232547:
        this.m_style &= ~FontStyles.UpperCase;
        return true;
      case -1690034531:
      case -884817987:
        float num2 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num2 == -9999.0 || (double) num2 == 0.0)
          return false;
        this.m_marginRight = num2;
        switch (tagUnits)
        {
          case TagUnits.FontUnits:
            this.m_marginRight *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float) this.m_fontAsset.tabSize;
            break;
          case TagUnits.Percentage:
            this.m_marginRight = (float) (((double) this.m_marginWidth - ((double) this.m_width != -1.0 ? (double) this.m_width : 0.0)) * (double) this.m_marginRight / 100.0);
            break;
        }
        this.m_marginRight = (double) this.m_marginRight >= 0.0 ? this.m_marginRight : 0.0f;
        return true;
      case -855002522:
      case 1100728678:
        float num3 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num3 == -9999.0 || (double) num3 == 0.0)
          return false;
        this.m_marginLeft = num3;
        switch (tagUnits)
        {
          case TagUnits.FontUnits:
            this.m_marginLeft *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float) this.m_fontAsset.tabSize;
            break;
          case TagUnits.Percentage:
            this.m_marginLeft = (float) (((double) this.m_marginWidth - ((double) this.m_width != -1.0 ? (double) this.m_width : 0.0)) * (double) this.m_marginLeft / 100.0);
            break;
        }
        this.m_marginLeft = (double) this.m_marginLeft >= 0.0 ? this.m_marginLeft : 0.0f;
        return true;
      case -842693512:
      case 1109349752:
        float num4 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num4 == -9999.0 || (double) num4 == 0.0)
          return false;
        this.m_lineHeight = num4;
        switch (tagUnits)
        {
          case TagUnits.FontUnits:
            this.m_lineHeight *= this.m_fontAsset.fontInfo.LineHeight * this.m_fontScale;
            break;
          case TagUnits.Percentage:
            this.m_lineHeight = (float) ((double) this.m_fontAsset.fontInfo.LineHeight * (double) this.m_lineHeight / 100.0) * this.m_fontScale;
            break;
        }
        return true;
      case -842656867:
      case 1109386397:
        float num5 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num5 == -9999.0 || (double) num5 == 0.0)
          return false;
        switch (tagUnits)
        {
          case TagUnits.Pixels:
            this.tag_LineIndent = num5;
            break;
          case TagUnits.FontUnits:
            this.tag_LineIndent = num5;
            this.tag_LineIndent *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float) this.m_fontAsset.tabSize;
            break;
          case TagUnits.Percentage:
            this.tag_LineIndent = (float) ((double) this.m_marginWidth * (double) num5 / 100.0);
            break;
        }
        this.m_xAdvance += this.tag_LineIndent;
        return true;
      case -445573839:
      case 1897350193:
        this.m_lineHeight = 0.0f;
        return true;
      case -445537194:
      case 1897386838:
        this.tag_LineIndent = 0.0f;
        return true;
      case -330774850:
      case 2012149182:
        float num6 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num6 == -9999.0 || (double) num6 == 0.0)
          return false;
        if ((this.m_fontStyle & FontStyles.Bold) == FontStyles.Bold)
          return true;
        this.m_style &= ~FontStyles.Bold;
        switch ((int) num6)
        {
          case 100:
            this.m_fontWeightInternal = 100;
            break;
          case 200:
            this.m_fontWeightInternal = 200;
            break;
          case 300:
            this.m_fontWeightInternal = 300;
            break;
          case 400:
            this.m_fontWeightInternal = 400;
            break;
          case 500:
            this.m_fontWeightInternal = 500;
            break;
          case 600:
            this.m_fontWeightInternal = 600;
            break;
          case 700:
            this.m_fontWeightInternal = 700;
            this.m_style |= FontStyles.Bold;
            break;
          case 800:
            this.m_fontWeightInternal = 800;
            break;
          case 900:
            this.m_fontWeightInternal = 900;
            break;
        }
        this.m_fontWeightStack.Add(this.m_fontWeightInternal);
        return true;
      case 66:
      case 98:
        this.m_style |= FontStyles.Bold;
        this.m_fontWeightInternal = 700;
        this.m_fontWeightStack.Add(700);
        return true;
      case 73:
      case 105:
        this.m_style |= FontStyles.Italic;
        return true;
      case 83:
      case 115:
        this.m_style |= FontStyles.Strikethrough;
        return true;
      case 85:
      case 117:
        this.m_style |= FontStyles.Underline;
        return true;
      case 395:
      case 427:
        if ((this.m_fontStyle & FontStyles.Bold) != FontStyles.Bold)
        {
          this.m_style &= ~FontStyles.Bold;
          this.m_fontWeightInternal = this.m_fontWeightStack.Remove();
        }
        return true;
      case 402:
      case 434:
        this.m_style &= ~FontStyles.Italic;
        return true;
      case 412:
      case 444:
        if ((this.m_fontStyle & FontStyles.Strikethrough) != FontStyles.Strikethrough)
          this.m_style &= ~FontStyles.Strikethrough;
        return true;
      case 414:
      case 446:
        if ((this.m_fontStyle & FontStyles.Underline) != FontStyles.Underline)
          this.m_style &= ~FontStyles.Underline;
        return true;
      case 426:
        return true;
      case 4556:
      case 6380:
        float num7 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num7 == -9999.0)
          return false;
        switch (tagUnits)
        {
          case TagUnits.Pixels:
            this.m_xAdvance = num7;
            return true;
          case TagUnits.FontUnits:
            this.m_xAdvance = num7 * this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float) this.m_fontAsset.tabSize;
            return true;
          case TagUnits.Percentage:
            this.m_xAdvance = (float) ((double) this.m_marginWidth * (double) num7 / 100.0);
            return true;
          default:
            return false;
        }
      case 4728:
      case 6552:
        this.m_fontScaleMultiplier = (double) this.m_currentFontAsset.fontInfo.SubSize > 0.0 ? this.m_currentFontAsset.fontInfo.SubSize : 1f;
        this.m_baselineOffset = this.m_currentFontAsset.fontInfo.SubscriptOffset * this.m_fontScale * this.m_fontScaleMultiplier;
        this.m_style |= FontStyles.Subscript;
        return true;
      case 4742:
      case 6566:
        this.m_fontScaleMultiplier = (double) this.m_currentFontAsset.fontInfo.SubSize > 0.0 ? this.m_currentFontAsset.fontInfo.SubSize : 1f;
        this.m_baselineOffset = this.m_currentFontAsset.fontInfo.SuperscriptOffset * this.m_fontScale * this.m_fontScaleMultiplier;
        this.m_style |= FontStyles.Superscript;
        return true;
      case 20677:
      case 22501:
        this.m_isIgnoringAlignment = false;
        return true;
      case 20849:
      case 22673:
        if ((this.m_style & FontStyles.Subscript) == FontStyles.Subscript)
        {
          if ((this.m_style & FontStyles.Superscript) == FontStyles.Superscript)
          {
            this.m_fontScaleMultiplier = (double) this.m_currentFontAsset.fontInfo.SubSize > 0.0 ? this.m_currentFontAsset.fontInfo.SubSize : 1f;
            this.m_baselineOffset = this.m_currentFontAsset.fontInfo.SuperscriptOffset * this.m_fontScale * this.m_fontScaleMultiplier;
          }
          else
          {
            this.m_baselineOffset = 0.0f;
            this.m_fontScaleMultiplier = 1f;
          }
          this.m_style &= ~FontStyles.Subscript;
        }
        return true;
      case 20863:
      case 22687:
        if ((this.m_style & FontStyles.Superscript) == FontStyles.Superscript)
        {
          if ((this.m_style & FontStyles.Subscript) == FontStyles.Subscript)
          {
            this.m_fontScaleMultiplier = (double) this.m_currentFontAsset.fontInfo.SubSize > 0.0 ? this.m_currentFontAsset.fontInfo.SubSize : 1f;
            this.m_baselineOffset = this.m_currentFontAsset.fontInfo.SubscriptOffset * this.m_fontScale * this.m_fontScaleMultiplier;
          }
          else
          {
            this.m_baselineOffset = 0.0f;
            this.m_fontScaleMultiplier = 1f;
          }
          this.m_style &= ~FontStyles.Superscript;
        }
        return true;
      case 28511:
      case 41311:
        int valueHashCode1 = this.m_xmlAttribute[0].valueHashCode;
        int nameHashCode = this.m_xmlAttribute[1].nameHashCode;
        int valueHashCode2 = this.m_xmlAttribute[1].valueHashCode;
        if (valueHashCode1 == 764638571 || valueHashCode1 == 523367755)
        {
          this.m_currentFontAsset = this.m_materialReferences[0].fontAsset;
          this.m_currentMaterial = this.m_materialReferences[0].material;
          this.m_currentMaterialIndex = 0;
          this.m_fontScale = (float) ((double) this.m_currentFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
          this.m_materialReferenceStack.Add(this.m_materialReferences[0]);
          return true;
        }
        TMP_FontAsset fontAsset;
        if (!MaterialReferenceManager.TryGetFontAsset(valueHashCode1, out fontAsset))
        {
          fontAsset = UnityEngine.Resources.Load<TMP_FontAsset>(TMP_Settings.defaultFontAssetPath + new string(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength));
          if ((UnityEngine.Object) fontAsset == (UnityEngine.Object) null)
            return false;
          MaterialReferenceManager.AddFontAsset(fontAsset);
        }
        if (nameHashCode == 0 && valueHashCode2 == 0)
        {
          this.m_currentMaterial = fontAsset.material;
          this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, fontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
          this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
        }
        else
        {
          if (nameHashCode != 103415287 && nameHashCode != 72669687)
            return false;
          Material material;
          if (MaterialReferenceManager.TryGetMaterial(valueHashCode2, out material))
          {
            this.m_currentMaterial = material;
            this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, fontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
            this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
          }
          else
          {
            material = UnityEngine.Resources.Load<Material>(TMP_Settings.defaultFontAssetPath + new string(this.m_htmlTag, this.m_xmlAttribute[1].valueStartIndex, this.m_xmlAttribute[1].valueLength));
            if ((UnityEngine.Object) material == (UnityEngine.Object) null)
              return false;
            MaterialReferenceManager.AddFontMaterial(valueHashCode2, material);
            this.m_currentMaterial = material;
            this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, fontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
            this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
          }
        }
        this.m_currentFontAsset = fontAsset;
        this.m_fontScale = (float) ((double) this.m_currentFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
        return true;
      case 30266:
      case 43066:
        if (this.m_isParsingText)
        {
          int linkCount = this.m_textInfo.linkCount;
          if (linkCount + 1 > this.m_textInfo.linkInfo.Length)
            TMP_TextInfo.Resize<TMP_LinkInfo>(ref this.m_textInfo.linkInfo, linkCount + 1);
          this.m_textInfo.linkInfo[linkCount].textComponent = this;
          this.m_textInfo.linkInfo[linkCount].hashCode = this.m_xmlAttribute[0].valueHashCode;
          this.m_textInfo.linkInfo[linkCount].linkTextfirstCharacterIndex = this.m_characterCount;
          this.m_textInfo.linkInfo[linkCount].linkIdFirstCharacterIndex = startIndex + this.m_xmlAttribute[0].valueStartIndex;
          this.m_textInfo.linkInfo[linkCount].linkIdLength = this.m_xmlAttribute[0].valueLength;
          this.m_textInfo.linkInfo[linkCount].SetLinkID(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength);
        }
        return true;
      case 31169:
      case 43969:
        this.m_isNonBreakingSpace = true;
        return true;
      case 31191:
      case 43991:
        if (this.m_overflowMode == TextOverflowModes.Page)
        {
          this.m_xAdvance = 0.0f + this.tag_LineIndent + this.tag_Indent;
          this.m_lineOffset = 0.0f;
          ++this.m_pageNumber;
          this.m_isNewPage = true;
        }
        return true;
      case 32745:
      case 45545:
        float num8 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num8 == -9999.0 || (double) num8 == 0.0)
          return false;
        switch (tagUnits)
        {
          case TagUnits.Pixels:
            if (this.m_htmlTag[5] == '+')
            {
              this.m_currentFontSize = this.m_fontSize + num8;
              this.m_sizeStack.Add(this.m_currentFontSize);
              this.m_fontScale = (float) ((double) this.m_currentFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
              return true;
            }
            if (this.m_htmlTag[5] == '-')
            {
              this.m_currentFontSize = this.m_fontSize + num8;
              this.m_sizeStack.Add(this.m_currentFontSize);
              this.m_fontScale = (float) ((double) this.m_currentFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
              return true;
            }
            this.m_currentFontSize = num8;
            this.m_sizeStack.Add(this.m_currentFontSize);
            this.m_fontScale = (float) ((double) this.m_currentFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
            return true;
          case TagUnits.FontUnits:
            this.m_currentFontSize = this.m_fontSize * num8;
            this.m_sizeStack.Add(this.m_currentFontSize);
            this.m_fontScale = (float) ((double) this.m_currentFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
            return true;
          case TagUnits.Percentage:
            this.m_currentFontSize = (float) ((double) this.m_fontSize * (double) num8 / 100.0);
            this.m_sizeStack.Add(this.m_currentFontSize);
            this.m_fontScale = (float) ((double) this.m_currentFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
            return true;
          default:
            return false;
        }
      case 141358:
      case 154158:
        MaterialReference materialReference1 = this.m_materialReferenceStack.Remove();
        this.m_currentFontAsset = materialReference1.fontAsset;
        this.m_currentMaterial = materialReference1.material;
        this.m_currentMaterialIndex = materialReference1.index;
        this.m_fontScale = (float) ((double) this.m_currentFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
        return true;
      case 143113:
      case 155913:
        if (this.m_isParsingText)
        {
          this.m_textInfo.linkInfo[this.m_textInfo.linkCount].linkTextLength = this.m_characterCount - this.m_textInfo.linkInfo[this.m_textInfo.linkCount].linkTextfirstCharacterIndex;
          ++this.m_textInfo.linkCount;
        }
        return true;
      case 144016:
      case 156816:
        this.m_isNonBreakingSpace = false;
        return true;
      case 145592:
      case 158392:
        this.m_currentFontSize = this.m_sizeStack.Remove();
        this.m_fontScale = (float) ((double) this.m_currentFontSize / (double) this.m_currentFontAsset.fontInfo.PointSize * (double) this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1.0 : 0.10000000149011612));
        return true;
      case 186285:
      case 275917:
        switch (this.m_xmlAttribute[0].valueHashCode)
        {
          case -523808257:
            this.m_lineJustification = TextAlignmentOptions.Justified;
            return true;
          case -458210101:
            this.m_lineJustification = TextAlignmentOptions.Center;
            return true;
          case 3774683:
            this.m_lineJustification = TextAlignmentOptions.Left;
            return true;
          case 136703040:
            this.m_lineJustification = TextAlignmentOptions.Right;
            return true;
          default:
            return false;
        }
      case 186622:
      case 276254:
        if (this.m_xmlAttribute[0].valueLength != 3)
          return false;
        this.m_htmlColor.a = (byte) (this.HexToInt(this.m_htmlTag[7]) * 16 /*0x10*/ + this.HexToInt(this.m_htmlTag[8]));
        return true;
      case 192323:
      case 281955:
        if (this.m_htmlTag[6] == '#' && tagCount == 13)
        {
          this.m_htmlColor = this.HexCharsToColor(this.m_htmlTag, tagCount);
          this.m_colorStack.Add(this.m_htmlColor);
          return true;
        }
        if (this.m_htmlTag[6] == '#' && tagCount == 15)
        {
          this.m_htmlColor = this.HexCharsToColor(this.m_htmlTag, tagCount);
          this.m_colorStack.Add(this.m_htmlColor);
          return true;
        }
        switch (this.m_xmlAttribute[0].valueHashCode)
        {
          case -36881330:
            this.m_htmlColor = new Color32((byte) 160 /*0xA0*/, (byte) 32 /*0x20*/, (byte) 240 /*0xF0*/, byte.MaxValue);
            this.m_colorStack.Add(this.m_htmlColor);
            return true;
          case 125395:
            this.m_htmlColor = (Color32) Color.red;
            this.m_colorStack.Add(this.m_htmlColor);
            return true;
          case 3573310:
            this.m_htmlColor = (Color32) Color.blue;
            this.m_colorStack.Add(this.m_htmlColor);
            return true;
          case 26556144:
            this.m_htmlColor = new Color32(byte.MaxValue, (byte) 128 /*0x80*/, (byte) 0, byte.MaxValue);
            this.m_colorStack.Add(this.m_htmlColor);
            return true;
          case 117905991:
            this.m_htmlColor = (Color32) Color.black;
            this.m_colorStack.Add(this.m_htmlColor);
            return true;
          case 121463835:
            this.m_htmlColor = (Color32) Color.green;
            this.m_colorStack.Add(this.m_htmlColor);
            return true;
          case 140357351:
            this.m_htmlColor = (Color32) Color.white;
            this.m_colorStack.Add(this.m_htmlColor);
            return true;
          case 554054276:
            this.m_htmlColor = (Color32) Color.yellow;
            this.m_colorStack.Add(this.m_htmlColor);
            return true;
          default:
            return false;
        }
      case 230446:
      case 320078:
        float num9 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num9 == -9999.0 || (double) num9 == 0.0)
          return false;
        switch (tagUnits)
        {
          case TagUnits.Pixels:
            this.m_xAdvance += num9;
            return true;
          case TagUnits.FontUnits:
            this.m_xAdvance += num9 * this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float) this.m_fontAsset.tabSize;
            return true;
          case TagUnits.Percentage:
            return false;
          default:
            return false;
        }
      case 233057:
      case 322689:
        TMP_Style style1 = TMP_StyleSheet.GetStyle(this.m_xmlAttribute[0].valueHashCode);
        if (style1 == null)
          return false;
        this.m_styleStack.Add(style1.hashCode);
        for (int endIndex1 = 0; endIndex1 < style1.styleOpeningTagArray.Length; ++endIndex1)
        {
          if (style1.styleOpeningTagArray[endIndex1] == 60 && !this.ValidateHtmlTag(style1.styleOpeningTagArray, endIndex1 + 1, out endIndex1))
            return false;
        }
        return true;
      case 237918:
      case 327550:
        float num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num10 == -9999.0 || (double) num10 == 0.0)
          return false;
        switch (tagUnits)
        {
          case TagUnits.Pixels:
            this.m_width = num10;
            break;
          case TagUnits.FontUnits:
            return false;
          case TagUnits.Percentage:
            this.m_width = (float) ((double) this.m_marginWidth * (double) num10 / 100.0);
            break;
        }
        return true;
      case 280416:
        return false;
      case 976214:
      case 1065846:
        this.m_lineJustification = this.m_textAlignment;
        return true;
      case 982252:
      case 1071884:
        this.m_htmlColor = this.m_colorStack.Remove();
        return true;
      case 1022986:
      case 1112618:
        TMP_Style style2 = TMP_StyleSheet.GetStyle(this.m_xmlAttribute[0].valueHashCode);
        if (style2 == null)
        {
          style2 = TMP_StyleSheet.GetStyle(this.m_styleStack.CurrentItem());
          this.m_styleStack.Remove();
        }
        if (style2 == null)
          return false;
        for (int endIndex2 = 0; endIndex2 < style2.styleClosingTagArray.Length; ++endIndex2)
        {
          if (style2.styleClosingTagArray[endIndex2] == 60)
            this.ValidateHtmlTag(style2.styleClosingTagArray, endIndex2 + 1, out endIndex2);
        }
        return true;
      case 1027847:
      case 1117479:
        this.m_width = -1f;
        return true;
      case 1286342:
      case 1913798:
        int valueHashCode3 = this.m_xmlAttribute[0].valueHashCode;
        if (this.m_isParsingText)
        {
          this.m_actionStack.Add(valueHashCode3);
          Debug.Log((object) $"Action ID: [{valueHashCode3.ToString()}] First character index: {this.m_characterCount.ToString()}");
        }
        return true;
      case 1356515:
      case 1983971:
        float num11 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num11 == -9999.0 || (double) num11 == 0.0)
          return false;
        switch (tagUnits)
        {
          case TagUnits.Pixels:
            this.m_cSpacing = num11;
            break;
          case TagUnits.FontUnits:
            this.m_cSpacing = num11;
            this.m_cSpacing *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float) this.m_fontAsset.tabSize;
            break;
          case TagUnits.Percentage:
            return false;
        }
        return true;
      case 1441524:
      case 2068980:
        float num12 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num12 == -9999.0 || (double) num12 == 0.0)
          return false;
        switch (tagUnits)
        {
          case TagUnits.Pixels:
            this.tag_Indent = num12;
            break;
          case TagUnits.FontUnits:
            this.tag_Indent = num12;
            this.tag_Indent *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float) this.m_fontAsset.tabSize;
            break;
          case TagUnits.Percentage:
            this.tag_Indent = (float) ((double) this.m_marginWidth * (double) num12 / 100.0);
            break;
        }
        this.m_indentStack.Add(this.tag_Indent);
        this.m_xAdvance = this.tag_Indent;
        return true;
      case 1482398:
      case 2109854:
        float num13 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num13 == -9999.0 || (double) num13 == 0.0)
          return false;
        this.m_marginLeft = num13;
        switch (tagUnits)
        {
          case TagUnits.FontUnits:
            this.m_marginLeft *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float) this.m_fontAsset.tabSize;
            break;
          case TagUnits.Percentage:
            this.m_marginLeft = (float) (((double) this.m_marginWidth - ((double) this.m_width != -1.0 ? (double) this.m_width : 0.0)) * (double) this.m_marginLeft / 100.0);
            break;
        }
        this.m_marginLeft = (double) this.m_marginLeft >= 0.0 ? this.m_marginLeft : 0.0f;
        this.m_marginRight = this.m_marginLeft;
        return true;
      case 1524585:
      case 2152041:
        float num14 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num14 == -9999.0 || (double) num14 == 0.0)
          return false;
        switch (tagUnits)
        {
          case TagUnits.Pixels:
            this.m_monoSpacing = num14;
            break;
          case TagUnits.FontUnits:
            this.m_monoSpacing = num14;
            this.m_monoSpacing *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float) this.m_fontAsset.tabSize;
            break;
          case TagUnits.Percentage:
            return false;
        }
        return true;
      case 1619421:
      case 2246877:
        int valueHashCode4 = this.m_xmlAttribute[0].valueHashCode;
        if (this.m_xmlAttribute[0].valueType == TagType.None || this.m_xmlAttribute[0].valueType == TagType.NumericalValue)
        {
          if ((UnityEngine.Object) this.m_defaultSpriteAsset == (UnityEngine.Object) null)
            this.m_defaultSpriteAsset = !((UnityEngine.Object) TMP_Settings.defaultSpriteAsset != (UnityEngine.Object) null) ? UnityEngine.Resources.Load<TMP_SpriteAsset>("Sprite Assets/Default Sprite Asset") : TMP_Settings.defaultSpriteAsset;
          this.m_currentSpriteAsset = this.m_defaultSpriteAsset;
          if ((UnityEngine.Object) this.m_currentSpriteAsset == (UnityEngine.Object) null)
            return false;
        }
        else
        {
          TMP_SpriteAsset spriteAsset;
          if (MaterialReferenceManager.TryGetSpriteAsset(valueHashCode4, out spriteAsset))
          {
            this.m_currentSpriteAsset = spriteAsset;
          }
          else
          {
            if ((UnityEngine.Object) spriteAsset == (UnityEngine.Object) null)
              spriteAsset = UnityEngine.Resources.Load<TMP_SpriteAsset>(TMP_Settings.defaultSpriteAssetPath + new string(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength));
            if ((UnityEngine.Object) spriteAsset == (UnityEngine.Object) null)
              return false;
            MaterialReferenceManager.AddSpriteAsset(valueHashCode4, spriteAsset);
            this.m_currentSpriteAsset = spriteAsset;
          }
        }
        if (this.m_xmlAttribute[0].valueType == TagType.NumericalValue)
        {
          int num15 = (int) this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
          if (num15 == -9999 || num15 > this.m_currentSpriteAsset.spriteInfoList.Count - 1)
            return false;
          this.m_spriteIndex = num15;
        }
        else if (this.m_xmlAttribute[1].nameHashCode == 43347 || this.m_xmlAttribute[1].nameHashCode == 30547)
        {
          int spriteIndex = this.m_currentSpriteAsset.GetSpriteIndex(this.m_xmlAttribute[1].valueHashCode);
          if (spriteIndex == -1)
            return false;
          this.m_spriteIndex = spriteIndex;
        }
        else
        {
          if (this.m_xmlAttribute[1].nameHashCode != 295562 && this.m_xmlAttribute[1].nameHashCode != 205930)
            return false;
          int num16 = (int) this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[1].valueStartIndex, this.m_xmlAttribute[1].valueLength, this.m_xmlAttribute[1].valueDecimalIndex);
          if (num16 == -9999 || num16 > this.m_currentSpriteAsset.spriteInfoList.Count - 1)
            return false;
          this.m_spriteIndex = num16;
        }
        this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentSpriteAsset.material, this.m_currentSpriteAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
        this.m_spriteColor = TMP_Text.s_colorWhite;
        this.m_tintSprite = false;
        if (this.m_xmlAttribute[1].nameHashCode == 45819 || this.m_xmlAttribute[1].nameHashCode == 33019)
          this.m_tintSprite = (double) this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[1].valueStartIndex, this.m_xmlAttribute[1].valueLength, this.m_xmlAttribute[1].valueDecimalIndex) != 0.0;
        else if (this.m_xmlAttribute[2].nameHashCode == 45819 || this.m_xmlAttribute[2].nameHashCode == 33019)
          this.m_tintSprite = (double) this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[2].valueStartIndex, this.m_xmlAttribute[2].valueLength, this.m_xmlAttribute[2].valueDecimalIndex) != 0.0;
        if (this.m_xmlAttribute[1].nameHashCode == 281955 || this.m_xmlAttribute[1].nameHashCode == 192323)
          this.m_spriteColor = this.HexCharsToColor(this.m_htmlTag, this.m_xmlAttribute[1].valueStartIndex, this.m_xmlAttribute[1].valueLength);
        else if (this.m_xmlAttribute[2].nameHashCode == 281955 || this.m_xmlAttribute[2].nameHashCode == 192323)
          this.m_spriteColor = this.HexCharsToColor(this.m_htmlTag, this.m_xmlAttribute[2].valueStartIndex, this.m_xmlAttribute[2].valueLength);
        this.m_xmlAttribute[1].nameHashCode = 0;
        this.m_xmlAttribute[2].nameHashCode = 0;
        this.m_textElementType = TMP_TextElementType.Sprite;
        return true;
      case 1750458:
        return false;
      case 6815845:
      case 7443301:
        if (this.m_isParsingText)
        {
          int num17 = this.m_actionStack.CurrentItem();
          string str1 = num17.ToString();
          num17 = this.m_characterCount - 1;
          string str2 = num17.ToString();
          Debug.Log((object) $"Action ID: [{str1}] Last character index: {str2}");
        }
        this.m_actionStack.Remove();
        return true;
      case 6886018:
      case 7513474:
        this.m_cSpacing = 0.0f;
        return true;
      case 6971027:
      case 7598483:
        this.tag_Indent = this.m_indentStack.Remove();
        return true;
      case 7011901:
      case 7639357:
        this.m_marginLeft = 0.0f;
        this.m_marginRight = 0.0f;
        return true;
      case 7054088:
      case 7681544:
        this.m_monoSpacing = 0.0f;
        return true;
      case 9133802:
      case 13526026:
      case 566686826:
      case 781906058:
        this.m_style |= FontStyles.UpperCase;
        return true;
      case 10723418:
      case 15115642:
        this.tag_NoParsing = true;
        return true;
      case 11642281:
      case 16034505:
        float num18 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
        if ((double) num18 == -9999.0 || (double) num18 == 0.0)
          return false;
        switch (tagUnits)
        {
          case TagUnits.Pixels:
            this.m_baselineOffset = num18;
            return true;
          case TagUnits.FontUnits:
            this.m_baselineOffset = num18 * this.m_fontScale * this.m_fontAsset.fontInfo.Ascender;
            return true;
          case TagUnits.Percentage:
            return false;
          default:
            return false;
        }
      case 50348802:
      case 54741026:
        this.m_baselineOffset = 0.0f;
        return true;
      case 72669687:
      case 103415287:
        int valueHashCode5 = this.m_xmlAttribute[0].valueHashCode;
        switch (valueHashCode5)
        {
          case 523367755:
          case 764638571:
            if (this.m_currentFontAsset.atlas.GetInstanceID() != this.m_currentMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
              return false;
            this.m_currentMaterial = this.m_materialReferences[0].material;
            this.m_currentMaterialIndex = 0;
            this.m_materialReferenceStack.Add(this.m_materialReferences[0]);
            return true;
          default:
            Material material1;
            if (MaterialReferenceManager.TryGetMaterial(valueHashCode5, out material1))
            {
              if (this.m_currentFontAsset.atlas.GetInstanceID() != material1.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
                return false;
              this.m_currentMaterial = material1;
              this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
              this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
            }
            else
            {
              material1 = UnityEngine.Resources.Load<Material>(TMP_Settings.defaultFontAssetPath + new string(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength));
              if ((UnityEngine.Object) material1 == (UnityEngine.Object) null || this.m_currentFontAsset.atlas.GetInstanceID() != material1.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
                return false;
              MaterialReferenceManager.AddFontMaterial(valueHashCode5, material1);
              this.m_currentMaterial = material1;
              this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
              this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
            }
            return true;
        }
      case 343615334:
      case 374360934:
        if (this.m_currentMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID() != this.m_materialReferenceStack.PreviousItem().material.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
          return false;
        MaterialReference materialReference2 = this.m_materialReferenceStack.Remove();
        this.m_currentMaterial = materialReference2.material;
        this.m_currentMaterialIndex = materialReference2.index;
        return true;
      case 514803617:
      case 730022849:
        this.m_style |= FontStyles.LowerCase;
        return true;
      case 551025096:
      case 766244328:
        this.m_style |= FontStyles.SmallCaps;
        return true;
      default:
        return false;
    }
  }

  protected enum TextInputSources
  {
    Text,
    SetText,
    SetCharArray,
    String,
  }
}
