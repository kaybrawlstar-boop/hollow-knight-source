// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetTagsOnChildren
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
[HutongGames.PlayMaker.Tooltip("Set the Tag on all children of a GameObject. Optionally filter by component.")]
public class SetTagsOnChildren : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject Parent")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Tag)]
  [HutongGames.PlayMaker.Tooltip("Set Tag To...")]
  public FsmString tag;
  [UIHint(UIHint.ScriptComponent)]
  [HutongGames.PlayMaker.Tooltip("Only set the Tag on children with this component.")]
  public FsmString filterByComponent;
  private System.Type componentFilter;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.tag = (FsmString) null;
    this.filterByComponent = (FsmString) null;
  }

  public override void OnEnter()
  {
    this.SetTag(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.Finish();
  }

  private void SetTag(GameObject parent)
  {
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
      return;
    if (string.IsNullOrEmpty(this.filterByComponent.Value))
    {
      IEnumerator enumerator = (IEnumerator) parent.transform.GetEnumerator();
      try
      {
        while (enumerator.MoveNext())
          ((Component) enumerator.Current).gameObject.tag = this.tag.Value;
      }
      finally
      {
        if (enumerator is IDisposable disposable)
          disposable.Dispose();
      }
    }
    else
    {
      this.UpdateComponentFilter();
      if (this.componentFilter != (System.Type) null)
      {
        foreach (Component componentsInChild in parent.GetComponentsInChildren((System.Type) this.componentFilter))
          componentsInChild.gameObject.tag = this.tag.Value;
      }
    }
    this.Finish();
  }

  private void UpdateComponentFilter()
  {
    this.componentFilter = (System.Type) ReflectionUtils.GetGlobalType(this.filterByComponent.Value);
    if (this.componentFilter == (System.Type) null)
      this.componentFilter = (System.Type) ReflectionUtils.GetGlobalType("UnityEngine." + this.filterByComponent.Value);
    if (!(this.componentFilter == (System.Type) null))
      return;
    Debug.LogWarning((object) ("Couldn't get type: " + this.filterByComponent.Value));
  }
}
