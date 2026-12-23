// Decompiled with JetBrains decompiler
// Type: SpriteFadePulse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SpriteFadePulse : MonoBehaviour
{
  public float lowAlpha;
  public float highAlpha;
  public float fadeDuration;
  private SpriteRenderer spriteRenderer;
  private int state;
  private float currentLerpTime;
  private float currentAlpha;

  private void Awake() => this.spriteRenderer = this.GetComponent<SpriteRenderer>();

  private void OnEnable() => this.FadeIn();

  private void Update()
  {
    float t = this.currentLerpTime / this.fadeDuration;
    this.currentAlpha = Mathf.Lerp(this.lowAlpha, this.highAlpha, t);
    this.spriteRenderer.color = this.spriteRenderer.color with
    {
      a = t
    };
    if (this.state == 0)
    {
      this.currentLerpTime += Time.deltaTime;
      if ((double) this.currentLerpTime <= (double) this.fadeDuration)
        return;
      this.FadeOut();
    }
    else
    {
      this.currentLerpTime -= Time.deltaTime;
      if ((double) this.currentLerpTime >= 0.0)
        return;
      this.FadeIn();
    }
  }

  public void FadeIn()
  {
    this.state = 0;
    this.currentLerpTime = 0.0f;
  }

  public void FadeOut()
  {
    this.state = 1;
    this.currentLerpTime = this.fadeDuration;
  }
}
