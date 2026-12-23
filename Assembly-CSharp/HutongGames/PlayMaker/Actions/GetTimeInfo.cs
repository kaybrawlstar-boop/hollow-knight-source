// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetTimeInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Time)]
[HutongGames.PlayMaker.Tooltip("Gets various useful Time measurements.")]
public class GetTimeInfo : FsmStateAction
{
  public GetTimeInfo.TimeInfo getInfo;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat storeValue;
  public bool everyFrame;

  public override void Reset()
  {
    this.getInfo = GetTimeInfo.TimeInfo.TimeSinceLevelLoad;
    this.storeValue = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetTimeInfo();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetTimeInfo();

  private void DoGetTimeInfo()
  {
    switch (this.getInfo)
    {
      case GetTimeInfo.TimeInfo.DeltaTime:
        this.storeValue.Value = Time.deltaTime;
        break;
      case GetTimeInfo.TimeInfo.TimeScale:
        this.storeValue.Value = Time.timeScale;
        break;
      case GetTimeInfo.TimeInfo.SmoothDeltaTime:
        this.storeValue.Value = Time.smoothDeltaTime;
        break;
      case GetTimeInfo.TimeInfo.TimeInCurrentState:
        this.storeValue.Value = this.State.StateTime;
        break;
      case GetTimeInfo.TimeInfo.TimeSinceStartup:
        this.storeValue.Value = Time.time;
        break;
      case GetTimeInfo.TimeInfo.TimeSinceLevelLoad:
        this.storeValue.Value = Time.timeSinceLevelLoad;
        break;
      case GetTimeInfo.TimeInfo.RealTimeSinceStartup:
        this.storeValue.Value = FsmTime.RealtimeSinceStartup;
        break;
      case GetTimeInfo.TimeInfo.RealTimeInCurrentState:
        this.storeValue.Value = FsmTime.RealtimeSinceStartup - this.State.RealStartTime;
        break;
      default:
        this.storeValue.Value = 0.0f;
        break;
    }
  }

  public enum TimeInfo
  {
    DeltaTime,
    TimeScale,
    SmoothDeltaTime,
    TimeInCurrentState,
    TimeSinceStartup,
    TimeSinceLevelLoad,
    RealTimeSinceStartup,
    RealTimeInCurrentState,
  }
}
