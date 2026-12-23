// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Tk2dPauseAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("2D Toolkit/SpriteAnimator")]
[HutongGames.PlayMaker.Tooltip("Pause a sprite animation. Can work everyframe to pause resume animation on the fly. \nNOTE: The Game Object must have a tk2dSpriteAnimator attached.")]
[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W720")]
public class Tk2dPauseAnimation : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to work with. NOTE: The Game Object must have a tk2dSpriteAnimator component attached.")]
  [CheckForComponent(typeof (tk2dSpriteAnimator))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Pause flag")]
  public FsmBool pause;
  [ActionSection("")]
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyframe;
  private tk2dSpriteAnimator _sprite;

  private void _getSprite()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    this._sprite = ownerDefaultTarget.GetComponent<tk2dSpriteAnimator>();
  }

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.pause = (FsmBool) true;
    this.everyframe = false;
  }

  public override void OnEnter()
  {
    this._getSprite();
    this.DoPauseAnimation();
    if (this.everyframe)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoPauseAnimation();

  private void DoPauseAnimation()
  {
    if ((Object) this._sprite == (Object) null)
    {
      this.LogWarning("Missing tk2dSpriteAnimator component: " + this._sprite.gameObject.name);
    }
    else
    {
      if (this._sprite.Paused == this.pause.Value)
        return;
      if (this.pause.Value)
        this._sprite.Pause();
      else
        this._sprite.Resume();
    }
  }
}
