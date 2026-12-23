// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetInControlDeviceInputButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("InControl")]
[Tooltip("Gets the pressed state of the specified InControl Button for a given Device and stores it in a Bool Variable.")]
public class GetInControlDeviceInputButton : FsmStateAction
{
  [Tooltip("The index of the device.")]
  public FsmInt deviceIndex;
  public InputControlType axis;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the result in a bool variable.")]
  public FsmBool storeResult;
  [Tooltip("Repeat every frame.")]
  public bool everyFrame;
  private InputDevice _inputDevice;

  public override void Reset()
  {
    this.deviceIndex = (FsmInt) null;
    this.axis = InputControlType.Action1;
    this.storeResult = (FsmBool) null;
    this.everyFrame = true;
  }

  public override void OnEnter()
  {
    this._inputDevice = this.deviceIndex.Value != -1 ? InputManager.Devices[this.deviceIndex.Value] : InputManager.ActiveDevice;
    this.DoGetButton();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetButton();

  private void DoGetButton()
  {
    this.storeResult.Value = this._inputDevice.GetControl(this.axis).IsPressed;
  }
}
