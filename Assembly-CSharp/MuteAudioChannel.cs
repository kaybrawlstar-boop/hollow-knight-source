// Decompiled with JetBrains decompiler
// Type: MuteAudioChannel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Audio;

#nullable disable
public class MuteAudioChannel : MonoBehaviour
{
  public AudioMixer mixer;
  public string exposedProperty = "volActors";
  private float initialVolume;

  public float Volume
  {
    get
    {
      float dB = 0.0f;
      if ((bool) (Object) this.mixer)
        this.mixer.GetFloat(this.exposedProperty, out dB);
      return this.DecibelToLinear(dB);
    }
    set
    {
      if (!(bool) (Object) this.mixer)
        return;
      this.mixer.SetFloat(this.exposedProperty, this.LinearToDecibel(value));
    }
  }

  private void OnEnable()
  {
    if (!(bool) (Object) this.mixer)
      return;
    this.initialVolume = this.Volume;
    this.Volume = 0.0f;
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.mixer)
      return;
    this.Volume = this.initialVolume;
  }

  private float LinearToDecibel(float linear)
  {
    return (double) linear == 0.0 ? -144f : 20f * Mathf.Log10(linear);
  }

  private float DecibelToLinear(float dB) => Mathf.Pow(10f, dB / 20f);
}
