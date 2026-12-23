// Decompiled with JetBrains decompiler
// Type: PlayMakerFSM
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using HutongGames.PlayMaker;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[AddComponentMenu("PlayMaker/PlayMakerFSM")]
public class PlayMakerFSM : MonoBehaviour, ISerializationCallbackReceiver
{
  private static readonly List<PlayMakerFSM> fsmList = new List<PlayMakerFSM>();
  public static bool MaximizeFileCompatibility;
  public static bool ApplicationIsQuitting;
  public static bool NotMainThread;
  [SerializeField]
  private Fsm fsm;
  [SerializeField]
  private FsmTemplate fsmTemplate;
  [SerializeField]
  private bool eventHandlerComponentsAdded;
  private PlayMakerFSM.AddEventHandlerDelegate addEventHandlers;

  public static string VersionNotes => "";

  public static string VersionLabel => "";

  public static List<PlayMakerFSM> FsmList => PlayMakerFSM.fsmList;

  public static PlayMakerFSM FindFsmOnGameObject(GameObject go, string fsmName)
  {
    foreach (PlayMakerFSM fsm in PlayMakerFSM.fsmList)
    {
      if ((UnityEngine.Object) fsm.gameObject == (UnityEngine.Object) go && fsm.FsmName == fsmName)
        return fsm;
    }
    return (PlayMakerFSM) null;
  }

  public FsmTemplate FsmTemplate => this.fsmTemplate;

  public static bool DrawGizmos { get; set; }

  public void Reset()
  {
    if (this.fsm == null)
      this.fsm = new Fsm();
    this.fsmTemplate = (FsmTemplate) null;
    this.fsm.Reset((MonoBehaviour) this);
  }

  private void Awake()
  {
    PlayMakerGlobals.Initialize();
    if (!PlayMakerGlobals.IsEditor)
      FsmLog.LoggingEnabled = false;
    this.Init();
  }

  public void Preprocess()
  {
    if ((UnityEngine.Object) this.fsmTemplate != (UnityEngine.Object) null)
      this.InitTemplate();
    else
      this.InitFsm();
    this.fsm.Preprocess((MonoBehaviour) this);
    this.AddEventHandlerComponents();
  }

  private void Init()
  {
    if ((UnityEngine.Object) this.fsmTemplate != (UnityEngine.Object) null)
    {
      if (Application.isPlaying)
        this.InitTemplate();
    }
    else
      this.InitFsm();
    if (PlayMakerGlobals.IsEditor)
    {
      this.fsm.Preprocessed = false;
      this.eventHandlerComponentsAdded = false;
    }
    this.fsm.Init((MonoBehaviour) this);
    if (this.eventHandlerComponentsAdded && this.fsm.Preprocessed)
      return;
    this.AddEventHandlerComponents();
  }

  private void InitTemplate()
  {
    string name = this.fsm.Name;
    bool enableDebugFlow = this.fsm.EnableDebugFlow;
    bool enableBreakpoints = this.fsm.EnableBreakpoints;
    bool showStateLabel = this.fsm.ShowStateLabel;
    this.fsm = new Fsm(this.fsmTemplate.fsm, this.fsm.Variables)
    {
      Name = name,
      UsedInTemplate = (FsmTemplate) null,
      EnableDebugFlow = enableDebugFlow,
      EnableBreakpoints = enableBreakpoints,
      ShowStateLabel = showStateLabel
    };
  }

  private void InitFsm()
  {
    if (this.fsm == null)
      this.Reset();
    if (this.fsm != null)
      return;
    Debug.LogError((object) "Could not initialize FSM!");
    this.enabled = false;
  }

  public void AddEventHandlerComponents()
  {
    if (PlayMakerPrefs.LogPerformanceWarnings)
    {
      int num = PlayMakerGlobals.IsEditor ? 1 : 0;
    }
    if (this.fsm.MouseEvents)
      this.AddEventHandlerComponent<PlayMakerMouseEvents>();
    if (this.fsm.HandleCollisionEnter)
      this.AddEventHandlerComponent<PlayMakerCollisionEnter>();
    if (this.fsm.HandleCollisionExit)
      this.AddEventHandlerComponent<PlayMakerCollisionExit>();
    if (this.fsm.HandleCollisionStay)
      this.AddEventHandlerComponent<PlayMakerCollisionStay>();
    if (this.fsm.HandleTriggerEnter)
      this.AddEventHandlerComponent<PlayMakerTriggerEnter>();
    if (this.fsm.HandleTriggerExit)
      this.AddEventHandlerComponent<PlayMakerTriggerExit>();
    if (this.fsm.HandleTriggerStay)
      this.AddEventHandlerComponent<PlayMakerTriggerStay>();
    if (this.fsm.HandleCollisionEnter2D)
      this.AddEventHandlerComponent<PlayMakerCollisionEnter2D>();
    if (this.fsm.HandleCollisionExit2D)
      this.AddEventHandlerComponent<PlayMakerCollisionExit2D>();
    if (this.fsm.HandleCollisionStay2D)
      this.AddEventHandlerComponent<PlayMakerCollisionStay2D>();
    if (this.fsm.HandleTriggerEnter2D)
      this.AddEventHandlerComponent<PlayMakerTriggerEnter2D>();
    if (this.fsm.HandleTriggerExit2D)
      this.AddEventHandlerComponent<PlayMakerTriggerExit2D>();
    if (this.fsm.HandleTriggerStay2D)
      this.AddEventHandlerComponent<PlayMakerTriggerStay2D>();
    if (this.fsm.HandleParticleCollision)
      this.AddEventHandlerComponent<PlayMakerParticleCollision>();
    if (this.fsm.HandleControllerColliderHit)
      this.AddEventHandlerComponent<PlayMakerControllerColliderHit>();
    if (this.fsm.HandleJointBreak)
      this.AddEventHandlerComponent<PlayMakerJointBreak>();
    if (this.fsm.HandleJointBreak2D)
      this.AddEventHandlerComponent<PlayMakerJointBreak>();
    if (this.fsm.HandleFixedUpdate)
      this.AddEventHandlerComponent<PlayMakerFixedUpdate>();
    if (this.fsm.HandleLateUpdate)
      this.AddEventHandlerComponent<PlayMakerLateUpdate>();
    if (this.fsm.HandleOnGUI && (UnityEngine.Object) this.GetComponent<PlayMakerOnGUI>() == (UnityEngine.Object) null)
      this.gameObject.AddComponent<PlayMakerOnGUI>().playMakerFSM = this;
    if (this.fsm.HandleApplicationEvents)
      this.AddEventHandlerComponent<PlayMakerApplicationEvents>();
    if (this.fsm.HandleAnimatorMove)
      this.AddEventHandlerComponent<PlayMakerAnimatorMove>();
    if (this.fsm.HandleAnimatorIK)
      this.AddEventHandlerComponent<PlayMakerAnimatorIK>();
    if (this.fsm.HandleLegacyNetworking || this.fsm.HandleUiEvents != UiEvents.None)
      this.AddEventHandlers(this);
    this.eventHandlerComponentsAdded = true;
  }

  private PlayMakerFSM.AddEventHandlerDelegate AddEventHandlers
  {
    get
    {
      if (this.addEventHandlers == null)
        this.addEventHandlers = (PlayMakerFSM.AddEventHandlerDelegate) Delegate.CreateDelegate(typeof (PlayMakerFSM.AddEventHandlerDelegate), (object) null, ReflectionUtils.GetGlobalType("HutongGames.PlayMaker.FsmProcessor").GetMethod("OnPreprocess"));
      return this.addEventHandlers;
    }
  }

  private void AddEventHandlerComponent<T>() where T : PlayMakerProxyBase
  {
    PlayMakerFSM.GetEventHandlerComponent<T>(this.gameObject).AddTarget(this);
    if (PlayMakerGlobals.IsEditor || !PlayMakerPrefs.LogPerformanceWarnings)
      return;
    Debug.Log((object) ("AddEventHandlerComponent: " + (object) typeof (T)));
  }

  public static T GetEventHandlerComponent<T>(GameObject go) where T : PlayMakerProxyBase
  {
    if ((UnityEngine.Object) go == (UnityEngine.Object) null)
      return default (T);
    T handlerComponent = go.GetComponent<T>();
    if ((UnityEngine.Object) handlerComponent == (UnityEngine.Object) null)
    {
      handlerComponent = go.AddComponent<T>();
      if (!PlayMakerPrefs.ShowEventHandlerComponents)
        handlerComponent.hideFlags = HideFlags.HideInInspector;
    }
    return handlerComponent;
  }

  public void SetFsmTemplate(FsmTemplate template)
  {
    this.fsmTemplate = template;
    this.Fsm.Clear((MonoBehaviour) this);
    if ((UnityEngine.Object) template != (UnityEngine.Object) null)
      this.Fsm.Variables = new FsmVariables(this.fsmTemplate.fsm.Variables);
    this.Init();
  }

  private void Start()
  {
    if (this.fsm.Started)
      return;
    this.fsm.Start();
  }

  private void OnEnable()
  {
    PlayMakerFSM.fsmList.Add(this);
    this.fsm.OnEnable();
  }

  private void Update()
  {
    if (this.fsm.Finished || this.fsm.ManualUpdate)
      return;
    this.fsm.Update();
  }

  public IEnumerator DoCoroutine(IEnumerator routine)
  {
    while (true)
    {
      FsmExecutionStack.PushFsm(this.fsm);
      if (routine.MoveNext())
      {
        FsmExecutionStack.PopFsm();
        yield return routine.Current;
      }
      else
        break;
    }
    FsmExecutionStack.PopFsm();
  }

  private void OnDisable()
  {
    if (this.fsm.Started)
      this.fsm.Event(FsmEvent.Disable);
    PlayMakerFSM.fsmList.Remove(this);
    if (this.fsm == null || this.fsm.Finished)
      return;
    this.fsm.OnDisable();
  }

  private void OnDestroy()
  {
    PlayMakerFSM.fsmList.Remove(this);
    if (this.fsm == null)
      return;
    this.fsm.OnDestroy();
  }

  private void OnApplicationQuit()
  {
    this.fsm.Event(FsmEvent.ApplicationQuit);
    PlayMakerFSM.ApplicationIsQuitting = true;
  }

  private void OnDrawGizmos()
  {
    if (this.fsm == null)
      return;
    this.fsm.OnDrawGizmos();
  }

  public void SetState(string stateName) => this.fsm.SetState(stateName);

  public void ChangeState(FsmEvent fsmEvent) => this.fsm.Event(fsmEvent);

  [Obsolete("Use SendEvent(string) instead.")]
  public void ChangeState(string eventName) => this.fsm.Event(eventName);

  public void SendEvent(string eventName) => this.fsm.Event(eventName);

  [Obsolete("Use PlayMakerRPCProxy component with SendRemote actions.")]
  public void SendRemoteFsmEvent(string eventName) => this.fsm.Event(eventName);

  [Obsolete("Use PlayMakerRPCProxy component with SendRemote actions.")]
  public void SendRemoteFsmEventWithData(string eventName, string eventData)
  {
    Fsm.EventData.StringData = eventData;
    this.fsm.Event(eventName);
  }

  public static void BroadcastEvent(string fsmEventName)
  {
    if (string.IsNullOrEmpty(fsmEventName))
      return;
    PlayMakerFSM.BroadcastEvent(FsmEvent.GetFsmEvent(fsmEventName));
  }

  public static void BroadcastEvent(FsmEvent fsmEvent)
  {
    foreach (PlayMakerFSM playMakerFsm in new List<PlayMakerFSM>((IEnumerable<PlayMakerFSM>) PlayMakerFSM.FsmList))
    {
      if (!((UnityEngine.Object) playMakerFsm == (UnityEngine.Object) null) && playMakerFsm.Fsm != null)
        playMakerFsm.Fsm.ProcessEvent(fsmEvent);
    }
  }

  private void OnBecameVisible() => this.fsm.Event(FsmEvent.BecameVisible);

  private void OnBecameInvisible() => this.fsm.Event(FsmEvent.BecameInvisible);

  public Fsm Fsm
  {
    get
    {
      this.fsm.Owner = (MonoBehaviour) this;
      return this.fsm;
    }
  }

  public string FsmName
  {
    get => this.fsm.Name;
    set => this.fsm.Name = value;
  }

  public string FsmDescription
  {
    get => this.fsm.Description;
    set => this.fsm.Description = value;
  }

  public bool Active => this.fsm.Active;

  public string ActiveStateName => this.fsm.ActiveState != null ? this.fsm.ActiveState.Name : "";

  public FsmState[] FsmStates => this.fsm.States;

  public FsmEvent[] FsmEvents => this.fsm.Events;

  public FsmTransition[] FsmGlobalTransitions => this.fsm.GlobalTransitions;

  public FsmVariables FsmVariables => this.fsm.Variables;

  public bool UsesTemplate => (UnityEngine.Object) this.fsmTemplate != (UnityEngine.Object) null;

  public void OnBeforeSerialize()
  {
  }

  public void OnAfterDeserialize()
  {
    PlayMakerFSM.NotMainThread = true;
    if (PlayMakerGlobals.Initialized)
      this.fsm.InitData();
    PlayMakerFSM.NotMainThread = false;
  }

  private delegate void AddEventHandlerDelegate(PlayMakerFSM fsm);
}
