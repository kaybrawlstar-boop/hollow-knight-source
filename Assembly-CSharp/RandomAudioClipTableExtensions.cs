// Decompiled with JetBrains decompiler
// Type: RandomAudioClipTableExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class RandomAudioClipTableExtensions
{
  public static void PlayOneShot(this RandomAudioClipTable table, AudioSource audioSource)
  {
    if ((Object) table == (Object) null)
      return;
    table.PlayOneShotUnsafe(audioSource);
  }

  public static void SpawnAndPlayOneShot(
    this RandomAudioClipTable table,
    AudioSource prefab,
    Vector3 position)
  {
    if ((Object) table == (Object) null || (Object) prefab == (Object) null)
      return;
    AudioClip clip = table.SelectClip();
    if ((Object) clip == (Object) null)
      return;
    AudioSource audioSource = prefab.Spawn<AudioSource>();
    audioSource.transform.position = position;
    audioSource.pitch = table.SelectPitch();
    audioSource.volume = 1f;
    audioSource.PlayOneShot(clip);
  }
}
