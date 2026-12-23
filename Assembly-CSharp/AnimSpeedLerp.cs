// Decompiled with JetBrains decompiler
// Type: AnimSpeedLerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class AnimSpeedLerp : FsmStateAction
{
  public FsmOwnerDefault target;
  public FsmFloat duration;
  public FsmFloat toSpeed;
  private float elapsed;
  private float fromSpeed;
  private Animator animator;

  public override void Reset()
  {
    this.target = (FsmOwnerDefault) null;
    this.duration = (FsmFloat) null;
    this.toSpeed = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this.elapsed = 0.0f;
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
    {
      this.animator = safe.GetComponent<Animator>();
      if ((bool) (Object) this.animator)
      {
        this.fromSpeed = this.animator.speed;
        return;
      }
    }
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (!(bool) (Object) this.animator)
      return;
    this.animator.speed = Mathf.Lerp(this.fromSpeed, this.toSpeed.Value, Mathf.Min(1f, this.elapsed / this.duration.Value));
    this.elapsed += Time.deltaTime;
  }

  public override void OnExit()
  {
    if (!(bool) (Object) this.animator)
      return;
    this.animator.speed = 0.0f;
  }
}
