// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.StringContains
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Tests if a String contains another String.")]
public class StringContains : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The String variable to test.")]
  public FsmString stringVariable;
  [RequiredField]
  [Tooltip("Test if the String variable contains this string.")]
  public FsmString containsString;
  [Tooltip("Event to send if true.")]
  public FsmEvent trueEvent;
  [Tooltip("Event to send if false.")]
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the true/false result in a bool variable.")]
  public FsmBool storeResult;
  [Tooltip("Repeat every frame. Useful if any of the strings are changing over time.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.stringVariable = (FsmString) null;
    this.containsString = (FsmString) "";
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoStringContains();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoStringContains();

  private void DoStringContains()
  {
    if (this.stringVariable.IsNone || this.containsString.IsNone)
      return;
    bool flag = this.stringVariable.Value.Contains(this.containsString.Value);
    if (this.storeResult != null)
      this.storeResult.Value = flag;
    if (flag && this.trueEvent != null)
    {
      this.Fsm.Event(this.trueEvent);
    }
    else
    {
      if (flag || this.falseEvent == null)
        return;
      this.Fsm.Event(this.falseEvent);
    }
  }
}
