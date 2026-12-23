// Decompiled with JetBrains decompiler
// Type: GGWaitForBossSceneTransitionIn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight/GG")]
public class GGWaitForBossSceneTransitionIn : FsmStateAction
{
  public FsmEvent finishEvent;

  public override void Reset() => this.finishEvent = (FsmEvent) null;

  public override void OnEnter() => this.DoCheck();

  public override void OnUpdate() => this.DoCheck();

  private void DoCheck()
  {
    if ((bool) (Object) BossSceneController.Instance)
    {
      if (!BossSceneController.Instance.HasTransitionedIn)
        return;
      this.Fsm.Event(this.finishEvent);
    }
    else
      this.Fsm.Event(this.finishEvent);
  }
}
