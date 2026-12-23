// Decompiled with JetBrains decompiler
// Type: Modding.Menu.Components.AutoSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu.Components;

/// <summary>A component to automatically select a menu item.</summary>
public class AutoSelector : MonoBehaviour
{
  /// <summary>The menu item to select.</summary>
  public Selectable Start { get; set; }

  private void OnEnable()
  {
    if (!((Object) this.Start != (Object) null))
      return;
    this.StartCoroutine((IEnumerator) this.SelectDelayed(this.Start));
  }

  private IEnumerator SelectDelayed(Selectable selectable)
  {
    while (!selectable.gameObject.activeInHierarchy)
      yield return (object) null;
    if (selectable is MenuSelectable menuSelectable)
    {
      menuSelectable.DontPlaySelectSound = true;
      selectable.Select();
      menuSelectable.DontPlaySelectSound = false;
    }
    else
      selectable.Select();
    foreach (Animator componentsInChild in selectable.GetComponentsInChildren<Animator>())
    {
      if (componentsInChild.HasParameter("hide"))
        componentsInChild.ResetTrigger("hide");
      if (componentsInChild.HasParameter("show"))
        componentsInChild.SetTrigger("show");
    }
  }
}
