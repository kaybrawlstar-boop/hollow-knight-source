// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAnimatorApplyRootMotion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Gets the value of ApplyRootMotion of an avatar. If true, root is controlled by animations")]
public class GetAnimatorApplyRootMotion : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The Target. An Animator component is required")]
  public FsmOwnerDefault gameObject;
  [ActionSection("Results")]
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Is the rootMotionapplied. If true, root is controlled by animations")]
  public FsmBool rootMotionApplied;
  [HutongGames.PlayMaker.Tooltip("Event send if the root motion is applied")]
  public FsmEvent rootMotionIsAppliedEvent;
  [HutongGames.PlayMaker.Tooltip("Event send if the root motion is not applied")]
  public FsmEvent rootMotionIsNotAppliedEvent;
  private Animator _animator;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.rootMotionApplied = (FsmBool) null;
    this.rootMotionIsAppliedEvent = (FsmEvent) null;
    this.rootMotionIsNotAppliedEvent = (FsmEvent) null;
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
        this.GetApplyMotionRoot();
        this.Finish();
      }
    }
  }

  private void GetApplyMotionRoot()
  {
    if (!((Object) this._animator != (Object) null))
      return;
    bool applyRootMotion = this._animator.applyRootMotion;
    this.rootMotionApplied.Value = applyRootMotion;
    if (applyRootMotion)
      this.Fsm.Event(this.rootMotionIsAppliedEvent);
    else
      this.Fsm.Event(this.rootMotionIsNotAppliedEvent);
  }
}
