// Decompiled with JetBrains decompiler
// Type: UnityStandardAssets.ImageEffects.FastNoise
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace UnityStandardAssets.ImageEffects;

[RequireComponent(typeof (Camera))]
[AddComponentMenu("Image Effects/Noise/Fast Noise")]
public class FastNoise : PostEffectsBase
{
  private bool monochrome = true;
  [Header("Update Rate")]
  public FastNoise.FrameMultiple frameRateMultiplier = FastNoise.FrameMultiple.Always;
  [Header("Intensity")]
  public float intensityMultiplier = 0.25f;
  public float generalIntensity = 0.5f;
  public float blackIntensity = 1f;
  public float whiteIntensity = 1f;
  [Range(0.0f, 1f)]
  public float midGrey = 0.2f;
  [Header("Noise Shape")]
  public Texture2D noiseTexture;
  public FilterMode filterMode = FilterMode.Bilinear;
  [Range(0.0f, 0.99f)]
  private Vector3 intensities = new Vector3(1f, 1f, 1f);
  [Range(0.0f, 0.99f)]
  public float softness = 0.052f;
  [Header("Advanced")]
  public float monochromeTiling = 64f;
  public Shader noiseShader;
  private Material noiseMaterial;
  private static float TILE_AMOUNT = 64f;
  private byte frameCount;
  private RenderTexture softnessTexture;

  protected void OnDisable()
  {
    if (!((Object) this.softnessTexture != (Object) null))
      return;
    Object.Destroy((Object) this.softnessTexture);
    this.softnessTexture = (RenderTexture) null;
  }

  public override bool CheckResources()
  {
    this.CheckSupport(false);
    this.noiseMaterial = this.CheckShaderAndCreateMaterial(this.noiseShader, this.noiseMaterial);
    if (!this.isSupported)
      this.ReportAutoDisable();
    return this.isSupported;
  }

  private void OnRenderImage(RenderTexture source, RenderTexture destination)
  {
    if (Application.isEditor && !Application.isPlaying)
      return;
    if (!this.CheckResources() || (Object) null == (Object) this.noiseTexture)
    {
      Graphics.Blit((Texture) source, destination);
      if (!((Object) null == (Object) this.noiseTexture))
        return;
      Debug.LogWarning((object) "FastNoise effect failing as noise texture is not assigned. please assign.", (Object) this.transform);
    }
    else
    {
      this.softness = Mathf.Clamp(this.softness, 0.0f, 0.99f);
      if ((bool) (Object) this.noiseTexture)
      {
        this.noiseTexture.wrapMode = TextureWrapMode.Repeat;
        this.noiseTexture.filterMode = this.filterMode;
      }
      this.noiseMaterial.SetTexture("_NoiseTex", (Texture) this.noiseTexture);
      this.noiseMaterial.SetVector("_NoisePerChannel", (Vector4) (this.monochrome ? Vector3.one : this.intensities));
      this.noiseMaterial.SetVector("_NoiseTilingPerChannel", (Vector4) (Vector3.one * this.monochromeTiling));
      this.noiseMaterial.SetVector("_MidGrey", (Vector4) new Vector3(this.midGrey, (float) (1.0 / (1.0 - (double) this.midGrey)), -1f / this.midGrey));
      this.noiseMaterial.SetVector("_NoiseAmount", (Vector4) (new Vector3(this.generalIntensity, this.blackIntensity, this.whiteIntensity) * this.intensityMultiplier));
      if ((double) this.softness > (double) Mathf.Epsilon)
      {
        int width = (int) ((double) source.width * (1.0 - (double) this.softness));
        int height = (int) ((double) source.height * (1.0 - (double) this.softness));
        if ((Object) this.softnessTexture != (Object) null && (this.softnessTexture.width != width || this.softnessTexture.height != height))
        {
          Object.Destroy((Object) this.softnessTexture);
          this.softnessTexture = (RenderTexture) null;
        }
        if ((Object) this.softnessTexture == (Object) null)
          this.softnessTexture = new RenderTexture(width, height, 0);
        FastNoise.DrawNoiseQuadGrid(source, this.softnessTexture, this.noiseMaterial, this.noiseTexture, 2, (int) this.frameRateMultiplier);
        this.noiseMaterial.SetTexture("_NoiseTex", (Texture) this.softnessTexture);
        Graphics.Blit((Texture) source, destination, this.noiseMaterial, 1);
      }
      else
        FastNoise.DrawNoiseQuadGrid(source, destination, this.noiseMaterial, this.noiseTexture, 0, (int) this.frameRateMultiplier);
      ++this.frameCount;
    }
  }

  private static void DrawNoiseQuadGrid(
    RenderTexture source,
    RenderTexture dest,
    Material fxMaterial,
    Texture2D noise,
    int passNr,
    int frameMultiple)
  {
    if (Time.frameCount % frameMultiple != 0)
      return;
    RenderTexture.active = dest;
    float num1 = (float) noise.width * 1f;
    float num2 = 1f * (float) source.width / FastNoise.TILE_AMOUNT;
    fxMaterial.SetTexture("_MainTex", (Texture) source);
    GL.PushMatrix();
    GL.LoadOrtho();
    float num3 = (float) (1.0 * (double) source.width / (1.0 * (double) source.height));
    float num4 = 1f / num2;
    float num5 = num4 * num3;
    float num6 = num1 / ((float) noise.width * 1f);
    fxMaterial.SetPass(passNr);
    GL.Begin(7);
    for (float x1 = 0.0f; (double) x1 < 1.0; x1 += num4)
    {
      for (float y1 = 0.0f; (double) y1 < 1.0; y1 += num5)
      {
        float num7 = Random.Range(0.0f, 1f);
        float num8 = Random.Range(0.0f, 1f);
        float x2 = Mathf.Floor(num7 * num1) / num1;
        float y2 = Mathf.Floor(num8 * num1) / num1;
        float num9 = 1f / num1;
        GL.MultiTexCoord2(0, x2, y2);
        GL.MultiTexCoord2(1, 0.0f, 0.0f);
        GL.Vertex3(x1, y1, 0.1f);
        GL.MultiTexCoord2(0, x2 + num6 * num9, y2);
        GL.MultiTexCoord2(1, 1f, 0.0f);
        GL.Vertex3(x1 + num4, y1, 0.1f);
        GL.MultiTexCoord2(0, x2 + num6 * num9, y2 + num6 * num9);
        GL.MultiTexCoord2(1, 1f, 1f);
        GL.Vertex3(x1 + num4, y1 + num5, 0.1f);
        GL.MultiTexCoord2(0, x2, y2 + num6 * num9);
        GL.MultiTexCoord2(1, 0.0f, 1f);
        GL.Vertex3(x1, y1 + num5, 0.1f);
      }
    }
    GL.End();
    GL.PopMatrix();
  }

  public enum FrameMultiple
  {
    Always = 1,
    Half = 2,
    Third = 3,
    Quarter = 4,
    Fifth = 5,
    Sixth = 6,
    Eighth = 8,
    Tenth = 10, // 0x0000000A
  }
}
