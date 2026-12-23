// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetTrailRenderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Trail Renderer")]
[HutongGames.PlayMaker.Tooltip("Set trail renderer parameters")]
public class SetTrailRenderer : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The particle emitting GameObject")]
  public FsmOwnerDefault gameObject;
  public FsmFloat startWidth;
  public FsmFloat endWidth;
  public FsmFloat time;
  public bool everyFrame;
  private TrailRenderer trail;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.startWidth = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.endWidth = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.time = fsmFloat3;
  }

  public override void OnEnter()
  {
    if (this.gameObject != null)
    {
      this.trail = this.Fsm.GetOwnerDefaultTarget(this.gameObject).GetComponent<TrailRenderer>();
      if ((Object) this.trail == (Object) null)
        this.Finish();
      this.DoSetTrail();
      if (this.everyFrame)
        return;
      this.Finish();
    }
    else
      this.Finish();
  }

  public override void OnUpdate() => this.DoSetTrail();

  private void DoSetTrail()
  {
    if (!this.startWidth.IsNone)
      this.trail.startWidth = this.startWidth.Value;
    if (!this.endWidth.IsNone)
      this.trail.endWidth = this.endWidth.Value;
    if (this.time.IsNone)
      return;
    this.trail.time = this.time.Value;
  }
}
