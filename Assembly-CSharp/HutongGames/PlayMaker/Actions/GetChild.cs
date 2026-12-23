// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetChild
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
[HutongGames.PlayMaker.Tooltip("Finds the Child of a GameObject by Name and/or Tag. Use this to find attach points etc. NOTE: This action will search recursively through all children and return the first match; To find a specific child use Find Child.")]
public class GetChild : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to search.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The name of the child to search for.")]
  public FsmString childName;
  [UIHint(UIHint.Tag)]
  [HutongGames.PlayMaker.Tooltip("The Tag to search for. If Child Name is set, both name and Tag need to match.")]
  public FsmString withTag;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a GameObject variable.")]
  public FsmGameObject storeResult;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.childName = (FsmString) "";
    this.withTag = (FsmString) "Untagged";
    this.storeResult = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    this.storeResult.Value = GetChild.DoGetChildByName(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.childName.Value, this.withTag.Value);
    this.Finish();
  }

  private static GameObject DoGetChildByName(GameObject root, string name, string tag)
  {
    if ((UnityEngine.Object) root == (UnityEngine.Object) null)
      return (GameObject) null;
    IEnumerator enumerator = (IEnumerator) root.transform.GetEnumerator();
    try
    {
      while (enumerator.MoveNext())
      {
        Transform current = (Transform) enumerator.Current;
        if (!string.IsNullOrEmpty(name))
        {
          if (current.name == name)
          {
            if (string.IsNullOrEmpty(tag))
              return current.gameObject;
            if (current.tag.Equals(tag))
              return current.gameObject;
          }
        }
        else if (!string.IsNullOrEmpty(tag) && current.tag == tag)
          return current.gameObject;
        GameObject childByName = GetChild.DoGetChildByName(current.gameObject, name, tag);
        if ((UnityEngine.Object) childByName != (UnityEngine.Object) null)
          return childByName;
      }
    }
    finally
    {
      if (enumerator is IDisposable disposable)
        disposable.Dispose();
    }
    return (GameObject) null;
  }

  public override string ErrorCheck()
  {
    return string.IsNullOrEmpty(this.childName.Value) && string.IsNullOrEmpty(this.withTag.Value) ? "Specify Child Name, Tag, or both." : (string) null;
  }
}
