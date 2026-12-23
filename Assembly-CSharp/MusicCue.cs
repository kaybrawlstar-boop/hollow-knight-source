// Decompiled with JetBrains decompiler
// Type: MusicCue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
[CreateAssetMenu(fileName = "MusicCue", menuName = "Hollow Knight/Music Cue", order = 1000)]
public class MusicCue : ScriptableObject
{
  [SerializeField]
  private string originalMusicEventName;
  [SerializeField]
  private int originalMusicTrackNumber;
  [SerializeField]
  private AudioMixerSnapshot snapshot;
  [SerializeField]
  [ArrayForEnum(typeof (MusicChannels))]
  private MusicCue.MusicChannelInfo[] channelInfos;
  [SerializeField]
  private MusicCue.Alternative[] alternatives;

  public string OriginalMusicEventName => this.originalMusicEventName;

  public int OriginalMusicTrackNumber => this.originalMusicTrackNumber;

  public AudioMixerSnapshot Snapshot => this.snapshot;

  public MusicCue.MusicChannelInfo GetChannelInfo(MusicChannels channel)
  {
    int index = (int) channel;
    return index < 0 || index >= this.channelInfos.Length ? (MusicCue.MusicChannelInfo) null : this.channelInfos[index];
  }

  public MusicCue ResolveAlternatives(PlayerData playerData)
  {
    if (this.alternatives != null)
    {
      for (int index = 0; index < this.alternatives.Length; ++index)
      {
        MusicCue.Alternative alternative = this.alternatives[index];
        if (playerData.GetBool(alternative.PlayerDataBoolKey))
        {
          MusicCue cue = alternative.Cue;
          return !((UnityEngine.Object) cue != (UnityEngine.Object) null) ? (MusicCue) null : cue.ResolveAlternatives(playerData);
        }
      }
    }
    return this;
  }

  [Serializable]
  public class MusicChannelInfo
  {
    [SerializeField]
    private AudioClip clip;
    [SerializeField]
    private MusicChannelSync sync;

    public AudioClip Clip => this.clip;

    public bool IsEnabled => (UnityEngine.Object) this.clip != (UnityEngine.Object) null;

    public bool IsSyncRequired
    {
      get
      {
        if (this.sync == MusicChannelSync.Implicit)
          return (UnityEngine.Object) this.clip != (UnityEngine.Object) null;
        return this.sync == MusicChannelSync.ExplicitOn;
      }
    }
  }

  [Serializable]
  public struct Alternative
  {
    public string PlayerDataBoolKey;
    public MusicCue Cue;
  }
}
