// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.EnableAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animation)]
[HutongGames.PlayMaker.Tooltip("Enables/Disables an Animation on a GameObject.\nAnimation time is paused while disabled. Animation must also have a non zero weight to play.")]
public class EnableAnimation : BaseAnimationAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animation))]
  [HutongGames.PlayMaker.Tooltip("The GameObject playing the animation.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Animation)]
  [HutongGames.PlayMaker.Tooltip("The name of the animation to enable/disable.")]
  public FsmString animName;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Set to True to enable, False to disable.")]
  public FsmBool enable;
  [HutongGames.PlayMaker.Tooltip("Reset the initial enabled state when exiting the state.")]
  public FsmBool resetOnExit;
  private AnimationState anim;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.animName = (FsmString) null;
    this.enable = (FsmBool) true;
    this.resetOnExit = (FsmBool) false;
  }

  public override void OnEnter()
  {
    this.DoEnableAnimation(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.Finish();
  }

  private void DoEnableAnimation(GameObject go)
  {
    if (!this.UpdateCache(go))
      return;
    this.anim = this.animation[this.animName.Value];
    if (!((TrackedReference) this.anim != (TrackedReference) null))
      return;
    this.anim.enabled = this.enable.Value;
  }

  public override void OnExit()
  {
    if (!this.resetOnExit.Value || !((TrackedReference) this.anim != (TrackedReference) null))
      return;
    this.anim.enabled = !this.enable.Value;
  }
}
