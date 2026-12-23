// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAnimatorIKGoal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Gets the position, rotation and weights of an IK goal. A GameObject can be set to use for the position and rotation")]
public class GetAnimatorIKGoal : FsmStateActionAnimatorBase
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The target. An Animator component is required")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The IK goal")]
  [ObjectType(typeof (AvatarIKGoal))]
  public FsmEnum iKGoal;
  [ActionSection("Results")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The gameObject to apply ik goal position and rotation to")]
  public FsmGameObject goal;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Gets The position of the ik goal. If Goal GameObject define, position is used as an offset from Goal")]
  public FsmVector3 position;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Gets The rotation of the ik goal.If Goal GameObject define, rotation is used as an offset from Goal")]
  public FsmQuaternion rotation;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Gets The translative weight of an IK goal (0 = at the original animation before IK, 1 = at the goal)")]
  public FsmFloat positionWeight;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Gets the rotational weight of an IK goal (0 = rotation before IK, 1 = rotation at the IK goal)")]
  public FsmFloat rotationWeight;
  private Animator _animator;
  private Transform _transform;
  private AvatarIKGoal _iKGoal;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.iKGoal = (FsmEnum) null;
    this.goal = (FsmGameObject) null;
    this.position = (FsmVector3) null;
    this.rotation = (FsmQuaternion) null;
    this.positionWeight = (FsmFloat) null;
    this.rotationWeight = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
    {
      this.Finish();
    }
    else
    {
      this._animator = ownerDefaultTarget.GetComponent<Animator>();
      if ((Object) this._animator == (Object) null)
      {
        this.Finish();
      }
      else
      {
        GameObject gameObject = this.goal.Value;
        if ((Object) gameObject != (Object) null)
          this._transform = gameObject.transform;
        this.DoGetIKGoal();
        if (this.everyFrame)
          return;
        this.Finish();
      }
    }
  }

  public override void OnActionUpdate() => this.DoGetIKGoal();

  private void DoGetIKGoal()
  {
    if ((Object) this._animator == (Object) null)
      return;
    this._iKGoal = (AvatarIKGoal) this.iKGoal.Value;
    if ((Object) this._transform != (Object) null)
    {
      this._transform.position = this._animator.GetIKPosition(this._iKGoal);
      this._transform.rotation = this._animator.GetIKRotation(this._iKGoal);
    }
    if (!this.position.IsNone)
      this.position.Value = this._animator.GetIKPosition(this._iKGoal);
    if (!this.rotation.IsNone)
      this.rotation.Value = this._animator.GetIKRotation(this._iKGoal);
    if (!this.positionWeight.IsNone)
      this.positionWeight.Value = this._animator.GetIKPositionWeight(this._iKGoal);
    if (this.rotationWeight.IsNone)
      return;
    this.rotationWeight.Value = this._animator.GetIKRotationWeight(this._iKGoal);
  }
}
