// Decompiled with JetBrains decompiler
// Type: ChangeFontByLanguage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using TMPro;
using UnityEngine;

#nullable disable
public class ChangeFontByLanguage : MonoBehaviour
{
  public TMP_FontAsset defaultFont;
  public TMP_FontAsset fontJA;
  public TMP_FontAsset fontRU;
  public TMP_FontAsset fontZH;
  public TMP_FontAsset fontKO;
  public bool onlyOnStart;
  private TextMeshPro tmpro;
  private float startFontSize;
  public ChangeFontByLanguage.FontScaleLangTypes fontScaleLangType;
  private ChangeFontByLanguage.FontScaleLang fontScaleAreaName = new ChangeFontByLanguage.FontScaleLang()
  {
    fontSizeJA = new float?(4.5f),
    fontSizeRU = new float?(2.8f),
    fontSizeZH = new float?(4.5f),
    fontSizeKO = new float?(4.5f)
  };
  private ChangeFontByLanguage.FontScaleLang fontScaleSubAreaName = new ChangeFontByLanguage.FontScaleLang()
  {
    fontSizeJA = new float?(),
    fontSizeRU = new float?(3.9f),
    fontSizeZH = new float?(),
    fontSizeKO = new float?()
  };
  private ChangeFontByLanguage.FontScaleLang fontScaleWideMap = new ChangeFontByLanguage.FontScaleLang()
  {
    fontSizeJA = new float?(2.5f),
    fontSizeRU = new float?(),
    fontSizeZH = new float?(3.14f),
    fontSizeKO = new float?(2.89f)
  };
  private ChangeFontByLanguage.FontScaleLang fontScaleCreditsTitle = new ChangeFontByLanguage.FontScaleLang()
  {
    fontSizeJA = new float?(),
    fontSizeRU = new float?(5.5f),
    fontSizeZH = new float?(),
    fontSizeKO = new float?()
  };
  private ChangeFontByLanguage.FontScaleLang fontScaleExcerptAuthor = new ChangeFontByLanguage.FontScaleLang()
  {
    fontSizeJA = new float?(4.5f),
    fontSizeRU = new float?(4.5f),
    fontSizeZH = new float?(4.5f),
    fontSizeKO = new float?(4.5f)
  };

  private void Awake()
  {
    this.tmpro = this.GetComponent<TextMeshPro>();
    if (!(bool) (Object) this.tmpro)
      return;
    if ((Object) this.defaultFont == (Object) null)
      this.defaultFont = this.tmpro.font;
    this.startFontSize = this.tmpro.fontSize;
  }

  private void Start() => this.SetFont();

  private void OnEnable()
  {
    if (this.onlyOnStart)
      return;
    this.SetFont();
  }

  public void SetFont()
  {
    if ((Object) this.tmpro == (Object) null)
      return;
    switch (Language.Language.CurrentLanguage().ToString())
    {
      case "JA":
        this.tmpro.fontSize = this.GetFontScale("JA");
        this.tmpro.font = (Object) this.fontJA != (Object) null ? this.fontJA : this.defaultFont;
        break;
      case "RU":
        this.tmpro.fontSize = this.GetFontScale("RU");
        this.tmpro.font = (Object) this.fontRU != (Object) null ? this.fontRU : this.defaultFont;
        break;
      case "ZH":
        this.tmpro.fontSize = this.GetFontScale("ZH");
        this.tmpro.font = (Object) this.fontZH != (Object) null ? this.fontZH : this.defaultFont;
        break;
      case "KO":
        this.tmpro.fontSize = this.GetFontScale("KO");
        this.tmpro.font = (Object) this.fontKO != (Object) null ? this.fontKO : this.defaultFont;
        break;
      default:
        this.tmpro.fontSize = this.startFontSize;
        if (!((Object) this.defaultFont != (Object) null))
          break;
        this.tmpro.font = this.defaultFont;
        break;
    }
  }

  private float GetFontScale(string lang)
  {
    switch (this.fontScaleLangType)
    {
      case ChangeFontByLanguage.FontScaleLangTypes.AreaName:
        return this.fontScaleAreaName.GetFontScale(lang, this.startFontSize);
      case ChangeFontByLanguage.FontScaleLangTypes.SubAreaName:
        return this.fontScaleSubAreaName.GetFontScale(lang, this.startFontSize);
      case ChangeFontByLanguage.FontScaleLangTypes.WideMap:
        return this.fontScaleWideMap.GetFontScale(lang, this.startFontSize);
      case ChangeFontByLanguage.FontScaleLangTypes.CreditsTitle:
        return this.fontScaleCreditsTitle.GetFontScale(lang, this.startFontSize);
      case ChangeFontByLanguage.FontScaleLangTypes.ExcerptAuthor:
        return this.fontScaleExcerptAuthor.GetFontScale(lang, this.startFontSize);
      default:
        return this.startFontSize;
    }
  }

  public enum FontScaleLangTypes
  {
    None,
    AreaName,
    SubAreaName,
    WideMap,
    CreditsTitle,
    ExcerptAuthor,
  }

  private class FontScaleLang
  {
    public float? fontSizeJA;
    public float? fontSizeRU;
    public float? fontSizeZH;
    public float? fontSizeKO;

    public float GetFontScale(string lang, float defaultScale)
    {
      switch (lang)
      {
        case "JA":
          return !this.fontSizeJA.HasValue ? defaultScale : this.fontSizeJA.Value;
        case "RU":
          return !this.fontSizeRU.HasValue ? defaultScale : this.fontSizeRU.Value;
        case "ZH":
          return !this.fontSizeZH.HasValue ? defaultScale : this.fontSizeZH.Value;
        case "KO":
          return !this.fontSizeKO.HasValue ? defaultScale : this.fontSizeKO.Value;
        default:
          return defaultScale;
      }
    }
  }
}
