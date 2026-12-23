// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SequenceEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Sends the next event on the state each time the state is entered.")]
public class SequenceEvent : FsmStateAction
{
  [HasFloatSlider(0.0f, 10f)]
  public FsmFloat delay;
  private DelayedEvent delayedEvent;
  private int eventIndex;

  public override void Reset() => this.delay = (FsmFloat) null;

  public override void OnEnter()
  {
    int length = this.State.Transitions.Length;
    if (length <= 0)
      return;
    FsmEvent fsmEvent = this.State.Transitions[this.eventIndex].FsmEvent;
    if ((double) this.delay.Value < 1.0 / 1000.0)
    {
      this.Fsm.Event(fsmEvent);
      this.Finish();
    }
    else
      this.delayedEvent = this.Fsm.DelayedEvent(fsmEvent, this.delay.Value);
    ++this.eventIndex;
    if (this.eventIndex != length)
      return;
    this.eventIndex = 0;
  }

  public override void OnUpdate()
  {
    if (!DelayedEvent.WasSent(this.delayedEvent))
      return;
    this.Finish();
  }
}
