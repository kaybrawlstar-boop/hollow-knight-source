// Decompiled with JetBrains decompiler
// Type: SpawnableAudioSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (AudioSource))]
public class SpawnableAudioSource : MonoBehaviour
{
  private AudioSource audioSource;
  private const int MinimumFrames = 5;
  private int framesPassed;

  private void Awake() => this.audioSource = this.GetComponent<AudioSource>();

  protected void OnEnable() => this.framesPassed = 0;

  protected void Update()
  {
    ++this.framesPassed;
    if (this.framesPassed <= 5 || this.audioSource.isPlaying)
      return;
    this.Recycle<SpawnableAudioSource>();
  }

  public void Stop() => this.audioSource.Stop();
}
