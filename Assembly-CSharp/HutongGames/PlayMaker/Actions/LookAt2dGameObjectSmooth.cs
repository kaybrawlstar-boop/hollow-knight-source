// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.LookAt2dGameObjectSmooth
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Rotates a 2d Game Object on it's z axis so its forward vector points at a Target. Rotates th eobject per frame via speed.")]
public class LookAt2dGameObjectSmooth : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to rotate.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The GameObject to Look At.")]
  public FsmGameObject targetObject;
  [HutongGames.PlayMaker.Tooltip("Set the GameObject starting offset. In degrees. 0 if your object is facing right, 180 if facing left etc...")]
  public FsmFloat rotationOffset;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Speed the object rotates at to meet its target angle (in degrees per frame).")]
  public FsmFloat speed;
  [Title("Draw Debug Line")]
  [HutongGames.PlayMaker.Tooltip("Draw a debug line from the GameObject to the Target.")]
  public FsmBool debug;
  [HutongGames.PlayMaker.Tooltip("Color to use for the debug line.")]
  public FsmColor debugLineColor;
  private GameObject go;
  private GameObject goTarget;
  private Vector3 lookAtPos;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.targetObject = (FsmGameObject) null;
    this.debug = (FsmBool) false;
    this.debugLineColor = (FsmColor) Color.green;
  }

  public override void OnEnter() => this.DoLookAt();

  public override void OnUpdate() => this.DoLookAt();

  private void DoLookAt()
  {
    this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.goTarget = this.targetObject.Value;
    if ((Object) this.go == (Object) null || this.targetObject == null)
      return;
    float num = Mathf.Atan2(this.goTarget.transform.position.y - this.go.transform.position.y, this.goTarget.transform.position.x - this.go.transform.position.x) * 57.2957764f;
    while ((double) num < 0.0)
      num += 360f;
    if ((double) this.go.transform.eulerAngles.z < (double) num - (double) this.rotationOffset.Value)
    {
      this.go.transform.Rotate(0.0f, 0.0f, this.speed.Value);
      if ((double) this.go.transform.eulerAngles.z > (double) num - (double) this.rotationOffset.Value)
        this.go.transform.rotation = Quaternion.Euler(0.0f, 0.0f, num - this.rotationOffset.Value);
    }
    if ((double) this.go.transform.eulerAngles.z > (double) num - (double) this.rotationOffset.Value)
    {
      this.go.transform.Rotate(0.0f, 0.0f, -this.speed.Value);
      if ((double) this.go.transform.eulerAngles.z < (double) num - (double) this.rotationOffset.Value)
        this.go.transform.rotation = Quaternion.Euler(0.0f, 0.0f, num - this.rotationOffset.Value);
    }
    if (!this.debug.Value)
      return;
    Debug.DrawLine(this.go.transform.position, this.goTarget.transform.position, this.debugLineColor.Value);
  }
}
