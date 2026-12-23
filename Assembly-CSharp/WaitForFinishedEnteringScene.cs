// Decompiled with JetBrains decompiler
// Type: WaitForFinishedEnteringScene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class WaitForFinishedEnteringScene : FsmStateAction
{
  [RequiredField]
  public FsmEvent sendEvent;

  public override void Reset() => this.sendEvent = (FsmEvent) null;

  public override void OnEnter()
  {
    if ((bool) (Object) GameManager.instance)
    {
      if (!GameManager.instance.HasFinishedEnteringScene)
      {
        GameManager.EnterSceneEvent temp = (GameManager.EnterSceneEvent) null;
        temp = (GameManager.EnterSceneEvent) (() =>
        {
          this.Fsm.Event(this.sendEvent);
          GameManager.instance.OnFinishedEnteringScene -= temp;
          this.Finish();
        });
        GameManager.instance.OnFinishedEnteringScene += temp;
      }
      else
        this.Fsm.Event(this.sendEvent);
    }
    else
      this.Finish();
  }
}
