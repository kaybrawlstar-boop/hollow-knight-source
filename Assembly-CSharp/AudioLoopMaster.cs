// Decompiled with JetBrains decompiler
// Type: AudioLoopMaster
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class AudioLoopMaster : MonoBehaviour
{
  private AudioSource audioSource;
  public AudioSource action;
  public AudioSource sub;
  public AudioSource mainAlt;
  public AudioSource tension;
  public AudioSource extra;
  private bool reset;
  private bool syncAction;
  private bool syncSub;
  private bool syncMainAlt;
  private bool syncTension;
  private bool syncExtra;

  private void Start() => this.audioSource = this.GetComponent<AudioSource>();

  private void Update()
  {
    float time = this.audioSource.time;
    if ((double) time >= 0.0 && (double) time <= 2.0 && !this.reset)
    {
      int timeSamples = this.audioSource.timeSamples;
      if (this.syncAction)
        this.action.timeSamples = timeSamples;
      if (this.syncSub)
        this.sub.timeSamples = timeSamples;
      if (this.syncMainAlt)
        this.mainAlt.timeSamples = timeSamples;
      if (this.syncTension)
        this.tension.timeSamples = timeSamples;
      if (this.syncExtra)
        this.extra.timeSamples = timeSamples;
      this.reset = true;
    }
    if ((double) time <= 1.0 || !this.reset)
      return;
    this.reset = false;
  }

  public void SetSyncAction(bool set) => this.syncAction = set;

  public void SetSyncSub(bool set) => this.syncSub = set;

  public void SetSyncMainAlt(bool set) => this.syncMainAlt = set;

  public void SetSyncTension(bool set) => this.syncTension = set;

  public void SetSyncExtra(bool set) => this.syncExtra = set;
}
