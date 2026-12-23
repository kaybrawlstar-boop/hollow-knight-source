// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_FontAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TMPro;

[Serializable]
public class TMP_FontAsset : TMP_Asset
{
  private static TMP_FontAsset s_defaultFontAsset;
  public TMP_FontAsset.FontAssetTypes fontAssetType;
  [SerializeField]
  private FaceInfo m_fontInfo;
  [SerializeField]
  public Texture2D atlas;
  [SerializeField]
  private List<TMP_Glyph> m_glyphInfoList;
  private Dictionary<int, TMP_Glyph> m_characterDictionary;
  private Dictionary<int, KerningPair> m_kerningDictionary;
  [SerializeField]
  private KerningTable m_kerningInfo;
  [SerializeField]
  private KerningPair m_kerningPair;
  [SerializeField]
  public List<TMP_FontAsset> fallbackFontAssets;
  [SerializeField]
  public FontCreationSetting fontCreationSettings;
  [SerializeField]
  public TMP_FontWeights[] fontWeights = new TMP_FontWeights[10];
  private int[] m_characterSet;
  public float normalStyle;
  public float normalSpacingOffset;
  public float boldStyle = 0.75f;
  public float boldSpacing = 7f;
  public byte italicStyle = 35;
  public byte tabSize = 10;
  private byte m_oldTabSize;

  public static TMP_FontAsset defaultFontAsset
  {
    get
    {
      if ((UnityEngine.Object) TMP_FontAsset.s_defaultFontAsset == (UnityEngine.Object) null)
        TMP_FontAsset.s_defaultFontAsset = UnityEngine.Resources.Load<TMP_FontAsset>("Fonts & Materials/ARIAL SDF");
      return TMP_FontAsset.s_defaultFontAsset;
    }
  }

  public FaceInfo fontInfo => this.m_fontInfo;

  public Dictionary<int, TMP_Glyph> characterDictionary
  {
    get
    {
      if (this.m_characterDictionary == null)
        this.ReadFontDefinition();
      return this.m_characterDictionary;
    }
  }

  public Dictionary<int, KerningPair> kerningDictionary => this.m_kerningDictionary;

  public KerningTable kerningInfo => this.m_kerningInfo;

  private void OnEnable()
  {
  }

  private void OnDisable()
  {
  }

  public void AddFaceInfo(FaceInfo faceInfo) => this.m_fontInfo = faceInfo;

  public void AddGlyphInfo(TMP_Glyph[] glyphInfo)
  {
    this.m_glyphInfoList = new List<TMP_Glyph>();
    int length = glyphInfo.Length;
    this.m_fontInfo.CharacterCount = length;
    this.m_characterSet = new int[length];
    for (int index = 0; index < length; ++index)
    {
      TMP_Glyph tmpGlyph = new TMP_Glyph();
      tmpGlyph.id = glyphInfo[index].id;
      tmpGlyph.x = glyphInfo[index].x;
      tmpGlyph.y = glyphInfo[index].y;
      tmpGlyph.width = glyphInfo[index].width;
      tmpGlyph.height = glyphInfo[index].height;
      tmpGlyph.xOffset = glyphInfo[index].xOffset;
      tmpGlyph.yOffset = glyphInfo[index].yOffset;
      tmpGlyph.xAdvance = glyphInfo[index].xAdvance;
      tmpGlyph.scale = 1f;
      this.m_glyphInfoList.Add(tmpGlyph);
      this.m_characterSet[index] = tmpGlyph.id;
    }
    this.m_glyphInfoList = this.m_glyphInfoList.OrderBy<TMP_Glyph, int>((Func<TMP_Glyph, int>) (s => s.id)).ToList<TMP_Glyph>();
  }

  public void AddKerningInfo(KerningTable kerningTable) => this.m_kerningInfo = kerningTable;

  public void ReadFontDefinition()
  {
    if (this.m_fontInfo == null)
      return;
    this.m_characterDictionary = new Dictionary<int, TMP_Glyph>();
    for (int index = 0; index < this.m_glyphInfoList.Count; ++index)
    {
      TMP_Glyph glyphInfo = this.m_glyphInfoList[index];
      if (!this.m_characterDictionary.ContainsKey(glyphInfo.id))
        this.m_characterDictionary.Add(glyphInfo.id, glyphInfo);
      if ((double) glyphInfo.scale == 0.0)
        glyphInfo.scale = 1f;
    }
    TMP_Glyph tmpGlyph1 = new TMP_Glyph();
    if (this.m_characterDictionary.ContainsKey(32 /*0x20*/))
    {
      this.m_characterDictionary[32 /*0x20*/].width = this.m_characterDictionary[32 /*0x20*/].xAdvance;
      this.m_characterDictionary[32 /*0x20*/].height = this.m_fontInfo.Ascender - this.m_fontInfo.Descender;
      this.m_characterDictionary[32 /*0x20*/].yOffset = this.m_fontInfo.Ascender;
      this.m_characterDictionary[32 /*0x20*/].scale = 1f;
    }
    else
    {
      TMP_Glyph tmpGlyph2 = new TMP_Glyph();
      tmpGlyph2.id = 32 /*0x20*/;
      tmpGlyph2.x = 0.0f;
      tmpGlyph2.y = 0.0f;
      tmpGlyph2.width = this.m_fontInfo.Ascender / 5f;
      tmpGlyph2.height = this.m_fontInfo.Ascender - this.m_fontInfo.Descender;
      tmpGlyph2.xOffset = 0.0f;
      tmpGlyph2.yOffset = this.m_fontInfo.Ascender;
      tmpGlyph2.xAdvance = this.m_fontInfo.PointSize / 4f;
      tmpGlyph2.scale = 1f;
      this.m_characterDictionary.Add(32 /*0x20*/, tmpGlyph2);
    }
    if (!this.m_characterDictionary.ContainsKey(160 /*0xA0*/))
      this.m_characterDictionary.Add(160 /*0xA0*/, TMP_Glyph.Clone(this.m_characterDictionary[32 /*0x20*/]));
    if (!this.m_characterDictionary.ContainsKey(8203))
    {
      TMP_Glyph tmpGlyph3 = TMP_Glyph.Clone(this.m_characterDictionary[32 /*0x20*/]);
      tmpGlyph3.width = 0.0f;
      tmpGlyph3.xAdvance = 0.0f;
      this.m_characterDictionary.Add(8203, tmpGlyph3);
    }
    if (!this.m_characterDictionary.ContainsKey(8288))
    {
      TMP_Glyph tmpGlyph4 = TMP_Glyph.Clone(this.m_characterDictionary[32 /*0x20*/]);
      tmpGlyph4.width = 0.0f;
      tmpGlyph4.xAdvance = 0.0f;
      this.m_characterDictionary.Add(8288, tmpGlyph4);
    }
    if (!this.m_characterDictionary.ContainsKey(10))
    {
      TMP_Glyph tmpGlyph5 = new TMP_Glyph();
      tmpGlyph5.id = 10;
      tmpGlyph5.x = 0.0f;
      tmpGlyph5.y = 0.0f;
      tmpGlyph5.width = 10f;
      tmpGlyph5.height = this.m_characterDictionary[32 /*0x20*/].height;
      tmpGlyph5.xOffset = 0.0f;
      tmpGlyph5.yOffset = this.m_characterDictionary[32 /*0x20*/].yOffset;
      tmpGlyph5.xAdvance = 0.0f;
      tmpGlyph5.scale = 1f;
      this.m_characterDictionary.Add(10, tmpGlyph5);
      if (!this.m_characterDictionary.ContainsKey(13))
        this.m_characterDictionary.Add(13, tmpGlyph5);
    }
    if (!this.m_characterDictionary.ContainsKey(9))
    {
      TMP_Glyph tmpGlyph6 = new TMP_Glyph();
      tmpGlyph6.id = 9;
      tmpGlyph6.x = this.m_characterDictionary[32 /*0x20*/].x;
      tmpGlyph6.y = this.m_characterDictionary[32 /*0x20*/].y;
      tmpGlyph6.width = (float) ((double) this.m_characterDictionary[32 /*0x20*/].width * (double) this.tabSize + ((double) this.m_characterDictionary[32 /*0x20*/].xAdvance - (double) this.m_characterDictionary[32 /*0x20*/].width) * (double) ((int) this.tabSize - 1));
      tmpGlyph6.height = this.m_characterDictionary[32 /*0x20*/].height;
      tmpGlyph6.xOffset = this.m_characterDictionary[32 /*0x20*/].xOffset;
      tmpGlyph6.yOffset = this.m_characterDictionary[32 /*0x20*/].yOffset;
      tmpGlyph6.xAdvance = this.m_characterDictionary[32 /*0x20*/].xAdvance * (float) this.tabSize;
      tmpGlyph6.scale = 1f;
      this.m_characterDictionary.Add(9, tmpGlyph6);
    }
    this.m_fontInfo.TabWidth = this.m_characterDictionary[9].xAdvance;
    if ((double) this.m_fontInfo.CapHeight == 0.0 && this.m_characterDictionary.ContainsKey(65))
      this.m_fontInfo.CapHeight = this.m_characterDictionary[65].yOffset;
    if ((double) this.m_fontInfo.Scale == 0.0)
      this.m_fontInfo.Scale = 1f;
    this.m_kerningDictionary = new Dictionary<int, KerningPair>();
    List<KerningPair> kerningPairs = this.m_kerningInfo.kerningPairs;
    for (int index = 0; index < kerningPairs.Count; ++index)
    {
      KerningPair kerningPair = kerningPairs[index];
      KerningPairKey kerningPairKey = new KerningPairKey(kerningPair.AscII_Left, kerningPair.AscII_Right);
      if (!this.m_kerningDictionary.ContainsKey(kerningPairKey.key))
        this.m_kerningDictionary.Add(kerningPairKey.key, kerningPair);
      else if (!TMP_Settings.warningsDisabled)
        Debug.LogWarning((object) $"Kerning Key for [{kerningPairKey.ascii_Left.ToString()}] and [{kerningPairKey.ascii_Right.ToString()}] already exists.");
    }
    this.hashCode = TMP_TextUtilities.GetSimpleHashCode(this.name);
    this.materialHashCode = TMP_TextUtilities.GetSimpleHashCode(this.material.name);
  }

  public bool HasCharacter(int character)
  {
    return this.m_characterDictionary != null && this.m_characterDictionary.ContainsKey(character);
  }

  public bool HasCharacter(char character)
  {
    return this.m_characterDictionary != null && this.m_characterDictionary.ContainsKey((int) character);
  }

  public bool HasCharacter(char character, bool searchFallbacks)
  {
    if (this.m_characterDictionary == null)
      return false;
    if (this.m_characterDictionary.ContainsKey((int) character))
      return true;
    if (searchFallbacks)
    {
      if (this.fallbackFontAssets != null && this.fallbackFontAssets.Count > 0)
      {
        for (int index = 0; index < this.fallbackFontAssets.Count; ++index)
        {
          if (this.fallbackFontAssets[index].characterDictionary != null && this.fallbackFontAssets[index].characterDictionary.ContainsKey((int) character))
            return true;
        }
      }
      if (TMP_Settings.fallbackFontAssets != null && TMP_Settings.fallbackFontAssets.Count > 0)
      {
        for (int index = 0; index < TMP_Settings.fallbackFontAssets.Count; ++index)
        {
          if (TMP_Settings.fallbackFontAssets[index].characterDictionary != null && TMP_Settings.fallbackFontAssets[index].characterDictionary.ContainsKey((int) character))
            return true;
        }
      }
    }
    return false;
  }

  public bool HasCharacters(string text, out List<char> missingCharacters)
  {
    if (this.m_characterDictionary == null)
    {
      missingCharacters = (List<char>) null;
      return false;
    }
    missingCharacters = new List<char>();
    for (int index = 0; index < text.Length; ++index)
    {
      if (!this.m_characterDictionary.ContainsKey((int) text[index]))
        missingCharacters.Add(text[index]);
    }
    return missingCharacters.Count == 0;
  }

  public static string GetCharacters(TMP_FontAsset fontAsset)
  {
    string empty = string.Empty;
    for (int index = 0; index < fontAsset.m_glyphInfoList.Count; ++index)
      empty += ((char) fontAsset.m_glyphInfoList[index].id).ToString();
    return empty;
  }

  public static int[] GetCharactersArray(TMP_FontAsset fontAsset)
  {
    int[] charactersArray = new int[fontAsset.m_glyphInfoList.Count];
    for (int index = 0; index < fontAsset.m_glyphInfoList.Count; ++index)
      charactersArray[index] = fontAsset.m_glyphInfoList[index].id;
    return charactersArray;
  }

  public enum FontAssetTypes
  {
    None,
    SDF,
    Bitmap,
  }
}
