// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListSendEventToGameObjects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Send event to all the GameObjects within an arrayList.")]
public class ArrayListSendEventToGameObjects : ArrayListActions
{
  [ActionSection("Set up")]
  public FsmEventTarget eventTarget;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The event to send. NOTE: Events must be marked Global to send between FSMs.")]
  public FsmEvent sendEvent;
  public FsmBool excludeSelf;
  public FsmBool sendToChildren;

  public override void Reset()
  {
    this.eventTarget = new FsmEventTarget();
    this.eventTarget.target = FsmEventTarget.EventTarget.BroadcastAll;
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.sendEvent = (FsmEvent) null;
    this.excludeSelf = (FsmBool) false;
    this.sendToChildren = (FsmBool) false;
  }

  public override void OnEnter()
  {
    if (!this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.Finish();
    this.DoSendEvent();
  }

  private void DoSendEvent()
  {
    if (!this.isProxyValid())
      return;
    foreach (GameObject array in this.proxy.arrayList)
      this.sendEventToGO(array);
  }

  private void sendEventToGO(GameObject _go)
  {
    FsmEventTarget eventTarget = new FsmEventTarget();
    eventTarget.excludeSelf = (FsmBool) this.excludeSelf.Value;
    FsmOwnerDefault fsmOwnerDefault = new FsmOwnerDefault()
    {
      OwnerOption = OwnerDefaultOption.SpecifyGameObject,
      GameObject = new FsmGameObject()
    };
    fsmOwnerDefault.GameObject.Value = _go;
    eventTarget.gameObject = fsmOwnerDefault;
    eventTarget.target = FsmEventTarget.EventTarget.GameObject;
    eventTarget.sendToChildren = (FsmBool) this.sendToChildren.Value;
    this.Fsm.Event(eventTarget, this.sendEvent);
  }
}
