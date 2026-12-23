// Decompiled with JetBrains decompiler
// Type: CheckSendEventLimit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class CheckSendEventLimit : FsmStateAction
{
  public FsmGameObject gameObject;
  public FsmEventTarget target;
  public FsmEvent trueEvent;
  public FsmEvent falseEvent;

  public override void Reset()
  {
    this.gameObject = new FsmGameObject();
    this.target = new FsmEventTarget();
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if ((bool) (Object) this.gameObject.Value)
    {
      LimitSendEvents component = this.Owner.gameObject.GetComponent<LimitSendEvents>();
      if ((bool) (Object) component && !component.Add(this.gameObject.Value))
        this.Fsm.Event(this.target, this.falseEvent);
      else
        this.Fsm.Event(this.target, this.trueEvent);
    }
    this.Finish();
  }
}
