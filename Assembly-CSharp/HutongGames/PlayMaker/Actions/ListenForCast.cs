// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ListenForCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Controls")]
[Tooltip("Listens for an action button press (using HeroActions InControl mappings).")]
public class ListenForCast : FsmStateAction
{
  [Tooltip("Where to send the event.")]
  public FsmEventTarget eventTarget;
  public FsmEvent wasPressed;
  public FsmEvent wasReleased;
  public FsmEvent isPressed;
  public FsmEvent isNotPressed;
  public FsmBool activeBool;
  public bool stateEntryOnly;
  private GameManager gm;
  private InputHandler inputHandler;

  public override void Reset()
  {
    this.eventTarget = (FsmEventTarget) null;
    FsmBool fsmBool = new FsmBool();
    fsmBool.UseVariable = true;
    this.activeBool = fsmBool;
  }

  public override void OnEnter()
  {
    this.gm = GameManager.instance;
    this.inputHandler = this.gm.GetComponent<InputHandler>();
    this.CheckForInput();
    if (!this.stateEntryOnly)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.CheckForInput();

  public void CheckForInput()
  {
    if (this.gm.isPaused || !this.activeBool.IsNone && !this.activeBool.Value)
      return;
    if (this.inputHandler.inputActions.cast.WasPressed)
      this.Fsm.Event(this.wasPressed);
    if (this.inputHandler.inputActions.cast.WasReleased)
      this.Fsm.Event(this.wasReleased);
    if (this.inputHandler.inputActions.cast.IsPressed)
      this.Fsm.Event(this.isPressed);
    if (this.inputHandler.inputActions.cast.IsPressed)
      return;
    this.Fsm.Event(this.isNotPressed);
  }
}
