// Decompiled with JetBrains decompiler
// Type: PlayMakerUGuiPointerEventsProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker.Actions;
using HutongGames.PlayMaker.Ecosystem.Utils;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class PlayMakerUGuiPointerEventsProxy : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerDownHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  IPointerUpHandler
{
  public bool debug;
  public PlayMakerEventTarget eventTarget;
  [EventTargetVariable("eventTarget")]
  [ShowOptions]
  public PlayMakerEvent onClickEvent = new PlayMakerEvent("UGUI / ON POINTER CLICK");
  [EventTargetVariable("eventTarget")]
  [ShowOptions]
  public PlayMakerEvent onDownEvent = new PlayMakerEvent("UGUI / ON POINTER DOWN");
  [EventTargetVariable("eventTarget")]
  [ShowOptions]
  public PlayMakerEvent onEnterEvent = new PlayMakerEvent("UGUI / ON POINTER ENTER");
  [EventTargetVariable("eventTarget")]
  [ShowOptions]
  public PlayMakerEvent onExitEvent = new PlayMakerEvent("UGUI / ON POINTER EXIT");
  [EventTargetVariable("eventTarget")]
  [ShowOptions]
  public PlayMakerEvent onUpEvent = new PlayMakerEvent("UGUI / ON POINTER UP");

  public void OnPointerClick(PointerEventData data)
  {
    if (this.debug)
      Debug.Log((object) $"OnPointerClick {data.pointerId.ToString()} on {this.gameObject.name}");
    GetLastPointerDataInfo.lastPointeEventData = data;
    this.onClickEvent.SendEvent(PlayMakerUGuiSceneProxy.fsm, this.eventTarget);
  }

  public void OnPointerDown(PointerEventData data)
  {
    if (this.debug)
      Debug.Log((object) $"OnPointerDown {data.pointerId.ToString()} on {this.gameObject.name}");
    GetLastPointerDataInfo.lastPointeEventData = data;
    this.onDownEvent.SendEvent(PlayMakerUGuiSceneProxy.fsm, this.eventTarget);
  }

  public void OnPointerEnter(PointerEventData data)
  {
    if (this.debug)
      Debug.Log((object) $"OnPointerEnter {data.pointerId.ToString()} on {this.gameObject.name}");
    GetLastPointerDataInfo.lastPointeEventData = data;
    this.onEnterEvent.SendEvent(PlayMakerUGuiSceneProxy.fsm, this.eventTarget);
  }

  public void OnPointerExit(PointerEventData data)
  {
    if (this.debug)
      Debug.Log((object) $"OnPointerExit {data.pointerId.ToString()} on {this.gameObject.name}");
    GetLastPointerDataInfo.lastPointeEventData = data;
    this.onExitEvent.SendEvent(PlayMakerUGuiSceneProxy.fsm, this.eventTarget);
  }

  public void OnPointerUp(PointerEventData data)
  {
    if (this.debug)
      Debug.Log((object) $"OnPointerUp {data.pointerId.ToString()} on {this.gameObject.name}");
    GetLastPointerDataInfo.lastPointeEventData = data;
    this.onUpEvent.SendEvent(PlayMakerUGuiSceneProxy.fsm, this.eventTarget);
  }
}
