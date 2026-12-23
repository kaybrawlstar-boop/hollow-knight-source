// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FloatChanged
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Tests if the value of a Float variable changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
public class FloatChanged : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Float variable to watch for a change.")]
  public FsmFloat floatVariable;
  [Tooltip("Event to send if the float variable changes.")]
  public FsmEvent changedEvent;
  [UIHint(UIHint.Variable)]
  [Tooltip("Set to True if the float variable changes.")]
  public FsmBool storeResult;
  private float previousValue;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.changedEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (this.floatVariable.IsNone)
      this.Finish();
    else
      this.previousValue = this.floatVariable.Value;
  }

  public override void OnUpdate()
  {
    this.storeResult.Value = false;
    if ((double) this.floatVariable.Value == (double) this.previousValue)
      return;
    this.previousValue = this.floatVariable.Value;
    this.storeResult.Value = true;
    this.Fsm.Event(this.changedEvent);
  }
}
