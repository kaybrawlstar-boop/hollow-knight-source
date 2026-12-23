// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RotateTo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Rotate to a specific z angle over time")]
public class RotateTo : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  public FsmFloat targetAngle;
  public FsmFloat speed;

  public override void Reset() => this.gameObject = (FsmOwnerDefault) null;

  public override void OnUpdate() => this.DoRotateTo();

  private void DoRotateTo()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    float num = this.targetAngle.Value - ownerDefaultTarget.transform.localEulerAngles.z;
    if ((double) num >= 0.0 ? (double) num <= 180.0 : (double) num < -180.0)
    {
      ownerDefaultTarget.transform.Rotate(0.0f, 0.0f, this.speed.Value * Time.deltaTime);
      if ((double) ownerDefaultTarget.transform.localEulerAngles.z <= (double) this.targetAngle.Value)
        return;
      ownerDefaultTarget.transform.localEulerAngles = new Vector3(ownerDefaultTarget.transform.rotation.x, ownerDefaultTarget.transform.rotation.y, this.targetAngle.Value);
    }
    else
    {
      ownerDefaultTarget.transform.Rotate(0.0f, 0.0f, -this.speed.Value * Time.deltaTime);
      if ((double) ownerDefaultTarget.transform.localEulerAngles.z >= (double) this.targetAngle.Value)
        return;
      ownerDefaultTarget.transform.localEulerAngles = new Vector3(ownerDefaultTarget.transform.rotation.x, ownerDefaultTarget.transform.rotation.y, this.targetAngle.Value);
    }
  }
}
