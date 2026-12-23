// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Gets an item from a PlayMaker ArrayList Proxy component")]
public class ArrayListGet : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [UIHint(UIHint.FsmInt)]
  [HutongGames.PlayMaker.Tooltip("The index to retrieve the item from")]
  public FsmInt atIndex;
  [ActionSection("Result")]
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmVar result;
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the action fails ( likely and index is out of range exception)")]
  public FsmEvent failureEvent;

  public override void Reset()
  {
    this.atIndex = (FsmInt) null;
    this.gameObject = (FsmOwnerDefault) null;
    this.failureEvent = (FsmEvent) null;
    this.result = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.GetItemAtIndex();
    this.Finish();
  }

  public void GetItemAtIndex()
  {
    if (!this.isProxyValid())
      return;
    if (this.result.IsNone)
    {
      this.Fsm.Event(this.failureEvent);
    }
    else
    {
      object array;
      try
      {
        array = this.proxy.arrayList[this.atIndex.Value];
      }
      catch (Exception ex)
      {
        Debug.Log((object) ex.Message);
        this.Fsm.Event(this.failureEvent);
        return;
      }
      PlayMakerUtils.ApplyValueToFsmVar(this.Fsm, this.result, array);
    }
  }
}
