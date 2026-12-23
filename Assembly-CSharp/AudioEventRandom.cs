// Decompiled with JetBrains decompiler
// Type: AudioEventRandom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public struct AudioEventRandom
{
  public AudioClip[] Clips;
  public float PitchMin;
  public float PitchMax;
  public float Volume;

  public void Reset()
  {
    this.PitchMin = 0.75f;
    this.PitchMax = 1.25f;
    this.Volume = 1f;
  }

  public float SelectPitch()
  {
    return Mathf.Approximately(this.PitchMin, this.PitchMax) ? this.PitchMax : UnityEngine.Random.Range(this.PitchMin, this.PitchMax);
  }

  public void SpawnAndPlayOneShot(AudioSource prefab, Vector3 position)
  {
    if (this.Clips.Length == 0)
      return;
    AudioClip clip = this.Clips[UnityEngine.Random.Range(0, this.Clips.Length)];
    if ((UnityEngine.Object) clip == (UnityEngine.Object) null || (double) this.Volume < (double) Mathf.Epsilon || (UnityEngine.Object) prefab == (UnityEngine.Object) null)
      return;
    AudioSource audioSource = prefab.Spawn<AudioSource>(position);
    audioSource.volume = this.Volume;
    audioSource.pitch = this.SelectPitch();
    audioSource.PlayOneShot(clip);
  }
}
