// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ForwardEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Forward an event received by this FSM to another target.")]
public class ForwardEvent : FsmStateAction
{
  [Tooltip("Forward to this target.")]
  public FsmEventTarget forwardTo;
  [Tooltip("The events to forward.")]
  public FsmEvent[] eventsToForward;
  [Tooltip("Should this action eat the events or pass them on.")]
  public bool eatEvents;

  public override void Reset()
  {
    this.forwardTo = new FsmEventTarget()
    {
      target = FsmEventTarget.EventTarget.FSMComponent
    };
    this.eventsToForward = (FsmEvent[]) null;
    this.eatEvents = true;
  }

  public override bool Event(FsmEvent fsmEvent)
  {
    if (this.eventsToForward != null)
    {
      foreach (FsmEvent fsmEvent1 in this.eventsToForward)
      {
        if (fsmEvent1 == fsmEvent)
        {
          this.Fsm.Event(this.forwardTo, fsmEvent);
          return this.eatEvents;
        }
      }
    }
    return false;
  }
}
