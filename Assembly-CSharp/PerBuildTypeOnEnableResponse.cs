// Decompiled with JetBrains decompiler
// Type: PerBuildTypeOnEnableResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
public class PerBuildTypeOnEnableResponse : MonoBehaviour
{
  [SerializeField]
  private BuildTypes[] buildTypes;
  [Space]
  public UnityEvent OnIsBuildType;
  [SerializeField]
  private PerBuildTypeOnEnableResponse.Tk2dSpriteColorResponse[] isBuildTypeColor;
  [Space]
  public UnityEvent OnNotBuildType;
  [SerializeField]
  private PerBuildTypeOnEnableResponse.Tk2dSpriteColorResponse[] notBuildTypeColor;

  private void OnEnable()
  {
    BuildTypes buildTypes = BuildTypes.Regular;
    foreach (BuildTypes buildType in this.buildTypes)
    {
      if (buildType == buildTypes)
      {
        this.DoEvent(true);
        return;
      }
    }
    this.DoEvent(false);
  }

  private void DoEvent(bool value)
  {
    if (value)
    {
      this.OnIsBuildType?.Invoke();
      foreach (PerBuildTypeOnEnableResponse.Tk2dSpriteColorResponse spriteColorResponse in this.isBuildTypeColor)
      {
        if ((bool) (UnityEngine.Object) spriteColorResponse.Sprite)
          spriteColorResponse.Sprite.color = spriteColorResponse.Color;
      }
    }
    else
    {
      this.OnNotBuildType?.Invoke();
      foreach (PerBuildTypeOnEnableResponse.Tk2dSpriteColorResponse spriteColorResponse in this.notBuildTypeColor)
      {
        if ((bool) (UnityEngine.Object) spriteColorResponse.Sprite)
          spriteColorResponse.Sprite.color = spriteColorResponse.Color;
      }
    }
  }

  [Serializable]
  private struct Tk2dSpriteColorResponse
  {
    public tk2dSprite Sprite;
    public Color Color;
  }
}
