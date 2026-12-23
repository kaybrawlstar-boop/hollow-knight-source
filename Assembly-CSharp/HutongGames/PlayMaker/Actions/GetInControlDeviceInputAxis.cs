// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetInControlDeviceInputAxis
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("InControl")]
[Tooltip("Gets the value of the specified Incontrol control Axis for a given device and stores it in a Float Variable.")]
public class GetInControlDeviceInputAxis : FsmStateAction
{
  [Tooltip("The index of the device. -1 to use the active device")]
  public FsmInt deviceIndex;
  public InputControlType axis;
  [Tooltip("Axis values are in the range -1 to 1. Use the multiplier to set a larger range.")]
  public FsmFloat multiplier;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the result in a float variable.")]
  public FsmFloat store;
  [Tooltip("Repeat every frame. Typically this would be set to True.")]
  public bool everyFrame;
  private InputDevice _inputDevice;

  public override void Reset()
  {
    this.deviceIndex = (FsmInt) 0;
    this.axis = InputControlType.LeftStickRight;
    this.multiplier = (FsmFloat) 1f;
    this.store = (FsmFloat) null;
    this.everyFrame = true;
  }

  public override void OnEnter()
  {
    this.DoGetAxis();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetAxis();

  private void DoGetAxis()
  {
    this._inputDevice = this.deviceIndex.Value != -1 ? InputManager.Devices[this.deviceIndex.Value] : InputManager.ActiveDevice;
    float num = this._inputDevice.GetControl(this.axis).Value;
    if (!this.multiplier.IsNone)
      num *= this.multiplier.Value;
    this.store.Value = num;
  }
}
