// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetParticleEmissionRate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Particle System")]
[HutongGames.PlayMaker.Tooltip("Set particle emission on or off on an object with a particle emitter")]
public class SetParticleEmissionRate : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The particle emitting GameObject")]
  public FsmOwnerDefault gameObject;
  public FsmFloat emissionRate;
  public bool everyFrame;
  private ParticleSystem emitter;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.emissionRate = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    if (this.gameObject == null)
      return;
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((bool) (Object) ownerDefaultTarget)
      this.emitter = ownerDefaultTarget.GetComponent<ParticleSystem>();
    this.DoSetEmitRate();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetEmitRate();

  private void DoSetEmitRate()
  {
    if (!(bool) (Object) this.emitter)
      return;
    this.emitter.emissionRate = this.emissionRate.Value;
  }
}
