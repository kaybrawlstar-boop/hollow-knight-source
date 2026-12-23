// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.WaitRandom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Time)]
[HutongGames.PlayMaker.Tooltip("Delays a State from finishing by the specified time. NOTE: Other actions continue, but FINISHED can't happen before Time.")]
public class WaitRandom : FsmStateAction
{
  [RequiredField]
  public FsmFloat timeMin;
  public FsmFloat timeMax;
  public FsmEvent finishEvent;
  public bool realTime;
  private float time;
  private float startTime;
  private float timer;

  public override void Reset()
  {
    this.timeMin = (FsmFloat) 0.0f;
    this.timeMax = (FsmFloat) 1f;
    this.finishEvent = (FsmEvent) null;
    this.realTime = false;
  }

  public override void OnEnter()
  {
    this.time = Random.Range(this.timeMin.Value, this.timeMax.Value);
    if ((double) this.time <= 0.0)
    {
      this.Fsm.Event(this.finishEvent);
      this.Finish();
    }
    else
    {
      this.startTime = FsmTime.RealtimeSinceStartup;
      this.timer = 0.0f;
    }
  }

  public override void OnUpdate()
  {
    if (this.realTime)
      this.timer = FsmTime.RealtimeSinceStartup - this.startTime;
    else
      this.timer += Time.deltaTime;
    if ((double) this.timer < (double) this.time)
      return;
    this.Finish();
    if (this.finishEvent == null)
      return;
    this.Fsm.Event(this.finishEvent);
  }
}
