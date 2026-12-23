// Decompiled with JetBrains decompiler
// Type: SceneColorManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

#nullable disable
[RequireComponent(typeof (ColorCorrectionCurves))]
public class SceneColorManager : MonoBehaviour
{
  public float Factor;
  public float SaturationA = 1f;
  public AnimationCurve RedA = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public AnimationCurve GreenA = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public AnimationCurve BlueA = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public Color AmbientColorA = Color.white;
  public float AmbientIntensityA = 1f;
  public Color HeroLightColorA = Color.white;
  public float SaturationB = 1f;
  public AnimationCurve RedB = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public AnimationCurve GreenB = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public AnimationCurve BlueB = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public Color AmbientColorB = Color.white;
  public float AmbientIntensityB = 1f;
  public Color HeroLightColorB = Color.white;
  private List<Keyframe[]> RedPairedKeyframes;
  private List<Keyframe[]> GreenPairedKeyframes;
  private List<Keyframe[]> BluePairedKeyframes;
  private ColorCorrectionCurves CurvesScript;
  private const float PAIRING_DISTANCE = 0.01f;
  private const float TANGENT_DISTANCE = 0.0012f;
  private const float UPDATE_RATE = 1f;
  private bool gameplayScene;
  private HeroController hero;
  private GameManager gm;
  private static List<Keyframe> tempA;
  private static List<Keyframe> tempB;
  private static List<Keyframe> finalFramesList;
  private static List<Keyframe[]> simplePairList;
  private bool ChangesInEditor = true;
  private float LastFactor;
  private float LastSaturationA;
  private float LastSaturationB;
  private float LastAmbientIntensityA;
  private float LastAmbientIntensityB;
  private float startBufferDuration = 0.5f;

  public bool markerActive { get; private set; }

  public void SetFactor(float factor) => this.Factor = factor;

  public void SetSaturationA(float saturationA) => this.SaturationA = saturationA;

  public void SetSaturationB(float saturationB) => this.SaturationB = saturationB;

  public bool startBufferActive { get; private set; }

  public void GameInit()
  {
    this.CurvesScript = this.GetComponent<ColorCorrectionCurves>();
    SceneColorManager.tempA = new List<Keyframe>(128 /*0x80*/);
    SceneColorManager.tempB = new List<Keyframe>(128 /*0x80*/);
    SceneColorManager.finalFramesList = new List<Keyframe>(128 /*0x80*/);
    SceneColorManager.simplePairList = new List<Keyframe[]>(128 /*0x80*/);
    this.gm = GameManager.instance;
    this.gm.UnloadingLevel += new GameManager.UnloadLevel(this.OnLevelUnload);
    this.UpdateSceneType();
    this.LastFactor = this.Factor;
    this.LastSaturationA = this.SaturationA;
    this.LastSaturationB = this.SaturationB;
    this.LastAmbientIntensityA = this.AmbientIntensityA;
    this.LastAmbientIntensityB = this.AmbientIntensityB;
    this.PairCurvesKeyframes();
  }

  public void SceneInit()
  {
    this.UpdateSceneType();
    if (!this.gameplayScene)
    {
      this.Factor = 0.0f;
    }
    else
    {
      this.startBufferActive = true;
      this.markerActive = true;
      this.UpdateScript(true);
      this.Invoke("FinishBufferPeriod", this.startBufferDuration);
    }
  }

  private void Update()
  {
    if (!this.markerActive && !this.startBufferActive || (double) Time.frameCount % 1.0 != 0.0)
      return;
    this.UpdateScript();
  }

  private void OnLevelUnload()
  {
    this.Factor = 0.0f;
    this.markerActive = false;
  }

  private void OnDisable()
  {
    if (!((UnityEngine.Object) this.gm != (UnityEngine.Object) null))
      return;
    this.gm.UnloadingLevel -= new GameManager.UnloadLevel(this.OnLevelUnload);
  }

  public IEnumerator ForceRefresh()
  {
    this.UpdateScript();
    this.SetFactor(0.0002f);
    yield return (object) new WaitForSeconds(0.1f);
    this.UpdateScript();
  }

  private void FinishBufferPeriod()
  {
    this.UpdateScript(true);
    this.startBufferActive = false;
  }

  public void MarkerActive(bool active)
  {
    if (this.startBufferActive)
      return;
    this.markerActive = active;
  }

  public void UpdateScript(bool forceUpdate = false)
  {
    if ((UnityEngine.Object) this.CurvesScript == (UnityEngine.Object) null)
      this.GetComponent<ColorCorrectionCurves>();
    if (!this.PairedListsInitiated())
      this.PairCurvesKeyframes();
    if (this.ChangesInEditor)
    {
      this.PairCurvesKeyframes();
      this.UpdateScriptParameters();
      this.CurvesScript.UpdateParameters();
      this.ChangesInEditor = false;
    }
    else if (forceUpdate)
    {
      this.PairCurvesKeyframes();
      this.UpdateScriptParameters();
      this.CurvesScript.UpdateParameters();
    }
    else
    {
      if ((double) this.Factor == (double) this.LastFactor && (double) this.SaturationA == (double) this.LastSaturationA && (double) this.SaturationB == (double) this.LastSaturationB && (double) this.AmbientIntensityA == (double) this.LastAmbientIntensityA && (double) this.AmbientIntensityB == (double) this.LastAmbientIntensityB)
        return;
      this.UpdateScriptParameters();
      this.CurvesScript.UpdateParameters();
      this.LastFactor = this.Factor;
      this.LastSaturationA = this.SaturationA;
      this.LastSaturationB = this.SaturationB;
      this.LastAmbientIntensityA = this.AmbientIntensityA;
      this.LastAmbientIntensityB = this.AmbientIntensityB;
    }
  }

  private void EditorHasChanged()
  {
    this.ChangesInEditor = true;
    this.UpdateScript();
  }

  public static List<Keyframe[]> PairKeyframes(AnimationCurve curveA, AnimationCurve curveB)
  {
    if (curveA.length == curveB.length)
      return SceneColorManager.SimplePairKeyframes(curveA, curveB);
    List<Keyframe[]> keyframeArrayList = new List<Keyframe[]>();
    SceneColorManager.tempA.Clear();
    SceneColorManager.tempA.AddRange((IEnumerable<Keyframe>) curveA.keys);
    SceneColorManager.tempB.Clear();
    SceneColorManager.tempB.AddRange((IEnumerable<Keyframe>) curveB.keys);
    int index1 = 0;
    bool flag = false;
    Keyframe aKeyframe = SceneColorManager.tempA[index1];
    while (index1 < SceneColorManager.tempA.Count)
    {
      if (flag)
        aKeyframe = SceneColorManager.tempA[index1];
      int index2 = SceneColorManager.tempB.FindIndex((Predicate<Keyframe>) (bKeyframe => (double) Mathf.Abs(aKeyframe.time - bKeyframe.time) < 0.0099999997764825821));
      if (index2 >= 0)
      {
        Keyframe[] keyframeArray = new Keyframe[2]
        {
          SceneColorManager.tempA[index1],
          SceneColorManager.tempB[index2]
        };
        keyframeArrayList.Add(keyframeArray);
        SceneColorManager.tempA.RemoveAt(index1);
        SceneColorManager.tempB.RemoveAt(index2);
        flag = false;
      }
      else
      {
        ++index1;
        flag = true;
      }
    }
    for (int index3 = 0; index3 < SceneColorManager.tempA.Count; ++index3)
    {
      Keyframe pair = SceneColorManager.CreatePair(SceneColorManager.tempA[index3], curveB);
      keyframeArrayList.Add(new Keyframe[2]
      {
        SceneColorManager.tempA[index3],
        pair
      });
    }
    for (int index4 = 0; index4 < SceneColorManager.tempB.Count; ++index4)
    {
      Keyframe pair = SceneColorManager.CreatePair(SceneColorManager.tempB[index4], curveA);
      keyframeArrayList.Add(new Keyframe[2]
      {
        pair,
        SceneColorManager.tempB[index4]
      });
    }
    return keyframeArrayList;
  }

  private static List<Keyframe[]> SimplePairKeyframes(AnimationCurve curveA, AnimationCurve curveB)
  {
    if (curveA.length != curveB.length)
      throw new UnityException("Simple Pair cannot work with curves with different number of Keyframes.");
    List<Keyframe[]> keyframeArrayList = new List<Keyframe[]>();
    Keyframe[] keys1 = curveA.keys;
    Keyframe[] keys2 = curveB.keys;
    for (int index = 0; index < curveA.length; ++index)
      keyframeArrayList.Add(new Keyframe[2]
      {
        keys1[index],
        keys2[index]
      });
    return keyframeArrayList;
  }

  private static Keyframe CreatePair(Keyframe kf, AnimationCurve curve)
  {
    Keyframe pair = new Keyframe();
    pair.time = kf.time;
    pair.value = curve.Evaluate(kf.time);
    if ((double) kf.time >= 0.0012000000569969416)
    {
      float time = kf.time - 0.0012f;
      pair.inTangent = (float) (((double) curve.Evaluate(time) - (double) curve.Evaluate(kf.time)) / ((double) time - (double) kf.time));
    }
    if ((double) kf.time + 0.0012000000569969416 <= 1.0)
    {
      float time = kf.time + 0.0012f;
      pair.outTangent = (float) (((double) curve.Evaluate(time) - (double) curve.Evaluate(kf.time)) / ((double) time - (double) kf.time));
    }
    return pair;
  }

  public static AnimationCurve CreateCurveFromKeyframes(
    IList<Keyframe[]> keyframePairs,
    float factor)
  {
    SceneColorManager.finalFramesList.Clear();
    for (int index = 0; index < keyframePairs.Count; ++index)
    {
      Keyframe[] keyframePair = keyframePairs[index];
      SceneColorManager.finalFramesList.Add(SceneColorManager.AverageKeyframe(keyframePair[0], keyframePair[1], factor));
    }
    return new AnimationCurve(SceneColorManager.finalFramesList.ToArray());
  }

  public static Keyframe AverageKeyframe(Keyframe a, Keyframe b, float factor)
  {
    return new Keyframe()
    {
      time = (float) ((double) a.time * (1.0 - (double) factor) + (double) b.time * (double) factor),
      value = (float) ((double) a.value * (1.0 - (double) factor) + (double) b.value * (double) factor),
      inTangent = (float) ((double) a.inTangent * (1.0 - (double) factor) + (double) b.inTangent * (double) factor),
      outTangent = (float) ((double) a.outTangent * (1.0 - (double) factor) + (double) b.outTangent * (double) factor)
    };
  }

  private void PairCurvesKeyframes()
  {
    this.RedPairedKeyframes = SceneColorManager.PairKeyframes(this.RedA, this.RedB);
    this.GreenPairedKeyframes = SceneColorManager.PairKeyframes(this.GreenA, this.GreenB);
    this.BluePairedKeyframes = SceneColorManager.PairKeyframes(this.BlueA, this.BlueB);
  }

  private void UpdateScriptParameters()
  {
    if ((UnityEngine.Object) this.CurvesScript == (UnityEngine.Object) null)
      this.CurvesScript = this.GetComponent<ColorCorrectionCurves>();
    this.Factor = Mathf.Clamp01(this.Factor);
    this.SaturationA = Mathf.Clamp(this.SaturationA, 0.0f, 5f);
    this.SaturationB = Mathf.Clamp(this.SaturationB, 0.0f, 5f);
    this.CurvesScript.saturation = Mathf.Lerp(this.SaturationA, this.SaturationB, this.Factor);
    this.CurvesScript.redChannel = SceneColorManager.CreateCurveFromKeyframes((IList<Keyframe[]>) this.RedPairedKeyframes, this.Factor);
    this.CurvesScript.greenChannel = SceneColorManager.CreateCurveFromKeyframes((IList<Keyframe[]>) this.GreenPairedKeyframes, this.Factor);
    this.CurvesScript.blueChannel = SceneColorManager.CreateCurveFromKeyframes((IList<Keyframe[]>) this.BluePairedKeyframes, this.Factor);
    SceneManager.SetLighting(Color.Lerp(this.AmbientColorA, this.AmbientColorB, this.Factor), Mathf.Lerp(this.AmbientIntensityA, this.AmbientIntensityB, this.Factor));
    if (!this.gameplayScene)
      return;
    if ((UnityEngine.Object) this.hero == (UnityEngine.Object) null)
      this.hero = HeroController.instance;
    this.hero.heroLight.color = Color.Lerp(this.HeroLightColorA, this.HeroLightColorB, this.Factor);
  }

  private bool PairedListsInitiated()
  {
    return this.RedPairedKeyframes != null && this.GreenPairedKeyframes != null && this.BluePairedKeyframes != null;
  }

  private void UpdateSceneType()
  {
    if ((UnityEngine.Object) this.gm == (UnityEngine.Object) null)
      this.gm = GameManager.instance;
    if (this.gm.IsGameplayScene())
    {
      this.gameplayScene = true;
      if (!((UnityEngine.Object) this.hero == (UnityEngine.Object) null))
        return;
      this.hero = HeroController.instance;
    }
    else
      this.gameplayScene = false;
  }
}
