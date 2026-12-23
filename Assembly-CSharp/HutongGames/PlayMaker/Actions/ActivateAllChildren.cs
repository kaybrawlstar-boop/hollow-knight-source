// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ActivateAllChildren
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
[HutongGames.PlayMaker.Tooltip("Activate or deactivate all children on a GameObject.")]
public class ActivateAllChildren : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmGameObject gameObject;
  public bool activate;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.activate = true;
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
          ((Component) enumerator.Current).gameObject.SetActive(this.activate);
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
