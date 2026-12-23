// Decompiled with JetBrains decompiler
// Type: CaptureMouseEvents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class CaptureMouseEvents : 
  UIBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler
{
  public Selectable forwardTarget;

  public void OnPointerEnter(PointerEventData eventData)
  {
    Debug.Log((object) (this.name + "pointer enter"));
    if (!(bool) (Object) this.forwardTarget)
      return;
    this.forwardTarget.OnPointerEnter(eventData);
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    Debug.Log((object) (this.name + "pointer exit"));
    if (!(bool) (Object) this.forwardTarget)
      return;
    this.forwardTarget.OnPointerExit(eventData);
  }
}
