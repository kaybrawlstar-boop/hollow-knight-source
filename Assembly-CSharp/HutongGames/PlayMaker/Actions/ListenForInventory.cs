// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ListenForInventory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Controls")]
[Tooltip("Listens for an action button press (using HeroActions InControl mappings).")]
public class ListenForInventory : FsmStateAction
{
  [Tooltip("Where to send the event.")]
  public FsmEventTarget eventTarget;
  public FsmEvent wasPressed;
  public FsmEvent wasReleased;
  public FsmEvent isPressed;
  public FsmEvent isNotPressed;
  private GameManager gm;
  private InputHandler inputHandler;

  public override void Reset() => this.eventTarget = (FsmEventTarget) null;

  public override void OnEnter()
  {
    this.gm = GameManager.instance;
    this.inputHandler = this.gm.GetComponent<InputHandler>();
  }

  public override void OnUpdate()
  {
    if (this.gm.isPaused)
      return;
    if (this.inputHandler.inputActions.openInventory.WasPressed)
      this.Fsm.Event(this.wasPressed);
    if (this.inputHandler.inputActions.openInventory.WasReleased)
      this.Fsm.Event(this.wasReleased);
    if (this.inputHandler.inputActions.openInventory.IsPressed)
      this.Fsm.Event(this.isPressed);
    if (this.inputHandler.inputActions.openInventory.IsPressed)
      return;
    this.Fsm.Event(this.isNotPressed);
  }
}
