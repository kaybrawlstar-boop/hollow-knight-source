// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AddAnimationClip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animation)]
[HutongGames.PlayMaker.Tooltip("Adds a named Animation Clip to a Game Object. Optionally trims the Animation.")]
public class AddAnimationClip : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animation))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to add the Animation Clip to.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [ObjectType(typeof (AnimationClip))]
  [HutongGames.PlayMaker.Tooltip("The animation clip to add. NOTE: Make sure the clip is compatible with the object's hierarchy.")]
  public FsmObject animationClip;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Name the animation. Used by other actions to reference this animation.")]
  public FsmString animationName;
  [HutongGames.PlayMaker.Tooltip("Optionally trim the animation by specifying a first and last frame.")]
  public FsmInt firstFrame;
  [HutongGames.PlayMaker.Tooltip("Optionally trim the animation by specifying a first and last frame.")]
  public FsmInt lastFrame;
  [HutongGames.PlayMaker.Tooltip("Add an extra looping frame that matches the first frame.")]
  public FsmBool addLoopFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.animationClip = (FsmObject) null;
    this.animationName = (FsmString) "";
    this.firstFrame = (FsmInt) 0;
    this.lastFrame = (FsmInt) 0;
    this.addLoopFrame = (FsmBool) false;
  }

  public override void OnEnter()
  {
    this.DoAddAnimationClip();
    this.Finish();
  }

  private void DoAddAnimationClip()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    AnimationClip clip = this.animationClip.Value as AnimationClip;
    if ((Object) clip == (Object) null)
      return;
    Animation component = ownerDefaultTarget.GetComponent<Animation>();
    if (this.firstFrame.Value == 0 && this.lastFrame.Value == 0)
      component.AddClip(clip, this.animationName.Value);
    else
      component.AddClip(clip, this.animationName.Value, this.firstFrame.Value, this.lastFrame.Value, this.addLoopFrame.Value);
  }
}
