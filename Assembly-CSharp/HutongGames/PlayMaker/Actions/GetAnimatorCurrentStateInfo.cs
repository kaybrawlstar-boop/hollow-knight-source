// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAnimatorCurrentStateInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Gets the current State information on a specified layer")]
public class GetAnimatorCurrentStateInfo : FsmStateActionAnimatorBase
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The target.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The layer's index")]
  public FsmInt layerIndex;
  [ActionSection("Results")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The layer's name.")]
  public FsmString name;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The layer's name Hash. Obsolete in Unity 5, use fullPathHash or shortPathHash instead, nameHash will be the same as shortNameHash for legacy")]
  public FsmInt nameHash;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The layer's tag hash")]
  public FsmInt tagHash;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Is the state looping. All animations in the state must be looping")]
  public FsmBool isStateLooping;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The Current duration of the state. In seconds, can vary when the State contains a Blend Tree ")]
  public FsmFloat length;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The integer part is the number of time a state has been looped. The fractional part is the % (0-1) of progress in the current loop")]
  public FsmFloat normalizedTime;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The integer part is the number of time a state has been looped. This is extracted from the normalizedTime")]
  public FsmInt loopCount;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The progress in the current loop. This is extracted from the normalizedTime")]
  public FsmFloat currentLoopProgress;
  private Animator _animator;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.layerIndex = (FsmInt) null;
    this.name = (FsmString) null;
    this.nameHash = (FsmInt) null;
    this.tagHash = (FsmInt) null;
    this.length = (FsmFloat) null;
    this.normalizedTime = (FsmFloat) null;
    this.isStateLooping = (FsmBool) null;
    this.loopCount = (FsmInt) null;
    this.currentLoopProgress = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((UnityEngine.Object) ownerDefaultTarget == (UnityEngine.Object) null)
    {
      this.Finish();
    }
    else
    {
      this._animator = ownerDefaultTarget.GetComponent<Animator>();
      if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
      {
        this.Finish();
      }
      else
      {
        this.GetLayerInfo();
        if (this.everyFrame)
          return;
        this.Finish();
      }
    }
  }

  public override void OnActionUpdate() => this.GetLayerInfo();

  private void GetLayerInfo()
  {
    if (!((UnityEngine.Object) this._animator != (UnityEngine.Object) null))
      return;
    AnimatorStateInfo animatorStateInfo = this._animator.GetCurrentAnimatorStateInfo(this.layerIndex.Value);
    if (!this.nameHash.IsNone)
      this.nameHash.Value = animatorStateInfo.nameHash;
    if (!this.name.IsNone)
      this.name.Value = this._animator.GetLayerName(this.layerIndex.Value);
    if (!this.tagHash.IsNone)
      this.tagHash.Value = animatorStateInfo.tagHash;
    if (!this.length.IsNone)
      this.length.Value = animatorStateInfo.length;
    if (!this.isStateLooping.IsNone)
      this.isStateLooping.Value = animatorStateInfo.loop;
    if (!this.normalizedTime.IsNone)
      this.normalizedTime.Value = animatorStateInfo.normalizedTime;
    if (this.loopCount.IsNone && this.currentLoopProgress.IsNone)
      return;
    this.loopCount.Value = (int) Math.Truncate((double) animatorStateInfo.normalizedTime);
    this.currentLoopProgress.Value = animatorStateInfo.normalizedTime - (float) this.loopCount.Value;
  }
}
