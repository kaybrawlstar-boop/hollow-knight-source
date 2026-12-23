// Decompiled with JetBrains decompiler
// Type: RandomAudioStart
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class RandomAudioStart : MonoBehaviour
{
  public AudioSource audioSource;
  public float timeMin;
  public float timeMax = 1f;
  private float time;
  private float timer;
  private bool started;

  private void Start()
  {
    this.time = Random.Range(this.timeMin, this.timeMax);
    if (!((Object) this.audioSource == (Object) null))
      return;
    this.audioSource = this.GetComponent<AudioSource>();
  }

  private void Update()
  {
    if (this.started)
      return;
    if ((double) this.timer >= (double) this.time)
    {
      this.audioSource.Play();
      this.started = true;
    }
    else
      this.timer += Time.deltaTime;
  }
}
