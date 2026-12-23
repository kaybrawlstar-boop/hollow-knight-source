// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGetNearestFloatValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Return the average value within an arrayList.")]
public class ArrayListGetNearestFloatValue : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("The target Value")]
  public FsmFloat floatValue;
  [HutongGames.PlayMaker.Tooltip("Performs every frame. WARNING, it could be affecting performances.")]
  public bool everyframe;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The index of the nearest Value")]
  public FsmInt nearestIndex;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The nearest Value")]
  public FsmFloat nearestValue;
  private List<float> _floats;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.floatValue = (FsmFloat) null;
    this.nearestIndex = (FsmInt) null;
    this.nearestValue = (FsmFloat) null;
    this.everyframe = true;
  }

  public override void OnEnter()
  {
    if (!this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.Finish();
    this.DoGetNearestValue();
    if (this.everyframe)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetNearestValue();

  private void DoGetNearestValue()
  {
    if (!this.isProxyValid())
      return;
    this._floats = new List<float>();
    foreach (object array in this.proxy.arrayList)
      this._floats.Add(Convert.ToSingle(array));
    float num1 = this.floatValue.Value;
    if (this._floats.Count <= 0)
      return;
    float num2 = float.MaxValue;
    float num3 = float.MaxValue;
    int num4 = 0;
    int num5 = 0;
    foreach (float num6 in this._floats)
    {
      float num7 = Mathf.Abs(num6 - num1);
      if ((double) num3 > (double) num7)
      {
        num3 = num7;
        num2 = num6;
        num4 = num5;
      }
      ++num5;
    }
    this.nearestIndex.Value = num4;
    this.nearestValue.Value = num2;
  }
}
