// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SendRandomEventV3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Sends a Random Event picked from an array of Events. Optionally set the relative weight of each event. Use ints to keep events from being fired x times in a row.")]
public class SendRandomEventV3 : FsmStateAction
{
  [CompoundArray("Events", "Event", "Weight")]
  public FsmEvent[] events;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat[] weights;
  [UIHint(UIHint.Variable)]
  public FsmInt[] trackingInts;
  public FsmInt[] eventMax;
  [UIHint(UIHint.Variable)]
  public FsmInt[] trackingIntsMissed;
  public FsmInt[] missedMax;
  private int loops;
  private DelayedEvent delayedEvent;

  public override void Reset()
  {
    this.events = new FsmEvent[3];
    this.weights = new FsmFloat[3]
    {
      (FsmFloat) 1f,
      (FsmFloat) 1f,
      (FsmFloat) 1f
    };
  }

  public override void OnEnter()
  {
    bool flag1 = false;
    bool flag2 = false;
    int index1 = 0;
    while (!flag1)
    {
      int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
      if (randomWeightedIndex != -1)
      {
        for (int index2 = 0; index2 < this.trackingIntsMissed.Length; ++index2)
        {
          if (this.trackingIntsMissed[index2].Value >= this.missedMax[index2].Value)
          {
            flag2 = true;
            index1 = index2;
          }
        }
        if (flag2)
        {
          flag1 = true;
          for (int index3 = 0; index3 < this.trackingInts.Length; ++index3)
          {
            this.trackingInts[index3].Value = 0;
            ++this.trackingIntsMissed[index3].Value;
          }
          this.trackingIntsMissed[index1].Value = 0;
          this.trackingInts[index1].Value = 1;
          this.Fsm.Event(this.events[index1]);
        }
        else if (this.trackingInts[randomWeightedIndex].Value < this.eventMax[randomWeightedIndex].Value)
        {
          int num = ++this.trackingInts[randomWeightedIndex].Value;
          for (int index4 = 0; index4 < this.trackingInts.Length; ++index4)
          {
            this.trackingInts[index4].Value = 0;
            ++this.trackingIntsMissed[index4].Value;
          }
          this.trackingInts[randomWeightedIndex].Value = num;
          this.trackingIntsMissed[randomWeightedIndex].Value = 0;
          flag1 = true;
          this.Fsm.Event(this.events[randomWeightedIndex]);
        }
      }
      ++this.loops;
      if (this.loops > 100)
      {
        this.Fsm.Event(this.events[0]);
        flag1 = true;
        this.Finish();
      }
    }
    this.Finish();
  }
}
