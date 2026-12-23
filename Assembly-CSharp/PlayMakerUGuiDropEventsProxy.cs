// Decompiled with JetBrains decompiler
// Type: PlayMakerUGuiDropEventsProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker.Actions;
using HutongGames.PlayMaker.Ecosystem.Utils;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class PlayMakerUGuiDropEventsProxy : MonoBehaviour, IDropHandler, IEventSystemHandler
{
  public bool debug;
  public PlayMakerEventTarget eventTarget = new PlayMakerEventTarget(true);
  [EventTargetVariable("eventTarget")]
  [ShowOptions]
  public PlayMakerEvent onDropEvent = new PlayMakerEvent("UGUI / ON DROP");

  public void OnDrop(PointerEventData data)
  {
    if (this.debug)
      Debug.Log((object) $"OnDrop {data.pointerId.ToString()} on {this.gameObject.name}");
    GetLastPointerDataInfo.lastPointeEventData = data;
    this.onDropEvent.SendEvent(PlayMakerUGuiSceneProxy.fsm, this.eventTarget);
  }
}
