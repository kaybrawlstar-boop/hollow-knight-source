// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SendTrigger2DEventByName
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Detect 2D trigger collisions between the Owner of this FSM and other Game Objects that have RigidBody2D components.\nNOTE: The system events, TRIGGER ENTER 2D, TRIGGER STAY 2D, and TRIGGER EXIT 2D are sent automatically on collisions triggers with any object. Use this action to filter collision triggers by Tag.")]
public class SendTrigger2DEventByName : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("Where to send the event.")]
  public FsmEventTarget eventTarget;
  [HutongGames.PlayMaker.Tooltip("The type of trigger to detect.")]
  public PlayMakerUnity2d.Trigger2DType trigger;
  [UIHint(UIHint.Tag)]
  [HutongGames.PlayMaker.Tooltip("Filter by Tag.")]
  public FsmString collideTag;
  [UIHint(UIHint.Layer)]
  [HutongGames.PlayMaker.Tooltip("Filter by Layer.")]
  public FsmInt collideLayer;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Event to send if a collision is detected.")]
  public FsmString sendEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the GameObject that collided with the Owner of this FSM.")]
  public FsmGameObject storeCollider;
  private PlayMakerUnity2DProxy _proxy;

  public override void Reset()
  {
    this.trigger = PlayMakerUnity2d.Trigger2DType.OnTriggerEnter2D;
    FsmString fsmString = new FsmString();
    fsmString.UseVariable = true;
    this.collideTag = fsmString;
    FsmInt fsmInt = new FsmInt();
    fsmInt.UseVariable = true;
    this.collideLayer = fsmInt;
    this.sendEvent = (FsmString) null;
    this.storeCollider = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    this._proxy = this.Owner.GetComponent<PlayMakerUnity2DProxy>();
    if ((Object) this._proxy == (Object) null)
      this._proxy = this.Owner.AddComponent<PlayMakerUnity2DProxy>();
    switch (this.trigger)
    {
      case PlayMakerUnity2d.Trigger2DType.OnTriggerEnter2D:
        this._proxy.AddOnTriggerEnter2dDelegate(new PlayMakerUnity2DProxy.OnTriggerEnter2dDelegate(this.DoTriggerEnter2D));
        break;
      case PlayMakerUnity2d.Trigger2DType.OnTriggerStay2D:
        this._proxy.AddOnTriggerStay2dDelegate(new PlayMakerUnity2DProxy.OnTriggerStay2dDelegate(this.DoTriggerStay2D));
        break;
      case PlayMakerUnity2d.Trigger2DType.OnTriggerExit2D:
        this._proxy.AddOnTriggerExit2dDelegate(new PlayMakerUnity2DProxy.OnTriggerExit2dDelegate(this.DoTriggerExit2D));
        break;
    }
  }

  public override void OnExit()
  {
    if ((Object) this._proxy == (Object) null)
      return;
    switch (this.trigger)
    {
      case PlayMakerUnity2d.Trigger2DType.OnTriggerEnter2D:
        this._proxy.RemoveOnTriggerEnter2dDelegate(new PlayMakerUnity2DProxy.OnTriggerEnter2dDelegate(this.DoTriggerEnter2D));
        break;
      case PlayMakerUnity2d.Trigger2DType.OnTriggerStay2D:
        this._proxy.RemoveOnTriggerStay2dDelegate(new PlayMakerUnity2DProxy.OnTriggerStay2dDelegate(this.DoTriggerStay2D));
        break;
      case PlayMakerUnity2d.Trigger2DType.OnTriggerExit2D:
        this._proxy.RemoveOnTriggerExit2dDelegate(new PlayMakerUnity2DProxy.OnTriggerExit2dDelegate(this.DoTriggerExit2D));
        break;
    }
  }

  private void StoreCollisionInfo(Collider2D collisionInfo)
  {
    this.storeCollider.Value = collisionInfo.gameObject;
  }

  public new void DoTriggerEnter2D(Collider2D collisionInfo)
  {
    if (this.trigger != PlayMakerUnity2d.Trigger2DType.OnTriggerEnter2D || !(collisionInfo.gameObject.tag == this.collideTag.Value) && !this.collideTag.IsNone && !string.IsNullOrEmpty(this.collideTag.Value) || collisionInfo.gameObject.layer != this.collideLayer.Value && !this.collideLayer.IsNone)
      return;
    this.StoreCollisionInfo(collisionInfo);
    this.Fsm.Event(this.eventTarget, FsmEvent.GetFsmEvent(this.sendEvent.Value));
  }

  public new void DoTriggerStay2D(Collider2D collisionInfo)
  {
    if (this.trigger != PlayMakerUnity2d.Trigger2DType.OnTriggerStay2D || !(collisionInfo.gameObject.tag == this.collideTag.Value) && !this.collideTag.IsNone && !string.IsNullOrEmpty(this.collideTag.Value) || collisionInfo.gameObject.layer != this.collideLayer.Value && !this.collideLayer.IsNone)
      return;
    this.StoreCollisionInfo(collisionInfo);
    this.Fsm.Event(this.eventTarget, FsmEvent.GetFsmEvent(this.sendEvent.Value));
  }

  public new void DoTriggerExit2D(Collider2D collisionInfo)
  {
    if (this.trigger != PlayMakerUnity2d.Trigger2DType.OnTriggerExit2D || !(collisionInfo.gameObject.tag == this.collideTag.Value) && !this.collideTag.IsNone && !string.IsNullOrEmpty(this.collideTag.Value) || collisionInfo.gameObject.layer != this.collideLayer.Value && !this.collideLayer.IsNone)
      return;
    this.StoreCollisionInfo(collisionInfo);
    this.Fsm.Event(this.eventTarget, FsmEvent.GetFsmEvent(this.sendEvent.Value));
  }

  public override string ErrorCheck()
  {
    string empty = string.Empty;
    if ((Object) this.Owner != (Object) null && (Object) this.Owner.GetComponent<Collider2D>() == (Object) null && (Object) this.Owner.GetComponent<Rigidbody2D>() == (Object) null)
      empty += "Owner requires a RigidBody2D or Collider2D!\n";
    return empty;
  }
}
