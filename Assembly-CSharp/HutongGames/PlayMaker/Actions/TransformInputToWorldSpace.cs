// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.TransformInputToWorldSpace
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[NoActionTargets]
[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Transforms 2d input into a 3d world space vector. E.g., can be used to transform input from a touch joystick to a movement vector.")]
public class TransformInputToWorldSpace : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The horizontal input.")]
  public FsmFloat horizontalInput;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The vertical input.")]
  public FsmFloat verticalInput;
  [HutongGames.PlayMaker.Tooltip("Input axis are reported in the range -1 to 1, this multiplier lets you set a new range.")]
  public FsmFloat multiplier;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The world plane to map the 2d input onto.")]
  public TransformInputToWorldSpace.AxisPlane mapToPlane;
  [HutongGames.PlayMaker.Tooltip("Make the result relative to a GameObject, typically the main camera.")]
  public FsmGameObject relativeTo;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the direction vector.")]
  public FsmVector3 storeVector;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the length of the direction vector.")]
  public FsmFloat storeMagnitude;

  public override void Reset()
  {
    this.horizontalInput = (FsmFloat) null;
    this.verticalInput = (FsmFloat) null;
    this.multiplier = (FsmFloat) 1f;
    this.mapToPlane = TransformInputToWorldSpace.AxisPlane.XZ;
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
        case TransformInputToWorldSpace.AxisPlane.XZ:
          vector3_1 = Vector3.forward;
          vector3_2 = Vector3.right;
          break;
        case TransformInputToWorldSpace.AxisPlane.XY:
          vector3_1 = Vector3.up;
          vector3_2 = Vector3.right;
          break;
        case TransformInputToWorldSpace.AxisPlane.YZ:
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
        case TransformInputToWorldSpace.AxisPlane.XZ:
          vector3_1 = transform.TransformDirection(Vector3.forward) with
          {
            y = 0.0f
          };
          vector3_1 = vector3_1.normalized;
          vector3_2 = new Vector3(vector3_1.z, 0.0f, -vector3_1.x);
          break;
        case TransformInputToWorldSpace.AxisPlane.XY:
        case TransformInputToWorldSpace.AxisPlane.YZ:
          vector3_1 = Vector3.up with { z = 0.0f };
          vector3_1 = vector3_1.normalized;
          vector3_2 = transform.TransformDirection(Vector3.right);
          break;
      }
    }
    double num1 = this.horizontalInput.IsNone ? 0.0 : (double) this.horizontalInput.Value;
    float num2 = this.verticalInput.IsNone ? 0.0f : this.verticalInput.Value;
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
