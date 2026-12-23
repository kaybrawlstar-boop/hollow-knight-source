// Decompiled with JetBrains decompiler
// Type: ColorCurvesManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

#nullable disable
[RequireComponent(typeof (ColorCorrectionCurves))]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Color Adjustments/Dynamic Color Correction (Curves, Saturation)")]
public class ColorCurvesManager : MonoBehaviour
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
  private List<Keyframe[]> DepthRedPairedKeyframes;
  private List<Keyframe[]> DepthGreenPairedKeyframes;
  private List<Keyframe[]> DepthBluePairedKeyframes;
  private List<Keyframe[]> ZCurvePairedKeyframes;
  private ColorCorrectionCurves CurvesScript;
  private const float PAIRING_DISTANCE = 0.01f;
  private const float TANGENT_DISTANCE = 0.0012f;
  private bool ChangesInEditor = true;
  private float LastFactor;
  private float LastSaturationA;
  private float LastSaturationB;

  public void SetFactor(float factor) => this.Factor = factor;

  public void SetSaturationA(float saturationA) => this.SaturationA = saturationA;

  public void SetSaturationB(float saturationB) => this.SaturationB = saturationB;

  private void Start()
  {
    this.LastFactor = this.Factor;
    this.LastSaturationA = this.SaturationA;
    this.LastSaturationB = this.SaturationB;
    this.CurvesScript = this.GetComponent<ColorCorrectionCurves>();
    this.PairCurvesKeyframes();
  }

  private void Update() => this.UpdateScript();

  private void UpdateScript()
  {
    if (!this.PairedListsInitiated())
      this.PairCurvesKeyframes();
    if (this.ChangesInEditor)
    {
      this.PairCurvesKeyframes();
      this.UpdateScriptParameters();
      this.CurvesScript.UpdateParameters();
      this.ChangesInEditor = false;
    }
    else
    {
      if ((double) this.Factor == (double) this.LastFactor && (double) this.SaturationA == (double) this.LastSaturationA && (double) this.SaturationB == (double) this.LastSaturationB)
        return;
      this.UpdateScriptParameters();
      this.CurvesScript.UpdateParameters();
      this.LastFactor = this.Factor;
      this.LastSaturationA = this.SaturationA;
      this.LastSaturationB = this.SaturationB;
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
      return ColorCurvesManager.SimplePairKeyframes(curveA, curveB);
    List<Keyframe[]> keyframeArrayList = new List<Keyframe[]>();
    List<Keyframe> keyframeList1 = new List<Keyframe>();
    List<Keyframe> keyframeList2 = new List<Keyframe>();
    keyframeList1.AddRange((IEnumerable<Keyframe>) curveA.keys);
    keyframeList2.AddRange((IEnumerable<Keyframe>) curveB.keys);
    int index1 = 0;
    while (index1 < keyframeList1.Count)
    {
      Keyframe aKeyframe = keyframeList1[index1];
      int index2 = keyframeList2.FindIndex((Predicate<Keyframe>) (bKeyframe => (double) Mathf.Abs(aKeyframe.time - bKeyframe.time) < 0.0099999997764825821));
      if (index2 >= 0)
      {
        Keyframe[] keyframeArray = new Keyframe[2]
        {
          keyframeList1[index1],
          keyframeList2[index2]
        };
        keyframeArrayList.Add(keyframeArray);
        keyframeList1.RemoveAt(index1);
        keyframeList2.RemoveAt(index2);
      }
      else
        ++index1;
    }
    foreach (Keyframe kf in keyframeList1)
    {
      Keyframe pair = ColorCurvesManager.CreatePair(kf, curveB);
      keyframeArrayList.Add(new Keyframe[2]{ kf, pair });
    }
    foreach (Keyframe kf in keyframeList2)
    {
      Keyframe pair = ColorCurvesManager.CreatePair(kf, curveA);
      keyframeArrayList.Add(new Keyframe[2]{ pair, kf });
    }
    return keyframeArrayList;
  }

  private static List<Keyframe[]> SimplePairKeyframes(AnimationCurve curveA, AnimationCurve curveB)
  {
    List<Keyframe[]> keyframeArrayList = new List<Keyframe[]>();
    if (curveA.length != curveB.length)
      throw new UnityException("Simple Pair cannot work with curves with different number of Keyframes.");
    for (int index = 0; index < curveA.length; ++index)
      keyframeArrayList.Add(new Keyframe[2]
      {
        curveA.keys[index],
        curveB.keys[index]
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
    Keyframe[] keyframeArray = new Keyframe[keyframePairs.Count];
    for (int index = 0; index < keyframePairs.Count; ++index)
    {
      Keyframe[] keyframePair = keyframePairs[index];
      keyframeArray[index] = ColorCurvesManager.AverageKeyframe(keyframePair[0], keyframePair[1], factor);
    }
    return new AnimationCurve(keyframeArray);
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
    this.RedPairedKeyframes = ColorCurvesManager.PairKeyframes(this.RedA, this.RedB);
    this.GreenPairedKeyframes = ColorCurvesManager.PairKeyframes(this.GreenA, this.GreenB);
    this.BluePairedKeyframes = ColorCurvesManager.PairKeyframes(this.BlueA, this.BlueB);
  }

  private void UpdateScriptParameters()
  {
    this.Factor = Mathf.Clamp01(this.Factor);
    this.SaturationA = Mathf.Clamp(this.SaturationA, 0.0f, 5f);
    this.SaturationB = Mathf.Clamp(this.SaturationB, 0.0f, 5f);
    this.CurvesScript.saturation = Mathf.Lerp(this.SaturationA, this.SaturationB, this.Factor);
    this.CurvesScript.redChannel = ColorCurvesManager.CreateCurveFromKeyframes((IList<Keyframe[]>) this.RedPairedKeyframes, this.Factor);
    this.CurvesScript.greenChannel = ColorCurvesManager.CreateCurveFromKeyframes((IList<Keyframe[]>) this.GreenPairedKeyframes, this.Factor);
    this.CurvesScript.blueChannel = ColorCurvesManager.CreateCurveFromKeyframes((IList<Keyframe[]>) this.BluePairedKeyframes, this.Factor);
  }

  private bool PairedListsInitiated()
  {
    return this.RedPairedKeyframes != null && this.GreenPairedKeyframes != null && this.BluePairedKeyframes != null && this.DepthRedPairedKeyframes != null && this.DepthGreenPairedKeyframes != null && this.DepthBluePairedKeyframes != null;
  }
}
