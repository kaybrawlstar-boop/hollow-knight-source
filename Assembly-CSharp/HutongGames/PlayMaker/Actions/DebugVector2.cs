// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DebugVector2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[Tooltip("Logs the value of a Vector2 Variable in the PlayMaker Log Window.")]
public class DebugVector2 : FsmStateAction
{
  [Tooltip("Info, Warning, or Error.")]
  public LogLevel logLevel;
  [UIHint(UIHint.Variable)]
  [Tooltip("Prints the value of a Vector2 variable in the PlayMaker log window.")]
  public FsmVector2 vector2Variable;

  public override void Reset()
  {
    this.logLevel = LogLevel.Info;
    this.vector2Variable = (FsmVector2) null;
  }

  public override void OnEnter()
  {
    string text = "None";
    if (!this.vector2Variable.IsNone)
      text = $"{this.vector2Variable.Name}: {this.vector2Variable.Value.ToString()}";
    ActionHelpers.DebugLog(this.Fsm, this.logLevel, text);
    this.Finish();
  }
}
