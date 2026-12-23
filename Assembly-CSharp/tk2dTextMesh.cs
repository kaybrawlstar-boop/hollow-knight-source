// Decompiled with JetBrains decompiler
// Type: tk2dTextMesh
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Text;
using tk2dRuntime;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
[RequireComponent(typeof (MeshFilter))]
[RequireComponent(typeof (MeshRenderer))]
[AddComponentMenu("2D Toolkit/Text/tk2dTextMesh")]
public class tk2dTextMesh : MonoBehaviour, ISpriteCollectionForceBuild
{
  private tk2dFontData _fontInst;
  private string _formattedText = "";
  [SerializeField]
  private tk2dFontData _font;
  [SerializeField]
  private string _text = "";
  [SerializeField]
  private Color _color = Color.white;
  [SerializeField]
  private Color _color2 = Color.white;
  [SerializeField]
  private bool _useGradient;
  [SerializeField]
  private int _textureGradient;
  [SerializeField]
  private TextAnchor _anchor = TextAnchor.LowerLeft;
  [SerializeField]
  private Vector3 _scale = new Vector3(1f, 1f, 1f);
  [SerializeField]
  private bool _kerning;
  [SerializeField]
  private int _maxChars = 16 /*0x10*/;
  [SerializeField]
  private bool _inlineStyling;
  [SerializeField]
  private bool _formatting;
  [SerializeField]
  private int _wordWrapWidth;
  [SerializeField]
  private float spacing;
  [SerializeField]
  private float lineSpacing;
  [SerializeField]
  private tk2dTextMeshData data = new tk2dTextMeshData();
  private Vector3[] vertices;
  private Vector2[] uvs;
  private Vector2[] uv2;
  private Color32[] colors;
  private Color32[] untintedColors;
  private tk2dTextMesh.UpdateFlags updateFlags = tk2dTextMesh.UpdateFlags.UpdateBuffers;
  private Mesh mesh;
  private MeshFilter meshFilter;
  private Renderer _cachedRenderer;

  public string FormattedText => this._formattedText;

  private void UpgradeData()
  {
    if (this.data.version != 1)
    {
      this.data.font = this._font;
      this.data.text = this._text;
      this.data.color = this._color;
      this.data.color2 = this._color2;
      this.data.useGradient = this._useGradient;
      this.data.textureGradient = this._textureGradient;
      this.data.anchor = this._anchor;
      this.data.scale = this._scale;
      this.data.kerning = this._kerning;
      this.data.maxChars = this._maxChars;
      this.data.inlineStyling = this._inlineStyling;
      this.data.formatting = this._formatting;
      this.data.wordWrapWidth = this._wordWrapWidth;
      this.data.spacing = this.spacing;
      this.data.lineSpacing = this.lineSpacing;
    }
    this.data.version = 1;
  }

  private static int GetInlineStyleCommandLength(int cmdSymbol)
  {
    int styleCommandLength = 0;
    switch (cmdSymbol)
    {
      case 67:
        styleCommandLength = 9;
        break;
      case 71:
        styleCommandLength = 17;
        break;
      case 99:
        styleCommandLength = 5;
        break;
      case 103:
        styleCommandLength = 9;
        break;
    }
    return styleCommandLength;
  }

  public string FormatText(string unformattedString)
  {
    string _targetString = "";
    this.FormatText(ref _targetString, unformattedString);
    return _targetString;
  }

  private void FormatText() => this.FormatText(ref this._formattedText, this.data.text);

  private void FormatText(ref string _targetString, string _source)
  {
    this.InitInstance();
    if (!this.formatting || this.wordWrapWidth == 0 || this._fontInst.texelSize == Vector2.zero)
    {
      _targetString = _source;
    }
    else
    {
      float num1 = this._fontInst.texelSize.x * (float) this.wordWrapWidth;
      StringBuilder stringBuilder = new StringBuilder(_source.Length);
      float num2 = 0.0f;
      float num3 = 0.0f;
      int num4 = -1;
      int num5 = -1;
      bool flag = false;
      for (int index1 = 0; index1 < _source.Length; ++index1)
      {
        char key = _source[index1];
        int num6 = key == '^' ? 1 : 0;
        tk2dFontChar tk2dFontChar;
        if (this._fontInst.useDictionary)
        {
          if (!this._fontInst.charDict.ContainsKey((int) key))
            key = char.MinValue;
          tk2dFontChar = this._fontInst.charDict[(int) key];
        }
        else
        {
          if ((int) key >= this._fontInst.chars.Length)
            key = char.MinValue;
          tk2dFontChar = this._fontInst.chars[(int) key];
        }
        if (num6 != 0)
          key = '^';
        if (flag)
        {
          flag = false;
        }
        else
        {
          if (this.data.inlineStyling && key == '^' && index1 + 1 < _source.Length)
          {
            if (_source[index1 + 1] == '^')
            {
              flag = true;
              stringBuilder.Append('^');
            }
            else
            {
              int num7 = 1 + tk2dTextMesh.GetInlineStyleCommandLength((int) _source[index1 + 1]);
              for (int index2 = 0; index2 < num7; ++index2)
              {
                if (index1 + index2 < _source.Length)
                  stringBuilder.Append(_source[index1 + index2]);
              }
              index1 += num7 - 1;
              continue;
            }
          }
          switch (key)
          {
            case '\n':
              num2 = 0.0f;
              num3 = 0.0f;
              num4 = stringBuilder.Length;
              num5 = index1;
              break;
            case ' ':
              num2 += (tk2dFontChar.advance + this.data.spacing) * this.data.scale.x;
              num3 = num2;
              num4 = stringBuilder.Length;
              num5 = index1;
              break;
            default:
              if ((double) num2 + (double) tk2dFontChar.p1.x * (double) this.data.scale.x > (double) num1)
              {
                if ((double) num3 > 0.0)
                {
                  num3 = 0.0f;
                  num2 = 0.0f;
                  stringBuilder.Remove(num4 + 1, stringBuilder.Length - num4 - 1);
                  stringBuilder.Append('\n');
                  index1 = num5;
                  continue;
                }
                stringBuilder.Append('\n');
                num2 = (tk2dFontChar.advance + this.data.spacing) * this.data.scale.x;
                break;
              }
              num2 += (tk2dFontChar.advance + this.data.spacing) * this.data.scale.x;
              break;
          }
          stringBuilder.Append(key);
        }
      }
      _targetString = stringBuilder.ToString();
    }
  }

  private void SetNeedUpdate(tk2dTextMesh.UpdateFlags uf)
  {
    if (this.updateFlags == tk2dTextMesh.UpdateFlags.UpdateNone)
    {
      this.updateFlags |= uf;
      tk2dUpdateManager.QueueCommit(this);
    }
    else
      this.updateFlags |= uf;
  }

  public tk2dFontData font
  {
    get
    {
      this.UpgradeData();
      return this.data.font;
    }
    set
    {
      this.UpgradeData();
      this.data.font = value;
      this._fontInst = this.data.font.inst;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
      this.UpdateMaterial();
    }
  }

  public bool formatting
  {
    get
    {
      this.UpgradeData();
      return this.data.formatting;
    }
    set
    {
      this.UpgradeData();
      if (this.data.formatting == value)
        return;
      this.data.formatting = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public int wordWrapWidth
  {
    get
    {
      this.UpgradeData();
      return this.data.wordWrapWidth;
    }
    set
    {
      this.UpgradeData();
      if (this.data.wordWrapWidth == value)
        return;
      this.data.wordWrapWidth = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public string text
  {
    get
    {
      this.UpgradeData();
      return this.data.text;
    }
    set
    {
      this.UpgradeData();
      this.data.text = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public Color color
  {
    get
    {
      this.UpgradeData();
      return this.data.color;
    }
    set
    {
      this.UpgradeData();
      this.data.color = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateColors);
    }
  }

  public Color color2
  {
    get
    {
      this.UpgradeData();
      return this.data.color2;
    }
    set
    {
      this.UpgradeData();
      this.data.color2 = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateColors);
    }
  }

  public bool useGradient
  {
    get
    {
      this.UpgradeData();
      return this.data.useGradient;
    }
    set
    {
      this.UpgradeData();
      this.data.useGradient = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateColors);
    }
  }

  public TextAnchor anchor
  {
    get
    {
      this.UpgradeData();
      return this.data.anchor;
    }
    set
    {
      this.UpgradeData();
      this.data.anchor = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public Vector3 scale
  {
    get
    {
      this.UpgradeData();
      return this.data.scale;
    }
    set
    {
      this.UpgradeData();
      this.data.scale = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public bool kerning
  {
    get
    {
      this.UpgradeData();
      return this.data.kerning;
    }
    set
    {
      this.UpgradeData();
      this.data.kerning = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public int maxChars
  {
    get
    {
      this.UpgradeData();
      return this.data.maxChars;
    }
    set
    {
      this.UpgradeData();
      this.data.maxChars = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateBuffers);
    }
  }

  public int textureGradient
  {
    get
    {
      this.UpgradeData();
      return this.data.textureGradient;
    }
    set
    {
      this.UpgradeData();
      this.data.textureGradient = value % this.font.gradientCount;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public bool inlineStyling
  {
    get
    {
      this.UpgradeData();
      return this.data.inlineStyling;
    }
    set
    {
      this.UpgradeData();
      this.data.inlineStyling = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public float Spacing
  {
    get
    {
      this.UpgradeData();
      return this.data.spacing;
    }
    set
    {
      this.UpgradeData();
      if ((double) this.data.spacing == (double) value)
        return;
      this.data.spacing = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public float LineSpacing
  {
    get
    {
      this.UpgradeData();
      return this.data.lineSpacing;
    }
    set
    {
      this.UpgradeData();
      if ((double) this.data.lineSpacing == (double) value)
        return;
      this.data.lineSpacing = value;
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateText);
    }
  }

  public int SortingOrder
  {
    get => this.CachedRenderer.sortingOrder;
    set
    {
      if (this.CachedRenderer.sortingOrder == value)
        return;
      this.data.renderLayer = value;
      this.CachedRenderer.sortingOrder = value;
    }
  }

  private void InitInstance()
  {
    if (this.data == null || !((UnityEngine.Object) this.data.font != (UnityEngine.Object) null))
      return;
    this._fontInst = this.data.font.inst;
    this._fontInst.InitDictionary();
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

  private void Awake()
  {
    this.UpgradeData();
    if ((UnityEngine.Object) this.data.font != (UnityEngine.Object) null)
      this._fontInst = this.data.font.inst;
    this.updateFlags = tk2dTextMesh.UpdateFlags.UpdateBuffers;
    if ((UnityEngine.Object) this.data.font != (UnityEngine.Object) null)
    {
      this.Init();
      this.UpdateMaterial();
    }
    this.updateFlags = tk2dTextMesh.UpdateFlags.UpdateNone;
  }

  protected void OnDestroy()
  {
    if ((UnityEngine.Object) this.meshFilter == (UnityEngine.Object) null)
      this.meshFilter = this.GetComponent<MeshFilter>();
    if ((UnityEngine.Object) this.meshFilter != (UnityEngine.Object) null)
      this.mesh = this.meshFilter.sharedMesh;
    if (!(bool) (UnityEngine.Object) this.mesh)
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.mesh, true);
    this.meshFilter.mesh = (Mesh) null;
  }

  private bool useInlineStyling => this.inlineStyling && this._fontInst.textureGradients;

  public int NumDrawnCharacters()
  {
    int num = this.NumTotalCharacters();
    if (num > this.data.maxChars)
      num = this.data.maxChars;
    return num;
  }

  public int NumTotalCharacters()
  {
    this.InitInstance();
    if ((this.updateFlags & (tk2dTextMesh.UpdateFlags.UpdateText | tk2dTextMesh.UpdateFlags.UpdateBuffers)) != tk2dTextMesh.UpdateFlags.UpdateNone)
      this.FormatText();
    int num1 = 0;
    for (int index = 0; index < this._formattedText.Length; ++index)
    {
      int key = (int) this._formattedText[index];
      int num2 = key == 94 ? 1 : 0;
      if (this._fontInst.useDictionary)
      {
        if (!this._fontInst.charDict.ContainsKey(key))
          key = 0;
      }
      else if (key >= this._fontInst.chars.Length)
        key = 0;
      if (num2 != 0)
        key = 94;
      if (key != 10)
      {
        if (this.data.inlineStyling && key == 94 && index + 1 < this._formattedText.Length)
        {
          if (this._formattedText[index + 1] == '^')
          {
            ++index;
          }
          else
          {
            index += tk2dTextMesh.GetInlineStyleCommandLength((int) this._formattedText[index + 1]);
            continue;
          }
        }
        ++num1;
      }
    }
    return num1;
  }

  [Obsolete("Use GetEstimatedMeshBoundsForString().size instead")]
  public Vector2 GetMeshDimensionsForString(string str)
  {
    return tk2dTextGeomGen.GetMeshDimensionsForString(str, tk2dTextGeomGen.Data(this.data, this._fontInst, this._formattedText));
  }

  public Bounds GetEstimatedMeshBoundsForString(string str)
  {
    this.InitInstance();
    tk2dTextGeomGen.GeomData geomData = tk2dTextGeomGen.Data(this.data, this._fontInst, this._formattedText);
    Vector2 dimensionsForString = tk2dTextGeomGen.GetMeshDimensionsForString(this.FormatText(str), geomData);
    float yanchorForHeight = tk2dTextGeomGen.GetYAnchorForHeight(dimensionsForString.y, geomData);
    double xanchorForWidth = (double) tk2dTextGeomGen.GetXAnchorForWidth(dimensionsForString.x, geomData);
    float num1 = (this._fontInst.lineHeight + this.data.lineSpacing) * this.data.scale.y;
    double num2 = (double) dimensionsForString.x * 0.5;
    return new Bounds(new Vector3((float) (xanchorForWidth + num2), yanchorForHeight + dimensionsForString.y * 0.5f + num1, 0.0f), Vector3.Scale((Vector3) dimensionsForString, new Vector3(1f, -1f, 1f)));
  }

  public void Init(bool force)
  {
    if (force)
      this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateBuffers);
    this.Init();
  }

  public void Init()
  {
    if (!(bool) (UnityEngine.Object) this._fontInst || (this.updateFlags & tk2dTextMesh.UpdateFlags.UpdateBuffers) == tk2dTextMesh.UpdateFlags.UpdateNone && !((UnityEngine.Object) this.mesh == (UnityEngine.Object) null))
      return;
    this._fontInst.InitDictionary();
    this.FormatText();
    tk2dTextGeomGen.GeomData geomData = tk2dTextGeomGen.Data(this.data, this._fontInst, this._formattedText);
    int numVertices;
    int numIndices;
    tk2dTextGeomGen.GetTextMeshGeomDesc(out numVertices, out numIndices, geomData);
    this.vertices = new Vector3[numVertices];
    this.uvs = new Vector2[numVertices];
    this.colors = new Color32[numVertices];
    this.untintedColors = new Color32[numVertices];
    if (this._fontInst.textureGradients)
      this.uv2 = new Vector2[numVertices];
    int[] indices = new int[numIndices];
    int target = tk2dTextGeomGen.SetTextMeshGeom(this.vertices, this.uvs, this.uv2, this.untintedColors, 0, geomData);
    if (!this._fontInst.isPacked)
    {
      Color32 color = (Color32) this.data.color;
      Color32 color32_1 = (Color32) (this.data.useGradient ? this.data.color2 : this.data.color);
      for (int index = 0; index < numVertices; ++index)
      {
        Color32 color32_2 = index % 4 < 2 ? color : color32_1;
        byte r = (byte) ((int) this.untintedColors[index].r * (int) color32_2.r / (int) byte.MaxValue);
        byte g = (byte) ((int) this.untintedColors[index].g * (int) color32_2.g / (int) byte.MaxValue);
        byte b = (byte) ((int) this.untintedColors[index].b * (int) color32_2.b / (int) byte.MaxValue);
        byte a = (byte) ((int) this.untintedColors[index].a * (int) color32_2.a / (int) byte.MaxValue);
        if (this._fontInst.premultipliedAlpha)
        {
          r = (byte) ((int) r * (int) a / (int) byte.MaxValue);
          g = (byte) ((int) g * (int) a / (int) byte.MaxValue);
          b = (byte) ((int) b * (int) a / (int) byte.MaxValue);
        }
        this.colors[index] = new Color32(r, g, b, a);
      }
    }
    else
      this.colors = this.untintedColors;
    tk2dTextGeomGen.SetTextMeshIndices(indices, 0, 0, geomData, target);
    if ((UnityEngine.Object) this.mesh == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.meshFilter == (UnityEngine.Object) null)
        this.meshFilter = this.GetComponent<MeshFilter>();
      this.mesh = new Mesh();
      this.mesh.MarkDynamic();
      this.mesh.hideFlags = HideFlags.DontSave;
      this.meshFilter.mesh = this.mesh;
    }
    else
      this.mesh.Clear();
    this.mesh.vertices = this.vertices;
    this.mesh.uv = this.uvs;
    if (this.font.textureGradients)
      this.mesh.uv2 = this.uv2;
    this.mesh.triangles = indices;
    this.mesh.colors32 = this.colors;
    this.mesh.RecalculateBounds();
    this.mesh.bounds = tk2dBaseSprite.AdjustedMeshBounds(this.mesh.bounds, this.data.renderLayer);
    this.updateFlags = tk2dTextMesh.UpdateFlags.UpdateNone;
  }

  public void Commit() => tk2dUpdateManager.FlushQueues();

  public void DoNotUse__CommitInternal()
  {
    this.InitInstance();
    if ((UnityEngine.Object) this._fontInst == (UnityEngine.Object) null)
      return;
    this._fontInst.InitDictionary();
    if ((this.updateFlags & tk2dTextMesh.UpdateFlags.UpdateBuffers) != tk2dTextMesh.UpdateFlags.UpdateNone || (UnityEngine.Object) this.mesh == (UnityEngine.Object) null)
    {
      this.Init();
    }
    else
    {
      if ((this.updateFlags & tk2dTextMesh.UpdateFlags.UpdateText) != tk2dTextMesh.UpdateFlags.UpdateNone)
      {
        this.FormatText();
        for (int index = tk2dTextGeomGen.SetTextMeshGeom(this.vertices, this.uvs, this.uv2, this.untintedColors, 0, tk2dTextGeomGen.Data(this.data, this._fontInst, this._formattedText)); index < this.data.maxChars; ++index)
          this.vertices[index * 4] = this.vertices[index * 4 + 1] = this.vertices[index * 4 + 2] = this.vertices[index * 4 + 3] = Vector3.zero;
        this.mesh.vertices = this.vertices;
        this.mesh.uv = this.uvs;
        if (this._fontInst.textureGradients)
          this.mesh.uv2 = this.uv2;
        if (this._fontInst.isPacked)
        {
          this.colors = this.untintedColors;
          this.mesh.colors32 = this.colors;
        }
        if (this.data.inlineStyling)
          this.SetNeedUpdate(tk2dTextMesh.UpdateFlags.UpdateColors);
        this.mesh.RecalculateBounds();
        this.mesh.bounds = tk2dBaseSprite.AdjustedMeshBounds(this.mesh.bounds, this.data.renderLayer);
      }
      if (!this.font.isPacked && (this.updateFlags & tk2dTextMesh.UpdateFlags.UpdateColors) != tk2dTextMesh.UpdateFlags.UpdateNone)
      {
        Color32 color = (Color32) this.data.color;
        Color32 color32_1 = (Color32) (this.data.useGradient ? this.data.color2 : this.data.color);
        for (int index = 0; index < this.colors.Length; ++index)
        {
          Color32 color32_2 = index % 4 < 2 ? color : color32_1;
          byte r = (byte) ((int) this.untintedColors[index].r * (int) color32_2.r / (int) byte.MaxValue);
          byte g = (byte) ((int) this.untintedColors[index].g * (int) color32_2.g / (int) byte.MaxValue);
          byte b = (byte) ((int) this.untintedColors[index].b * (int) color32_2.b / (int) byte.MaxValue);
          byte a = (byte) ((int) this.untintedColors[index].a * (int) color32_2.a / (int) byte.MaxValue);
          if (this._fontInst.premultipliedAlpha)
          {
            r = (byte) ((int) r * (int) a / (int) byte.MaxValue);
            g = (byte) ((int) g * (int) a / (int) byte.MaxValue);
            b = (byte) ((int) b * (int) a / (int) byte.MaxValue);
          }
          this.colors[index] = new Color32(r, g, b, a);
        }
        this.mesh.colors32 = this.colors;
      }
    }
    this.updateFlags = tk2dTextMesh.UpdateFlags.UpdateNone;
  }

  public void MakePixelPerfect()
  {
    float num1 = 1f;
    tk2dCamera tk2dCamera = tk2dCamera.CameraForLayer(this.gameObject.layer);
    if ((UnityEngine.Object) tk2dCamera != (UnityEngine.Object) null)
    {
      if (this._fontInst.version < 1)
        Debug.LogError((object) "Need to rebuild font.");
      float distance = this.transform.position.z - tk2dCamera.transform.position.z;
      float num2 = this._fontInst.invOrthoSize * this._fontInst.halfTargetHeight;
      num1 = tk2dCamera.GetSizeAtDistance(distance) * num2;
    }
    else if ((bool) (UnityEngine.Object) Camera.main)
      num1 = (!Camera.main.orthographic ? tk2dPixelPerfectHelper.CalculateScaleForPerspectiveCamera(Camera.main.fieldOfView, this.transform.position.z - Camera.main.transform.position.z) : Camera.main.orthographicSize) * this._fontInst.invOrthoSize;
    this.scale = new Vector3(Mathf.Sign(this.scale.x) * num1, Mathf.Sign(this.scale.y) * num1, Mathf.Sign(this.scale.z) * num1);
  }

  public bool UsesSpriteCollection(tk2dSpriteCollectionData spriteCollection)
  {
    return !((UnityEngine.Object) this.data.font != (UnityEngine.Object) null) || !((UnityEngine.Object) this.data.font.spriteCollection != (UnityEngine.Object) null) || (UnityEngine.Object) this.data.font.spriteCollection == (UnityEngine.Object) spriteCollection;
  }

  private void UpdateMaterial()
  {
    if (!((UnityEngine.Object) this.GetComponent<Renderer>().sharedMaterial != (UnityEngine.Object) this._fontInst.materialInst))
      return;
    this.GetComponent<Renderer>().material = this._fontInst.materialInst;
  }

  public void ForceBuild()
  {
    if ((UnityEngine.Object) this.data.font != (UnityEngine.Object) null)
    {
      this._fontInst = this.data.font.inst;
      this.UpdateMaterial();
    }
    this.Init(true);
  }

  [Flags]
  private enum UpdateFlags
  {
    UpdateNone = 0,
    UpdateText = 1,
    UpdateColors = 2,
    UpdateBuffers = 4,
  }
}
