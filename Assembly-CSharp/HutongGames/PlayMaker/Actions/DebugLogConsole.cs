// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DebugLogConsole
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[HutongGames.PlayMaker.Tooltip("Sends a log message to the Console Log Window.")]
public class DebugLogConsole : BaseLogAction
{
  [HutongGames.PlayMaker.Tooltip("Info, Warning, or Error.")]
  public LogLevel logLevel;
  [HutongGames.PlayMaker.Tooltip("Text to send to the log.")]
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
    {
      if (this.logLevel == LogLevel.Info)
        Debug.Log((object) this.text.Value);
      else if (this.logLevel == LogLevel.Warning)
        Debug.LogWarning((object) this.text.Value);
      else if (this.logLevel == LogLevel.Error)
        Debug.LogError((object) this.text.Value);
    }
    this.Finish();
  }
}
