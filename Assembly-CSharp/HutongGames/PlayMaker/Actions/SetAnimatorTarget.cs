// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetAnimatorTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Sets an AvatarTarget and a targetNormalizedTime for the current state")]
public class SetAnimatorTarget : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The avatar target")]
  public AvatarTarget avatarTarget;
  [HutongGames.PlayMaker.Tooltip("The current state Time that is queried")]
  public FsmFloat targetNormalizedTime;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame during OnAnimatorMove. Useful when changing over time.")]
  public bool everyFrame;
  private Animator _animator;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.avatarTarget = AvatarTarget.Body;
    this.targetNormalizedTime = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnPreprocess() => this.Fsm.HandleAnimatorMove = true;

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
        this.SetTarget();
        if (this.everyFrame)
          return;
        this.Finish();
      }
    }
  }

  public override void DoAnimatorMove() => this.SetTarget();

  private void SetTarget()
  {
    if (!((Object) this._animator != (Object) null))
      return;
    this._animator.SetTarget(this.avatarTarget, this.targetNormalizedTime.Value);
  }
}
