// Decompiled with JetBrains decompiler
// Type: RealtimeReflections
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
public class RealtimeReflections : MonoBehaviour
{
  public int cubemapSize = 128 /*0x80*/;
  public float nearClip = 0.01f;
  public float farClip = 500f;
  public bool oneFacePerFrame;
  public Material[] materials;
  public ReflectionProbe[] reflectionProbes;
  public LayerMask layerMask = (LayerMask) -1;
  private Camera cam;
  private RenderTexture renderTexture;

  private void OnEnable() => this.layerMask.value = -1;

  private void Start()
  {
    foreach (ReflectionProbe reflectionProbe in this.reflectionProbes)
    {
      reflectionProbe.mode = ReflectionProbeMode.Realtime;
      reflectionProbe.boxProjection = true;
      reflectionProbe.resolution = this.cubemapSize;
      reflectionProbe.transform.parent = this.transform.parent;
      reflectionProbe.transform.localPosition = Vector3.zero;
    }
    if (this.materials.Length == 0)
      return;
    this.UpdateCubemap(63 /*0x3F*/);
  }

  private void LateUpdate()
  {
    if (this.materials.Length == 0)
      return;
    if (this.oneFacePerFrame)
      this.UpdateCubemap(1 << Time.frameCount % 6);
    else
      this.UpdateCubemap(63 /*0x3F*/);
  }

  private void UpdateCubemap(int faceMask)
  {
    if (!(bool) (UnityEngine.Object) this.cam)
    {
      GameObject gameObject = new GameObject("CubemapCamera", (System.Type[]) new System.Type[1]
      {
        typeof (Camera)
      });
      gameObject.hideFlags = HideFlags.HideAndDontSave;
      gameObject.transform.position = this.transform.position;
      gameObject.transform.rotation = Quaternion.identity;
      this.cam = gameObject.GetComponent<Camera>();
      this.cam.cullingMask = (int) this.layerMask;
      this.cam.nearClipPlane = this.nearClip;
      this.cam.farClipPlane = this.farClip;
      this.cam.enabled = false;
    }
    if (!(bool) (UnityEngine.Object) this.renderTexture)
    {
      this.renderTexture = new RenderTexture(this.cubemapSize, this.cubemapSize, 16 /*0x10*/);
      this.renderTexture.isPowerOfTwo = true;
      this.renderTexture.isCubemap = true;
      this.renderTexture.hideFlags = HideFlags.HideAndDontSave;
      foreach (Renderer componentsInChild in this.GetComponentsInChildren<Renderer>())
      {
        foreach (Material sharedMaterial in componentsInChild.sharedMaterials)
        {
          if (sharedMaterial.HasProperty("_Cube"))
            sharedMaterial.SetTexture("_Cube", (Texture) this.renderTexture);
        }
      }
      foreach (ReflectionProbe reflectionProbe in this.reflectionProbes)
        reflectionProbe.customBakedTexture = (Texture) this.renderTexture;
    }
    this.cam.transform.position = this.transform.position;
    this.cam.RenderToCubemap(this.renderTexture, faceMask);
  }

  private void OnDisable()
  {
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.cam);
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.renderTexture);
  }
}
