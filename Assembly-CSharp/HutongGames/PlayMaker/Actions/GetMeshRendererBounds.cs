// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetMeshRendererBounds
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
[HutongGames.PlayMaker.Tooltip("Set Mesh Renderer to active or inactive. Can only be one Mesh Renderer on object. ")]
public class GetMeshRendererBounds : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmFloat width;
  [UIHint(UIHint.Variable)]
  public FsmFloat height;
  public FsmFloat widthMax;
  public FsmFloat heightMax;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.width = (FsmFloat) null;
    this.height = (FsmFloat) null;
    this.widthMax = (FsmFloat) null;
    this.heightMax = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    if (this.gameObject != null)
    {
      GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      MeshRenderer component1 = ownerDefaultTarget.GetComponent<MeshRenderer>();
      if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
        this.width.Value = component1.bounds.size.x;
      IEnumerator enumerator = (IEnumerator) ownerDefaultTarget.transform.GetEnumerator();
      try
      {
        while (enumerator.MoveNext())
        {
          MeshRenderer component2 = ((Component) enumerator.Current).GetComponent<MeshRenderer>();
          if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
          {
            UnityEngine.Bounds bounds = component2.bounds;
            float x = bounds.size.x;
            bounds = component2.bounds;
            float y = bounds.size.y;
            if ((double) x > (double) this.width.Value)
              this.width.Value = x;
            if ((double) y > (double) this.height.Value)
              this.height.Value = y;
          }
        }
      }
      finally
      {
        if (enumerator is IDisposable disposable)
          disposable.Dispose();
      }
      if (!this.widthMax.IsNone && (double) this.width.Value > (double) this.widthMax.Value)
        this.width.Value = 0.0f;
      this.height.Value = component1.bounds.size.y;
      if (!this.heightMax.IsNone && (double) this.height.Value > (double) this.heightMax.Value)
        this.height.Value = 0.0f;
    }
    this.Finish();
  }
}
