// Decompiled with JetBrains decompiler
// Type: LogoLanguage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class LogoLanguage : MonoBehaviour
{
  public SpriteRenderer spriteRenderer;
  [Space]
  public Image uiImage;
  public bool setNativeSize = true;
  [Space]
  public Sprite englishSprite;
  public Sprite chineseSprite;

  private void OnEnable() => this.SetSprite();

  public void SetSprite()
  {
    if (Language.Language.CurrentLanguage().ToString() == "ZH")
    {
      if ((bool) (Object) this.spriteRenderer)
        this.spriteRenderer.sprite = this.chineseSprite;
      if ((bool) (Object) this.uiImage)
        this.uiImage.sprite = this.chineseSprite;
    }
    else
    {
      if ((bool) (Object) this.spriteRenderer)
        this.spriteRenderer.sprite = this.englishSprite;
      if ((bool) (Object) this.uiImage)
        this.uiImage.sprite = this.englishSprite;
    }
    if (!(bool) (Object) this.uiImage || !this.setNativeSize)
      return;
    this.uiImage.SetNativeSize();
  }
}
