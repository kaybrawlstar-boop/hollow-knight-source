// Decompiled with JetBrains decompiler
// Type: ScrollBarHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (RectTransform))]
public class ScrollBarHandle : MonoBehaviour
{
  public Scrollbar scrollBar;
  private RectTransform trans;

  private void Awake()
  {
    this.trans = this.GetComponent<RectTransform>();
    if ((bool) (Object) this.scrollBar)
      return;
    this.scrollBar = this.GetComponentInParent<Scrollbar>();
  }

  private void Start()
  {
    if (!(bool) (Object) this.scrollBar)
      return;
    this.scrollBar.onValueChanged.AddListener(new UnityAction<float>(this.UpdatePosition));
  }

  private void UpdatePosition(float value)
  {
    this.trans.pivot = new Vector2(0.5f, value);
    this.trans.anchorMin = new Vector2(0.5f, value);
    this.trans.anchorMax = new Vector2(0.5f, value);
    this.trans.anchoredPosition.Set(this.trans.anchoredPosition.x, 0.0f);
  }
}
