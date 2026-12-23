// Decompiled with JetBrains decompiler
// Type: tk2dUIAudioManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/UI/Core/tk2dUIAudioManager")]
public class tk2dUIAudioManager : MonoBehaviour
{
  private static tk2dUIAudioManager instance;
  private AudioSource audioSrc;

  public static tk2dUIAudioManager Instance
  {
    get
    {
      if ((UnityEngine.Object) tk2dUIAudioManager.instance == (UnityEngine.Object) null)
      {
        tk2dUIAudioManager.instance = UnityEngine.Object.FindObjectOfType((System.Type) typeof (tk2dUIAudioManager)) as tk2dUIAudioManager;
        if ((UnityEngine.Object) tk2dUIAudioManager.instance == (UnityEngine.Object) null)
          tk2dUIAudioManager.instance = new GameObject(nameof (tk2dUIAudioManager)).AddComponent<tk2dUIAudioManager>();
      }
      return tk2dUIAudioManager.instance;
    }
  }

  private void Awake()
  {
    if ((UnityEngine.Object) tk2dUIAudioManager.instance == (UnityEngine.Object) null)
      tk2dUIAudioManager.instance = this;
    else if ((UnityEngine.Object) tk2dUIAudioManager.instance != (UnityEngine.Object) this)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this);
      return;
    }
    this.Setup();
  }

  private void Setup()
  {
    if ((UnityEngine.Object) this.audioSrc == (UnityEngine.Object) null)
      this.audioSrc = this.gameObject.GetComponent<AudioSource>();
    if (!((UnityEngine.Object) this.audioSrc == (UnityEngine.Object) null))
      return;
    this.audioSrc = this.gameObject.AddComponent<AudioSource>();
    this.audioSrc.playOnAwake = false;
  }

  public void Play(AudioClip clip) => this.audioSrc.PlayOneShot(clip, AudioListener.volume);
}
