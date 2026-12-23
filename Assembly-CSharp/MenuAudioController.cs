// Decompiled with JetBrains decompiler
// Type: MenuAudioController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class MenuAudioController : MonoBehaviour
{
  private AudioSource audioSource;
  [Header("Sound Effects")]
  public AudioClip select;
  public AudioClip submit;
  public AudioClip cancel;
  public AudioClip slider;
  public AudioClip startGame;

  private void Awake() => this.audioSource = this.GetComponent<AudioSource>();

  private IEnumerator Start()
  {
    if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Pre_Menu_Intro")
    {
      float startVol = this.audioSource.volume;
      this.audioSource.volume = 0.0f;
      yield return (object) GameManager.instance.timeTool.TimeScaleIndependentWaitForSeconds(1f);
      this.audioSource.volume = startVol;
    }
  }

  public void PlaySelect()
  {
    if (!(bool) (Object) this.select)
      return;
    this.audioSource.PlayOneShot(this.select);
  }

  public void PlaySubmit()
  {
    if (!(bool) (Object) this.submit)
      return;
    this.audioSource.PlayOneShot(this.submit);
  }

  public void PlayCancel()
  {
    if (!(bool) (Object) this.cancel)
      return;
    this.audioSource.PlayOneShot(this.cancel);
  }

  public void PlaySlider()
  {
    if (!(bool) (Object) this.slider)
      return;
    this.audioSource.PlayOneShot(this.slider);
  }

  public void PlayStartGame()
  {
    if (!(bool) (Object) this.startGame)
      return;
    this.audioSource.PlayOneShot(this.startGame);
  }
}
