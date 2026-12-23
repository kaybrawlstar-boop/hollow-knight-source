// Decompiled with JetBrains decompiler
// Type: EventRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class EventRegister : MonoBehaviour
{
  public static Dictionary<string, List<EventRegister>> eventRegister = new Dictionary<string, List<EventRegister>>();
  [SerializeField]
  private string subscribedEvent = "";

  public event EventRegister.RegisteredEvent OnReceivedEvent;

  private void Awake() => EventRegister.SubscribeEvent(this);

  private void OnDestroy() => EventRegister.UnsubscribeEvent(this);

  public void ReceiveEvent()
  {
    FSMUtility.SendEventToGameObject(this.gameObject, this.subscribedEvent);
    if (this.OnReceivedEvent == null)
      return;
    this.OnReceivedEvent();
  }

  public void SwitchEvent(string eventName)
  {
    EventRegister.UnsubscribeEvent(this);
    this.subscribedEvent = eventName;
    EventRegister.SubscribeEvent(this);
  }

  public static void SendEvent(string eventName)
  {
    if (eventName == "" || !EventRegister.eventRegister.ContainsKey(eventName))
      return;
    foreach (EventRegister eventRegister in EventRegister.eventRegister[eventName])
      eventRegister.ReceiveEvent();
  }

  public static void SubscribeEvent(EventRegister register)
  {
    string subscribedEvent = register.subscribedEvent;
    List<EventRegister> eventRegisterList;
    if (EventRegister.eventRegister.ContainsKey(subscribedEvent))
    {
      eventRegisterList = EventRegister.eventRegister[subscribedEvent];
    }
    else
    {
      eventRegisterList = new List<EventRegister>();
      EventRegister.eventRegister.Add(subscribedEvent, eventRegisterList);
    }
    eventRegisterList.Add(register);
  }

  public static void UnsubscribeEvent(EventRegister register)
  {
    string subscribedEvent = register.subscribedEvent;
    if (!EventRegister.eventRegister.ContainsKey(subscribedEvent))
      return;
    List<EventRegister> eventRegisterList = EventRegister.eventRegister[subscribedEvent];
    if (eventRegisterList.Contains(register))
      eventRegisterList.Remove(register);
    if (eventRegisterList.Count > 0)
      return;
    EventRegister.eventRegister.Remove(subscribedEvent);
  }

  public delegate void RegisteredEvent();
}
