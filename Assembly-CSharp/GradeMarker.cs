// Decompiled with JetBrains decompiler
// Type: GradeMarker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
[Serializable]
public class GradeMarker : MonoBehaviour
{
  public bool enableGrade = true;
  private bool activating;
  private bool deactivating;
  [Header("Range")]
  public float maxIntensityRadius;
  public float cutoffRadius;
  [Header("Target Color Grade")]
  [Range(0.0f, 5f)]
  public float saturation;
  public AnimationCurve redChannel;
  public AnimationCurve greenChannel;
  public AnimationCurve blueChannel;
  [Header("Target Scene Lighting")]
  [Range(0.0f, 1f)]
  public float ambientIntensity;
  public Color ambientColor;
  [Header("Target Hero Light")]
  public Color heroLightColor;
  private GameManager gm;
  private GameCameras gc;
  private HeroController hero;
  private SceneColorManager scm;
  private int updateEvery = 2;
  private Vector2 heading;
  private float sqrNear;
  private float sqrFar;
  private float sqrEffectRange;
  private float t;
  private float u;
  private float origMaxIntensityRadius;
  private float origCutoffRadius;
  private float startMaxIntensityRadius;
  private float startCutoffRadius;
  private float finalMaxIntensityRadius;
  private float finalCutoffRadius;
  private float shrunkPercentage = 30f;
  [HideInInspector]
  public float easeDuration = 1.5f;
  private float easeTimer = 2f;
  private IEnumerator startup;

  protected void OnEnable()
  {
    this.gm = GameManager.instance;
    if (!((UnityEngine.Object) this.gm != (UnityEngine.Object) null))
      return;
    this.gm.UnloadingLevel += new GameManager.UnloadLevel(this.OnUnloadingLevel);
  }

  protected void OnDisable()
  {
    if (!((UnityEngine.Object) this.gm != (UnityEngine.Object) null))
      return;
    this.gm.UnloadingLevel -= new GameManager.UnloadLevel(this.OnUnloadingLevel);
  }

  private void Start()
  {
    if (this.startup != null)
      this.StopCoroutine((IEnumerator) this.startup);
    this.startup = this.OnStart();
    this.StartCoroutine((IEnumerator) this.startup);
  }

  private void OnUnloadingLevel()
  {
    this.Deactivate();
    this.enabled = false;
  }

  public void SetStartSizeForTrigger()
  {
    this.origCutoffRadius = this.cutoffRadius;
    this.origMaxIntensityRadius = this.maxIntensityRadius;
    this.cutoffRadius = this.origCutoffRadius * (this.shrunkPercentage / 100f);
    this.maxIntensityRadius = this.origMaxIntensityRadius * (this.shrunkPercentage / 100f);
    this.startCutoffRadius = this.cutoffRadius;
    this.startMaxIntensityRadius = this.maxIntensityRadius;
  }

  public void Activate()
  {
    this.heading = (Vector2) (this.hero.transform.position - this.transform.position);
    this.sqrNear = this.maxIntensityRadius * this.maxIntensityRadius;
    this.sqrFar = this.cutoffRadius * this.cutoffRadius;
    this.sqrEffectRange = this.sqrFar - this.sqrNear;
    this.u = (this.heading.sqrMagnitude - this.sqrNear) / this.sqrEffectRange;
    this.t = Mathf.Clamp01(1f - this.u);
    this.scm.SaturationB = SceneManager.AdjustSaturationForPlatform(this.saturation);
    this.scm.RedB = this.redChannel;
    this.scm.GreenB = this.greenChannel;
    this.scm.BlueB = this.blueChannel;
    this.scm.AmbientColorB = this.ambientColor;
    this.scm.AmbientIntensityB = this.ambientIntensity;
    if (GameManager.instance.IsGameplayScene())
      this.scm.HeroLightColorB = this.heroLightColor;
    this.enableGrade = true;
    this.scm.MarkerActive(true);
  }

  public void Deactivate()
  {
    if (this.startup != null)
      this.StopCoroutine((IEnumerator) this.startup);
    this.startup = (IEnumerator) null;
    if ((UnityEngine.Object) this.scm == (UnityEngine.Object) null)
      this.enableGrade = false;
    else
      this.orig_Deactivate();
  }

  public void ActivateGradual()
  {
    this.startCutoffRadius = this.cutoffRadius;
    this.startMaxIntensityRadius = this.maxIntensityRadius;
    this.finalCutoffRadius = this.origCutoffRadius;
    this.finalMaxIntensityRadius = this.origMaxIntensityRadius;
    this.cutoffRadius = this.startCutoffRadius;
    this.maxIntensityRadius = this.startMaxIntensityRadius;
    this.Activate();
    this.activating = true;
    this.deactivating = false;
    this.easeTimer = 0.0f;
  }

  public void DeactivateGradual()
  {
    this.startCutoffRadius = this.cutoffRadius;
    this.startMaxIntensityRadius = this.maxIntensityRadius;
    this.finalCutoffRadius = this.cutoffRadius * (this.shrunkPercentage / 100f);
    this.finalMaxIntensityRadius = this.maxIntensityRadius * (this.shrunkPercentage / 100f);
    this.activating = false;
    this.deactivating = true;
    this.easeTimer = 0.0f;
  }

  private void Update()
  {
    if ((UnityEngine.Object) this.hero == (UnityEngine.Object) null)
      return;
    this.orig_Update();
  }

  private void UpdateLow()
  {
    if ((UnityEngine.Object) this.hero == (UnityEngine.Object) null)
      return;
    this.orig_UpdateLow();
  }

  private void orig_Start()
  {
    this.gc = GameCameras.instance;
    this.scm = this.gc.sceneColorManager;
    this.hero = HeroController.instance;
    if (!this.enableGrade)
      return;
    this.Activate();
  }

  private IEnumerator OnStart()
  {
    while ((UnityEngine.Object) HeroController.instance == (UnityEngine.Object) null)
      yield return (object) null;
    this.orig_Start();
  }

  private void orig_Update()
  {
    if (Time.frameCount % this.updateEvery == 0)
      this.UpdateLow();
    if ((double) this.easeTimer >= (double) this.easeDuration)
      return;
    this.easeTimer += Time.deltaTime;
    float t = this.easeTimer / this.easeDuration;
    this.maxIntensityRadius = Mathf.Lerp(this.startMaxIntensityRadius, this.finalMaxIntensityRadius, t);
    this.cutoffRadius = Mathf.Lerp(this.startCutoffRadius, this.finalCutoffRadius, t);
    if (this.activating)
    {
      if ((double) this.easeTimer >= (double) this.easeDuration)
        this.activating = false;
    }
    else if (this.deactivating && (double) this.easeTimer >= (double) this.easeDuration)
    {
      this.deactivating = false;
      this.enableGrade = false;
    }
    if ((double) this.easeTimer <= (double) this.easeDuration)
      return;
    this.easeTimer = this.easeDuration;
  }

  private void orig_UpdateLow()
  {
    this.heading = (Vector2) (this.hero.transform.position - this.transform.position);
    this.sqrNear = this.maxIntensityRadius * this.maxIntensityRadius;
    this.sqrFar = this.cutoffRadius * this.cutoffRadius;
    this.sqrEffectRange = this.sqrFar - this.sqrNear;
    this.u = (this.heading.sqrMagnitude - this.sqrNear) / this.sqrEffectRange;
    this.t = Mathf.Clamp01(1f - this.u);
    if (this.scm.startBufferActive)
    {
      this.scm.MarkerActive(true);
      this.scm.SetFactor(this.t);
    }
    else
    {
      int num1 = this.scm.markerActive ? 1 : 0;
      if ((double) this.u < 0.0)
      {
        this.scm.MarkerActive(false);
        this.scm.SetFactor(1f);
      }
      else if ((double) this.u < 1.1000000238418579)
      {
        this.scm.MarkerActive(true);
        this.scm.SetFactor(this.t);
      }
      else
      {
        this.scm.MarkerActive(false);
        this.scm.SetFactor(0.0f);
      }
      int num2 = this.scm.markerActive ? 1 : 0;
      if (num1 == num2)
        return;
      this.scm.UpdateScript();
    }
  }

  public void orig_Deactivate()
  {
    this.enableGrade = false;
    this.scm.SetFactor(0.0f);
  }
}
