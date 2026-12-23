// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListIndexOf
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Return the index of an item from a PlayMaker Array List Proxy component. Can search within a range")]
public class ArrayListIndexOf : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component (necessary if several component coexists on the same GameObject)")]
  [UIHint(UIHint.FsmString)]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("Optional start index to search from: set to 0 to ignore")]
  [UIHint(UIHint.FsmInt)]
  public FsmInt startIndex;
  [HutongGames.PlayMaker.Tooltip("Optional amount of elements to search within: set to 0 to ignore")]
  [UIHint(UIHint.FsmInt)]
  public FsmInt count;
  [ActionSection("Data")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The variable to get the index of.")]
  public FsmVar variable;
  [ActionSection("Result")]
  [HutongGames.PlayMaker.Tooltip("The index of the item described below")]
  [UIHint(UIHint.Variable)]
  public FsmInt indexOf;
  [HutongGames.PlayMaker.Tooltip("Optional Event sent if this arrayList contains that element ( described below)")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent itemFound;
  [HutongGames.PlayMaker.Tooltip("Optional Event sent if this arrayList does not contains that element ( described below)")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent itemNotFound;
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("Optional Event to trigger if the action fails ( likely an out of range exception when using wrong values for index and/or count)")]
  public FsmEvent failureEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.startIndex = (FsmInt) null;
    this.count = (FsmInt) null;
    this.itemFound = (FsmEvent) null;
    this.itemNotFound = (FsmEvent) null;
    this.variable = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoArrayListIndexOf();
    this.Finish();
  }

  public void DoArrayListIndexOf()
  {
    if (!this.isProxyValid())
      return;
    object valueFromFsmVar = PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variable);
    int num;
    try
    {
      if (this.startIndex.IsNone)
      {
        Debug.Log((object) "hello");
        num = PlayMakerUtils_Extensions.IndexOf(this.proxy.arrayList, valueFromFsmVar);
      }
      else if (this.count.IsNone || this.count.Value == 0)
      {
        if (this.startIndex.Value < 0 || this.startIndex.Value >= this.proxy.arrayList.Count)
        {
          this.LogError("start index out of range");
          return;
        }
        num = PlayMakerUtils_Extensions.IndexOf(this.proxy.arrayList, valueFromFsmVar);
      }
      else
      {
        if (this.startIndex.Value < 0 || this.startIndex.Value >= this.proxy.arrayList.Count - this.count.Value)
        {
          this.LogError("start index and count out of range");
          return;
        }
        num = PlayMakerUtils_Extensions.IndexOf(this.proxy.arrayList, valueFromFsmVar);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.Message);
      this.Fsm.Event(this.failureEvent);
      return;
    }
    this.indexOf.Value = num;
    if (num == -1)
      this.Fsm.Event(this.itemNotFound);
    else
      this.Fsm.Event(this.itemFound);
  }
}
