// Decompiled with JetBrains decompiler
// Type: AtmosCue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Audio;

#nullable disable
[CreateAssetMenu(fileName = "NewAtmosCue", menuName = "Hollow Knight/Atmos Cue", order = 1000)]
public class AtmosCue : ScriptableObject
{
  [SerializeField]
  private AudioMixerSnapshot snapshot;
  [SerializeField]
  [ArrayForEnum(typeof (AtmosChannels))]
  private bool[] isChannelEnabled;

  public AudioMixerSnapshot Snapshot => this.snapshot;

  public bool IsChannelEnabled(AtmosChannels channel)
  {
    int index = (int) channel;
    return index >= 0 && index < this.isChannelEnabled.Length && this.isChannelEnabled[index];
  }
}
