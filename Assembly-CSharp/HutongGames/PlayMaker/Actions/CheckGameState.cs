// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CheckGameState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Game Manager")]
[HutongGames.PlayMaker.Tooltip("Perform a generic scene transition.")]
public class CheckGameState : FsmStateAction
{
  public FsmEvent playing;
  public FsmEvent otherwise;
  public bool everyFrame;

  public override void Reset()
  {
    this.playing = (FsmEvent) null;
    this.otherwise = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this.Check();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void Check()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if ((Object) unsafeInstance == (Object) null)
    {
      this.Fsm.Event(this.otherwise);
      this.LogError("Cannot CheckGameState() before the game manager is loaded.");
    }
    else if (unsafeInstance.gameState == GameState.PLAYING)
      this.Fsm.Event(this.playing);
    else
      this.Fsm.Event(this.otherwise);
  }

  public override void OnUpdate()
  {
    base.OnUpdate();
    this.Check();
  }
}
