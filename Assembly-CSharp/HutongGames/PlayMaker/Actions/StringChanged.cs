// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.StringChanged
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Tests if the value of a string variable has changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
public class StringChanged : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString stringVariable;
  public FsmEvent changedEvent;
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;
  private string previousValue;

  public override void Reset()
  {
    this.stringVariable = (FsmString) null;
    this.changedEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (this.stringVariable.IsNone)
      this.Finish();
    else
      this.previousValue = this.stringVariable.Value;
  }

  public override void OnUpdate()
  {
    if (!(this.stringVariable.Value != this.previousValue))
      return;
    this.storeResult.Value = true;
    this.Fsm.Event(this.changedEvent);
  }
}
