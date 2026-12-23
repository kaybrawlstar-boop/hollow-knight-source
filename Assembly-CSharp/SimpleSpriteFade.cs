// Decompiled with JetBrains decompiler
// Type: SimpleSpriteFade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SimpleSpriteFade : MonoBehaviour
{
  public Color fadeInColor;
  private SpriteRenderer spriteRenderer;
  private Color normalColor;
  public float fadeDuration;
  private bool fadingIn;
  private bool fadingOut;
  private float currentLerpTime;
  public bool fadeInOnStart;
  public bool deactivateOnFadeIn;
  public bool recycleOnFadeIn;

  private void Awake()
  {
    this.spriteRenderer = this.GetComponent<SpriteRenderer>();
    this.normalColor = this.spriteRenderer.color;
  }

  private void OnEnable()
  {
    this.spriteRenderer.color = this.normalColor;
    if (!this.fadeInOnStart)
      return;
    this.FadeIn();
  }

  private void Update()
  {
    if (!this.fadingIn && !this.fadingOut)
      return;
    if (this.fadingIn)
    {
      this.currentLerpTime += Time.deltaTime;
      if ((double) this.currentLerpTime > (double) this.fadeDuration)
      {
        this.currentLerpTime = this.fadeDuration;
        this.fadingIn = false;
        if (this.recycleOnFadeIn)
          this.gameObject.Recycle();
        if (this.deactivateOnFadeIn)
          this.gameObject.SetActive(false);
      }
    }
    else if (this.fadingOut)
    {
      this.currentLerpTime -= Time.deltaTime;
      if ((double) this.currentLerpTime < 0.0)
      {
        this.currentLerpTime = 0.0f;
        this.fadingOut = false;
      }
    }
    this.spriteRenderer.color = Color.Lerp(this.normalColor, this.fadeInColor, this.currentLerpTime / this.fadeDuration);
  }

  public void FadeIn()
  {
    this.fadingIn = true;
    this.currentLerpTime = 0.0f;
  }

  public void FadeOut()
  {
    this.fadingOut = true;
    this.currentLerpTime = this.fadeDuration;
  }
}
