// Decompiled with JetBrains decompiler
// Type: Throbber
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class Throbber : MonoBehaviour
{
  [SerializeField]
  private Image image;
  [SerializeField]
  private Sprite[] sprites;
  [SerializeField]
  private float frameRate;
  private float frameTimer;
  private int frameIndex;

  protected void Update()
  {
    float num = Mathf.Min(0.0166666675f, Time.unscaledDeltaTime);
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
