// Decompiled with JetBrains decompiler
// Type: AutoRecycleSelf
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections;
using UnityEngine;

#nullable disable
public class AutoRecycleSelf : MonoBehaviour
{
  [Header("Trigger Event Type")]
  public AfterEvent afterEvent;
  [Header("Time Event Settings")]
  public float timeToWait;
  private AudioSource audioSource;
  private bool validAudioSource;
  private bool ApplicationIsQuitting;

  private void OnEnable()
  {
    if (this.afterEvent == AfterEvent.TIME)
    {
      if ((double) this.timeToWait <= 0.0)
        return;
      this.StartCoroutine((IEnumerator) this.StartTimer(this.timeToWait));
    }
    else if (this.afterEvent == AfterEvent.LEVEL_UNLOAD)
    {
      GameManager.instance.DestroyPersonalPools += new GameManager.DestroyPooledObjects(this.RecycleSelf);
    }
    else
    {
      if (this.afterEvent != AfterEvent.AUDIO_CLIP_END)
        return;
      this.audioSource = this.GetComponent<AudioSource>();
      if ((Object) this.audioSource == (Object) null)
      {
        Debug.LogError((object) (this.name + " requires an AudioSource to auto-recycle itself."));
        this.validAudioSource = false;
      }
      else
        this.validAudioSource = true;
    }
  }

  private void Update()
  {
    if (Time.frameCount % 20 != 0)
      return;
    this.Update20();
  }

  private void Update20()
  {
    if (!this.validAudioSource || this.audioSource.isPlaying)
      return;
    this.RecycleSelf();
  }

  private void OnDisable()
  {
    if (this.afterEvent != AfterEvent.LEVEL_UNLOAD || this.ApplicationIsQuitting)
      return;
    GameManager.instance.DestroyPersonalPools -= new GameManager.DestroyPooledObjects(this.RecycleSelf);
  }

  private void OnApplicationQuit() => this.ApplicationIsQuitting = true;

  private IEnumerator StartTimer(float wait)
  {
    yield return (object) new WaitForSeconds(wait);
    this.gameObject.Recycle();
  }

  private void RecycleSelf() => this.gameObject.Recycle();
}
