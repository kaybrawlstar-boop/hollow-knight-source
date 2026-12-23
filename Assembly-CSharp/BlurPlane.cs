// Decompiled with JetBrains decompiler
// Type: BlurPlane
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (MeshRenderer))]
public class BlurPlane : MonoBehaviour
{
  private MeshRenderer meshRenderer;
  private static List<BlurPlane> blurPlanes;

  public Material OriginalMaterial { get; private set; }

  public static int BlurPlaneCount => BlurPlane.blurPlanes.Count;

  public static BlurPlane GetBlurPlane(int index) => BlurPlane.blurPlanes[index];

  public static BlurPlane ClosestBlurPlane
  {
    get => BlurPlane.blurPlanes.Count <= 0 ? (BlurPlane) null : BlurPlane.blurPlanes[0];
  }

  public static event BlurPlane.BlurPlanesChangedDelegate BlurPlanesChanged;

  public float PlaneZ => this.transform.position.z;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  private static void Init() => BlurPlane.blurPlanes = new List<BlurPlane>();

  protected void Awake()
  {
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.OriginalMaterial = this.meshRenderer.sharedMaterial;
  }

  protected void OnEnable()
  {
    int index;
    for (index = 0; index < BlurPlane.blurPlanes.Count; ++index)
    {
      BlurPlane blurPlane = BlurPlane.blurPlanes[index];
      if ((double) blurPlane.PlaneZ > (double) blurPlane.PlaneZ)
        break;
    }
    BlurPlane.blurPlanes.Insert(index, this);
    BlurPlane.BlurPlanesChangedDelegate blurPlanesChanged = BlurPlane.BlurPlanesChanged;
    if (blurPlanesChanged == null)
      return;
    blurPlanesChanged();
  }

  protected void OnDisable()
  {
    BlurPlane.blurPlanes.Remove(this);
    BlurPlane.BlurPlanesChangedDelegate blurPlanesChanged = BlurPlane.BlurPlanesChanged;
    if (blurPlanesChanged == null)
      return;
    blurPlanesChanged();
  }

  public void SetPlaneVisibility(bool isVisible) => this.meshRenderer.enabled = isVisible;

  public void SetPlaneMaterial(Material material)
  {
    this.meshRenderer.sharedMaterial = (Object) material == (Object) null ? this.OriginalMaterial : material;
  }

  public delegate void BlurPlanesChangedDelegate();
}
