// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Tk2dPlayAnimationV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("2D Toolkit/SpriteAnimator")]
[HutongGames.PlayMaker.Tooltip("Plays a sprite animation. \nNOTE: The Game Object must have a tk2dSpriteAnimator attached.")]
public class Tk2dPlayAnimationV2 : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to work with. NOTE: The Game Object must have a tk2dSpriteAnimator component attached.")]
  [CheckForComponent(typeof (tk2dSpriteAnimator))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The anim Lib name. Leave empty to use the one current selected")]
  public FsmString animLibName;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The clip name to play")]
  public FsmString clipName;
  [HutongGames.PlayMaker.Tooltip("If true and requested anim clip is same as current clip, don't replay clip from the start")]
  public bool doNotResetCurrentClip;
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
    this.animLibName = (FsmString) null;
    this.clipName = (FsmString) null;
    this.doNotResetCurrentClip = false;
  }

  public override void OnEnter()
  {
    this._getSprite();
    this.DoPlayAnimation();
    this.Finish();
  }

  private void DoPlayAnimation()
  {
    if ((Object) this._sprite == (Object) null)
    {
      this.LogWarning("Missing tk2dSpriteAnimator component");
    }
    else
    {
      if (this.doNotResetCurrentClip && this.clipName.Value == this._sprite.CurrentClip.name)
        return;
      this._sprite.Play(this.clipName.Value);
    }
  }
}
