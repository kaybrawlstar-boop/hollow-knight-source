// Decompiled with JetBrains decompiler
// Type: UIWindowBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class UIWindowBase : MonoBehaviour, IDragHandler, IEventSystemHandler
{
  private RectTransform m_transform;

  private void Start() => this.m_transform = this.GetComponent<RectTransform>();

  public void OnDrag(PointerEventData eventData)
  {
    RectTransform transform = this.m_transform;
    transform.position = transform.position + new Vector3(eventData.delta.x, eventData.delta.y);
  }

  public void ChangeStrength(float value)
  {
    this.GetComponent<Image>().material.SetFloat("_Size", value);
  }

  public void ChangeVibrancy(float value)
  {
    this.GetComponent<Image>().material.SetFloat("_Vibrancy", value);
  }
}
