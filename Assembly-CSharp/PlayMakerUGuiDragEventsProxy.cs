// Decompiled with JetBrains decompiler
// Type: PlayMakerUGuiDragEventsProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker.Actions;
using HutongGames.PlayMaker.Ecosystem.Utils;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class PlayMakerUGuiDragEventsProxy : 
  MonoBehaviour,
  IDragHandler,
  IEventSystemHandler,
  IBeginDragHandler,
  IEndDragHandler
{
  public bool debug;
  public PlayMakerEventTarget eventTarget = new PlayMakerEventTarget(true);
  [EventTargetVariable("eventTarget")]
  [ShowOptions]
  public PlayMakerEvent onBeginDragEvent = new PlayMakerEvent("UGUI / ON BEGIN DRAG");
  [EventTargetVariable("eventTarget")]
  [ShowOptions]
  public PlayMakerEvent onDragEvent = new PlayMakerEvent("UGUI / ON DRAG");
  [EventTargetVariable("eventTarget")]
  [ShowOptions]
  public PlayMakerEvent onEndDragEvent = new PlayMakerEvent("UGUI / ON END DRAG");

  public void OnBeginDrag(PointerEventData data)
  {
    if (this.debug)
      Debug.Log((object) $"OnBeginDrag {data.pointerId.ToString()} on {this.gameObject.name}");
    GetLastPointerDataInfo.lastPointeEventData = data;
    this.onBeginDragEvent.SendEvent(PlayMakerUGuiSceneProxy.fsm, this.eventTarget);
  }

  public void OnDrag(PointerEventData data)
  {
    if (this.debug)
      Debug.Log((object) $"OnDrag {data.pointerId.ToString()} on {this.gameObject.name}");
    GetLastPointerDataInfo.lastPointeEventData = data;
    this.onDragEvent.SendEvent(PlayMakerUGuiSceneProxy.fsm, this.eventTarget);
  }

  public void OnEndDrag(PointerEventData data)
  {
    if (this.debug)
      Debug.Log((object) $"OnEndDrag {data.pointerId.ToString()} on {this.gameObject.name}");
    GetLastPointerDataInfo.lastPointeEventData = data;
    this.onEndDragEvent.SendEvent(PlayMakerUGuiSceneProxy.fsm, this.eventTarget);
  }
}
