// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PlayParticleEmitter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Particle System")]
[HutongGames.PlayMaker.Tooltip("Set particle emission on or off on an object with a particle emitter")]
public class PlayParticleEmitter : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The particle emitting GameObject")]
  public FsmOwnerDefault gameObject;
  public FsmInt emit;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.emit = new FsmInt((FsmInt) 0);
  }

  public override void OnEnter()
  {
    if (this.gameObject != null)
    {
      GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      if ((Object) ownerDefaultTarget != (Object) null)
      {
        ParticleSystem component = ownerDefaultTarget.GetComponent<ParticleSystem>();
        if ((bool) (Object) component && !component.isPlaying && this.emit.Value <= 0)
          component.Play();
        else if (this.emit.Value > 0)
          component.Emit(this.emit.Value);
      }
    }
    this.Finish();
  }
}
