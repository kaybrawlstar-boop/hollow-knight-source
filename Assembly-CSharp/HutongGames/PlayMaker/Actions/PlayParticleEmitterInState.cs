// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PlayParticleEmitterInState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Particle System")]
[HutongGames.PlayMaker.Tooltip("Set particle emission on or off on an object with a particle emitter")]
public class PlayParticleEmitterInState : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The particle emitting GameObject")]
  public FsmOwnerDefault gameObject;

  public override void Reset() => this.gameObject = (FsmOwnerDefault) null;

  public override void OnEnter()
  {
    if (this.gameObject == null)
      return;
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!((Object) ownerDefaultTarget != (Object) null))
      return;
    ParticleSystem component = ownerDefaultTarget.GetComponent<ParticleSystem>();
    if (!(bool) (Object) component || component.isPlaying)
      return;
    component.Play();
  }

  public override void OnExit()
  {
    if (this.gameObject == null)
      return;
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!((Object) ownerDefaultTarget != (Object) null))
      return;
    ParticleSystem component = ownerDefaultTarget.GetComponent<ParticleSystem>();
    if (!(bool) (Object) component || !component.isPlaying)
      return;
    component.Stop();
  }
}
