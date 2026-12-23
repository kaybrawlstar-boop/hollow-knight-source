// Decompiled with JetBrains decompiler
// Type: ActivateChildrenOnContact
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class ActivateChildrenOnContact : MonoBehaviour
{
  public CircleCollider2D circleCollider;
  public BoxCollider2D boxCollider;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    IEnumerator enumerator = (IEnumerator) this.transform.GetEnumerator();
    try
    {
      while (enumerator.MoveNext())
        ((Component) enumerator.Current).gameObject.SetActive(true);
    }
    finally
    {
      if (enumerator is IDisposable disposable)
        disposable.Dispose();
    }
    if ((UnityEngine.Object) this.circleCollider != (UnityEngine.Object) null)
      this.circleCollider.enabled = false;
    if (!((UnityEngine.Object) this.boxCollider != (UnityEngine.Object) null))
      return;
    this.boxCollider.enabled = false;
  }
}
