// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AnyKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Sends an Event when the user hits any Key or Mouse Button.")]
public class AnyKey : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Event to send when any Key or Mouse Button is pressed.")]
  public FsmEvent sendEvent;

  public override void Reset() => this.sendEvent = (FsmEvent) null;

  public override void OnUpdate()
  {
    if (!Input.anyKeyDown)
      return;
    this.Fsm.Event(this.sendEvent);
  }
}
