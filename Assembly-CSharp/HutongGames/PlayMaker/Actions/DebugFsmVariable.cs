// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DebugFsmVariable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[Tooltip("Print the value of any FSM Variable in the PlayMaker Log Window.")]
public class DebugFsmVariable : BaseLogAction
{
  [Tooltip("Info, Warning, or Error.")]
  public LogLevel logLevel;
  [HideTypeFilter]
  [UIHint(UIHint.Variable)]
  [Tooltip("The variable to debug.")]
  public FsmVar variable;

  public override void Reset()
  {
    this.logLevel = LogLevel.Info;
    this.variable = (FsmVar) null;
    base.Reset();
  }

  public override void OnEnter()
  {
    ActionHelpers.DebugLog(this.Fsm, this.logLevel, this.variable.DebugString(), this.sendToUnityLog);
    this.Finish();
  }
}
