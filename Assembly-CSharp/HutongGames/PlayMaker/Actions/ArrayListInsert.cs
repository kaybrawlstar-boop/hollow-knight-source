// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListInsert
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Insert item at a specified index of a PlayMaker ArrayList Proxy component")]
public class ArrayListInsert : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [UIHint(UIHint.FsmInt)]
  [HutongGames.PlayMaker.Tooltip("The index to remove at")]
  public FsmInt index;
  [ActionSection("Data")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The variable to add.")]
  public FsmVar variable;
  [ActionSection("Result")]
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the removeAt throw errors")]
  public FsmEvent failureEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.variable = (FsmVar) null;
    this.failureEvent = (FsmEvent) null;
    this.index = (FsmInt) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.doArrayListInsert();
    this.Finish();
  }

  public void doArrayListInsert()
  {
    if (!this.isProxyValid())
      return;
    try
    {
      this.proxy.arrayList.Insert(this.index.Value, PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variable));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.Message);
      this.Fsm.Event(this.failureEvent);
    }
  }
}
