// Decompiled with JetBrains decompiler
// Type: PreselectOption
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
public class PreselectOption : MonoBehaviour
{
  public Selectable itemToHighlight;

  public void HighlightDefault(bool deselect = false)
  {
    if (!((UnityEngine.Object) EventSystem.current.currentSelectedGameObject == (UnityEngine.Object) null | deselect))
      return;
    if (this.itemToHighlight is MenuSelectable)
      ((MenuSelectable) this.itemToHighlight).DontPlaySelectSound = true;
    this.itemToHighlight.Select();
    if (this.itemToHighlight is MenuSelectable)
      ((MenuSelectable) this.itemToHighlight).DontPlaySelectSound = false;
    IEnumerator enumerator = (IEnumerator) this.itemToHighlight.transform.GetEnumerator();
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

  public void SetDefaultHighlight(Button button) => this.itemToHighlight = (Selectable) button;

  public void DeselectAll() => this.StartCoroutine((IEnumerator) this.ForceDeselect());

  private IEnumerator ForceDeselect()
  {
    yield return (object) new WaitForSeconds(0.165f);
    UIManager.instance.eventSystem.SetSelectedGameObject((GameObject) null);
  }
}
