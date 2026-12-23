// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetAnimationSpeed
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animation)]
[HutongGames.PlayMaker.Tooltip("Sets the Speed of an Animation. Check Every Frame to update the animation time continuosly, e.g., if you're manipulating a variable that controls animation speed.")]
public class SetAnimationSpeed : BaseAnimationAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animation))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Animation)]
  public FsmString animName;
  public FsmFloat speed = (FsmFloat) 1f;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.animName = (FsmString) null;
    this.speed = (FsmFloat) 1f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetAnimationSpeed(this.gameObject.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.gameObject.GameObject.Value);
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    this.DoSetAnimationSpeed(this.gameObject.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.gameObject.GameObject.Value);
  }

  private void DoSetAnimationSpeed(GameObject go)
  {
    if (!this.UpdateCache(go))
      return;
    AnimationState animationState = this.animation[this.animName.Value];
    if ((TrackedReference) animationState == (TrackedReference) null)
      this.LogWarning("Missing animation: " + this.animName.Value);
    else
      animationState.speed = this.speed.Value;
  }
}
