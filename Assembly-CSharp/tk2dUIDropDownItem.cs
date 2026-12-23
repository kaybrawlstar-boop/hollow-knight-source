// Decompiled with JetBrains decompiler
// Type: tk2dUIDropDownItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/UI/tk2dUIDropDownItem")]
public class tk2dUIDropDownItem : tk2dUIBaseItemControl
{
  public tk2dTextMesh label;
  public float height;
  public tk2dUIUpDownHoverButton upDownHoverBtn;
  private int index;

  public int Index
  {
    get => this.index;
    set => this.index = value;
  }

  public event Action<tk2dUIDropDownItem> OnItemSelected;

  public string LabelText
  {
    get => this.label.text;
    set
    {
      this.label.text = value;
      this.label.Commit();
    }
  }

  private void OnEnable()
  {
    if (!(bool) (UnityEngine.Object) this.uiItem)
      return;
    this.uiItem.OnClick += new Action(this.ItemSelected);
  }

  private void OnDisable()
  {
    if (!(bool) (UnityEngine.Object) this.uiItem)
      return;
    this.uiItem.OnClick -= new Action(this.ItemSelected);
  }

  private void ItemSelected()
  {
    if (this.OnItemSelected == null)
      return;
    this.OnItemSelected(this);
  }
}
