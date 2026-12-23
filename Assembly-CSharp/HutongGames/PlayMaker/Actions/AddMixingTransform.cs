// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AddMixingTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animation)]
[HutongGames.PlayMaker.Tooltip("Play an animation on a subset of the hierarchy. E.g., A waving animation on the upper body.")]
public class AddMixingTransform : BaseAnimationAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animation))]
  [HutongGames.PlayMaker.Tooltip("The GameObject playing the animation.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The name of the animation to mix. NOTE: The animation should already be added to the Animation Component on the GameObject.")]
  public FsmString animationName;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The mixing transform. E.g., root/upper_body/left_shoulder")]
  public FsmString transform;
  [HutongGames.PlayMaker.Tooltip("If recursive is true all children of the mix transform will also be animated.")]
  public FsmBool recursive;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.animationName = (FsmString) "";
    this.transform = (FsmString) "";
    this.recursive = (FsmBool) true;
  }

  public override void OnEnter()
  {
    this.DoAddMixingTransform();
    this.Finish();
  }

  private void DoAddMixingTransform()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!this.UpdateCache(ownerDefaultTarget))
      return;
    AnimationState animationState = this.animation[this.animationName.Value];
    if ((TrackedReference) animationState == (TrackedReference) null)
      return;
    Transform mix = ownerDefaultTarget.transform.Find(this.transform.Value);
    animationState.AddMixingTransform(mix, this.recursive.Value);
  }
}
