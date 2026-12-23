// Decompiled with JetBrains decompiler
// Type: CheckTrackTriggerCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
[HutongGames.PlayMaker.Tooltip("Check and respond to the amount of objects in a Trigger that has TrackTriggerObjects attached to the same object.")]
public class CheckTrackTriggerCount : FsmStateAction
{
  public FsmOwnerDefault target;
  public FsmInt count;
  [ObjectType(typeof (CheckTrackTriggerCount.IntTest))]
  public FsmEnum test;
  public bool everyFrame;
  [Space]
  public FsmEvent successEvent;
  private TrackTriggerObjects track;

  public override void Reset()
  {
    this.target = (FsmOwnerDefault) null;
    this.count = (FsmInt) null;
    this.test = (FsmEnum) null;
    this.everyFrame = true;
    this.successEvent = (FsmEvent) null;
  }

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
    {
      this.track = safe.GetComponent<TrackTriggerObjects>();
      if ((bool) (Object) this.track)
      {
        if (!this.CheckCount())
        {
          if (this.everyFrame)
            return;
        }
        else
          this.Fsm.Event(this.successEvent);
      }
      else
        Debug.LogError((object) "Target GameObject does not have a TrackTriggerObjects component attached!", (Object) this.Owner);
    }
    this.Finish();
  }

  public override void OnFixedUpdate()
  {
    if (!this.everyFrame || !this.CheckCount())
      return;
    this.Fsm.Event(this.successEvent);
  }

  public bool CheckCount()
  {
    if ((bool) (Object) this.track)
    {
      switch ((CheckTrackTriggerCount.IntTest) this.test.Value)
      {
        case CheckTrackTriggerCount.IntTest.Equal:
          return this.track.InsideCount == this.count.Value;
        case CheckTrackTriggerCount.IntTest.LessThan:
          return this.track.InsideCount < this.count.Value;
        case CheckTrackTriggerCount.IntTest.MoreThan:
          return this.track.InsideCount > this.count.Value;
        case CheckTrackTriggerCount.IntTest.LessThanOrEqual:
          return this.track.InsideCount <= this.count.Value;
        case CheckTrackTriggerCount.IntTest.MoreThanOrEqual:
          return this.track.InsideCount >= this.count.Value;
        default:
          Debug.LogError((object) $"IntTest type {((CheckTrackTriggerCount.IntTest) this.test.Value).ToString()} not implemented!", (Object) this.Owner);
          break;
      }
    }
    return false;
  }

  public enum IntTest
  {
    Equal,
    LessThan,
    MoreThan,
    LessThanOrEqual,
    MoreThanOrEqual,
  }
}
