// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RewindAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animation)]
[HutongGames.PlayMaker.Tooltip("Rewinds the named animation.")]
public class RewindAnimation : BaseAnimationAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animation))]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Animation)]
  public FsmString animName;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.animName = (FsmString) null;
  }

  public override void OnEnter()
  {
    this.DoRewindAnimation();
    this.Finish();
  }

  private void DoRewindAnimation()
  {
    if (string.IsNullOrEmpty(this.animName.Value) || !this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.animation.Rewind(this.animName.Value);
  }
}
