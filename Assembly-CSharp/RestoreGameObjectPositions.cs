// Decompiled with JetBrains decompiler
// Type: RestoreGameObjectPositions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class RestoreGameObjectPositions : FsmStateAction
{
  private Dictionary<GameObject, Vector3> positions;

  public override void Reset()
  {
    base.Reset();
    this.positions = (Dictionary<GameObject, Vector3>) null;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    if (this.positions == null)
    {
      this.positions = new Dictionary<GameObject, Vector3>(this.Owner.transform.childCount);
      IEnumerator enumerator = (IEnumerator) this.Owner.transform.GetEnumerator();
      try
      {
        while (enumerator.MoveNext())
        {
          Transform current = (Transform) enumerator.Current;
          this.positions.Add(current.gameObject, current.localPosition);
        }
      }
      finally
      {
        if (enumerator is IDisposable disposable)
          disposable.Dispose();
      }
    }
    else
    {
      foreach (KeyValuePair<GameObject, Vector3> position in this.positions)
        position.Key.transform.localPosition = position.Value;
    }
    this.Finish();
  }
}
