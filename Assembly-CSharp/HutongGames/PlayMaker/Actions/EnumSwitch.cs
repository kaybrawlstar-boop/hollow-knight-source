// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.EnumSwitch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Sends an Event based on the value of an Enum Variable.")]
public class EnumSwitch : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmEnum enumVariable;
  [CompoundArray("Enum Switches", "Compare Enum Values", "Send")]
  [MatchFieldType("enumVariable")]
  public FsmEnum[] compareTo;
  public FsmEvent[] sendEvent;
  public bool everyFrame;

  public override void Reset()
  {
    this.enumVariable = (FsmEnum) null;
    this.compareTo = new FsmEnum[0];
    this.sendEvent = new FsmEvent[0];
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoEnumSwitch();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoEnumSwitch();

  private void DoEnumSwitch()
  {
    if (this.enumVariable.IsNone)
      return;
    for (int index = 0; index < this.compareTo.Length; ++index)
    {
      if (object.Equals((object) this.enumVariable.Value, (object) this.compareTo[index].Value))
      {
        this.Fsm.Event(this.sendEvent[index]);
        break;
      }
    }
  }
}
