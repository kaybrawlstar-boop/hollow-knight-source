// Decompiled with JetBrains decompiler
// Type: LightBlurredBackground
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (GameCameras))]
public class LightBlurredBackground : MonoBehaviour
{
  [SerializeField]
  private float distantFarClipPlane;
  [SerializeField]
  private int renderTextureHeight;
  [SerializeField]
  private Material blitMaterial;
  [SerializeField]
  private float clipEpsilon;
  [SerializeField]
  private LayerMask blurPlaneLayer;
  private GameCameras gameCameras;
  private Camera sceneCamera;
  private Camera backgroundCamera;
  private RenderTexture renderTexture;
  private Material blurMaterialInstance;
  private Material blitMaterialInstance;
  private LightBlur lightBlur;
  private int passGroupCount;
  private static readonly int _vibrancyProp = Shader.PropertyToID("_Vibrancy");
  private static readonly int _blurPlaneVibranceProp = Shader.PropertyToID("_BlurPlaneVibrance");

  public int RenderTextureHeight
  {
    get => this.renderTextureHeight;
    set => this.renderTextureHeight = value;
  }

  protected void Awake()
  {
    this.gameCameras = this.GetComponent<GameCameras>();
    this.sceneCamera = this.gameCameras.tk2dCam.GetComponent<Camera>();
    this.passGroupCount = 2;
  }

  protected void OnEnable()
  {
    this.distantFarClipPlane = this.sceneCamera.farClipPlane;
    GameObject gameObject = new GameObject("BlurCamera");
    gameObject.transform.SetParent(this.sceneCamera.transform);
    this.backgroundCamera = gameObject.AddComponent<Camera>();
    this.backgroundCamera.CopyFrom(this.sceneCamera);
    this.backgroundCamera.farClipPlane = this.distantFarClipPlane;
    this.backgroundCamera.cullingMask &= ~this.blurPlaneLayer.value;
    this.backgroundCamera.depth -= 5f;
    this.backgroundCamera.rect = new Rect(0.0f, 0.0f, 1f, 1f);
    this.lightBlur = gameObject.AddComponent<LightBlur>();
    this.lightBlur.PassGroupCount = this.passGroupCount;
    this.UpdateCameraClipPlanes();
    this.blitMaterialInstance = new Material(this.blitMaterial);
    this.blitMaterialInstance.EnableKeyword("BLUR_PLANE");
    this.OnCameraAspectChanged(ForceCameraAspect.CurrentViewportAspect);
    ForceCameraAspect.ViewportAspectChanged += new Action<float>(this.OnCameraAspectChanged);
    this.OnBlurPlanesChanged();
    BlurPlane.BlurPlanesChanged += new BlurPlane.BlurPlanesChangedDelegate(this.OnBlurPlanesChanged);
  }

  private void OnCameraAspectChanged(float aspect)
  {
    if ((double) aspect <= (double) Mathf.Epsilon)
      return;
    int width = Mathf.RoundToInt((float) this.renderTextureHeight * aspect);
    if (width <= 0)
      return;
    if ((UnityEngine.Object) this.renderTexture != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.renderTexture);
    this.renderTexture = new RenderTexture(width, this.renderTextureHeight, 16 /*0x10*/, RenderTextureFormat.Default);
    this.backgroundCamera.targetTexture = this.renderTexture;
    this.blitMaterialInstance.mainTexture = (Texture) this.renderTexture;
  }

  protected void OnDisable()
  {
    ForceCameraAspect.ViewportAspectChanged -= new Action<float>(this.OnCameraAspectChanged);
    BlurPlane.BlurPlanesChanged -= new BlurPlane.BlurPlanesChangedDelegate(this.OnBlurPlanesChanged);
    for (int index = 0; index < BlurPlane.BlurPlaneCount; ++index)
    {
      BlurPlane blurPlane = BlurPlane.GetBlurPlane(index);
      blurPlane.SetPlaneMaterial((Material) null);
      blurPlane.SetPlaneVisibility(true);
    }
    UnityEngine.Object.Destroy((UnityEngine.Object) this.blitMaterialInstance);
    this.blitMaterialInstance = (Material) null;
    this.lightBlur = (LightBlur) null;
    this.backgroundCamera.targetTexture = (RenderTexture) null;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.renderTexture);
    this.renderTexture = (RenderTexture) null;
    this.sceneCamera.farClipPlane = this.distantFarClipPlane;
    UnityEngine.Object.DestroyObject((UnityEngine.Object) this.backgroundCamera.gameObject);
    this.backgroundCamera = (Camera) null;
  }

  public int PassGroupCount
  {
    get => this.passGroupCount;
    set
    {
      this.passGroupCount = value;
      if (!((UnityEngine.Object) this.lightBlur != (UnityEngine.Object) null))
        return;
      this.lightBlur.PassGroupCount = this.passGroupCount;
    }
  }

  private void OnBlurPlanesChanged()
  {
    for (int index = 0; index < BlurPlane.BlurPlaneCount; ++index)
    {
      BlurPlane blurPlane = BlurPlane.GetBlurPlane(index);
      blurPlane.SetPlaneVisibility(true);
      blurPlane.SetPlaneMaterial(this.blitMaterialInstance);
      float num = blurPlane.OriginalMaterial.GetFloat(LightBlurredBackground._vibrancyProp);
      this.blitMaterialInstance.SetFloat(LightBlurredBackground._blurPlaneVibranceProp, num);
    }
    this.UpdateCameraClipPlanes();
  }

  protected void LateUpdate() => this.UpdateCameraClipPlanes();

  private void UpdateCameraClipPlanes()
  {
    BlurPlane closestBlurPlane = BlurPlane.ClosestBlurPlane;
    if ((UnityEngine.Object) closestBlurPlane != (UnityEngine.Object) null)
    {
      this.sceneCamera.farClipPlane = closestBlurPlane.PlaneZ - this.sceneCamera.transform.GetPositionZ() + this.clipEpsilon;
      this.backgroundCamera.nearClipPlane = closestBlurPlane.PlaneZ - this.backgroundCamera.transform.GetPositionZ() + this.clipEpsilon;
    }
    else
    {
      this.sceneCamera.farClipPlane = this.distantFarClipPlane;
      this.backgroundCamera.nearClipPlane = this.distantFarClipPlane;
    }
  }
}
