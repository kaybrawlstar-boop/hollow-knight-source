// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DestroyAllChildren
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Destroy all children on a GameObject.")]
public class DestroyAllChildren : FsmStateAction
{
  [RequiredField]
  public FsmGameObject gameObject;
  public FsmBool disable;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.disable = new FsmBool((FsmBool) false);
  }

  public override void OnEnter()
  {
    GameObject gameObject = this.gameObject.Value;
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
    {
      IEnumerator enumerator = (IEnumerator) gameObject.transform.GetEnumerator();
      try
      {
        while (enumerator.MoveNext())
        {
          Transform current = (Transform) enumerator.Current;
          if (this.disable.Value)
            current.gameObject.SetActive(false);
          else
            UnityEngine.Object.Destroy((UnityEngine.Object) current.gameObject);
        }
      }
      finally
      {
        if (enumerator is IDisposable disposable)
          disposable.Dispose();
      }
    }
    this.Finish();
  }
}
