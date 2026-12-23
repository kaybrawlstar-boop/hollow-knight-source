// Decompiled with JetBrains decompiler
// Type: TimeLimitCheck
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class TimeLimitCheck : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmFloat storedValue;
  public FsmEvent aboveEvent;
  public FsmEvent belowEvent;

  public override void Reset()
  {
    this.storedValue = (FsmFloat) null;
    this.aboveEvent = (FsmEvent) null;
    this.belowEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this.Fsm.Event((double) Time.time >= (double) this.storedValue.Value ? this.aboveEvent : this.belowEvent);
    this.Finish();
  }
}
