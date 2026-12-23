// Decompiled with JetBrains decompiler
// Type: ReduceParticleEffects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ReduceParticleEffects : MonoBehaviour
{
  private GameManager gm;
  private ParticleSystem emitter;
  private float emissionRateHigh;
  private float emissionRateLow;
  private int maxParticlesHigh;
  private int maxParticlesLow;
  private bool init;

  private void Start()
  {
    this.gm = GameManager.instance;
    this.gm.RefreshParticleLevel += new GameManager.RefreshParticles(this.SetEmission);
    this.emitter = this.GetComponent<ParticleSystem>();
    this.emissionRateHigh = (Object) this.emitter != (Object) null ? this.emitter.emissionRate : 1f;
    this.emissionRateLow = this.emissionRateHigh / 2f;
    this.maxParticlesHigh = (Object) this.emitter != (Object) null ? this.emitter.maxParticles : 20;
    this.maxParticlesLow = this.maxParticlesHigh / 2;
    this.SetEmission();
    this.init = true;
  }

  private void SetEmission()
  {
    if (!((Object) this.emitter != (Object) null))
      return;
    if (this.gm.gameSettings.particleEffectsLevel == 0)
    {
      this.emitter.emissionRate = this.emissionRateLow;
      this.emitter.maxParticles = this.maxParticlesLow;
    }
    else
    {
      this.emitter.emissionRate = this.emissionRateHigh;
      this.emitter.maxParticles = this.maxParticlesHigh;
    }
  }

  private void OnEnable()
  {
    if (!this.init)
      return;
    this.gm.RefreshParticleLevel += new GameManager.RefreshParticles(this.SetEmission);
  }

  private void OnDisable()
  {
    if (!this.init)
      return;
    this.gm.RefreshParticleLevel -= new GameManager.RefreshParticles(this.SetEmission);
  }
}
