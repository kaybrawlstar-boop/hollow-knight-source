// Decompiled with JetBrains decompiler
// Type: RandomAudioClipTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "RandomAudioClipTable", menuName = "Hollow Knight/Random Audio Clip Table", order = 1000)]
public class RandomAudioClipTable : ScriptableObject
{
  [SerializeField]
  private RandomAudioClipTable.Option[] options;
  [SerializeField]
  private float pitchMin;
  [SerializeField]
  private float pitchMax;

  protected void Reset()
  {
    this.pitchMin = 1f;
    this.pitchMax = 1f;
  }

  public AudioClip SelectClip()
  {
    if (this.options.Length == 0)
      return (AudioClip) null;
    if (this.options.Length == 1)
      return this.options[0].Clip;
    float maxInclusive = 0.0f;
    for (int index = 0; index < this.options.Length; ++index)
    {
      RandomAudioClipTable.Option option = this.options[index];
      maxInclusive += option.Weight;
    }
    float num1 = UnityEngine.Random.Range(0.0f, maxInclusive);
    float num2 = 0.0f;
    for (int index = 0; index < this.options.Length - 1; ++index)
    {
      RandomAudioClipTable.Option option = this.options[index];
      num2 += option.Weight;
      if ((double) num1 < (double) num2)
        return option.Clip;
    }
    return this.options[this.options.Length - 1].Clip;
  }

  public float SelectPitch()
  {
    return Mathf.Approximately(this.pitchMin, this.pitchMax) ? this.pitchMax : UnityEngine.Random.Range(this.pitchMin, this.pitchMax);
  }

  public void PlayOneShotUnsafe(AudioSource audioSource)
  {
    if ((UnityEngine.Object) audioSource == (UnityEngine.Object) null)
      return;
    AudioClip clip = this.SelectClip();
    if ((UnityEngine.Object) clip == (UnityEngine.Object) null)
      return;
    audioSource.pitch = this.SelectPitch();
    audioSource.PlayOneShot(clip);
  }

  [Serializable]
  private struct Option
  {
    public AudioClip Clip;
    [Range(1f, 10f)]
    public float Weight;
  }
}
