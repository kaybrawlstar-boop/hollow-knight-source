// Decompiled with JetBrains decompiler
// Type: ModalDialog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ModalDialog : MonoBehaviour
{
  public CanvasGroup content;
  public Selectable defaultHighlight;

  public CanvasGroup modalWindow => this.GetComponent<CanvasGroup>();

  public void HighlightDefault()
  {
    if ((UnityEngine.Object) this.defaultHighlight != (UnityEngine.Object) null)
    {
      this.defaultHighlight.Select();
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
    else
      Debug.LogError((object) "No default highlight item defined.");
  }
}
