// Decompiled with JetBrains decompiler
// Type: SimpleFadeOut
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SimpleFadeOut : MonoBehaviour
{
  private SpriteRenderer spriteRenderer;
  public float fadeDuration = 1f;
  public bool waitForCall;
  private Color startColor;
  private Color fadeColor;
  private float currentLerpTime;

  private void Awake()
  {
    this.spriteRenderer = this.GetComponent<SpriteRenderer>();
    this.startColor = this.spriteRenderer.color;
    this.fadeColor = new Color(this.startColor.r, this.startColor.g, this.startColor.b, 0.0f);
  }

  private void OnEnable() => this.currentLerpTime = 0.0f;

  private void Update()
  {
    if (this.waitForCall)
      return;
    this.currentLerpTime += Time.deltaTime;
    if ((double) this.currentLerpTime > (double) this.fadeDuration)
    {
      this.currentLerpTime = this.fadeDuration;
      this.gameObject.SetActive(false);
    }
    this.spriteRenderer.color = Color.Lerp(this.startColor, this.fadeColor, this.currentLerpTime / this.fadeDuration);
  }

  public void FadeOut() => this.waitForCall = false;
}
