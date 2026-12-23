// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Collision2dEventLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Detect 2D collisions between the Owner of this FSM and other Game Objects that have RigidBody2D components.\nNOTE: The system events, COLLISION ENTER 2D, COLLISION STAY 2D, and COLLISION EXIT 2D are sent automatically on collisions with any object. Use this action to filter collisions by Tag.")]
public class Collision2dEventLayer : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("The type of collision to detect.")]
  public PlayMakerUnity2d.Collision2DType collision;
  [UIHint(UIHint.Tag)]
  [HutongGames.PlayMaker.Tooltip("Filter by Tag.")]
  public FsmString collideTag;
  [UIHint(UIHint.Layer)]
  [HutongGames.PlayMaker.Tooltip("Filter by Layer.")]
  public FsmInt collideLayer;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Event to send if a collision is detected.")]
  public FsmEvent sendEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the GameObject that collided with the Owner of this FSM.")]
  public FsmGameObject storeCollider;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the force of the collision. NOTE: Use Get Collision Info to get more info about the collision.")]
  public FsmFloat storeForce;
  private PlayMakerUnity2DProxy _proxy;

  public override void Reset()
  {
    this.collision = PlayMakerUnity2d.Collision2DType.OnCollisionEnter2D;
    FsmString fsmString = new FsmString();
    fsmString.UseVariable = true;
    this.collideTag = fsmString;
    this.sendEvent = (FsmEvent) null;
    this.storeCollider = (FsmGameObject) null;
    this.storeForce = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this._proxy = this.Owner.GetComponent<PlayMakerUnity2DProxy>();
    if ((Object) this._proxy == (Object) null)
      this._proxy = this.Owner.AddComponent<PlayMakerUnity2DProxy>();
    switch (this.collision)
    {
      case PlayMakerUnity2d.Collision2DType.OnCollisionEnter2D:
        this._proxy.AddOnCollisionEnter2dDelegate(new PlayMakerUnity2DProxy.OnCollisionEnter2dDelegate(this.DoCollisionEnter2D));
        break;
      case PlayMakerUnity2d.Collision2DType.OnCollisionStay2D:
        this._proxy.AddOnCollisionStay2dDelegate(new PlayMakerUnity2DProxy.OnCollisionStay2dDelegate(this.DoCollisionStay2D));
        break;
      case PlayMakerUnity2d.Collision2DType.OnCollisionExit2D:
        this._proxy.AddOnCollisionExit2dDelegate(new PlayMakerUnity2DProxy.OnCollisionExit2dDelegate(this.DoCollisionExit2D));
        break;
    }
  }

  public override void OnExit()
  {
    if ((Object) this._proxy == (Object) null)
      return;
    switch (this.collision)
    {
      case PlayMakerUnity2d.Collision2DType.OnCollisionEnter2D:
        this._proxy.RemoveOnCollisionEnter2dDelegate(new PlayMakerUnity2DProxy.OnCollisionEnter2dDelegate(this.DoCollisionEnter2D));
        break;
      case PlayMakerUnity2d.Collision2DType.OnCollisionStay2D:
        this._proxy.RemoveOnCollisionStay2dDelegate(new PlayMakerUnity2DProxy.OnCollisionStay2dDelegate(this.DoCollisionStay2D));
        break;
      case PlayMakerUnity2d.Collision2DType.OnCollisionExit2D:
        this._proxy.RemoveOnCollisionExit2dDelegate(new PlayMakerUnity2DProxy.OnCollisionExit2dDelegate(this.DoCollisionExit2D));
        break;
    }
  }

  private void StoreCollisionInfo(Collision2D collisionInfo)
  {
    this.storeCollider.Value = collisionInfo.gameObject;
    this.storeForce.Value = collisionInfo.relativeVelocity.magnitude;
  }

  public new void DoCollisionEnter2D(Collision2D collisionInfo)
  {
    if (this.collision != PlayMakerUnity2d.Collision2DType.OnCollisionEnter2D || !(collisionInfo.collider.gameObject.tag == this.collideTag.Value) && !this.collideTag.IsNone && !string.IsNullOrEmpty(this.collideTag.Value) || collisionInfo.gameObject.layer != this.collideLayer.Value && !this.collideLayer.IsNone)
      return;
    this.StoreCollisionInfo(collisionInfo);
    this.Fsm.Event(this.sendEvent);
  }

  public new void DoCollisionStay2D(Collision2D collisionInfo)
  {
    if (this.collision != PlayMakerUnity2d.Collision2DType.OnCollisionStay2D || !(collisionInfo.collider.gameObject.tag == this.collideTag.Value) && !this.collideTag.IsNone && !string.IsNullOrEmpty(this.collideTag.Value) || collisionInfo.gameObject.layer != this.collideLayer.Value && !this.collideLayer.IsNone)
      return;
    this.StoreCollisionInfo(collisionInfo);
    this.Fsm.Event(this.sendEvent);
  }

  public new void DoCollisionExit2D(Collision2D collisionInfo)
  {
    if (this.collision != PlayMakerUnity2d.Collision2DType.OnCollisionExit2D || !(collisionInfo.collider.gameObject.tag == this.collideTag.Value) && !this.collideTag.IsNone && !string.IsNullOrEmpty(this.collideTag.Value) || collisionInfo.gameObject.layer != this.collideLayer.Value && !this.collideLayer.IsNone)
      return;
    this.StoreCollisionInfo(collisionInfo);
    this.Fsm.Event(this.sendEvent);
  }

  public override string ErrorCheck()
  {
    string empty = string.Empty;
    if ((Object) this.Owner != (Object) null && (Object) this.Owner.GetComponent<Collider2D>() == (Object) null && (Object) this.Owner.GetComponent<Rigidbody2D>() == (Object) null)
      empty += "Owner requires a RigidBody2D or Collider2D!\n";
    return empty;
  }
}
