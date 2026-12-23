// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RunGarbageCollector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("System")]
[Tooltip("Tell the Garbage Collector to run.")]
public class RunGarbageCollector : FsmStateAction
{
  public FsmEvent finishEvent;

  public override void Reset() => this.finishEvent = (FsmEvent) null;

  public override void OnEnter()
  {
    GC.Collect();
    this.Finish();
    if (this.finishEvent == null)
      return;
    this.Fsm.Event(this.finishEvent);
  }
}
