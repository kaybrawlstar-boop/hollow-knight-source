// Decompiled with JetBrains decompiler
// Type: BlurManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (LightBlurredBackground))]
public class BlurManager : MonoBehaviour
{
  private ShaderQualities appliedShaderQuality;
  private LightBlurredBackground lightBlurredBackground;
  [SerializeField]
  private int baseHeight;
  [SerializeField]
  private int largeConsoleHeight;

  protected void Awake()
  {
    this.appliedShaderQuality = ShaderQualities.High;
    this.lightBlurredBackground = this.GetComponent<LightBlurredBackground>();
    int num = this.baseHeight;
    if (Application.isConsolePlatform)
      num = this.largeConsoleHeight;
    this.lightBlurredBackground.RenderTextureHeight = num;
  }

  protected void Update()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if (!((Object) unsafeInstance != (Object) null))
      return;
    ShaderQualities shaderQuality = unsafeInstance.gameSettings.shaderQuality;
    if (shaderQuality == this.appliedShaderQuality)
      return;
    this.appliedShaderQuality = shaderQuality;
    if (shaderQuality <= ShaderQualities.Medium)
    {
      this.lightBlurredBackground.PassGroupCount = shaderQuality == ShaderQualities.Low ? 1 : 2;
      this.lightBlurredBackground.enabled = true;
    }
    else
      this.lightBlurredBackground.enabled = false;
  }
}
