// Decompiled with JetBrains decompiler
// Type: SetSceneAudio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Audio;

#nullable disable
public class SetSceneAudio : MonoBehaviour
{
  public AudioMixerSnapshot atmosSnapshot;
  public AudioMixerSnapshot enviroSnapshot;
  public AudioMixerSnapshot actorSnapshot;
  public float transitionTime;

  private void Start()
  {
    this.atmosSnapshot.TransitionTo(this.transitionTime);
    this.enviroSnapshot.TransitionTo(this.transitionTime);
    this.actorSnapshot.TransitionTo(this.transitionTime);
  }
}
