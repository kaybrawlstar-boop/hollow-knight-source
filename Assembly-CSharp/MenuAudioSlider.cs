// Decompiled with JetBrains decompiler
// Type: MenuAudioSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

#nullable disable
public class MenuAudioSlider : MonoBehaviour
{
  public Slider slider;
  public Text textUI;
  public AudioMixer masterMixer;
  public MenuAudioSlider.AudioSettingType audioSetting;
  private GameSettings gs;
  [SerializeField]
  private float value;

  private void Start()
  {
    this.gs = GameManager.instance.gameSettings;
    this.UpdateValue();
  }

  public void UpdateValue() => this.textUI.text = this.slider.value.ToString();

  public void RefreshValueFromSettings()
  {
    if (this.gs == null)
      this.gs = GameManager.instance.gameSettings;
    if (this.audioSetting == MenuAudioSlider.AudioSettingType.MasterVolume)
    {
      this.slider.value = this.gs.masterVolume;
      this.UpdateValue();
    }
    else if (this.audioSetting == MenuAudioSlider.AudioSettingType.MusicVolume)
    {
      this.slider.value = this.gs.musicVolume;
      this.UpdateValue();
    }
    else
    {
      if (this.audioSetting != MenuAudioSlider.AudioSettingType.SoundVolume)
        return;
      this.slider.value = this.gs.soundVolume;
      this.UpdateValue();
    }
  }

  public void UpdateTextValue(float value) => this.textUI.text = value.ToString();

  public void SetMasterLevel(float masterLevel)
  {
    this.masterMixer.SetFloat("MasterVolume", (double) masterLevel <= 9.0 ? this.GetVolumeLevel(masterLevel) : 0.0f);
    this.gs.masterVolume = masterLevel;
  }

  public void SetMusicLevel(float musicLevel)
  {
    this.masterMixer.SetFloat("MusicVolume", (double) musicLevel <= 9.0 ? this.GetVolumeLevel(musicLevel) : 0.0f);
    this.gs.musicVolume = musicLevel;
  }

  public void SetSoundLevel(float soundLevel)
  {
    this.masterMixer.SetFloat("SFXVolume", (double) soundLevel <= 9.0 ? this.GetVolumeLevel(soundLevel) : 0.0f);
    this.gs.soundVolume = soundLevel;
  }

  private float GetVolumeLevel(float x)
  {
    return (float) (-1.0199999809265137 * ((double) x * (double) x) + 17.5 * (double) x - 76.5999984741211);
  }

  public enum AudioSettingType
  {
    MasterVolume,
    MusicVolume,
    SoundVolume,
  }
}
