// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DebugInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[Tooltip("Logs the value of an Integer Variable in the PlayMaker Log Window.")]
public class DebugInt : BaseLogAction
{
  [Tooltip("Info, Warning, or Error.")]
  public LogLevel logLevel;
  [UIHint(UIHint.Variable)]
  [Tooltip("The Int variable to debug.")]
  public FsmInt intVariable;

  public override void Reset()
  {
    this.logLevel = LogLevel.Info;
    this.intVariable = (FsmInt) null;
  }

  public override void OnEnter()
  {
    string text = "None";
    if (!this.intVariable.IsNone)
      text = $"{this.intVariable.Name}: {this.intVariable.Value.ToString()}";
    ActionHelpers.DebugLog(this.Fsm, this.logLevel, text, this.sendToUnityLog);
    this.Finish();
  }
}
