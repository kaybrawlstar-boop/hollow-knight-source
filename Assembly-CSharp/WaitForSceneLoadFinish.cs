// Decompiled with JetBrains decompiler
// Type: WaitForSceneLoadFinish
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class WaitForSceneLoadFinish : FsmStateAction
{
  [RequiredField]
  public FsmEvent sendEvent;

  public override void Reset() => this.sendEvent = (FsmEvent) null;

  public override void OnEnter()
  {
    if ((bool) (Object) GameManager.instance && GameManager.instance.IsInSceneTransition)
    {
      GameManager.SceneTransitionFinishEvent temp = (GameManager.SceneTransitionFinishEvent) null;
      temp = (GameManager.SceneTransitionFinishEvent) (() =>
      {
        this.Fsm.Event(this.sendEvent);
        GameManager.instance.OnFinishedSceneTransition -= temp;
        this.Finish();
      });
      GameManager.instance.OnFinishedSceneTransition += temp;
    }
    else
      this.Finish();
  }
}
