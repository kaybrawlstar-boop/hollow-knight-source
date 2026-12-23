// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGetPrevious
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Each time this action is called it gets the previous item from a PlayMaker ArrayList Proxy component. \nThis lets you quickly loop backward through all the children of an object to perform actions on them.\nNOTE: To get to specific item use ArrayListGet instead.")]
public class ArrayListGetPrevious : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("Set to true to force iterating from the last item. This variable will be set to false as it carries on iterating, force it back to true if you want to renter this action back to the last item.")]
  [UIHint(UIHint.Variable)]
  public FsmBool reset;
  [HutongGames.PlayMaker.Tooltip("From where to start iteration, leave to 0 to start from the end. index is relative to the last item, so if the start index is 2, this will start 2 items before the last item.")]
  public FsmInt startIndex;
  [HutongGames.PlayMaker.Tooltip("When to end iteration, leave to 0 to iterate until the beginning, index is relative to the last item.")]
  public FsmInt endIndex;
  [HutongGames.PlayMaker.Tooltip("Event to send to get the previous item.")]
  public FsmEvent loopEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send when there are no more items.")]
  public FsmEvent finishedEvent;
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the action fails ( likely and index is out of range exception)")]
  public FsmEvent failureEvent;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  public FsmInt currentIndex;
  [UIHint(UIHint.Variable)]
  public FsmVar result;
  private int nextItemIndex;
  private int countBase;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.reset = (FsmBool) null;
    this.startIndex = (FsmInt) null;
    this.endIndex = (FsmInt) null;
    this.loopEvent = (FsmEvent) null;
    this.finishedEvent = (FsmEvent) null;
    this.failureEvent = (FsmEvent) null;
    this.currentIndex = (FsmInt) null;
    this.result = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (this.reset.Value)
    {
      this.reset.Value = false;
      this.nextItemIndex = 0;
    }
    if (this.nextItemIndex == 0)
    {
      if (!this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      {
        this.Fsm.Event(this.failureEvent);
        this.Finish();
      }
      this.countBase = this.proxy.arrayList.Count - 1;
      if (this.startIndex.Value > 0)
        this.nextItemIndex = this.startIndex.Value;
    }
    this.DoGetPreviousItem();
    this.Finish();
  }

  private void DoGetPreviousItem()
  {
    if (this.nextItemIndex > this.countBase)
    {
      this.nextItemIndex = 0;
      this.Fsm.Event(this.finishedEvent);
    }
    else
    {
      this.GetItemAtIndex();
      if (this.nextItemIndex >= this.countBase)
      {
        this.nextItemIndex = 0;
        this.Fsm.Event(this.finishedEvent);
      }
      else if (this.endIndex.Value > 0 && this.nextItemIndex > this.countBase - this.endIndex.Value)
      {
        this.nextItemIndex = 0;
        this.Fsm.Event(this.finishedEvent);
      }
      else
      {
        ++this.nextItemIndex;
        if (this.loopEvent == null)
          return;
        this.Fsm.Event(this.loopEvent);
      }
    }
  }

  public void GetItemAtIndex()
  {
    if (!this.isProxyValid())
      return;
    this.currentIndex.Value = this.countBase - this.nextItemIndex;
    object array;
    try
    {
      array = this.proxy.arrayList[this.currentIndex.Value];
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.Message);
      this.Fsm.Event(this.failureEvent);
      return;
    }
    PlayMakerUtils.ApplyValueToFsmVar(this.Fsm, this.result, array);
  }
}
