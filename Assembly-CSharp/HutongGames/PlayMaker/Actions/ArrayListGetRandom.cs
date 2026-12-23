// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGetRandom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Gets a random item from a PlayMaker ArrayList Proxy component")]
public class ArrayListGetRandom : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("Result")]
  [HutongGames.PlayMaker.Tooltip("The random item data picked from the array")]
  [UIHint(UIHint.Variable)]
  public FsmVar randomItem;
  [HutongGames.PlayMaker.Tooltip("The random item index picked from the array")]
  [UIHint(UIHint.Variable)]
  public FsmInt randomIndex;
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the action fails ( likely and index is out of range exception)")]
  public FsmEvent failureEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.failureEvent = (FsmEvent) null;
    this.randomItem = (FsmVar) null;
    this.randomIndex = (FsmInt) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.GetRandomItem();
    this.Finish();
  }

  public void GetRandomItem()
  {
    if (!this.isProxyValid())
      return;
    int index = UnityEngine.Random.Range(0, this.proxy.arrayList.Count);
    object array;
    try
    {
      array = this.proxy.arrayList[index];
    }
    catch (Exception ex)
    {
      Debug.LogWarning((object) ex.Message);
      this.Fsm.Event(this.failureEvent);
      return;
    }
    this.randomIndex.Value = index;
    if (PlayMakerUtils.ApplyValueToFsmVar(this.Fsm, this.randomItem, array))
      return;
    Debug.LogWarning((object) "ApplyValueToFsmVar failed");
    this.Fsm.Event(this.failureEvent);
  }
}
