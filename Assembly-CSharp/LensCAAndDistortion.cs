// Decompiled with JetBrains decompiler
// Type: LensCAAndDistortion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[ExecuteInEditMode]
[RequireComponent(typeof (Camera))]
[AddComponentMenu("Image Effects/Lens CA And Distortion")]
public class LensCAAndDistortion : MonoBehaviour
{
  public Shader LensShader;
  [Range(-10f, 10f)]
  public float RedCyan;
  [Range(-10f, 10f)]
  public float GreenMagenta;
  [Range(-10f, 10f)]
  public float BlueYellow;
  public bool TrimExtents;
  public Texture2D TrimTexture;
  [Range(-1f, 1f)]
  public float Zoom;
  [Range(-5f, 5f)]
  public float BarrelDistortion;
  private Material curMaterial;

  private Material material
  {
    get
    {
      if ((Object) this.curMaterial == (Object) null)
      {
        this.curMaterial = new Material(this.LensShader);
        this.curMaterial.hideFlags = HideFlags.HideAndDontSave;
      }
      return this.curMaterial;
    }
  }

  private void Start()
  {
    if (SystemInfo.supportsImageEffects)
      return;
    this.enabled = false;
  }

  private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
  {
    if ((Object) this.LensShader != (Object) null)
    {
      this.material.SetFloat("_RedCyan", this.RedCyan * 10f);
      this.material.SetFloat("_GreenMagenta", this.GreenMagenta * 10f);
      this.material.SetFloat("_BlueYellow", this.BlueYellow * 10f);
      this.material.SetFloat("_Zoom", 0.0f - this.Zoom);
      this.material.SetFloat("_BarrelDistortion", this.BarrelDistortion);
      this.material.SetTexture("_BorderTex", (Texture) this.TrimTexture);
      if (this.TrimExtents)
        this.material.SetInt("_BorderOnOff", 1);
      else
        this.material.SetInt("_BorderOnOff", 0);
      Graphics.Blit((Texture) sourceTexture, destTexture, this.material);
    }
    else
      Graphics.Blit((Texture) sourceTexture, destTexture);
  }

  private void Update()
  {
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.curMaterial)
      return;
    Object.DestroyImmediate((Object) this.curMaterial);
  }
}
