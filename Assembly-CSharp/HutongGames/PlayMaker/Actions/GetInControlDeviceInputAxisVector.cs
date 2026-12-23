// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetInControlDeviceInputAxisVector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("InControl")]
[HutongGames.PlayMaker.Tooltip("Gets a world direction Vector from 2 Incontrol control Axis for a given device. Typically used for a third person controller with Relative To set to the camera.")]
public class GetInControlDeviceInputAxisVector : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("The index of the device. -1 to use the active device")]
  public FsmInt deviceIndex;
  public InputControlType horizontalAxis;
  public InputControlType verticalAxis;
  [HutongGames.PlayMaker.Tooltip("Input axis are reported in the range -1 to 1, this multiplier lets you set a new range.")]
  public FsmFloat multiplier;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The world plane to map the 2d input onto.")]
  public GetInControlDeviceInputAxisVector.AxisPlane mapToPlane;
  [HutongGames.PlayMaker.Tooltip("Make the result relative to a GameObject, typically the main camera.")]
  public FsmGameObject relativeTo;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the direction vector.")]
  public FsmVector3 storeVector;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the length of the direction vector.")]
  public FsmFloat storeMagnitude;
  private InputDevice _inputDevice;
  private InputControl _inputControl;

  public override void Reset()
  {
    this.deviceIndex = (FsmInt) 0;
    this.horizontalAxis = InputControlType.LeftStickRight;
    this.verticalAxis = InputControlType.LeftStickRight;
    this.multiplier = (FsmFloat) 1f;
    this.mapToPlane = GetInControlDeviceInputAxisVector.AxisPlane.XZ;
    this.storeVector = (FsmVector3) null;
    this.storeMagnitude = (FsmFloat) null;
  }

  public override void OnUpdate()
  {
    Vector3 vector3_1 = new Vector3();
    Vector3 vector3_2 = new Vector3();
    if ((Object) this.relativeTo.Value == (Object) null)
    {
      switch (this.mapToPlane)
      {
        case GetInControlDeviceInputAxisVector.AxisPlane.XZ:
          vector3_1 = Vector3.forward;
          vector3_2 = Vector3.right;
          break;
        case GetInControlDeviceInputAxisVector.AxisPlane.XY:
          vector3_1 = Vector3.up;
          vector3_2 = Vector3.right;
          break;
        case GetInControlDeviceInputAxisVector.AxisPlane.YZ:
          vector3_1 = Vector3.up;
          vector3_2 = Vector3.forward;
          break;
      }
    }
    else
    {
      Transform transform = this.relativeTo.Value.transform;
      switch (this.mapToPlane)
      {
        case GetInControlDeviceInputAxisVector.AxisPlane.XZ:
          vector3_1 = transform.TransformDirection(Vector3.forward) with
          {
            y = 0.0f
          };
          vector3_1 = vector3_1.normalized;
          vector3_2 = new Vector3(vector3_1.z, 0.0f, -vector3_1.x);
          break;
        case GetInControlDeviceInputAxisVector.AxisPlane.XY:
        case GetInControlDeviceInputAxisVector.AxisPlane.YZ:
          vector3_1 = Vector3.up with { z = 0.0f };
          vector3_1 = vector3_1.normalized;
          vector3_2 = transform.TransformDirection(Vector3.right);
          break;
      }
    }
    this._inputDevice = this.deviceIndex.Value != -1 ? InputManager.Devices[this.deviceIndex.Value] : InputManager.ActiveDevice;
    double num1 = (double) this._inputDevice.GetControl(this.horizontalAxis).Value;
    float num2 = this._inputDevice.GetControl(this.verticalAxis).Value;
    Vector3 vector3_3 = vector3_2;
    Vector3 vector3_4 = ((float) num1 * vector3_3 + num2 * vector3_1) * this.multiplier.Value;
    this.storeVector.Value = vector3_4;
    if (this.storeMagnitude.IsNone)
      return;
    this.storeMagnitude.Value = vector3_4.magnitude;
  }

  public enum AxisPlane
  {
    XZ,
    XY,
    YZ,
  }
}
