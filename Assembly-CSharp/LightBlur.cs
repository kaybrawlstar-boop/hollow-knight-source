// Decompiled with JetBrains decompiler
// Type: LightBlur
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityStandardAssets.ImageEffects;

#nullable disable
public class LightBlur : PostEffectsBase
{
  private const string BlurShaderName = "Hollow Knight/Light Blur";
  private const int BlurMaterialPassCount = 2;
  private int passGroupCount;
  private const int BlurPassCountMax = 4;
  private const string BlurInfoPropertyName = "_BlurInfo";
  private int blurInfoId;
  private Shader blurShader;
  private Material blurMaterial;

  public int PassGroupCount
  {
    get => this.passGroupCount;
    set => this.passGroupCount = value;
  }

  public int BlurPassCount => this.passGroupCount * 2;

  protected void Awake() => this.passGroupCount = 2;

  protected void OnDestroy()
  {
    if ((Object) this.blurMaterial != (Object) null)
      Object.Destroy((Object) this.blurMaterial);
    this.blurMaterial = (Material) null;
  }

  public override bool CheckResources()
  {
    bool flag = true;
    if (this.blurInfoId == 0)
      this.blurInfoId = Shader.PropertyToID("_BlurInfo");
    if ((Object) this.blurShader == (Object) null)
    {
      this.blurShader = Shader.Find("Hollow Knight/Light Blur");
      if ((Object) this.blurShader == (Object) null)
      {
        Debug.LogErrorFormat((Object) this, "Failed to find shader {0}", (object) "Hollow Knight/Light Blur");
        flag = false;
      }
    }
    if ((Object) this.blurMaterial == (Object) null)
      this.blurMaterial = this.CheckShaderAndCreateMaterial(this.blurShader, this.blurMaterial);
    return this.CheckSupport() & flag;
  }

  private void OnRenderImage(RenderTexture source, RenderTexture destination)
  {
    if (!this.CheckResources())
    {
      Debug.LogWarningFormat((Object) this, "Light blur misconfigured or unsupported");
      this.enabled = false;
      Graphics.Blit((Texture) source, destination);
    }
    else
    {
      RenderTexture renderTexture = source;
      for (int index = 0; index < this.BlurPassCount; ++index)
      {
        RenderTexture dest = index != this.BlurPassCount - 1 ? RenderTexture.GetTemporary(source.width, source.height, 16 /*0x10*/, source.format) : destination;
        this.blurMaterial.SetVector(this.blurInfoId, new Vector4(1f / (float) source.width, 1f / (float) source.height, 0.0f, 0.0f));
        renderTexture.filterMode = FilterMode.Bilinear;
        Graphics.Blit((Texture) renderTexture, dest, this.blurMaterial, index % 2);
        if ((Object) renderTexture != (Object) source)
          RenderTexture.ReleaseTemporary(renderTexture);
        renderTexture = dest;
      }
    }
  }
}
