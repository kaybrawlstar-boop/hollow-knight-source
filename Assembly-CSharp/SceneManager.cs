// Decompiled with JetBrains decompiler
// Type: SceneManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using Modding;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
[Serializable]
public class SceneManager : MonoBehaviour
{
  [Space(6f)]
  [Tooltip("This denotes the type of this scene, mainly if it is a gameplay scene or not.")]
  public SceneType sceneType;
  [Header("Gameplay Scene Settings")]
  [Tooltip("The area of the map this scene belongs to.")]
  [Space(6f)]
  public MapZone mapZone;
  [Tooltip("Determines if this area is currently windy.")]
  public bool isWindy;
  [Tooltip("Determines if this level experiences tremors.")]
  public bool isTremorZone;
  [Tooltip("Set environment type on scene entry. 0 = Dust, 1 = Grass, 2 = Bone, 3 = Spa, 4 = Metal, 5 = No Effect, 6 = Wet")]
  public int environmentType;
  public int darknessLevel;
  public bool noLantern;
  [Header("Camera Color Correction Curves")]
  [Range(0.0f, 5f)]
  public float saturation;
  public bool ignorePlatformSaturationModifiers;
  public AnimationCurve redChannel;
  public AnimationCurve greenChannel;
  public AnimationCurve blueChannel;
  [Header("Ambient Light")]
  [Tooltip("The default ambient light colour for this scene.")]
  [Space(6f)]
  public Color defaultColor;
  [Tooltip("The intensity of the ambient light in this scene.")]
  [Range(0.0f, 1f)]
  public float defaultIntensity;
  [Header("Hero Light")]
  [Tooltip("Color of the hero's light gradient (not point lights)")]
  [Space(6f)]
  public Color heroLightColor;
  [Header("Scene Particles")]
  public bool noParticles;
  public MapZone overrideParticlesWith;
  [Header("Audio Snapshots")]
  [Space(6f)]
  [SerializeField]
  private AtmosCue atmosCue;
  [SerializeField]
  private MusicCue musicCue;
  [SerializeField]
  private MusicCue infectedMusicCue;
  [SerializeField]
  private AudioMixerSnapshot musicSnapshot;
  [SerializeField]
  private float musicDelayTime;
  [SerializeField]
  private float musicTransitionTime;
  public AudioMixerSnapshot atmosSnapshot;
  public AudioMixerSnapshot enviroSnapshot;
  public AudioMixerSnapshot actorSnapshot;
  public AudioMixerSnapshot shadeSnapshot;
  public float transitionTime;
  [Header("Scene Border")]
  [Space(6f)]
  public GameObject borderPrefab;
  [Header("Mapping")]
  [Space(6f)]
  public bool manualMapTrigger;
  [Header("Object Spawns")]
  [Space(6f)]
  public GameObject hollowShadeObject;
  public GameObject dreamgateObject;
  private GameManager gm;
  private GameCameras gc;
  private HeroController heroCtrl;
  private PlayerData pd;
  private float enviroTimer;
  private bool enviroSent;
  private bool heroInfoSent;
  private bool setSaturation;
  private bool isGameplayScene;
  public static float AmbientIntesityMix = 0.5f;
  private const float SwitchConstant = 0.17f;
  private const float SwitchConstantGG = 0.1466f;
  private const float RegularConstant = 0.1466f;
  private bool gameplayScene;

  private void Start()
  {
    try
    {
      this.orig_Start();
    }
    catch (NullReferenceException ex) when (!ModLoader.LoadState.HasFlag((Enum) ModLoader.ModLoadState.Preloaded))
    {
    }
  }

  public static void SetLighting(Color ambientLightColor, float ambientLightIntensity)
  {
    float num = Mathf.Lerp(1f, ambientLightIntensity, SceneManager.AmbientIntesityMix);
    RenderSettings.ambientLight = new Color(ambientLightColor.r * num, ambientLightColor.g * num, ambientLightColor.b * num, 1f);
    RenderSettings.ambientIntensity = 1f;
  }

  private void Update()
  {
    if (this.gameplayScene && !this.heroInfoSent && (UnityEngine.Object) this.heroCtrl != (UnityEngine.Object) null && ((UnityEngine.Object) this.heroCtrl.heroLight == (UnityEngine.Object) null || (UnityEngine.Object) this.heroCtrl.heroLight.material == (UnityEngine.Object) null))
    {
      this.heroCtrl.SetDarkness(this.darknessLevel);
      this.heroInfoSent = true;
    }
    this.orig_Update();
  }

  public int GetDarknessLevel() => this.darknessLevel;

  public void SetWindy(bool setting) => this.isWindy = setting;

  public float AdjustSaturation(float originalSaturation)
  {
    return this.ignorePlatformSaturationModifiers ? originalSaturation : SceneManager.AdjustSaturationForPlatform(originalSaturation, new MapZone?(this.mapZone));
  }

  public static float AdjustSaturationForPlatform(float originalSaturation, MapZone? mapZone = null)
  {
    if (Application.platform != RuntimePlatform.Switch)
      return originalSaturation + 0.1466f;
    if (mapZone.HasValue)
    {
      MapZone? nullable = mapZone;
      MapZone mapZone1 = MapZone.GODS_GLORY;
      if (nullable.GetValueOrDefault() == mapZone1 & nullable.HasValue)
        return originalSaturation + 0.1466f;
    }
    return originalSaturation + 0.17f;
  }

  private void PrintDebugInfo()
  {
    string str1 = "SM Setting Curves to " + "R: (";
    foreach (Keyframe key in this.redChannel.keys)
      str1 = $"{str1}{key.value.ToString()}, ";
    string str2 = str1 + ") G: (";
    foreach (Keyframe key in this.greenChannel.keys)
      str2 = $"{str2}{key.value.ToString()}, ";
    string str3 = str2 + " ) B: (";
    foreach (Keyframe key in this.blueChannel.keys)
      str3 = $"{str3}{key.value.ToString()}, ";
    Debug.Log((object) $"{str3}) S: {this.saturation.ToString()}");
  }

  private void DrawBlackBorders()
  {
    List<GameObject> borders = new List<GameObject>();
    GameObject gameObject1 = UnityEngine.Object.Instantiate<GameObject>(this.borderPrefab);
    gameObject1.transform.SetPosition2D(this.gm.sceneWidth + 10f, this.gm.sceneHeight / 2f);
    gameObject1.transform.localScale = (Vector3) new Vector2(20f, this.gm.sceneHeight + 40f);
    borders.Add(gameObject1);
    GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.borderPrefab);
    gameObject2.transform.SetPosition2D(-10f, this.gm.sceneHeight / 2f);
    gameObject2.transform.localScale = (Vector3) new Vector2(20f, this.gm.sceneHeight + 40f);
    borders.Add(gameObject2);
    GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(this.borderPrefab);
    gameObject3.transform.SetPosition2D(this.gm.sceneWidth / 2f, this.gm.sceneHeight + 10f);
    gameObject3.transform.localScale = (Vector3) new Vector2(40f + this.gm.sceneWidth, 20f);
    borders.Add(gameObject3);
    GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(this.borderPrefab);
    gameObject4.transform.SetPosition2D(this.gm.sceneWidth / 2f, -10f);
    gameObject4.transform.localScale = (Vector3) new Vector2(40f + this.gm.sceneWidth, 20f);
    borders.Add(gameObject4);
    ModHooks.OnDrawBlackBorders(borders);
    foreach (GameObject go in borders)
      UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, this.gameObject.scene);
  }

  private void AddSceneMapped()
  {
    if (this.pd.GetVariable<List<string>>("scenesVisited").Contains(this.gm.GetSceneNameString()) || this.manualMapTrigger || this.mapZone == MapZone.WHITE_PALACE || this.mapZone == MapZone.GODS_GLORY)
      return;
    this.pd.GetVariable<List<string>>("scenesVisited").Add(this.gm.GetSceneNameString());
  }

  public void UpdateSceneSettings(SceneManagerSettings sms)
  {
    this.mapZone = sms.mapZone;
    this.defaultColor = new Color(sms.defaultColor.r, sms.defaultColor.g, sms.defaultColor.b, sms.defaultColor.a);
    this.defaultIntensity = sms.defaultIntensity;
    this.saturation = sms.saturation;
    this.redChannel = new AnimationCurve(sms.redChannel.keys.Clone() as Keyframe[]);
    this.greenChannel = new AnimationCurve(sms.greenChannel.keys.Clone() as Keyframe[]);
    this.blueChannel = new AnimationCurve(sms.blueChannel.keys.Clone() as Keyframe[]);
    this.heroLightColor = new Color(sms.heroLightColor.r, sms.heroLightColor.g, sms.heroLightColor.b, sms.heroLightColor.a);
  }

  private void orig_Update()
  {
    if (!this.isGameplayScene)
      return;
    if ((double) this.enviroTimer < 0.25)
      this.enviroTimer += Time.deltaTime;
    else if (!this.enviroSent && (UnityEngine.Object) this.heroCtrl != (UnityEngine.Object) null)
    {
      this.heroCtrl.checkEnvironment();
      this.enviroSent = true;
    }
    if (!this.heroInfoSent && (UnityEngine.Object) this.heroCtrl != (UnityEngine.Object) null)
    {
      this.heroCtrl.heroLight.material.SetColor("_Color", Color.white);
      this.heroCtrl.SetDarkness(this.darknessLevel);
      this.heroInfoSent = true;
    }
    if (this.setSaturation)
      return;
    if ((double) this.AdjustSaturation(this.saturation) != (double) this.gc.colorCorrectionCurves.saturation)
      this.gc.colorCorrectionCurves.saturation = this.AdjustSaturation(this.saturation);
    this.setSaturation = true;
  }

  private void orig_Start()
  {
    this.gm = GameManager.instance;
    this.gc = GameCameras.instance;
    this.pd = PlayerData.instance;
    if (this.gm.IsGameplayScene())
    {
      this.isGameplayScene = true;
      this.heroCtrl = HeroController.instance;
    }
    else
      this.isGameplayScene = false;
    this.gc.colorCorrectionCurves.saturation = this.AdjustSaturation(this.saturation);
    this.gc.colorCorrectionCurves.redChannel = this.redChannel;
    this.gc.colorCorrectionCurves.greenChannel = this.greenChannel;
    this.gc.colorCorrectionCurves.blueChannel = this.blueChannel;
    this.gc.colorCorrectionCurves.UpdateParameters();
    this.gc.sceneColorManager.SaturationA = this.AdjustSaturation(this.saturation);
    this.gc.sceneColorManager.RedA = this.redChannel;
    this.gc.sceneColorManager.GreenA = this.greenChannel;
    this.gc.sceneColorManager.BlueA = this.blueChannel;
    SceneManager.SetLighting(this.defaultColor, this.defaultIntensity);
    this.gc.sceneColorManager.AmbientColorA = this.defaultColor;
    this.gc.sceneColorManager.AmbientIntensityA = this.defaultIntensity;
    if (this.isGameplayScene)
    {
      if ((UnityEngine.Object) this.heroCtrl != (UnityEngine.Object) null)
        this.heroCtrl.heroLight.color = this.heroLightColor;
      this.gc.sceneColorManager.HeroLightColorA = this.heroLightColor;
    }
    this.pd.SetIntSwappedArgs(this.environmentType, "environmentType");
    this.pd.SetIntSwappedArgs(this.environmentType, "environmentTypeDefault");
    if ((bool) (UnityEngine.Object) GameManager.instance)
    {
      GameManager.EnterSceneEvent temp = (GameManager.EnterSceneEvent) null;
      temp = (GameManager.EnterSceneEvent) (() =>
      {
        this.AddSceneMapped();
        GameManager.instance.OnFinishedEnteringScene -= temp;
      });
      GameManager.instance.OnFinishedEnteringScene += temp;
    }
    else
      this.AddSceneMapped();
    if ((UnityEngine.Object) this.atmosCue != (UnityEngine.Object) null)
      this.gm.AudioManager.ApplyAtmosCue(this.atmosCue, this.transitionTime);
    MusicCue musicCue = this.musicCue;
    if (this.gm.playerData.GetBool("crossroadsInfected") && (UnityEngine.Object) this.infectedMusicCue != (UnityEngine.Object) null)
      musicCue = this.infectedMusicCue;
    if ((UnityEngine.Object) musicCue != (UnityEngine.Object) null)
      this.gm.AudioManager.ApplyMusicCue(musicCue, this.musicDelayTime, this.musicTransitionTime, false);
    if ((UnityEngine.Object) this.musicSnapshot != (UnityEngine.Object) null)
      this.gm.AudioManager.ApplyMusicSnapshot(this.musicSnapshot, this.musicDelayTime, this.musicTransitionTime);
    if ((UnityEngine.Object) this.enviroSnapshot != (UnityEngine.Object) null)
      this.enviroSnapshot.TransitionTo(this.transitionTime);
    if ((UnityEngine.Object) this.actorSnapshot != (UnityEngine.Object) null)
      this.actorSnapshot.TransitionTo(this.transitionTime);
    if ((UnityEngine.Object) this.shadeSnapshot != (UnityEngine.Object) null)
      this.shadeSnapshot.TransitionTo(this.transitionTime);
    if (this.sceneType == SceneType.GAMEPLAY)
    {
      GameObject gameObjectWithTag = GameObject.FindGameObjectWithTag("Vignette");
      if ((bool) (UnityEngine.Object) gameObjectWithTag)
      {
        PlayMakerFSM fsm = FSMUtility.LocateFSM(gameObjectWithTag, "Darkness Control");
        if ((bool) (UnityEngine.Object) fsm)
          FSMUtility.SetInt(fsm, "Darkness Level", this.darknessLevel);
        if (!this.noLantern)
        {
          FSMUtility.LocateFSM(gameObjectWithTag, "Darkness Control").SendEvent("RESET");
        }
        else
        {
          FSMUtility.LocateFSM(gameObjectWithTag, "Darkness Control").SendEvent("SCENE RESET NO LANTERN");
          if ((UnityEngine.Object) this.heroCtrl != (UnityEngine.Object) null)
            this.heroCtrl.wieldingLantern = false;
        }
      }
    }
    if (this.isGameplayScene)
      this.DrawBlackBorders();
    if (this.pd.GetBool("soulLimited") && this.isGameplayScene && this.pd.GetString("shadeScene") == this.gameObject.scene.name)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.hollowShadeObject, new Vector3(this.pd.GetFloat("shadePositionX"), this.pd.GetFloat("shadePositionY"), 3f / 500f), Quaternion.identity);
      gameObject.transform.SetParent(this.transform, true);
      gameObject.transform.SetParent((Transform) null);
    }
    if (!this.isGameplayScene || !(this.pd.GetString("dreamGateScene") == this.gameObject.scene.name))
      return;
    GameObject gameObject1 = UnityEngine.Object.Instantiate<GameObject>(this.dreamgateObject, new Vector3(this.pd.GetFloat("dreamGateX"), this.pd.GetFloat("dreamGateY") - 1.429361f, -1f / 500f), Quaternion.identity);
    gameObject1.transform.SetParent(this.transform, true);
    gameObject1.transform.SetParent((Transform) null);
  }
}
