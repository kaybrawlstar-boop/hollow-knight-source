// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.KillDelayedEvents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Note("Kill all queued delayed events.")]
[Tooltip("Kill all queued delayed events. Normally delayed events are automatically killed when the active state is exited, but you can override this behaviour in FSM settings. If you choose to keep delayed events you can use this action to kill them when needed.")]
public class KillDelayedEvents : FsmStateAction
{
  public override void OnEnter()
  {
    this.Fsm.KillDelayedEvents();
    this.Finish();
  }
}
