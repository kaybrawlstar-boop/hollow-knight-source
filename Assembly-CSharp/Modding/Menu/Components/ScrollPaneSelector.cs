// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Components.ScrollPaneSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu.Components;

/// <summary>A component that scrolls a pane on select</summary>
public class ScrollPaneSelector : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
  /// <summary>The pane that gets moved by the scrollbar.</summary>
  public RectTransform PaneRect { get; set; }

  /// <summary>The mask that is the visual size for the pane.</summary>
  public RectTransform MaskRect { get; set; }

  /// <summary>The scrollbar.</summary>
  public Scrollbar Scrollbar { get; set; }

  /// <summary>
  /// A function to get padding for the selection scrolling. The returned tuple is `(bottom, top)`.
  /// </summary>
  public Func<RectTransform, (float, float)> SelectionPadding { get; set; }

  /// <summary>Move the scrollbar to show the selected item.</summary>
  /// <param name="eventData">The event data.</param>
  public void OnSelect(BaseEventData eventData)
  {
    if (!(eventData is AxisEventData))
      return;
    RectTransform component = this.gameObject.GetComponent<RectTransform>();
    (float num1, float _) = this.SelectionPadding(component);
    Matrix4x4 matrix4x4 = this.MaskRect.worldToLocalMatrix * component.localToWorldMatrix;
    float num2 = matrix4x4.MultiplyPoint(new Vector3(0.0f, component.rect.yMax, 0.0f)).y + num1;
    matrix4x4.MultiplyPoint(new Vector3(0.0f, component.rect.yMin, 0.0f));
    this.Scrollbar.value = (this.PaneRect.rect.height - this.MaskRect.rect.height) / (this.PaneRect.anchoredPosition.y + (float) (((double) this.MaskRect.rect.yMax - (double) num2) * 2.0));
  }
}
