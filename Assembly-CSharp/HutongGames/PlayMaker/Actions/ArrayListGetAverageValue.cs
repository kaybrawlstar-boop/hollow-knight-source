// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGetAverageValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[Tooltip("Return the average value within an arrayList. It can use float, int, vector2 and vector3 ( uses magnitude), rect ( uses surface), gameobject ( using bounding box volume), and string ( use lenght)")]
public class ArrayListGetAverageValue : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [Tooltip("Performs every frame. WARNING, it could be affecting performances.")]
  public bool everyframe;
  [ActionSection("Result")]
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The average Value")]
  public FsmFloat averageValue;
  private List<float> _floats;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.averageValue = (FsmFloat) null;
    this.everyframe = true;
  }

  public override void OnEnter()
  {
    if (!this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.Finish();
    this.DoGetAverageValue();
    if (this.everyframe)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetAverageValue();

  private void DoGetAverageValue()
  {
    if (!this.isProxyValid())
      return;
    this._floats = new List<float>();
    foreach (object array in this.proxy.arrayList)
      this._floats.Add(Convert.ToSingle(array));
    if (this._floats.Count > 0)
      this.averageValue.Value = this._floats.Aggregate<float>((Func<float, float, float>) ((acc, cur) => acc + cur)) / (float) this._floats.Count;
    else
      this.averageValue.Value = 0.0f;
  }
}
