// Decompiled with JetBrains decompiler
// Type: MusicRegion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
public class MusicRegion : MonoBehaviour
{
  public bool dirtmouth;
  public bool minesDelay;
  [Space]
  public MusicCue enterMusicCue;
  public AudioMixerSnapshot enterMusicSnapshot;
  public string enterTrackEvent;
  public float enterTransitionTime;
  [Space]
  public MusicCue exitMusicCue;
  public AudioMixerSnapshot exitMusicSnapshot;
  public string exitTrackEvent;
  public float exitTransitionTime;
  private Coroutine fadeInRoutine;

  private void Reset()
  {
    PlayMakerFSM component = this.GetComponent<PlayMakerFSM>();
    if (!(bool) (Object) component || !(component.FsmName == "Music Region"))
      return;
    FsmVariables fsmVariables = component.FsmVariables;
    this.dirtmouth = fsmVariables.GetFsmBool("Dirtmouth").Value;
    this.minesDelay = fsmVariables.GetFsmBool("Mines Delay").Value;
    this.enterMusicCue = fsmVariables.GetFsmObject("Enter Music Cue").Value as MusicCue;
    this.enterMusicSnapshot = fsmVariables.GetFsmObject("Enter Music Snapshot").Value as AudioMixerSnapshot;
    this.enterTrackEvent = fsmVariables.GetFsmString("Enter Track Event").Value;
    this.enterTransitionTime = fsmVariables.GetFsmFloat("Enter Transition Time").Value;
    this.exitMusicCue = fsmVariables.GetFsmObject("Exit Music Cue").Value as MusicCue;
    this.exitMusicSnapshot = fsmVariables.GetFsmObject("Exit Music Snapshot").Value as AudioMixerSnapshot;
    this.exitTrackEvent = fsmVariables.GetFsmString("Exit Track Event").Value;
    this.exitTransitionTime = fsmVariables.GetFsmFloat("Exit Transition Time").Value;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.layer != 9)
      return;
    if (this.fadeInRoutine != null)
      this.StopCoroutine(this.fadeInRoutine);
    this.fadeInRoutine = this.StartCoroutine((IEnumerator) this.FadeIn());
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (collision.gameObject.layer != 9)
      return;
    if (this.fadeInRoutine != null)
      this.StopCoroutine(this.fadeInRoutine);
    this.FadeOut();
  }

  private IEnumerator FadeIn()
  {
    if (this.minesDelay)
      yield return (object) new WaitForSeconds(2.35f);
    float timeToReach = this.enterTransitionTime;
    if (this.dirtmouth)
    {
      MusicCue currentMusicCue = GameManager.instance.AudioManager.CurrentMusicCue;
      if (((bool) (Object) currentMusicCue ? currentMusicCue.name : "") != "Dirtmouth")
        timeToReach = 1f;
    }
    if ((Object) this.enterMusicSnapshot != (Object) null)
      this.enterMusicSnapshot.TransitionTo(timeToReach);
    if ((bool) (Object) this.enterMusicCue)
      GameManager.instance.AudioManager.ApplyMusicCue(this.enterMusicCue, 0.0f, 0.0f, false);
    this.fadeInRoutine = (Coroutine) null;
  }

  private void FadeOut()
  {
    if ((Object) this.exitMusicSnapshot != (Object) null)
      this.exitMusicSnapshot.TransitionTo(this.exitTransitionTime);
    if (!(bool) (Object) this.exitMusicCue)
      return;
    GameManager.instance.AudioManager.ApplyMusicCue(this.exitMusicCue, 0.0f, 0.0f, false);
  }
}
