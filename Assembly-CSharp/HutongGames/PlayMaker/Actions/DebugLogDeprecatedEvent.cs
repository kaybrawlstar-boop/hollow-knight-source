// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DebugLogDeprecatedEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[HutongGames.PlayMaker.Tooltip("Logs a detailed deprecation message.")]
public class DebugLogDeprecatedEvent : BaseLogAction
{
  [HutongGames.PlayMaker.Tooltip("Text to send to the log.")]
  public FsmString noteText;

  public override void Reset()
  {
    this.noteText = (FsmString) "";
    base.Reset();
  }

  public override void OnEnter()
  {
    string str1;
    if (Fsm.EventData.SentByFsm == null)
      str1 = "<native-code>";
    else
      str1 = $"{((Object) Fsm.EventData.SentByFsm.GameObject == (Object) null ? (object) "<unknown-game-object>" : (object) Fsm.EventData.SentByFsm.GameObject.name)}.{Fsm.EventData.SentByFsm.Name}.{(Fsm.EventData.SentByState == null ? (object) "<unknown-state>" : (object) Fsm.EventData.SentByState.Name)}.{(Fsm.EventData.SentByAction == null ? (object) "<unknown-action>" : (object) Fsm.EventData.SentByAction.Name)}";
    PlayMakerFSM owner = this.Fsm.Owner as PlayMakerFSM;
    string str2 = !((Object) owner == (Object) null) ? $"{owner.gameObject.name}.{this.Fsm.Name}.{this.Fsm.ActiveStateName}" : "<no-owner>";
    string str3 = this.noteText.Value;
    string message = $"Entry to {str2} (sent by {str1}) is deprecated";
    if (!string.IsNullOrEmpty(str3))
      message = $"{message}: {str3}";
    Debug.LogError((object) message, (Object) owner);
    this.Finish();
  }
}
