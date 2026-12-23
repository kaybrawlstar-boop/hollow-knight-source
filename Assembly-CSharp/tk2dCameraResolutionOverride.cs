// Decompiled with JetBrains decompiler
// Type: tk2dCameraResolutionOverride
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class tk2dCameraResolutionOverride
{
  public string name;
  public tk2dCameraResolutionOverride.MatchByType matchBy;
  public int width;
  public int height;
  public float aspectRatioNumerator = 4f;
  public float aspectRatioDenominator = 3f;
  public float scale = 1f;
  public Vector2 offsetPixels = new Vector2(0.0f, 0.0f);
  public tk2dCameraResolutionOverride.AutoScaleMode autoScaleMode;
  public tk2dCameraResolutionOverride.FitMode fitMode;

  public bool Match(int pixelWidth, int pixelHeight)
  {
    switch (this.matchBy)
    {
      case tk2dCameraResolutionOverride.MatchByType.Resolution:
        return pixelWidth == this.width && pixelHeight == this.height;
      case tk2dCameraResolutionOverride.MatchByType.AspectRatio:
        return (double) Mathf.Abs((float) pixelHeight / (float) pixelWidth * this.aspectRatioNumerator - this.aspectRatioDenominator) < 0.05000000074505806;
      case tk2dCameraResolutionOverride.MatchByType.Wildcard:
        return true;
      default:
        return false;
    }
  }

  public void Upgrade(int version)
  {
    if (version != 0)
      return;
    this.matchBy = this.width == -1 && this.height == -1 || this.width == 0 && this.height == 0 ? tk2dCameraResolutionOverride.MatchByType.Wildcard : tk2dCameraResolutionOverride.MatchByType.Resolution;
  }

  public static tk2dCameraResolutionOverride DefaultOverride
  {
    get
    {
      return new tk2dCameraResolutionOverride()
      {
        name = "Override",
        matchBy = tk2dCameraResolutionOverride.MatchByType.Wildcard,
        autoScaleMode = tk2dCameraResolutionOverride.AutoScaleMode.FitVisible,
        fitMode = tk2dCameraResolutionOverride.FitMode.Center
      };
    }
  }

  public enum MatchByType
  {
    Resolution,
    AspectRatio,
    Wildcard,
  }

  public enum AutoScaleMode
  {
    None,
    FitWidth,
    FitHeight,
    FitVisible,
    StretchToFit,
    ClosestMultipleOfTwo,
    PixelPerfect,
    Fill,
  }

  public enum FitMode
  {
    Constant,
    Center,
  }
}
