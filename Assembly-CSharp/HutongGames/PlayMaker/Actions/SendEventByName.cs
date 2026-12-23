// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SendEventByName
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Sends an Event by name after an optional delay. NOTE: Use this over Send Event if you store events as string variables.")]
public class SendEventByName : FsmStateAction
{
  [Tooltip("Where to send the event.")]
  public FsmEventTarget eventTarget;
  [RequiredField]
  [Tooltip("The event to send. NOTE: Events must be marked Global to send between FSMs.")]
  public FsmString sendEvent;
  [HasFloatSlider(0.0f, 10f)]
  [Tooltip("Optional delay in seconds.")]
  public FsmFloat delay;
  [Tooltip("Repeat every frame. Rarely needed, but can be useful when sending events to other FSMs.")]
  public bool everyFrame;
  private DelayedEvent delayedEvent;

  public override void Reset()
  {
    this.eventTarget = (FsmEventTarget) null;
    this.sendEvent = (FsmString) null;
    this.delay = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    if ((double) this.delay.Value < 1.0 / 1000.0)
    {
      this.Fsm.Event(this.eventTarget, this.sendEvent.Value);
      if (this.everyFrame)
        return;
      this.Finish();
    }
    else
      this.delayedEvent = this.Fsm.DelayedEvent(this.eventTarget, FsmEvent.GetFsmEvent(this.sendEvent.Value), this.delay.Value);
  }

  public override void OnUpdate()
  {
    if (!this.everyFrame)
    {
      if (!DelayedEvent.WasSent(this.delayedEvent))
        return;
      this.Finish();
    }
    else
      this.Fsm.Event(this.eventTarget, this.sendEvent.Value);
  }
}
