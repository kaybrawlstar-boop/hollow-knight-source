// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RemoveMixingTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animation)]
[HutongGames.PlayMaker.Tooltip("Removes a mixing transform previously added with Add Mixing Transform. If transform has been added as recursive, then it will be removed as recursive. Once you remove all mixing transforms added to animation state all curves become animated again.")]
public class RemoveMixingTransform : BaseAnimationAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animation))]
  [HutongGames.PlayMaker.Tooltip("The GameObject playing the animation.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The name of the animation.")]
  public FsmString animationName;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The mixing transform to remove. E.g., root/upper_body/left_shoulder")]
  public FsmString transfrom;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.animationName = (FsmString) "";
  }

  public override void OnEnter()
  {
    this.DoRemoveMixingTransform();
    this.Finish();
  }

  private void DoRemoveMixingTransform()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!this.UpdateCache(ownerDefaultTarget))
      return;
    AnimationState animationState = this.animation[this.animationName.Value];
    if ((TrackedReference) animationState == (TrackedReference) null)
      return;
    Transform mix = ownerDefaultTarget.transform.Find(this.transfrom.Value);
    animationState.AddMixingTransform(mix);
  }
}
