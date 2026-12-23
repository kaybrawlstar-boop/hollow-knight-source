// Decompiled with JetBrains decompiler
// Type: LimitSendEvents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class LimitSendEvents : MonoBehaviour
{
  public Collider2D monitorCollider;
  private bool? previousColliderState;
  private List<GameObject> sentList = new List<GameObject>();

  private void OnEnable() => this.sentList.Clear();

  private void Update()
  {
    if ((bool) (Object) this.monitorCollider)
    {
      int num1 = this.monitorCollider.enabled ? 1 : 0;
      bool? previousColliderState = this.previousColliderState;
      int num2 = previousColliderState.GetValueOrDefault() ? 1 : 0;
      if (num1 == num2 & previousColliderState.HasValue)
        return;
      this.previousColliderState = new bool?(this.monitorCollider.enabled);
    }
    if (this.sentList.Count <= 0)
      return;
    this.sentList.Clear();
  }

  public bool Add(GameObject obj)
  {
    if (this.sentList.Contains(obj))
      return false;
    this.sentList.Add(obj);
    return true;
  }
}
