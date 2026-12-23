// Decompiled with JetBrains decompiler
// Type: tk2dUILayoutContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public abstract class tk2dUILayoutContainer : tk2dUILayout
{
  protected Vector2 innerSize = Vector2.zero;

  public Vector2 GetInnerSize() => this.innerSize;

  protected abstract void DoChildLayout();

  public event Action OnChangeContent;

  public override void Reshape(Vector3 dMin, Vector3 dMax, bool updateChildren)
  {
    this.bMin = this.bMin + dMin;
    this.bMax = this.bMax + dMax;
    Vector3 vector3 = new Vector3(this.bMin.x, this.bMax.y);
    this.transform.position += vector3;
    this.bMin = this.bMin - vector3;
    this.bMax = this.bMax - vector3;
    this.DoChildLayout();
    if (this.OnChangeContent == null)
      return;
    this.OnChangeContent();
  }

  public void AddLayout(tk2dUILayout layout, tk2dUILayoutItem item)
  {
    item.gameObj = layout.gameObject;
    item.layout = layout;
    this.layoutItems.Add(item);
    layout.gameObject.transform.parent = this.transform;
    this.Refresh();
  }

  public void AddLayoutAtIndex(tk2dUILayout layout, tk2dUILayoutItem item, int index)
  {
    item.gameObj = layout.gameObject;
    item.layout = layout;
    this.layoutItems.Insert(index, item);
    layout.gameObject.transform.parent = this.transform;
    this.Refresh();
  }

  public void RemoveLayout(tk2dUILayout layout)
  {
    foreach (tk2dUILayoutItem layoutItem in this.layoutItems)
    {
      if ((UnityEngine.Object) layoutItem.layout == (UnityEngine.Object) layout)
      {
        this.layoutItems.Remove(layoutItem);
        layout.gameObject.transform.parent = (Transform) null;
        break;
      }
    }
    this.Refresh();
  }
}
