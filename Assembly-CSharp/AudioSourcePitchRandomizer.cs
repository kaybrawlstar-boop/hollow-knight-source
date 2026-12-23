// Decompiled with JetBrains decompiler
// Type: AudioSourcePitchRandomizer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (AudioSource))]
public class AudioSourcePitchRandomizer : MonoBehaviour
{
  [Header("Randomize Pitch")]
  [Range(0.75f, 1f)]
  public float pitchLower = 1f;
  [Range(1f, 1.25f)]
  public float pitchUpper = 1f;
  private AudioSource audioSource;

  private void Awake()
  {
    this.audioSource = this.GetComponent<AudioSource>();
    this.audioSource.pitch = Random.Range(this.pitchLower, this.pitchUpper);
  }
}
