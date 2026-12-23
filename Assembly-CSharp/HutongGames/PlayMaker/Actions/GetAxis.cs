// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAxis
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Gets the value of the specified Input Axis and stores it in a Float Variable. See Unity Input Manager docs.")]
public class GetAxis : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The name of the axis. Set in the Unity Input Manager.")]
  public FsmString axisName;
  [HutongGames.PlayMaker.Tooltip("Axis values are in the range -1 to 1. Use the multiplier to set a larger range.")]
  public FsmFloat multiplier;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a float variable.")]
  public FsmFloat store;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Typically this would be set to True.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.axisName = (FsmString) "";
    this.multiplier = (FsmFloat) 1f;
    this.store = (FsmFloat) null;
    this.everyFrame = true;
  }

  public override void OnEnter()
  {
    this.DoGetAxis();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetAxis();

  private void DoGetAxis()
  {
    if (FsmString.IsNullOrEmpty(this.axisName))
      return;
    float axis = Input.GetAxis(this.axisName.Value);
    if (!this.multiplier.IsNone)
      axis *= this.multiplier.Value;
    this.store.Value = axis;
  }
}
