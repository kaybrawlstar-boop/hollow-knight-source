// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGetNext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Each time this action is called it gets the next item from a PlayMaker ArrayList Proxy component. \nThis lets you quickly loop through all the children of an object to perform actions on them.\nNOTE: To get to specific item use ArrayListGet instead.")]
public class ArrayListGetNext : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("Set to true to force iterating from the first item. This variable will be set to false as it carries on iterating, force it back to true if you want to renter this action back to the first item.")]
  [UIHint(UIHint.Variable)]
  public FsmBool reset;
  [HutongGames.PlayMaker.Tooltip("From where to start iteration, leave to 0 to start from the beginning")]
  public FsmInt startIndex;
  [HutongGames.PlayMaker.Tooltip("When to end iteration, leave to 0 to iterate until the end")]
  public FsmInt endIndex;
  [HutongGames.PlayMaker.Tooltip("Event to send to get the next item.")]
  public FsmEvent loopEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send when there are no more items.")]
  public FsmEvent finishedEvent;
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the action fails ( likely and index is out of range exception)")]
  public FsmEvent failureEvent;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The current index.")]
  public FsmInt currentIndex;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The value for the current index.")]
  public FsmVar result;
  private int nextItemIndex;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.startIndex = (FsmInt) null;
    this.endIndex = (FsmInt) null;
    this.reset = (FsmBool) null;
    this.loopEvent = (FsmEvent) null;
    this.finishedEvent = (FsmEvent) null;
    this.failureEvent = (FsmEvent) null;
    this.result = (FsmVar) null;
    this.currentIndex = (FsmInt) null;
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
      if (this.startIndex.Value > 0)
        this.nextItemIndex = this.startIndex.Value;
    }
    this.DoGetNextItem();
    this.Finish();
  }

  private void DoGetNextItem()
  {
    if (this.nextItemIndex >= this.proxy.arrayList.Count)
    {
      this.nextItemIndex = 0;
      this.Fsm.Event(this.finishedEvent);
    }
    else
    {
      this.GetItemAtIndex();
      if (this.nextItemIndex >= this.proxy.arrayList.Count)
      {
        this.nextItemIndex = 0;
        this.Fsm.Event(this.finishedEvent);
      }
      else if (this.endIndex.Value > 0 && this.nextItemIndex >= this.endIndex.Value)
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
    if (!this.isProxyValid() || this.result.IsNone)
      return;
    this.currentIndex.Value = this.nextItemIndex;
    object array;
    try
    {
      array = this.proxy.arrayList[this.nextItemIndex];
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
