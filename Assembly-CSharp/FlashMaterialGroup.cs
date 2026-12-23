// Decompiled with JetBrains decompiler
// Type: FlashMaterialGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Renderer))]
public class FlashMaterialGroup : MonoBehaviour
{
  [Range(0.0f, 1f)]
  public float flashAmount;
  private Renderer renderer;
  private Material material;

  private void Awake() => this.renderer = this.GetComponent<Renderer>();

  private void Start()
  {
    Renderer[] componentsInChildren = this.GetComponentsInChildren<Renderer>();
    List<Renderer> rendererList = new List<Renderer>();
    foreach (Renderer renderer in componentsInChildren)
    {
      if ((Object) renderer != (Object) this.renderer && (Object) renderer.sharedMaterial == (Object) this.renderer.sharedMaterial)
        rendererList.Add(renderer);
    }
    this.material = new Material(this.renderer.sharedMaterial);
    this.renderer.sharedMaterial = this.material;
    foreach (Renderer renderer in rendererList)
      renderer.material = this.material;
  }

  private void Update()
  {
    if (!(bool) (Object) this.material)
      return;
    this.material.SetFloat("_FlashAmount", this.flashAmount);
  }
}
