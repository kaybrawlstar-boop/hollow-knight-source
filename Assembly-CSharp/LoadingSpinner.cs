// Decompiled with JetBrains decompiler
// Type: LoadingSpinner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class LoadingSpinner : MonoBehaviour
{
  [SerializeField]
  private Image image;
  [SerializeField]
  private float displayDelay;
  [SerializeField]
  private float fadeDuration;
  [SerializeField]
  private float fadeAmount;
  [SerializeField]
  private float fadeVariance;
  [SerializeField]
  private float fadePulseDuration;
  [SerializeField]
  private Sprite[] sprites;
  [SerializeField]
  private float frameRate;
  private float fadeFactor;
  private float frameTimer;
  private int frameIndex;
  private float displayDelayAdjustment;

  public float DisplayDelayAdjustment
  {
    get => this.displayDelayAdjustment;
    set => this.displayDelayAdjustment = value;
  }

  public float DisplayDelay => this.displayDelay + this.displayDelayAdjustment;

  protected void OnEnable() => this.fadeFactor = 0.0f;

  protected void Start()
  {
    this.image.color = new Color(1f, 1f, 1f, 0.0f);
    this.image.enabled = false;
    this.fadeFactor = 0.0f;
  }

  protected void Update()
  {
    float num = Mathf.Max(0.0166666675f, Time.unscaledDeltaTime);
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if ((Object) unsafeInstance != (Object) null)
    {
      this.fadeFactor = Mathf.MoveTowards(this.fadeFactor, (double) unsafeInstance.CurrentLoadDuration <= (double) this.DisplayDelay || unsafeInstance.IsUsingCustomLoadAnimation ? 0.0f : 1f, num / this.fadeDuration);
      if ((double) this.fadeFactor < (double) Mathf.Epsilon)
      {
        if (this.image.enabled)
          this.image.enabled = false;
      }
      else
      {
        if (!this.image.enabled)
          this.image.enabled = true;
        this.image.color = new Color(1f, 1f, 1f, this.fadeFactor * (this.fadeAmount + this.fadeVariance * Mathf.Sin((float) ((double) unsafeInstance.CurrentLoadDuration * 3.1415927410125732 * 2.0) / this.fadePulseDuration)));
      }
    }
    if (this.sprites.Length == 0)
      return;
    this.frameTimer += num * this.frameRate;
    int frameTimer = (int) this.frameTimer;
    if (frameTimer <= 0)
      return;
    this.frameTimer -= (float) frameTimer;
    this.frameIndex = (this.frameIndex + frameTimer) % this.sprites.Length;
    this.image.sprite = this.sprites[this.frameIndex];
  }
}
