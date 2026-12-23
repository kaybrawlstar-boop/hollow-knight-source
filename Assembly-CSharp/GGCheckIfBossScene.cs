// Decompiled with JetBrains decompiler
// Type: GGCheckIfBossScene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight/GG")]
public class GGCheckIfBossScene : FsmStateAction
{
  public FsmEvent bossSceneEvent;
  public FsmEvent regularSceneEvent;

  public override void Reset()
  {
    this.bossSceneEvent = (FsmEvent) null;
    this.regularSceneEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (BossSceneController.IsBossScene)
      this.Fsm.Event(this.bossSceneEvent);
    else
      this.Fsm.Event(this.regularSceneEvent);
    this.Finish();
  }
}
