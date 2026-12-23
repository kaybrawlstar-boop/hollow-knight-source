// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DebugLog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[Tooltip("Sends a log message to the PlayMaker Log Window.")]
public class DebugLog : BaseLogAction
{
  [Tooltip("Info, Warning, or Error.")]
  public LogLevel logLevel;
  [Tooltip("Text to send to the log.")]
  public FsmString text;

  public override void Reset()
  {
    this.logLevel = LogLevel.Info;
    this.text = (FsmString) "";
    base.Reset();
  }

  public override void OnEnter()
  {
    if (!string.IsNullOrEmpty(this.text.Value))
      ActionHelpers.DebugLog(this.Fsm, this.logLevel, this.text.Value, this.sendToUnityLog);
    this.Finish();
  }
}
