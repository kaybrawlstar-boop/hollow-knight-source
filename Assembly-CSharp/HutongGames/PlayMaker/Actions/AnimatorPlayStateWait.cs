// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AnimatorPlayStateWait
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[HutongGames.PlayMaker.Tooltip("Plays an animator state and waits until it's completion. Will never finish if state or animator can not be found.")]
public class AnimatorPlayStateWait : FsmStateAction
{
  public FsmOwnerDefault target;
  public FsmString stateName;
  public FsmEvent finishEvent;
  private Animator animator;
  private bool hasWaited;
  private float? resumeTime;

  public override void Reset()
  {
    this.target = (FsmOwnerDefault) null;
    this.stateName = (FsmString) null;
    this.finishEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this.hasWaited = false;
    this.resumeTime = new float?();
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if (!(bool) (Object) safe)
      return;
    this.animator = safe.GetComponent<Animator>();
    if (!(bool) (Object) this.animator)
      return;
    this.animator.Play(this.stateName.Value);
  }

  public override void OnUpdate()
  {
    if (this.hasWaited)
    {
      if ((bool) (Object) this.animator && !this.resumeTime.HasValue)
        this.resumeTime = new float?(this.animator.GetCurrentAnimatorStateInfo(0).length + Time.time);
      if (!this.resumeTime.HasValue)
        return;
      double time = (double) Time.time;
      float? resumeTime = this.resumeTime;
      double valueOrDefault = (double) resumeTime.GetValueOrDefault();
      if (!(time >= valueOrDefault & resumeTime.HasValue))
        return;
      this.Fsm.Event(this.finishEvent);
    }
    else
      this.hasWaited = true;
  }
}
