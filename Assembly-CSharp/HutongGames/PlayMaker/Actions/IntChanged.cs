// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.IntChanged
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Tests if the value of an integer variable changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
public class IntChanged : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmInt intVariable;
  public FsmEvent changedEvent;
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;
  private int previousValue;

  public override void Reset()
  {
    this.intVariable = (FsmInt) null;
    this.changedEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (this.intVariable.IsNone)
      this.Finish();
    else
      this.previousValue = this.intVariable.Value;
  }

  public override void OnUpdate()
  {
    this.storeResult.Value = false;
    if (this.intVariable.Value == this.previousValue)
      return;
    this.previousValue = this.intVariable.Value;
    this.storeResult.Value = true;
    this.Fsm.Event(this.changedEvent);
  }
}
