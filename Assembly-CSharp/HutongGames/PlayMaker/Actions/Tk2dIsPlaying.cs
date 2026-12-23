// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Tk2dIsPlaying
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("2D Toolkit/SpriteAnimator")]
[HutongGames.PlayMaker.Tooltip("Check if a sprite animation is playing. \nNOTE: The Game Object must have a tk2dSpriteAnimator attached.")]
[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W720")]
public class Tk2dIsPlaying : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to work with. NOTE: The Game Object must have a tk2dSpriteAnimator component attached.")]
  [CheckForComponent(typeof (tk2dSpriteAnimator))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The clip name to play")]
  public FsmString clipName;
  [HutongGames.PlayMaker.Tooltip("is the clip playing?")]
  [UIHint(UIHint.Variable)]
  public FsmBool isPlaying;
  [HutongGames.PlayMaker.Tooltip("EVvnt sent if clip is playing")]
  public FsmEvent isPlayingEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if clip is not playing")]
  public FsmEvent isNotPlayingEvent;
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
    this.clipName = (FsmString) null;
    this.everyframe = false;
    this.isPlayingEvent = (FsmEvent) null;
    this.isNotPlayingEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this._getSprite();
    this.DoIsPlaying();
    if (this.everyframe)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoIsPlaying();

  private void DoIsPlaying()
  {
    if ((Object) this._sprite == (Object) null)
    {
      this.LogWarning("Missing tk2dSpriteAnimator component: " + this._sprite.gameObject.name);
    }
    else
    {
      bool flag = this._sprite.IsPlaying(this.clipName.Value);
      this.isPlaying.Value = flag;
      if (flag)
        this.Fsm.Event(this.isPlayingEvent);
      else
        this.Fsm.Event(this.isNotPlayingEvent);
    }
  }
}
