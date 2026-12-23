// Decompiled with JetBrains decompiler
// Type: MenuScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class MenuScreen : MonoBehaviour
{
  public CanvasGroup title;
  public Animator topFleur;
  public CanvasGroup content;
  public CanvasGroup controls;
  public Selectable defaultHighlight;
  public Animator bottomFleur;

  public CanvasGroup screenCanvasGroup => this.GetComponent<CanvasGroup>();

  public void HighlightDefault()
  {
    EventSystem current = EventSystem.current;
    if (!((UnityEngine.Object) this.defaultHighlight != (UnityEngine.Object) null) || !((UnityEngine.Object) current.currentSelectedGameObject == (UnityEngine.Object) null))
      return;
    Selectable firstInteractable = this.defaultHighlight.GetFirstInteractable();
    if (!(bool) (UnityEngine.Object) firstInteractable)
      return;
    firstInteractable.Select();
    IEnumerator enumerator = (IEnumerator) this.defaultHighlight.transform.GetEnumerator();
    try
    {
      while (enumerator.MoveNext())
      {
        Animator component = ((Component) enumerator.Current).GetComponent<Animator>();
        if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        {
          component.ResetTrigger("hide");
          component.SetTrigger("show");
          break;
        }
      }
    }
    finally
    {
      if (enumerator is IDisposable disposable)
        disposable.Dispose();
    }
  }
}
