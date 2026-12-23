// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ReceivedDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Combat")]
[HutongGames.PlayMaker.Tooltip("Detect 2D entry collisions or triggers between the Owner of this FSM and other Game Objects that have a Damager FSM.")]
public class ReceivedDamage : FsmStateAction
{
  [UIHint(UIHint.Tag)]
  [HutongGames.PlayMaker.Tooltip("Filter by Tag.")]
  public FsmString collideTag;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Event to send if a collision is detected.")]
  public FsmEvent sendEvent;
  [HutongGames.PlayMaker.Tooltip("Name of FSM to look for on colliding object.")]
  public FsmString fsmName;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the GameObject that collided with the Owner of this FSM.")]
  public FsmGameObject storeGameObject;
  [HutongGames.PlayMaker.Tooltip("Ignore damage from Acid")]
  public FsmBool ignoreAcid;
  [HutongGames.PlayMaker.Tooltip("Ignore damage from Water")]
  public FsmBool ignoreWater;
  private PlayMakerUnity2DProxy _proxy;

  public override void Reset()
  {
    FsmString fsmString = new FsmString();
    fsmString.UseVariable = true;
    this.collideTag = fsmString;
    this.sendEvent = (FsmEvent) null;
    this.storeGameObject = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    this._proxy = this.Owner.GetComponent<PlayMakerUnity2DProxy>();
    if ((Object) this._proxy == (Object) null)
      this._proxy = this.Owner.AddComponent<PlayMakerUnity2DProxy>();
    this._proxy.AddOnCollisionEnter2dDelegate(new PlayMakerUnity2DProxy.OnCollisionEnter2dDelegate(this.DoCollisionEnter2D));
    this._proxy.AddOnTriggerEnter2dDelegate(new PlayMakerUnity2DProxy.OnTriggerEnter2dDelegate(this.DoTriggerEnter2D));
    this._proxy.AddOnTriggerStay2dDelegate(new PlayMakerUnity2DProxy.OnTriggerStay2dDelegate(this.DoTriggerStay2D));
  }

  public override void OnExit()
  {
    if ((Object) this._proxy == (Object) null)
      return;
    this._proxy.RemoveOnCollisionEnter2dDelegate(new PlayMakerUnity2DProxy.OnCollisionEnter2dDelegate(this.DoCollisionEnter2D));
    this._proxy.RemoveOnTriggerEnter2dDelegate(new PlayMakerUnity2DProxy.OnTriggerEnter2dDelegate(this.DoTriggerEnter2D));
    this._proxy.RemoveOnTriggerStay2dDelegate(new PlayMakerUnity2DProxy.OnTriggerStay2dDelegate(this.DoTriggerStay2D));
  }

  public new void DoCollisionEnter2D(Collision2D collisionInfo)
  {
    if (!(collisionInfo.collider.gameObject.tag == this.collideTag.Value) && !this.collideTag.IsNone && !string.IsNullOrEmpty(this.collideTag.Value) || this.ignoreAcid.Value && !(collisionInfo.gameObject.tag != "Acid") || this.ignoreWater.Value && !(collisionInfo.gameObject.tag != "Water Surface"))
      return;
    this.StoreCollisionInfo(collisionInfo);
  }

  public new void DoTriggerEnter2D(Collider2D collisionInfo)
  {
    if (!(collisionInfo.gameObject.tag == this.collideTag.Value) && !this.collideTag.IsNone && !string.IsNullOrEmpty(this.collideTag.Value) || this.ignoreAcid.Value && !(collisionInfo.gameObject.tag != "Acid") || this.ignoreWater.Value && !(collisionInfo.gameObject.tag != "Water Surface"))
      return;
    this.StoreTriggerInfo(collisionInfo);
  }

  public new void DoTriggerStay2D(Collider2D collisionInfo)
  {
    if (!(collisionInfo.gameObject.tag == this.collideTag.Value) && !this.collideTag.IsNone && !string.IsNullOrEmpty(this.collideTag.Value) || this.ignoreAcid.Value && !(collisionInfo.gameObject.tag != "Acid") || this.ignoreWater.Value && !(collisionInfo.gameObject.tag != "Water Surface"))
      return;
    this.StoreTriggerInfo(collisionInfo);
  }

  private void StoreCollisionInfo(Collision2D collisionInfo)
  {
    this.storeGameObject.Value = collisionInfo.gameObject;
    this.StoreIfDamagingObject(collisionInfo.gameObject);
  }

  private void StoreTriggerInfo(Collider2D collisionInfo)
  {
    this.storeGameObject.Value = collisionInfo.gameObject;
    this.StoreIfDamagingObject(collisionInfo.gameObject);
  }

  private void StoreIfDamagingObject(GameObject go)
  {
    PlayMakerFSM playMakerFsm = FSMUtility.LocateFSM(go, this.fsmName.Value);
    if (!((Object) playMakerFsm != (Object) null) || playMakerFsm.FsmVariables.GetFsmInt("damageDealt").Value <= 0)
      return;
    this.storeGameObject.Value = go;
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
