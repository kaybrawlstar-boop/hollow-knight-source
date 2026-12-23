// Decompiled with JetBrains decompiler
// Type: GGCheckBoundSoul
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight/GG")]
public class GGCheckBoundSoul : FsmStateAction
{
  public FsmEvent boundEvent;
  public FsmEvent unboundEvent;

  public override void Reset()
  {
    this.boundEvent = (FsmEvent) null;
    this.unboundEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (BossSequenceController.IsInSequence)
    {
      if (BossSequenceController.BoundSoul)
        this.Fsm.Event(this.boundEvent);
      else
        this.Fsm.Event(this.unboundEvent);
    }
    else
      this.Fsm.Event(this.unboundEvent);
    this.Finish();
  }
}
