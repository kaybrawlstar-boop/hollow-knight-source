// Decompiled with JetBrains decompiler
// Type: GradeOverride
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class GradeOverride : MonoBehaviour
{
  [Header("Overriding Color Grade")]
  [Range(0.0f, 5f)]
  public float saturation;
  public AnimationCurve redChannel;
  public AnimationCurve greenChannel;
  public AnimationCurve blueChannel;
  [Header("Overriding Scene Lighting")]
  [Range(0.0f, 1f)]
  public float ambientIntensity;
  public Color ambientColor;
  [Header("Overriding Hero Light")]
  public Color heroLightColor;
  private float o_saturation;
  private AnimationCurve o_redChannel;
  private AnimationCurve o_greenChannel;
  private AnimationCurve o_blueChannel;
  private float o_ambientIntensity;
  private Color o_ambientColor;
  private Color o_heroLightColor;
  private GameCameras gc;
  private HeroController hero;
  private SceneColorManager scm;

  private void Start()
  {
    this.gc = GameCameras.instance;
    this.hero = HeroController.instance;
  }

  private void OnEnable() => this.Invoke("Activate", 0.1f);

  private void OnDisable() => this.Deactivate();

  public void Activate()
  {
    this.gc = GameCameras.instance;
    this.scm = this.gc.sceneColorManager;
    this.hero = HeroController.instance;
    this.o_saturation = this.scm.SaturationA;
    this.o_redChannel = this.scm.RedA;
    this.o_greenChannel = this.scm.GreenA;
    this.o_blueChannel = this.scm.BlueA;
    this.o_ambientIntensity = this.scm.AmbientIntensityA;
    this.o_ambientColor = this.scm.AmbientColorA;
    this.scm.SaturationA = SceneManager.AdjustSaturationForPlatform(this.saturation);
    this.scm.RedA = this.redChannel;
    this.scm.GreenA = this.greenChannel;
    this.scm.BlueA = this.blueChannel;
    this.scm.AmbientColorA = this.ambientColor;
    this.scm.AmbientIntensityA = this.ambientIntensity;
    SceneManager.SetLighting(this.ambientColor, this.ambientIntensity);
    if (GameManager.instance.IsGameplayScene())
    {
      this.o_heroLightColor = this.scm.HeroLightColorA;
      this.scm.HeroLightColorA = this.heroLightColor;
    }
    this.scm.MarkerActive(true);
    this.StartCoroutine((IEnumerator) this.scm.ForceRefresh());
  }

  public void Deactivate()
  {
    this.scm.SaturationA = this.o_saturation;
    this.scm.RedA = this.o_redChannel;
    this.scm.GreenA = this.o_greenChannel;
    this.scm.BlueA = this.o_blueChannel;
    this.scm.AmbientColorA = this.o_ambientColor;
    this.scm.AmbientIntensityA = this.o_ambientIntensity;
    SceneManager.SetLighting(this.o_ambientColor, this.o_ambientIntensity);
    if (!((Object) GameManager.instance != (Object) null) || !GameManager.instance.IsGameplayScene())
      return;
    this.scm.HeroLightColorA = this.o_heroLightColor;
  }
}
