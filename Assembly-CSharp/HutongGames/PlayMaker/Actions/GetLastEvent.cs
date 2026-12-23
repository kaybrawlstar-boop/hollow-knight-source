// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetLastEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Gets the event that caused the transition to the current state, and stores it in a String Variable.")]
public class GetLastEvent : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmString storeEvent;

  public override void Reset() => this.storeEvent = (FsmString) null;

  public override void OnEnter()
  {
    this.storeEvent.Value = this.Fsm.LastTransition == null ? "START" : this.Fsm.LastTransition.EventName;
    this.Finish();
  }
}
