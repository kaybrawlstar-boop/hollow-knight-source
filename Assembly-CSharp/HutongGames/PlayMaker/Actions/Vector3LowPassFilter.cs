// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Vector3LowPassFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Vector3)]
[HutongGames.PlayMaker.Tooltip("Use a low pass filter to reduce the influence of sudden changes in a Vector3 Variable. Useful when working with Get Device Acceleration to isolate gravity.")]
public class Vector3LowPassFilter : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Vector3 Variable to filter. Should generally come from some constantly updated input, e.g., acceleration.")]
  public FsmVector3 vector3Variable;
  [HutongGames.PlayMaker.Tooltip("Determines how much influence new changes have. E.g., 0.1 keeps 10 percent of the unfiltered vector and 90 percent of the previously filtered value.")]
  public FsmFloat filteringFactor;
  private Vector3 filteredVector;

  public override void Reset()
  {
    this.vector3Variable = (FsmVector3) null;
    this.filteringFactor = (FsmFloat) 0.1f;
  }

  public override void OnEnter()
  {
    this.filteredVector = new Vector3(this.vector3Variable.Value.x, this.vector3Variable.Value.y, this.vector3Variable.Value.z);
  }

  public override void OnUpdate()
  {
    this.filteredVector.x = (float) ((double) this.vector3Variable.Value.x * (double) this.filteringFactor.Value + (double) this.filteredVector.x * (1.0 - (double) this.filteringFactor.Value));
    this.filteredVector.y = (float) ((double) this.vector3Variable.Value.y * (double) this.filteringFactor.Value + (double) this.filteredVector.y * (1.0 - (double) this.filteringFactor.Value));
    this.filteredVector.z = (float) ((double) this.vector3Variable.Value.z * (double) this.filteringFactor.Value + (double) this.filteredVector.z * (1.0 - (double) this.filteringFactor.Value));
    this.vector3Variable.Value = new Vector3(this.filteredVector.x, this.filteredVector.y, this.filteredVector.z);
  }
}
