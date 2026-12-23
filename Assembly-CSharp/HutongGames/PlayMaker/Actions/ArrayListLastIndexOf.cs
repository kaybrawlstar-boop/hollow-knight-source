// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListLastIndexOf
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Return the Last index occurence of an item from a PlayMaker Array List Proxy component. Can search within a range")]
public class ArrayListLastIndexOf : ArrayListActions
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
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The index of the last item described below")]
  public FsmInt lastIndexOf;
  [HutongGames.PlayMaker.Tooltip("Event sent if this arraList contains that element ( described below)")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent itemFound;
  [HutongGames.PlayMaker.Tooltip("Event sent if this arraList does not contains that element ( described below)")]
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
    this.lastIndexOf = (FsmInt) null;
    this.itemFound = (FsmEvent) null;
    this.itemNotFound = (FsmEvent) null;
    this.failureEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoArrayListLastIndex();
    this.Finish();
  }

  public void DoArrayListLastIndex()
  {
    if (!this.isProxyValid())
      return;
    object valueFromFsmVar = PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variable);
    int num;
    try
    {
      if (this.startIndex.Value == 0 && this.count.Value == 0)
        num = PlayMakerUtils_Extensions.LastIndexOf(this.proxy.arrayList, valueFromFsmVar);
      else if (this.count.Value == 0)
      {
        if (this.startIndex.Value < 0 || this.startIndex.Value >= this.proxy.arrayList.Count)
        {
          Debug.LogError((object) "start index out of range");
          return;
        }
        num = PlayMakerUtils_Extensions.LastIndexOf(this.proxy.arrayList, valueFromFsmVar, this.startIndex.Value);
      }
      else
      {
        if (this.startIndex.Value < 0 || this.startIndex.Value >= this.proxy.arrayList.Count - this.count.Value)
        {
          Debug.LogError((object) "start index and count out of range");
          return;
        }
        num = PlayMakerUtils_Extensions.LastIndexOf(this.proxy.arrayList, valueFromFsmVar, this.startIndex.Value, this.count.Value);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.Message);
      this.Fsm.Event(this.failureEvent);
      return;
    }
    this.lastIndexOf.Value = num;
    if (num == -1)
      this.Fsm.Event(this.itemNotFound);
    else
      this.Fsm.Event(this.itemFound);
  }
}
