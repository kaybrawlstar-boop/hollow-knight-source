// Decompiled with JetBrains decompiler
// Type: MenuStyles
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;

#nullable disable
public class MenuStyles : MonoBehaviour
{
  public static MenuStyles Instance;
  public MenuStyles.MenuStyle[] styles;
  [Space]
  public MenuStyles.StyleSettings StyleDefault;
  public MenuStyles.StyleSettingsPlatform[] StylePlatforms;
  private MenuStyles.StyleSettings currentSettings;
  [Space]
  public SpriteRenderer blackSolid;
  public float fadeTime = 0.25f;
  private Coroutine fadeRoutine;
  public MenuStyleTitle title;
  private bool subscribed;

  public int CurrentStyle => this.currentSettings.styleIndex;

  private void Awake() => MenuStyles.Instance = this;

  private void Start()
  {
    this.currentSettings = this.StyleDefault;
    foreach (MenuStyles.StyleSettingsPlatform stylePlatform in this.StylePlatforms)
    {
      if (Application.platform == stylePlatform.platform)
      {
        this.currentSettings = stylePlatform.settings;
        break;
      }
    }
    this.LoadStyle(true, false);
    if (Platform.Current.AreAchievementsFetched)
    {
      this.UnlockFromAchievements();
    }
    else
    {
      Platform.AchievementsFetched += new Platform.AchievementsFetchedDelegate(this.UnlockFromAchievements);
      this.subscribed = true;
    }
  }

  public void LoadStyle(bool force, bool fade)
  {
    bool flag = false;
    if (Platform.Current.SharedData.HasKey("lastVersion") && Platform.Current.SharedData.GetString("lastVersion", "0.0.0.0") == this.currentSettings.autoChangeVersion)
    {
      int num = Platform.Current.EncryptedSharedData.GetInt("menuStyle", this.currentSettings.styleIndex);
      if (this.currentSettings.styleIndex != num)
      {
        this.currentSettings.styleIndex = num;
        flag = true;
      }
    }
    string key = "unlockedMenuStyle";
    if (Platform.Current.SharedData.HasKey(key))
    {
      string str = Platform.Current.SharedData.GetString(key, "");
      Platform.Current.SharedData.DeleteKey(key);
      for (int index = 0; index < this.styles.Length; ++index)
      {
        if (this.styles[index].unlockKey == str && this.styles[index].IsAvailable)
        {
          int num = index;
          if (this.currentSettings.styleIndex != num)
          {
            this.currentSettings.styleIndex = num;
            flag = true;
            break;
          }
          break;
        }
      }
    }
    if (!(flag | force))
      return;
    this.SetStyle(this.currentSettings.styleIndex, fade);
  }

  private void OnDestroy()
  {
    if (!this.subscribed)
      return;
    Platform.AchievementsFetched -= new Platform.AchievementsFetchedDelegate(this.UnlockFromAchievements);
  }

  public void SetStyle(int index, bool fade, bool save = true)
  {
    if (index < 0 || index >= this.styles.Length)
    {
      Debug.LogError((object) $"Menu Style \"{index.ToString()}\" is out of bounds.");
    }
    else
    {
      if (this.fadeRoutine != null)
        this.StopCoroutine(this.fadeRoutine);
      this.fadeRoutine = this.StartCoroutine((IEnumerator) this.SwitchStyle(index, fade, this.currentSettings.styleIndex));
      this.currentSettings.styleIndex = index;
      if (!save)
        return;
      Platform.Current.SharedData.SetString("lastVersion", this.currentSettings.autoChangeVersion);
      Platform.Current.EncryptedSharedData.SetInt("menuStyle", this.currentSettings.styleIndex);
      Platform.Current.SharedData.Save();
      Platform.Current.EncryptedSharedData.Save();
    }
  }

  private IEnumerator SwitchStyle(int index, bool fade, int oldIndex)
  {
    yield return (object) null;
    if ((bool) (UnityEngine.Object) this.styles[index].musicSnapshot)
      GameManager.instance.AudioManager.ApplyMusicSnapshot(this.styles[index].musicSnapshot, 0.0f, fade ? this.fadeTime * 2f : 0.0f);
    AudioSource[] componentsInChildren1 = this.styles[oldIndex].styleObject.GetComponentsInChildren<AudioSource>();
    this.styles[oldIndex].SetInitialAudioVolumes(componentsInChildren1);
    yield return (object) this.StartCoroutine((IEnumerator) this.Fade(oldIndex, MenuStyles.FadeType.Down, fade, componentsInChildren1));
    this.UpdateTitle();
    for (int index1 = 0; index1 < this.styles.Length; ++index1)
      this.styles[index1].styleObject.SetActive(index == index1);
    GameCameras instance = GameCameras.instance;
    if ((bool) (UnityEngine.Object) instance && (bool) (UnityEngine.Object) instance.colorCorrectionCurves)
    {
      MenuStyles.MenuStyle.CameraCurves cameraColorCorrection = this.styles[index].cameraColorCorrection;
      instance.colorCorrectionCurves.saturation = cameraColorCorrection.saturation;
      instance.colorCorrectionCurves.redChannel = cameraColorCorrection.redChannel;
      instance.colorCorrectionCurves.greenChannel = cameraColorCorrection.greenChannel;
      instance.colorCorrectionCurves.blueChannel = cameraColorCorrection.blueChannel;
    }
    AudioSource[] componentsInChildren2 = this.styles[index].styleObject.GetComponentsInChildren<AudioSource>();
    this.styles[index].SetInitialAudioVolumes(componentsInChildren2);
    yield return (object) this.StartCoroutine((IEnumerator) this.Fade(index, MenuStyles.FadeType.Up, fade, componentsInChildren2));
    this.fadeRoutine = (Coroutine) null;
  }

  private IEnumerator Fade(
    int styleIndex,
    MenuStyles.FadeType fadeType,
    bool fade,
    AudioSource[] audioSources)
  {
    float toAlpha = fadeType == MenuStyles.FadeType.Down ? 1f : 0.0f;
    if ((bool) (UnityEngine.Object) this.blackSolid)
    {
      Color color = this.blackSolid.color;
      float startAlpha = color.a;
      if (fade)
      {
        for (float elapsed = 0.0f; (double) elapsed < (double) this.fadeTime; elapsed += Time.deltaTime)
        {
          float t = elapsed / this.fadeTime;
          color.a = Mathf.Lerp(startAlpha, toAlpha, t);
          this.blackSolid.color = color;
          for (int index = 0; index < audioSources.Length; ++index)
          {
            float initialAudioVolume = this.styles[styleIndex].initialAudioVolumes[index];
            audioSources[index].volume = fadeType != MenuStyles.FadeType.Down ? Mathf.Lerp(0.0f, initialAudioVolume, t) : Mathf.Lerp(initialAudioVolume, 0.0f, t);
          }
          yield return (object) null;
        }
        for (int index = 0; index < audioSources.Length; ++index)
        {
          float initialAudioVolume = this.styles[styleIndex].initialAudioVolumes[index];
          audioSources[index].volume = fadeType != MenuStyles.FadeType.Down ? initialAudioVolume : 0.0f;
        }
      }
      color.a = toAlpha;
      this.blackSolid.color = color;
      color = new Color();
    }
  }

  public void StopAudio()
  {
    this.StartCoroutine((IEnumerator) this.FadeOutAudio(this.styles[this.currentSettings.styleIndex].styleObject.GetComponentsInChildren<AudioSource>()));
  }

  private IEnumerator FadeOutAudio(AudioSource[] audioSources)
  {
    for (float elapsed = 0.0f; (double) elapsed <= (double) this.fadeTime; elapsed += Time.deltaTime)
    {
      foreach (AudioSource audioSource in audioSources)
        audioSource.volume = Mathf.Lerp(0.0f, 1f, elapsed / this.fadeTime);
      yield return (object) null;
    }
    foreach (AudioSource audioSource in audioSources)
      audioSource.volume = 0.0f;
  }

  public void UnlockFromAchievements()
  {
    foreach (MenuStyles.MenuStyle style in this.styles)
    {
      if (!style.IsAvailable && style.achievementKeys.Length != 0)
      {
        foreach (string achievementKey in style.achievementKeys)
        {
          if (Platform.Current.IsAchievementUnlocked(achievementKey).GetValueOrDefault())
          {
            style.enabled = true;
            Platform.Current.EncryptedSharedData.SetInt(style.unlockKey, 1);
            Debug.Log((object) $"Unlocked menu style: {style.displayName} with achievement: {achievementKey}");
            break;
          }
        }
      }
    }
  }

  public void UpdateTitle()
  {
    if (!(bool) (UnityEngine.Object) this.title)
      return;
    this.title.SetTitle(this.styles[this.CurrentStyle].titleIndex);
  }

  [Serializable]
  public class MenuStyle
  {
    public bool enabled = true;
    public string displayName = "Untitled Style";
    public GameObject styleObject;
    public MenuStyles.MenuStyle.CameraCurves cameraColorCorrection;
    [FormerlySerializedAs("snapshot")]
    public AudioMixerSnapshot musicSnapshot;
    public int titleIndex = -1;
    public string unlockKey = "";
    public string[] achievementKeys;
    [HideInInspector]
    public float[] initialAudioVolumes;

    public bool IsAvailable
    {
      get
      {
        if (this.unlockKey == "" || (bool) (UnityEngine.Object) GameManager.instance && GameManager.instance.gameConfig.unlockAllMenuStyles)
          return this.enabled;
        return this.enabled && Platform.Current.EncryptedSharedData.GetInt(this.unlockKey, 0) == 1;
      }
    }

    public void SetInitialAudioVolumes(AudioSource[] sources)
    {
      if (this.initialAudioVolumes != null && this.initialAudioVolumes.Length != 0)
        return;
      this.initialAudioVolumes = new float[sources.Length];
      for (int index = 0; index < this.initialAudioVolumes.Length; ++index)
        this.initialAudioVolumes[index] = sources[index].volume;
    }

    [Serializable]
    public class CameraCurves
    {
      [Range(0.0f, 5f)]
      public float saturation = 1f;
      public AnimationCurve redChannel = new AnimationCurve(new Keyframe[2]
      {
        new Keyframe(0.0f, 0.0f),
        new Keyframe(1f, 1f)
      });
      public AnimationCurve greenChannel = new AnimationCurve(new Keyframe[2]
      {
        new Keyframe(0.0f, 0.0f),
        new Keyframe(1f, 1f)
      });
      public AnimationCurve blueChannel = new AnimationCurve(new Keyframe[2]
      {
        new Keyframe(0.0f, 0.0f),
        new Keyframe(1f, 1f)
      });
    }
  }

  [Serializable]
  public struct StyleSettings
  {
    public int styleIndex;
    public string autoChangeVersion;
  }

  [Serializable]
  public struct StyleSettingsPlatform
  {
    public RuntimePlatform platform;
    public MenuStyles.StyleSettings settings;
  }

  private enum FadeType
  {
    Up,
    Down,
  }
}
