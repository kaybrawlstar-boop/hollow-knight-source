// Decompiled with JetBrains decompiler
// Type: MenuStyleTitle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Language;
using System;
using UnityEngine;

#nullable disable
public class MenuStyleTitle : MonoBehaviour
{
  public SpriteRenderer Title;
  public MenuStyleTitle.TitleSpriteCollection DefaultTitleSprite;
  public MenuStyleTitle.TitleSpriteCollection[] TitleSprites;

  public void SetTitle(int index)
  {
    MenuStyleTitle.TitleSpriteCollection spriteCollection = index < 0 || index >= this.TitleSprites.Length ? this.DefaultTitleSprite : this.TitleSprites[index];
    bool flag = false;
    foreach (RuntimePlatform runtimePlatform in spriteCollection.PlatformWhitelist)
    {
      if (Application.platform == runtimePlatform)
      {
        flag = true;
        break;
      }
    }
    if (!flag)
      spriteCollection = this.DefaultTitleSprite;
    if (!(bool) (UnityEngine.Object) this.Title)
      return;
    switch (Language.Language.CurrentLanguage())
    {
      case LanguageCode.ES:
        this.Title.sprite = (bool) (UnityEngine.Object) spriteCollection.Spanish ? spriteCollection.Spanish : spriteCollection.Default;
        break;
      case LanguageCode.FR:
        this.Title.sprite = (bool) (UnityEngine.Object) spriteCollection.French ? spriteCollection.French : spriteCollection.Default;
        break;
      case LanguageCode.IT:
        this.Title.sprite = (bool) (UnityEngine.Object) spriteCollection.Italian ? spriteCollection.Italian : spriteCollection.Default;
        break;
      case LanguageCode.JA:
        this.Title.sprite = (bool) (UnityEngine.Object) spriteCollection.Japanese ? spriteCollection.Japanese : spriteCollection.Default;
        break;
      case LanguageCode.KO:
        this.Title.sprite = (bool) (UnityEngine.Object) spriteCollection.Korean ? spriteCollection.Korean : spriteCollection.Default;
        break;
      case LanguageCode.PT:
      case LanguageCode.PT_BR:
        this.Title.sprite = (bool) (UnityEngine.Object) spriteCollection.BrazilianPT ? spriteCollection.BrazilianPT : spriteCollection.Default;
        break;
      case LanguageCode.RU:
        this.Title.sprite = (bool) (UnityEngine.Object) spriteCollection.Russian ? spriteCollection.Russian : spriteCollection.Default;
        break;
      case LanguageCode.ZH:
        this.Title.sprite = (bool) (UnityEngine.Object) spriteCollection.Chinese ? spriteCollection.Chinese : spriteCollection.Default;
        break;
      default:
        this.Title.sprite = spriteCollection.Default;
        break;
    }
  }

  [Serializable]
  public struct TitleSpriteCollection
  {
    public RuntimePlatform[] PlatformWhitelist;
    public Sprite Default;
    public Sprite Chinese;
    public Sprite Russian;
    public Sprite Italian;
    public Sprite Japanese;
    public Sprite Spanish;
    public Sprite Korean;
    public Sprite French;
    public Sprite BrazilianPT;
  }
}
