// Decompiled with JetBrains decompiler
// Type: GGCheckIfBossSequenceCompleted
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight/GG")]
public class GGCheckIfBossSequenceCompleted : FsmStateAction
{
  public FsmEvent completedEvent;
  public FsmEvent notCompletedEvent;

  public override void Reset()
  {
    this.completedEvent = (FsmEvent) null;
    this.notCompletedEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (BossSequenceController.WasCompleted)
      this.Fsm.Event(this.completedEvent);
    else
      this.Fsm.Event(this.notCompletedEvent);
    this.Finish();
  }
}
