// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.StopAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animation)]
[HutongGames.PlayMaker.Tooltip("Stops all playing Animations on a Game Object. Optionally, specify a single Animation to Stop.")]
public class StopAnimation : BaseAnimationAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animation))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Leave empty to stop all playing animations.")]
  [UIHint(UIHint.Animation)]
  public FsmString animName;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.animName = (FsmString) null;
  }

  public override void OnEnter()
  {
    this.DoStopAnimation();
    this.Finish();
  }

  private void DoStopAnimation()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    if (FsmString.IsNullOrEmpty(this.animName))
      this.animation.Stop();
    else
      this.animation.Stop(this.animName.Value);
  }
}
