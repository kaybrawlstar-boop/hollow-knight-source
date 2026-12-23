// Decompiled with JetBrains decompiler
// Type: TriggerEnterEventSubscribe
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class TriggerEnterEventSubscribe : FsmStateAction
{
  [ObjectType(typeof (TriggerEnterEvent))]
  public FsmObject trigger;
  public FsmEvent triggerEnteredEvent;
  public FsmEvent triggerExitedEvent;
  public FsmEvent triggerStayedEvent;

  public override void Reset()
  {
    this.triggerEnteredEvent = (FsmEvent) null;
    this.triggerExitedEvent = (FsmEvent) null;
    this.triggerStayedEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (!this.trigger.IsNone)
    {
      TriggerEnterEvent triggerEnterEvent = (TriggerEnterEvent) this.trigger.Value;
      triggerEnterEvent.OnTriggerEntered += new TriggerEnterEvent.CollisionEvent(this.SendEnteredEvent);
      triggerEnterEvent.OnTriggerExited += new TriggerEnterEvent.CollisionEvent(this.SendExitedEvent);
      triggerEnterEvent.OnTriggerStayed += new TriggerEnterEvent.CollisionEvent(this.SendStayedEvent);
    }
    this.Finish();
  }

  public override void OnExit()
  {
    if (this.trigger.IsNone)
      return;
    TriggerEnterEvent triggerEnterEvent = (TriggerEnterEvent) this.trigger.Value;
    triggerEnterEvent.OnTriggerEntered -= new TriggerEnterEvent.CollisionEvent(this.SendEnteredEvent);
    triggerEnterEvent.OnTriggerExited -= new TriggerEnterEvent.CollisionEvent(this.SendExitedEvent);
    triggerEnterEvent.OnTriggerStayed -= new TriggerEnterEvent.CollisionEvent(this.SendStayedEvent);
  }

  private void SendEnteredEvent(Collider2D collider, GameObject sender)
  {
    this.Fsm.Event(this.triggerEnteredEvent);
  }

  private void SendExitedEvent(Collider2D collider, GameObject sender)
  {
    this.Fsm.Event(this.triggerExitedEvent);
  }

  private void SendStayedEvent(Collider2D collider, GameObject sender)
  {
    this.Fsm.Event(this.triggerStayedEvent);
  }
}
