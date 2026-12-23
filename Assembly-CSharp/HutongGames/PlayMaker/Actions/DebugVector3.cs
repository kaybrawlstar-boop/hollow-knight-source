// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DebugVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[Tooltip("Logs the value of a Vector3 Variable in the PlayMaker Log Window.")]
public class DebugVector3 : BaseLogAction
{
  [Tooltip("Info, Warning, or Error.")]
  public LogLevel logLevel;
  [UIHint(UIHint.Variable)]
  [Tooltip("The Vector3 variable to debug.")]
  public FsmVector3 vector3Variable;

  public override void Reset()
  {
    this.logLevel = LogLevel.Info;
    this.vector3Variable = (FsmVector3) null;
    base.Reset();
  }

  public override void OnEnter()
  {
    string text = "None";
    if (!this.vector3Variable.IsNone)
      text = $"{this.vector3Variable.Name}: {this.vector3Variable.Value.ToString()}";
    ActionHelpers.DebugLog(this.Fsm, this.logLevel, text, this.sendToUnityLog);
    this.Finish();
  }
}
