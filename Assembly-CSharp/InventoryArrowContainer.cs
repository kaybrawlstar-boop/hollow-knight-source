// Decompiled with JetBrains decompiler
// Type: InventoryArrowContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using TMPro;
using UnityEngine;

#nullable disable
public class InventoryArrowContainer : MonoBehaviour
{
  [SerializeField]
  private GameObject arrowVariant;
  [SerializeField]
  private GameObject promptVariant;
  [SerializeField]
  private TextMeshPro label;
  [SerializeField]
  private float labelLeftInset;
  [SerializeField]
  private float labelRightInset;

  protected void Start()
  {
    this.Setup();
    InputHandler.Instance.RefreshActiveControllerEvent += new InputHandler.ActiveControllerSwitch(this.Setup);
  }

  private void OnDestroy()
  {
    InputHandler.Instance.RefreshActiveControllerEvent -= new InputHandler.ActiveControllerSwitch(this.Setup);
  }

  private void Setup()
  {
    bool controllerImplicit = Platform.Current.IsControllerImplicit;
    this.arrowVariant.SetActive(!controllerImplicit);
    this.promptVariant.SetActive(controllerImplicit);
    if (controllerImplicit)
    {
      Vector4 margin = this.label.margin;
      margin.x += this.labelLeftInset;
      margin.z += this.labelRightInset;
      this.label.margin = margin;
    }
    this.enabled = false;
  }
}
