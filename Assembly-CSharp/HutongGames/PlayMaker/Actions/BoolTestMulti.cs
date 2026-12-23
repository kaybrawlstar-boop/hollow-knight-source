// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.BoolTestMulti
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Tests if all the given Bool Variables are are equal to thier Bool States.")]
public class BoolTestMulti : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("This must be the same number used for Bool States.")]
  public FsmBool[] boolVariables;
  [RequiredField]
  [Tooltip("This must be the same number used for Bool Variables.")]
  public FsmBool[] boolStates;
  public FsmEvent trueEvent;
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.boolVariables = (FsmBool[]) null;
    this.boolStates = (FsmBool[]) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoAllTrue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoAllTrue();

  private void DoAllTrue()
  {
    if (this.boolVariables.Length == 0 || this.boolStates.Length == 0 || this.boolVariables.Length != this.boolStates.Length)
      return;
    bool flag = true;
    for (int index = 0; index < this.boolVariables.Length; ++index)
    {
      if (this.boolVariables[index].Value != this.boolStates[index].Value)
      {
        flag = false;
        break;
      }
    }
    this.storeResult.Value = flag;
    if (flag)
      this.Fsm.Event(this.trueEvent);
    else
      this.Fsm.Event(this.falseEvent);
  }
}
