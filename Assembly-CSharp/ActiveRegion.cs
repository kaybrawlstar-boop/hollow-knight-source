// Decompiled with JetBrains decompiler
// Type: ActiveRegion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (BoxCollider2D))]
public class ActiveRegion : MonoBehaviour
{
  private bool verboseMode;
  [Tooltip("Activate FSMs immediately or over multiple frames.")]
  [HideInInspector]
  public bool staggeredActivation = true;
  private BoxCollider2D activeRegion;

  private void OnTriggerEnter2D(Collider2D col)
  {
    FSMActivator component = col.GetComponent<FSMActivator>();
    if ((bool) (Object) component)
    {
      if (this.staggeredActivation)
        this.StartCoroutine((IEnumerator) component.ActivateStaggered());
      else
        component.Activate();
    }
    else
    {
      if (!this.verboseMode)
        return;
      Debug.Log((object) (col.gameObject.name + " doesn't have an FSMActivator component."));
    }
  }
}
