// Decompiled with JetBrains decompiler
// Type: PlayMakerGlobals
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using HutongGames.PlayMaker;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class PlayMakerGlobals : ScriptableObject
{
  private static PlayMakerGlobals instance;
  [SerializeField]
  private FsmVariables variables = new FsmVariables();
  [SerializeField]
  private List<string> events = new List<string>();

  public static bool Initialized { get; private set; }

  public static bool IsPlayingInEditor { get; private set; }

  public static bool IsPlaying { get; private set; }

  public static bool IsEditor { get; private set; }

  public static bool IsBuilding { get; set; }

  public static void InitApplicationFlags()
  {
    PlayMakerGlobals.IsPlayingInEditor = Application.isEditor && Application.isPlaying;
    PlayMakerGlobals.IsPlaying = Application.isPlaying || PlayMakerGlobals.IsBuilding;
    PlayMakerGlobals.IsEditor = Application.isEditor;
  }

  public static void Initialize()
  {
    if (PlayMakerGlobals.Initialized)
      return;
    PlayMakerGlobals.InitApplicationFlags();
    UnityEngine.Object @object = Resources.Load(nameof (PlayMakerGlobals), typeof (PlayMakerGlobals));
    if (@object != (UnityEngine.Object) null)
    {
      if (PlayMakerGlobals.IsPlayingInEditor)
      {
        PlayMakerGlobals playMakerGlobals = (PlayMakerGlobals) @object;
        PlayMakerGlobals.instance = ScriptableObject.CreateInstance<PlayMakerGlobals>();
        PlayMakerGlobals.instance.Variables = new FsmVariables(playMakerGlobals.variables);
        PlayMakerGlobals.instance.Events = new List<string>((IEnumerable<string>) playMakerGlobals.Events);
      }
      else
        PlayMakerGlobals.instance = @object as PlayMakerGlobals;
    }
    else
      PlayMakerGlobals.instance = ScriptableObject.CreateInstance<PlayMakerGlobals>();
    PlayMakerGlobals.Initialized = true;
  }

  public static PlayMakerGlobals Instance
  {
    get
    {
      PlayMakerGlobals.Initialize();
      return PlayMakerGlobals.instance;
    }
  }

  public static void ResetInstance() => PlayMakerGlobals.instance = (PlayMakerGlobals) null;

  public FsmVariables Variables
  {
    get => this.variables;
    set => this.variables = value;
  }

  public List<string> Events
  {
    get => this.events;
    set => this.events = value;
  }

  public FsmEvent AddEvent(string eventName)
  {
    if (!this.events.Contains(eventName))
      this.events.Add(eventName);
    FsmEvent fsmEvent = FsmEvent.FindEvent(eventName) ?? FsmEvent.GetFsmEvent(eventName);
    fsmEvent.IsGlobal = true;
    return fsmEvent;
  }

  public static void AddGlobalEvent(string eventName)
  {
    if (PlayMakerGlobals.Instance.Events.Contains(eventName))
      return;
    PlayMakerGlobals.Instance.Events.Add(eventName);
  }

  public static void RemoveGlobalEvent(string eventName)
  {
    PlayMakerGlobals.Instance.events.RemoveAll((Predicate<string>) (m => m == eventName));
  }

  public void OnEnable()
  {
  }

  public void OnDestroy()
  {
    PlayMakerGlobals.Initialized = false;
    PlayMakerGlobals.instance = (PlayMakerGlobals) null;
  }
}
