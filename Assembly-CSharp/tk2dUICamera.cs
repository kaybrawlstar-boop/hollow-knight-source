// Decompiled with JetBrains decompiler
// Type: tk2dUICamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/UI/Core/tk2dUICamera")]
public class tk2dUICamera : MonoBehaviour
{
  [SerializeField]
  private LayerMask raycastLayerMask = (LayerMask) -1;
  [SerializeField]
  private tk2dUICamera.tk2dRaycastType raycastType;

  public tk2dUICamera.tk2dRaycastType RaycastType => this.raycastType;

  public void AssignRaycastLayerMask(LayerMask mask) => this.raycastLayerMask = mask;

  public LayerMask FilteredMask
  {
    get => (LayerMask) ((int) this.raycastLayerMask & this.GetComponent<Camera>().cullingMask);
  }

  public Camera HostCamera => this.GetComponent<Camera>();

  private void OnEnable()
  {
    if ((Object) this.GetComponent<Camera>() == (Object) null)
    {
      Debug.LogError((object) "tk2dUICamera should only be attached to a camera.");
      this.enabled = false;
    }
    else if (!this.GetComponent<Camera>().orthographic && this.raycastType == tk2dUICamera.tk2dRaycastType.Physics2D)
    {
      Debug.LogError((object) "tk2dUICamera - Physics2D raycast only works with orthographic cameras.");
      this.enabled = false;
    }
    else
      tk2dUIManager.RegisterCamera(this);
  }

  private void OnDisable() => tk2dUIManager.UnregisterCamera(this);

  public enum tk2dRaycastType
  {
    Physics3D,
    Physics2D,
  }
}
