// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetEventTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Sets the target FSM for all subsequent events sent by this state. The default 'Self' sends events to this FSM.")]
public class SetEventTarget : FsmStateAction
{
  public FsmEventTarget eventTarget;

  public override void Reset()
  {
  }

  public override void OnEnter()
  {
    this.Fsm.EventTarget = this.eventTarget;
    this.Finish();
  }
}
