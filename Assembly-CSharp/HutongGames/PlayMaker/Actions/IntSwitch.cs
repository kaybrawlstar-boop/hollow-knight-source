// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.IntSwitch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Sends an Event based on the value of an Integer Variable.")]
public class IntSwitch : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmInt intVariable;
  [CompoundArray("Int Switches", "Compare Int", "Send Event")]
  public FsmInt[] compareTo;
  public FsmEvent[] sendEvent;
  public bool everyFrame;

  public override void Reset()
  {
    this.intVariable = (FsmInt) null;
    this.compareTo = new FsmInt[1];
    this.sendEvent = new FsmEvent[1];
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoIntSwitch();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoIntSwitch();

  private void DoIntSwitch()
  {
    if (this.intVariable.IsNone)
      return;
    for (int index = 0; index < this.compareTo.Length; ++index)
    {
      if (this.intVariable.Value == this.compareTo[index].Value)
      {
        this.Fsm.Event(this.sendEvent[index]);
        break;
      }
    }
  }
}
