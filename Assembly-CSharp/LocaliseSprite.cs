// Decompiled with JetBrains decompiler
// Type: LocaliseSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Language;
using System;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (SpriteRenderer))]
public class LocaliseSprite : MonoBehaviour
{
  public LocaliseSprite.LangSpritePair[] sprites;
  private SpriteRenderer spriteRenderer;

  private void Awake() => this.spriteRenderer = this.GetComponent<SpriteRenderer>();

  private void Start()
  {
    LanguageCode languageCode = Language.Language.CurrentLanguage();
    foreach (LocaliseSprite.LangSpritePair sprite in this.sprites)
    {
      if (sprite.language == languageCode)
      {
        this.spriteRenderer.sprite = sprite.sprite;
        break;
      }
    }
  }

  [Serializable]
  public struct LangSpritePair
  {
    public LanguageCode language;
    public Sprite sprite;
  }
}
