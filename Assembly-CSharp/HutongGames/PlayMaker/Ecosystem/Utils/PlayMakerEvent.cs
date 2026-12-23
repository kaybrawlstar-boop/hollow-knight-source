// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Ecosystem.Utils.PlayMakerEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace HutongGames.PlayMaker.Ecosystem.Utils;

[Serializable]
public class PlayMakerEvent
{
  public string eventName;
  public bool allowLocalEvents;
  public string defaultEventName;

  public PlayMakerEvent()
  {
  }

  public PlayMakerEvent(string defaultEventName)
  {
    this.defaultEventName = defaultEventName;
    this.eventName = defaultEventName;
  }

  public bool SendEvent(PlayMakerFSM fromFsm, PlayMakerEventTarget eventTarget)
  {
    if (eventTarget.eventTarget == ProxyEventTarget.BroadCastAll)
      PlayMakerFSM.BroadcastEvent(this.eventName);
    else if (eventTarget.eventTarget == ProxyEventTarget.Owner || eventTarget.eventTarget == ProxyEventTarget.GameObject)
      PlayMakerUtils.SendEventToGameObject(fromFsm, eventTarget.gameObject, this.eventName, eventTarget.includeChildren);
    else if (eventTarget.eventTarget == ProxyEventTarget.FsmComponent)
      eventTarget.fsmComponent.SendEvent(this.eventName);
    return true;
  }
}
