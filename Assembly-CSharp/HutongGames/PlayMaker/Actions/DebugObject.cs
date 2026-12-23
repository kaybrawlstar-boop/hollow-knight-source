// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DebugObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[Tooltip("Logs the value of an Object Variable in the PlayMaker Log Window.")]
public class DebugObject : BaseLogAction
{
  [Tooltip("Info, Warning, or Error.")]
  public LogLevel logLevel;
  [UIHint(UIHint.Variable)]
  [Tooltip("The Object variable to debug.")]
  public FsmObject fsmObject;

  public override void Reset()
  {
    this.logLevel = LogLevel.Info;
    this.fsmObject = (FsmObject) null;
    base.Reset();
  }

  public override void OnEnter()
  {
    string text = "None";
    if (!this.fsmObject.IsNone)
      text = $"{this.fsmObject.Name}: {((object) this.fsmObject)?.ToString()}";
    ActionHelpers.DebugLog(this.Fsm, this.logLevel, text, this.sendToUnityLog);
    this.Finish();
  }
}
