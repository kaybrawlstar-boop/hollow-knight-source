// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAnimatorIsMatchingTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Returns true if automatic matching is active. Can also send events")]
public class GetAnimatorIsMatchingTarget : FsmStateActionAnimatorBase
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The target. An Animator component and a PlayMakerAnimatorProxy component are required")]
  public FsmOwnerDefault gameObject;
  [ActionSection("Results")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("True if automatic matching is active")]
  public FsmBool isMatchingActive;
  [HutongGames.PlayMaker.Tooltip("Event send if automatic matching is active")]
  public FsmEvent matchingActivatedEvent;
  [HutongGames.PlayMaker.Tooltip("Event send if automatic matching is not active")]
  public FsmEvent matchingDeactivedEvent;
  private Animator _animator;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.isMatchingActive = (FsmBool) null;
    this.matchingActivatedEvent = (FsmEvent) null;
    this.matchingDeactivedEvent = (FsmEvent) null;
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
        this.DoCheckIsMatchingActive();
        if (this.everyFrame)
          return;
        this.Finish();
      }
    }
  }

  public override void OnActionUpdate() => this.DoCheckIsMatchingActive();

  private void DoCheckIsMatchingActive()
  {
    if ((Object) this._animator == (Object) null)
      return;
    bool isMatchingTarget = this._animator.isMatchingTarget;
    this.isMatchingActive.Value = isMatchingTarget;
    if (isMatchingTarget)
      this.Fsm.Event(this.matchingActivatedEvent);
    else
      this.Fsm.Event(this.matchingDeactivedEvent);
  }
}
