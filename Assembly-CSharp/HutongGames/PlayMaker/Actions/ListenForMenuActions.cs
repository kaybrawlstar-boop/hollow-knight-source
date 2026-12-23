// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ListenForMenuActions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Controls")]
[HutongGames.PlayMaker.Tooltip("Listens for menu actions, and safely disambiguates jump/submit/attack/cancel/cast.")]
public class ListenForMenuActions : FsmStateAction
{
  public FsmEventTarget eventTarget;
  public FsmEvent submitPressed;
  public FsmEvent cancelPressed;
  public FsmBool ignoreAttack;
  private GameManager gm;
  private InputHandler inputHandler;

  public override void Reset() => this.eventTarget = (FsmEventTarget) null;

  public override void OnEnter()
  {
    this.gm = GameManager.instance;
    if ((Object) this.gm == (Object) null)
    {
      this.LogError("Cannot listen for buttons without game manager.");
    }
    else
    {
      this.inputHandler = this.gm.inputHandler;
      if (!((Object) this.inputHandler == (Object) null))
        return;
      this.LogError("Cannot listen for buttons without input handler.");
    }
  }

  public override void OnUpdate()
  {
    if (!((Object) this.gm != (Object) null) || this.gm.isPaused || !((Object) this.inputHandler != (Object) null))
      return;
    HeroActions inputActions = this.inputHandler.inputActions;
    bool attackInput = !this.ignoreAttack.Value && inputActions.attack.WasPressed;
    switch (Platform.Current.GetMenuAction(inputActions.menuSubmit.WasPressed, inputActions.menuCancel.WasPressed, inputActions.jump.WasPressed, attackInput, inputActions.cast.WasPressed))
    {
      case Platform.MenuActions.Submit:
        this.Fsm.Event(this.eventTarget, this.submitPressed);
        break;
      case Platform.MenuActions.Cancel:
        this.Fsm.Event(this.eventTarget, this.cancelPressed);
        break;
    }
  }
}
