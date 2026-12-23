// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetMouseButtonDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Sends an Event when the specified Mouse Button is pressed. Optionally store the button state in a bool variable.")]
public class GetMouseButtonDown : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The mouse button to test.")]
  public MouseButton button;
  [HutongGames.PlayMaker.Tooltip("Event to send if the mouse button is down.")]
  public FsmEvent sendEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the button state in a Bool Variable.")]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Uncheck to run when entering the state.")]
  public bool inUpdateOnly;

  public override void Reset()
  {
    this.button = MouseButton.Left;
    this.sendEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
    this.inUpdateOnly = true;
  }

  public override void OnEnter()
  {
    if (this.inUpdateOnly)
      return;
    this.DoGetMouseButtonDown();
  }

  public override void OnUpdate() => this.DoGetMouseButtonDown();

  private void DoGetMouseButtonDown()
  {
    bool mouseButtonDown = Input.GetMouseButtonDown((int) this.button);
    if (mouseButtonDown)
      this.Fsm.Event(this.sendEvent);
    this.storeResult.Value = mouseButtonDown;
  }
}
