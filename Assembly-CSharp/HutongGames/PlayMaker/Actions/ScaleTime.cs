// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ScaleTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Time)]
[HutongGames.PlayMaker.Tooltip("Scales time: 1 = normal, 0.5 = half speed, 2 = double speed.")]
public class ScaleTime : FsmStateAction
{
  [RequiredField]
  [HasFloatSlider(0.0f, 4f)]
  [HutongGames.PlayMaker.Tooltip("Scales time: 1 = normal, 0.5 = half speed, 2 = double speed.")]
  public FsmFloat timeScale;
  [HutongGames.PlayMaker.Tooltip("Adjust the fixed physics time step to match the time scale.")]
  public FsmBool adjustFixedDeltaTime;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful when animating the value.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.timeScale = (FsmFloat) 1f;
    this.adjustFixedDeltaTime = (FsmBool) true;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoTimeScale();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoTimeScale();

  private void DoTimeScale()
  {
    Debug.LogErrorFormat("ScaleTime PlayMaker action was manually disabled.");
  }
}
