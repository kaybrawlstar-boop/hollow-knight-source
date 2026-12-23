// Decompiled with JetBrains decompiler
// Type: CheckCurrentMapZone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class CheckCurrentMapZone : FsmStateAction
{
  [RequiredField]
  public FsmString mapZone;
  public FsmEvent equalEvent;
  public FsmEvent notEqualEvent;

  public override void Reset()
  {
    this.mapZone = (FsmString) null;
    this.equalEvent = (FsmEvent) null;
    this.notEqualEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if ((bool) (Object) GameManager.instance)
    {
      if (this.mapZone.Value == GameManager.instance.GetCurrentMapZone())
        this.Fsm.Event(this.equalEvent);
      else
        this.Fsm.Event(this.notEqualEvent);
    }
    this.Finish();
  }
}
