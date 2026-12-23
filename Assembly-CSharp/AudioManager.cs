// Decompiled with JetBrains decompiler
// Type: AudioManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
public class AudioManager : MonoBehaviour
{
  [SerializeField]
  [ArrayForEnum(typeof (AtmosChannels))]
  private AudioSource[] atmosSources;
  private AtmosCue currentAtmosCue;
  private IEnumerator applyAtmosCueRoutine;
  [SerializeField]
  private AudioLoopMaster audioLoopMaster;
  [SerializeField]
  [ArrayForEnum(typeof (MusicChannels))]
  private AudioSource[] musicSources;
  private MusicCue currentMusicCue;
  private IEnumerator applyMusicCueRoutine;
  private IEnumerator applyMusicSnapshotRoutine;

  public MusicCue CurrentMusicCue => this.currentMusicCue;

  protected void Start()
  {
  }

  public void ApplyAtmosCue(AtmosCue atmosCue, float transitionTime)
  {
    if ((Object) atmosCue == (Object) null)
    {
      Debug.LogError((object) "Unable to apply null AtmosCue");
    }
    else
    {
      if (this.applyAtmosCueRoutine != null)
      {
        this.StopCoroutine((IEnumerator) this.applyAtmosCueRoutine);
        this.applyAtmosCueRoutine = (IEnumerator) null;
      }
      this.StartCoroutine((IEnumerator) (this.applyAtmosCueRoutine = this.BeginApplyAtmosCue(atmosCue, transitionTime)));
    }
  }

  protected IEnumerator BeginApplyAtmosCue(AtmosCue atmosCue, float transitionTime)
  {
    this.currentAtmosCue = atmosCue;
    atmosCue.Snapshot.TransitionTo(transitionTime);
    for (int channel = 0; channel < this.atmosSources.Length; ++channel)
    {
      if (atmosCue.IsChannelEnabled((AtmosChannels) channel))
      {
        AudioSource atmosSource = this.atmosSources[channel];
        if (!atmosSource.isPlaying)
          atmosSource.Play();
      }
    }
    yield return (object) new WaitForSecondsRealtime(transitionTime);
    for (int channel = 0; channel < this.atmosSources.Length; ++channel)
    {
      if (!atmosCue.IsChannelEnabled((AtmosChannels) channel))
      {
        AudioSource atmosSource = this.atmosSources[channel];
        if (atmosSource.isPlaying)
          atmosSource.Stop();
      }
    }
  }

  public void ApplyMusicCue(
    MusicCue musicCue,
    float delayTime,
    float transitionTime,
    bool applySnapshot)
  {
    if ((Object) musicCue == (Object) null)
    {
      Debug.LogError((object) "Unable to apply null MusicCue");
    }
    else
    {
      GameManager unsafeInstance = GameManager.UnsafeInstance;
      if ((Object) unsafeInstance != (Object) null)
      {
        PlayerData playerData = unsafeInstance.playerData;
        if (playerData != null)
        {
          MusicCue musicCue1 = musicCue;
          musicCue = musicCue.ResolveAlternatives(playerData);
          int num = (Object) musicCue != (Object) musicCue1 ? 1 : 0;
        }
      }
      if ((Object) this.currentMusicCue == (Object) musicCue)
        return;
      if (this.applyMusicCueRoutine != null)
      {
        this.StopCoroutine((IEnumerator) this.applyMusicCueRoutine);
        this.applyMusicCueRoutine = (IEnumerator) null;
      }
      this.StartCoroutine((IEnumerator) (this.applyMusicCueRoutine = this.BeginApplyMusicCue(musicCue, delayTime, transitionTime, applySnapshot)));
    }
  }

  protected IEnumerator BeginApplyMusicCue(
    MusicCue musicCue,
    float delayTime,
    float transitionTime,
    bool applySnapshot)
  {
    this.currentMusicCue = musicCue;
    yield return (object) new WaitForSecondsRealtime(delayTime);
    for (int index = 0; index < this.musicSources.Length; ++index)
    {
      AudioSource musicSource = this.musicSources[index];
      musicSource.Stop();
      musicSource.clip = (AudioClip) null;
    }
    for (int index = 0; index < this.musicSources.Length; ++index)
    {
      AudioSource musicSource = this.musicSources[index];
      MusicCue.MusicChannelInfo channelInfo = musicCue.GetChannelInfo((MusicChannels) index);
      if (channelInfo != null && channelInfo.IsEnabled)
      {
        if ((Object) musicSource.clip != (Object) channelInfo.Clip)
          musicSource.clip = channelInfo.Clip;
        musicSource.volume = 1f;
        musicSource.Play();
      }
      this.UpdateMusicSync((MusicChannels) index, channelInfo != null && channelInfo.IsSyncRequired);
    }
    yield return (object) new WaitForSecondsRealtime(transitionTime);
    for (int channel = 0; channel < this.musicSources.Length; ++channel)
    {
      MusicCue.MusicChannelInfo channelInfo = musicCue.GetChannelInfo((MusicChannels) channel);
      if (channelInfo == null || !channelInfo.IsEnabled)
      {
        AudioSource musicSource = this.musicSources[channel];
        if (musicSource.isPlaying)
        {
          musicSource.clip = (AudioClip) null;
          musicSource.Stop();
        }
      }
    }
  }

  private void UpdateMusicSync(MusicChannels musicChannel, bool isSyncRequired)
  {
    switch (musicChannel)
    {
      case MusicChannels.MainAlt:
        this.audioLoopMaster.SetSyncMainAlt(isSyncRequired);
        break;
      case MusicChannels.Action:
        this.audioLoopMaster.SetSyncAction(isSyncRequired);
        break;
      case MusicChannels.Sub:
        this.audioLoopMaster.SetSyncSub(isSyncRequired);
        break;
      case MusicChannels.Tension:
        this.audioLoopMaster.SetSyncTension(isSyncRequired);
        break;
      case MusicChannels.Extra:
        this.audioLoopMaster.SetSyncExtra(isSyncRequired);
        break;
    }
  }

  public void ApplyMusicSnapshot(
    AudioMixerSnapshot snapshot,
    float delayTime,
    float transitionTime)
  {
    if (this.applyMusicSnapshotRoutine != null)
    {
      this.StopCoroutine((IEnumerator) this.applyMusicSnapshotRoutine);
      this.applyMusicSnapshotRoutine = (IEnumerator) null;
    }
    if (!((Object) snapshot != (Object) null))
      return;
    this.StartCoroutine((IEnumerator) (this.applyMusicSnapshotRoutine = this.BeginApplyMusicSnapshot(snapshot, delayTime, transitionTime)));
  }

  protected IEnumerator BeginApplyMusicSnapshot(
    AudioMixerSnapshot snapshot,
    float delayTime,
    float transitionTime)
  {
    if ((double) delayTime > (double) Mathf.Epsilon)
      yield return (object) new WaitForSecondsRealtime(delayTime);
    if ((Object) snapshot != (Object) null)
      snapshot.TransitionTo(transitionTime);
  }
}
