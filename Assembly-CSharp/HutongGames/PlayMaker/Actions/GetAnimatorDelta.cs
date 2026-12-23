// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAnimatorDelta
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Gets the avatar delta position and rotation for the last evaluated frame.")]
public class GetAnimatorDelta : FsmStateActionAnimatorBase
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The target. An Animator component is required")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The avatar delta position for the last evaluated frame")]
  public FsmVector3 deltaPosition;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The avatar delta position for the last evaluated frame")]
  public FsmQuaternion deltaRotation;
  private Transform _transform;
  private Animator _animator;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.deltaPosition = (FsmVector3) null;
    this.deltaRotation = (FsmQuaternion) null;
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
        this.DoGetDeltaPosition();
        this.Finish();
      }
    }
  }

  public override void OnActionUpdate() => this.DoGetDeltaPosition();

  private void DoGetDeltaPosition()
  {
    if ((Object) this._animator == (Object) null)
      return;
    this.deltaPosition.Value = this._animator.deltaPosition;
    this.deltaRotation.Value = this._animator.deltaRotation;
  }
}
