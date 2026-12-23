// Decompiled with JetBrains decompiler
// Type: HeroAudioController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections;
using UnityEngine;

#nullable disable
public class HeroAudioController : MonoBehaviour
{
  private HeroController heroCtrl;
  [Header("Sound Effects")]
  public AudioSource softLanding;
  public AudioSource hardLanding;
  public AudioSource jump;
  public AudioSource takeHit;
  public AudioSource backDash;
  public AudioSource dash;
  public AudioSource footStepsRun;
  public AudioSource footStepsWalk;
  public AudioSource wallslide;
  public AudioSource nailArtCharge;
  public AudioSource nailArtReady;
  public AudioSource falling;
  public AudioSource walljump;
  private Coroutine fallingCo;

  private void Awake() => this.heroCtrl = this.GetComponent<HeroController>();

  public void PlaySound(HeroSounds soundEffect)
  {
    if (this.heroCtrl.cState.isPaused)
      return;
    switch (soundEffect)
    {
      case HeroSounds.FOOTSTEPS_RUN:
        if (this.footStepsRun.isPlaying || this.softLanding.isPlaying)
          break;
        this.footStepsRun.Play();
        break;
      case HeroSounds.FOOTSTEPS_WALK:
        if (this.footStepsWalk.isPlaying || this.softLanding.isPlaying)
          break;
        this.footStepsWalk.Play();
        break;
      case HeroSounds.JUMP:
        this.RandomizePitch(this.jump, 0.9f, 1.1f);
        this.jump.Play();
        break;
      case HeroSounds.WALLJUMP:
        this.RandomizePitch(this.walljump, 0.9f, 1.1f);
        this.walljump.Play();
        break;
      case HeroSounds.SOFT_LANDING:
        this.RandomizePitch(this.jump, 0.9f, 1.1f);
        this.softLanding.Play();
        break;
      case HeroSounds.HARD_LANDING:
        this.hardLanding.Play();
        break;
      case HeroSounds.BACKDASH:
        this.backDash.Play();
        break;
      case HeroSounds.DASH:
        this.dash.Play();
        break;
      case HeroSounds.TAKE_HIT:
        this.takeHit.Play();
        break;
      case HeroSounds.WALLSLIDE:
        this.wallslide.Play();
        break;
      case HeroSounds.NAIL_ART_CHARGE:
        this.nailArtCharge.Play();
        break;
      case HeroSounds.NAIL_ART_READY:
        this.nailArtReady.Play();
        break;
      case HeroSounds.FALLING:
        this.fallingCo = this.StartCoroutine((IEnumerator) this.FadeInVolume(this.falling, 0.7f));
        this.falling.Play();
        break;
    }
  }

  public void StopSound(HeroSounds soundEffect)
  {
    switch (soundEffect)
    {
      case HeroSounds.FOOTSTEPS_RUN:
        this.footStepsRun.Stop();
        break;
      case HeroSounds.FOOTSTEPS_WALK:
        this.footStepsWalk.Stop();
        break;
      case HeroSounds.WALLSLIDE:
        this.wallslide.Stop();
        break;
      case HeroSounds.NAIL_ART_CHARGE:
        this.nailArtCharge.Stop();
        break;
      case HeroSounds.NAIL_ART_READY:
        this.nailArtReady.Stop();
        break;
      case HeroSounds.FALLING:
        this.falling.Stop();
        if (this.fallingCo == null)
          break;
        this.StopCoroutine(this.fallingCo);
        break;
    }
  }

  public void StopAllSounds()
  {
    this.softLanding.Stop();
    this.hardLanding.Stop();
    this.jump.Stop();
    this.takeHit.Stop();
    this.backDash.Stop();
    this.dash.Stop();
    this.footStepsRun.Stop();
    this.footStepsWalk.Stop();
    this.wallslide.Stop();
    this.nailArtCharge.Stop();
    this.nailArtReady.Stop();
    this.falling.Stop();
  }

  public void PauseAllSounds()
  {
    this.softLanding.Pause();
    this.hardLanding.Pause();
    this.jump.Pause();
    this.takeHit.Pause();
    this.backDash.Pause();
    this.dash.Pause();
    this.footStepsRun.Pause();
    this.footStepsWalk.Pause();
    this.wallslide.Pause();
    this.nailArtCharge.Pause();
    this.nailArtReady.Pause();
    this.falling.Pause();
  }

  public void UnPauseAllSounds()
  {
    this.softLanding.UnPause();
    this.hardLanding.UnPause();
    this.jump.UnPause();
    this.takeHit.UnPause();
    this.backDash.UnPause();
    this.dash.UnPause();
    this.footStepsRun.UnPause();
    this.footStepsWalk.UnPause();
    this.wallslide.UnPause();
    this.nailArtCharge.UnPause();
    this.nailArtReady.UnPause();
    this.falling.UnPause();
  }

  private void RandomizePitch(AudioSource src, float minPitch, float maxPitch)
  {
    float num = Random.Range(minPitch, maxPitch);
    src.pitch = num;
  }

  private void ResetPitch(AudioSource src) => src.pitch = 1f;

  private IEnumerator FadeInVolume(AudioSource src, float duration)
  {
    float elapsedTime = 0.0f;
    src.volume = 0.0f;
    while ((double) elapsedTime < (double) duration)
    {
      elapsedTime += Time.deltaTime;
      src.volume = Mathf.Lerp(0.0f, 1f, elapsedTime / duration);
      yield return (object) null;
    }
  }
}
