// Decompiled with JetBrains decompiler
// Type: PlayAudioAndRecycle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class PlayAudioAndRecycle : MonoBehaviour
{
  public AudioSource audioSource;

  private void OnEnable() => this.audioSource.Play();

  private void Update()
  {
    if (this.audioSource.isPlaying)
      return;
    this.gameObject.Recycle();
  }
}
