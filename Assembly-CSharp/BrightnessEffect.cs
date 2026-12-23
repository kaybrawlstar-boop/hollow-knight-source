// Decompiled with JetBrains decompiler
// Type: BrightnessEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityStandardAssets.ImageEffects;

#nullable disable
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Custom/Brightness Effect")]
public class BrightnessEffect : ImageEffectBase
{
  [Range(0.0f, 2f)]
  public float _Brightness = 1f;
  [Range(0.0f, 2f)]
  public float _Contrast = 1f;

  private void OnRenderImage(RenderTexture source, RenderTexture destination)
  {
    this.material.SetFloat("_Brightness", this._Brightness);
    this.material.SetFloat("_Contrast", this._Contrast);
    Graphics.Blit((Texture) source, destination, this.material);
    if (!(bool) (Object) GameCameraTextureDisplay.Instance)
      return;
    GameCameraTextureDisplay.Instance.UpdateDisplay(source, this.material);
  }

  public void SetBrightness(float value) => this._Brightness = value;

  public void SetContrast(float value) => this._Contrast = value;
}
