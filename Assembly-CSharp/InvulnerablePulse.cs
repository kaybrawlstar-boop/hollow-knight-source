// Decompiled with JetBrains decompiler
// Type: InvulnerablePulse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InvulnerablePulse : MonoBehaviour
{
  public Color invulColor;
  public float pulseDuration;
  private Color normalColor;
  private tk2dSprite sprite;
  private bool pulsing;
  private bool reverse;
  private float currentLerpTime;

  private void Start()
  {
    this.sprite = this.GetComponent<tk2dSprite>();
    this.normalColor = this.sprite.color;
    this.pulsing = false;
    this.currentLerpTime = 0.0f;
  }

  private void Update()
  {
    if (!this.pulsing)
      return;
    if (!this.reverse)
    {
      this.currentLerpTime += Time.deltaTime;
      if ((double) this.currentLerpTime > (double) this.pulseDuration)
      {
        this.currentLerpTime = this.pulseDuration;
        this.reverse = true;
      }
    }
    else
    {
      this.currentLerpTime -= Time.deltaTime;
      if ((double) this.currentLerpTime < 0.0)
      {
        this.currentLerpTime = 0.0f;
        this.reverse = false;
      }
    }
    this.sprite.color = Color.Lerp(this.normalColor, this.invulColor, this.currentLerpTime / this.pulseDuration);
  }

  public void startInvulnerablePulse()
  {
    this.pulsing = true;
    this.currentLerpTime = 0.0f;
  }

  public void stopInvulnerablePulse()
  {
    this.pulsing = false;
    this.updateSpriteColor(this.normalColor);
    this.currentLerpTime = 0.0f;
  }

  public void updateSpriteColor(Color color) => this.sprite.color = color;
}
