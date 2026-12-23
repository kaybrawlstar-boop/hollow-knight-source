// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SendRandomEventV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Sends a Random Event picked from an array of Events. Optionally set the relative weight of each event. Use ints to keep events from being fired x times in a row.")]
public class SendRandomEventV2 : FsmStateAction
{
  [CompoundArray("Events", "Event", "Weight")]
  public FsmEvent[] events;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat[] weights;
  [UIHint(UIHint.Variable)]
  public FsmInt[] trackingInts;
  public FsmInt[] eventMax;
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
    bool flag = false;
    while (!flag)
    {
      int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
      if (randomWeightedIndex != -1 && this.trackingInts[randomWeightedIndex].Value < this.eventMax[randomWeightedIndex].Value)
      {
        int num = ++this.trackingInts[randomWeightedIndex].Value;
        for (int index = 0; index < this.trackingInts.Length; ++index)
          this.trackingInts[index].Value = 0;
        this.trackingInts[randomWeightedIndex].Value = num;
        flag = true;
        this.Fsm.Event(this.events[randomWeightedIndex]);
      }
    }
    this.Finish();
  }
}
