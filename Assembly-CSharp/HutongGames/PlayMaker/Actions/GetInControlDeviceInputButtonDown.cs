// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetInControlDeviceInputButtonDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("InControl")]
[Tooltip("Sends an Event when the specified Incontrol control Axis for a given Device is pressed. Optionally store the control state in a bool variable.")]
public class GetInControlDeviceInputButtonDown : FsmStateAction
{
  [Tooltip("The index of the Device.")]
  public FsmInt deviceIndex;
  public InputControlType axis;
  public FsmEvent sendEvent;
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;
  private bool wasPressed;
  private InputDevice _inputDevice;

  public override void Reset()
  {
    this.deviceIndex = (FsmInt) null;
    this.axis = InputControlType.Action1;
    this.sendEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (this.deviceIndex.Value == -1)
      this._inputDevice = InputManager.ActiveDevice;
    else
      this._inputDevice = InputManager.Devices[this.deviceIndex.Value];
  }

  public override void OnUpdate()
  {
    this.wasPressed = this._inputDevice.GetControl(this.axis).WasPressed;
    if (this.wasPressed)
      this.Fsm.Event(this.sendEvent);
    this.storeResult.Value = this.wasPressed;
  }
}
