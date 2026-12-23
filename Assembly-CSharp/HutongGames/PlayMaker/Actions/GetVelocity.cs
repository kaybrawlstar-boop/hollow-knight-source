// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetVelocity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Gets the Velocity of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable. NOTE: The Game Object must have a Rigid Body.")]
public class GetVelocity : ComponentAction<Rigidbody>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody))]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmVector3 vector;
  [UIHint(UIHint.Variable)]
  public FsmFloat x;
  [UIHint(UIHint.Variable)]
  public FsmFloat y;
  [UIHint(UIHint.Variable)]
  public FsmFloat z;
  public Space space;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.vector = (FsmVector3) null;
    this.x = (FsmFloat) null;
    this.y = (FsmFloat) null;
    this.z = (FsmFloat) null;
    this.space = Space.World;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetVelocity();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetVelocity();

  private void DoGetVelocity()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!this.UpdateCache(ownerDefaultTarget))
      return;
    Vector3 direction = this.rigidbody.velocity;
    if (this.space == Space.Self)
      direction = ownerDefaultTarget.transform.InverseTransformDirection(direction);
    this.vector.Value = direction;
    this.x.Value = direction.x;
    this.y.Value = direction.y;
    this.z.Value = direction.z;
  }
}
