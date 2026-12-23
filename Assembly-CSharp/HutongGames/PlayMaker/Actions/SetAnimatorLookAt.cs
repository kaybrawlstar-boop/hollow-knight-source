// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetAnimatorLookAt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Sets look at position and weights. A GameObject can be set to control the look at position, or it can be manually expressed.")]
public class SetAnimatorLookAt : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The target. An Animator component is required.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The gameObject to look at")]
  public FsmGameObject target;
  [HutongGames.PlayMaker.Tooltip("The lookat position. If Target GameObject set, targetPosition is used as an offset from Target")]
  public FsmVector3 targetPosition;
  [HasFloatSlider(0.0f, 1f)]
  [HutongGames.PlayMaker.Tooltip("The global weight of the LookAt, multiplier for other parameters. Range from 0 to 1")]
  public FsmFloat weight;
  [HasFloatSlider(0.0f, 1f)]
  [HutongGames.PlayMaker.Tooltip("determines how much the body is involved in the LookAt. Range from 0 to 1")]
  public FsmFloat bodyWeight;
  [HasFloatSlider(0.0f, 1f)]
  [HutongGames.PlayMaker.Tooltip("determines how much the head is involved in the LookAt. Range from 0 to 1")]
  public FsmFloat headWeight;
  [HasFloatSlider(0.0f, 1f)]
  [HutongGames.PlayMaker.Tooltip("determines how much the eyes are involved in the LookAt. Range from 0 to 1")]
  public FsmFloat eyesWeight;
  [HasFloatSlider(0.0f, 1f)]
  [HutongGames.PlayMaker.Tooltip("0.0 means the character is completely unrestrained in motion, 1.0 means he's completely clamped (look at becomes impossible), and 0.5 means he'll be able to move on half of the possible range (180 degrees).")]
  public FsmFloat clampWeight;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame during OnAnimatorIK(). Useful for changing over time.")]
  public bool everyFrame;
  private Animator _animator;
  private Transform _transform;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.targetPosition = fsmVector3;
    this.weight = (FsmFloat) 1f;
    this.bodyWeight = (FsmFloat) 0.3f;
    this.headWeight = (FsmFloat) 0.6f;
    this.eyesWeight = (FsmFloat) 1f;
    this.clampWeight = (FsmFloat) 0.5f;
    this.everyFrame = false;
  }

  public override void OnPreprocess() => this.Fsm.HandleAnimatorIK = true;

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
        GameObject gameObject = this.target.Value;
        if (!((Object) gameObject != (Object) null))
          return;
        this._transform = gameObject.transform;
      }
    }
  }

  public override void DoAnimatorIK(int layerIndex)
  {
    this.DoSetLookAt();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void DoSetLookAt()
  {
    if ((Object) this._animator == (Object) null)
      return;
    if ((Object) this._transform != (Object) null)
    {
      if (this.targetPosition.IsNone)
        this._animator.SetLookAtPosition(this._transform.position);
      else
        this._animator.SetLookAtPosition(this._transform.position + this.targetPosition.Value);
    }
    else if (!this.targetPosition.IsNone)
      this._animator.SetLookAtPosition(this.targetPosition.Value);
    if (!this.clampWeight.IsNone)
      this._animator.SetLookAtWeight(this.weight.Value, this.bodyWeight.Value, this.headWeight.Value, this.eyesWeight.Value, this.clampWeight.Value);
    else if (!this.eyesWeight.IsNone)
      this._animator.SetLookAtWeight(this.weight.Value, this.bodyWeight.Value, this.headWeight.Value, this.eyesWeight.Value);
    else if (!this.headWeight.IsNone)
      this._animator.SetLookAtWeight(this.weight.Value, this.bodyWeight.Value, this.headWeight.Value);
    else if (!this.bodyWeight.IsNone)
    {
      this._animator.SetLookAtWeight(this.weight.Value, this.bodyWeight.Value);
    }
    else
    {
      if (this.weight.IsNone)
        return;
      this._animator.SetLookAtWeight(this.weight.Value);
    }
  }
}
