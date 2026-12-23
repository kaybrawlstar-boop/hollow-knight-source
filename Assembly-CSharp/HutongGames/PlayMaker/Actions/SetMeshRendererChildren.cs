// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetMeshRendererChildren
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("GameObject")]
[HutongGames.PlayMaker.Tooltip("Set Mesh Renderer of object's children to active or inactive. Can only be one Mesh Renderer on each object. ")]
public class SetMeshRendererChildren : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  public FsmBool active;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.active = (FsmBool) false;
  }

  public override void OnEnter()
  {
    if (this.gameObject != null)
    {
      GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      if ((UnityEngine.Object) ownerDefaultTarget != (UnityEngine.Object) null)
      {
        IEnumerator enumerator = (IEnumerator) ownerDefaultTarget.transform.GetEnumerator();
        try
        {
          while (enumerator.MoveNext())
          {
            MeshRenderer component = ((Component) enumerator.Current).GetComponent<MeshRenderer>();
            if ((UnityEngine.Object) component != (UnityEngine.Object) null)
              component.enabled = this.active.Value;
          }
        }
        finally
        {
          if (enumerator is IDisposable disposable)
            disposable.Dispose();
        }
      }
    }
    this.Finish();
  }
}
