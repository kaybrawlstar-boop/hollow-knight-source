// Decompiled with JetBrains decompiler
// Type: BossSceneController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BossSceneController : MonoBehaviour
{
  public static BossSceneController Instance;
  public static BossSceneController.SetupEventDelegate SetupEvent;
  public Transform heroSpawn;
  public GameObject transitionPrefab;
  public EventRegister endTransitionEvent;
  public bool doTransitionIn = true;
  public float transitionInHoldTime;
  public bool doTransitionOut = true;
  public float transitionOutHoldTime;
  private bool isTransitioningOut;
  private bool canTransition = true;
  [Space]
  [Tooltip("If scene end is handled elsewhere then leave empty. Only assign bosses here if you want the scene to end on HealthManager death event.")]
  public HealthManager[] bosses;
  private int bossesLeft;
  public float bossesDeadWaitTime = 5f;
  private int bossLevel;
  private bool endedScene;
  private bool knightDamagedSubscribed;
  private bool restoreBindingsOnDestroy = true;
  public TransitionPoint customExitPoint;
  private bool doTransition = true;

  public event Action OnBossesDead;

  public event Action OnBossSceneComplete;

  public static bool IsBossScene => (UnityEngine.Object) BossSceneController.Instance != (UnityEngine.Object) null;

  public bool HasTransitionedIn { get; private set; }

  public static bool IsTransitioning
  {
    get
    {
      return (UnityEngine.Object) BossSceneController.Instance != (UnityEngine.Object) null && BossSceneController.Instance.isTransitioningOut;
    }
  }

  public bool CanTransition
  {
    get => this.canTransition;
    set => this.canTransition = value;
  }

  public int BossLevel
  {
    get => this.bossLevel;
    set => this.bossLevel = value;
  }

  public string DreamReturnEvent { get; set; }

  public Dictionary<HealthManager, BossSceneController.BossHealthDetails> BossHealthLookup { get; private set; }

  private void Awake()
  {
    BossSceneController.Instance = this;
    this.BossHealthLookup = new Dictionary<HealthManager, BossSceneController.BossHealthDetails>();
    if (BossSceneController.SetupEvent == null)
    {
      BossSequenceController.CheckLoadSequence((MonoBehaviour) this);
      this.doTransition = false;
    }
    if (BossSceneController.SetupEvent != null)
    {
      BossSceneController.SetupEventDelegate setupEvent = BossSceneController.SetupEvent;
      BossSceneController.SetupEvent = (BossSceneController.SetupEventDelegate) null;
      setupEvent(this);
      this.Setup();
    }
    if (!(bool) (UnityEngine.Object) this.customExitPoint)
      return;
    this.customExitPoint.OnBeforeTransition += (TransitionPoint.BeforeTransitionEvent) (() => this.restoreBindingsOnDestroy = false);
  }

  private void OnDestroy()
  {
    if (this.restoreBindingsOnDestroy)
      this.RestoreBindings();
    if (!((UnityEngine.Object) BossSceneController.Instance == (UnityEngine.Object) this))
      return;
    BossSceneController.Instance = (BossSceneController) null;
  }

  private IEnumerator Start()
  {
    if ((bool) (UnityEngine.Object) GameManager.instance.sm && GameManager.instance.sm.mapZone != MapZone.GODS_GLORY)
      Debug.LogError((object) "SceneManager map zone not set to GODS_GLORY, boss logic and dream death may break!");
    if (this.doTransition)
    {
      if ((bool) (UnityEngine.Object) this.transitionPrefab)
        UnityEngine.Object.Instantiate<GameObject>(this.transitionPrefab);
      else
        Debug.LogError((object) "Boss Scene Controller has no transition prefab assigned!", (UnityEngine.Object) this);
      if (this.doTransitionIn)
      {
        if ((double) this.transitionInHoldTime > 0.0)
        {
          EventRegister.SendEvent("GG TRANSITION OUT INSTANT");
          yield return (object) new WaitForSeconds(this.transitionInHoldTime);
        }
        EventRegister.SendEvent("GG TRANSITION IN");
      }
    }
    this.HasTransitionedIn = true;
  }

  private void Update()
  {
    float timer = BossSequenceController.Timer;
    GameManager.instance.IncreaseGameTimer(ref timer);
    BossSequenceController.Timer = timer;
  }

  private void Setup()
  {
    for (int index = 0; index < this.bosses.Length; ++index)
    {
      if ((bool) (UnityEngine.Object) this.bosses[index])
      {
        ++this.bossesLeft;
        this.bosses[index].OnDeath += (HealthManager.DeathEvent) (() =>
        {
          --this.bossesLeft;
          this.CheckBossesDead();
        });
      }
    }
    if (BossSequenceController.KnightDamaged || !(bool) (UnityEngine.Object) HeroController.instance)
      return;
    HeroController.instance.OnTakenDamage += new HeroController.TakeDamageEvent(this.SetKnightDamaged);
    this.knightDamagedSubscribed = true;
  }

  private void SetKnightDamaged() => BossSequenceController.KnightDamaged = true;

  private void CheckBossesDead()
  {
    if (this.bossesLeft > 0)
      return;
    this.EndBossScene();
  }

  public void EndBossScene()
  {
    if (this.endedScene)
      return;
    this.endedScene = true;
    if (this.knightDamagedSubscribed)
      HeroController.instance.OnTakenDamage -= new HeroController.TakeDamageEvent(this.SetKnightDamaged);
    if (this.OnBossesDead != null)
      this.OnBossesDead();
    this.StartCoroutine((IEnumerator) this.EndSceneDelayed());
  }

  private IEnumerator EndSceneDelayed()
  {
    yield return (object) new WaitForSeconds(this.bossesDeadWaitTime);
    bool waitingForTransition = false;
    if (this.doTransitionOut)
    {
      if ((bool) (UnityEngine.Object) this.endTransitionEvent)
      {
        this.isTransitioningOut = true;
        waitingForTransition = true;
        this.endTransitionEvent.OnReceivedEvent += (EventRegister.RegisteredEvent) (() => waitingForTransition = false);
      }
      else
        Debug.LogError((object) "Boss Scene controller has no end transition event assigned!", (UnityEngine.Object) this);
      if (BossSequenceController.IsInSequence)
      {
        if (BossSequenceController.IsLastBossScene)
          EventRegister.SendEvent("GG TRANSITION FINAL");
        else
          EventRegister.SendEvent("GG TRANSITION OUT");
      }
      else
        EventRegister.SendEvent("GG TRANSITION OUT STATUE");
    }
    yield return (object) new WaitForSeconds(this.transitionOutHoldTime);
    while (waitingForTransition || HeroController.instance.cState.hazardRespawning || HeroController.instance.cState.hazardDeath || HeroController.instance.cState.spellQuake || !this.CanTransition)
      yield return (object) null;
    if (!HeroController.instance.cState.dead && !HeroController.instance.cState.transitioning)
    {
      Debug.Log((object) "Boss scene ended");
      this.restoreBindingsOnDestroy = false;
      if (this.OnBossSceneComplete != null)
        this.OnBossSceneComplete();
    }
  }

  public void DoDreamReturn()
  {
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(this.gameObject, "Dream Return");
    if (!(bool) (UnityEngine.Object) fsmOnGameObject)
      return;
    fsmOnGameObject.SendEvent(this.DreamReturnEvent);
  }

  public void ApplyBindings() => BossSequenceController.ApplyBindings();

  public void RestoreBindings() => BossSequenceController.RestoreBindings();

  public static void ReportHealth(
    HealthManager healthManager,
    int baseHP,
    int adjustedHP,
    bool forceAdd = false)
  {
    if (!(bool) (UnityEngine.Object) BossSceneController.Instance)
      return;
    bool flag = false;
    if (forceAdd)
    {
      flag = true;
    }
    else
    {
      foreach (UnityEngine.Object boss in BossSceneController.Instance.bosses)
      {
        if (boss == (UnityEngine.Object) healthManager)
        {
          flag = true;
          break;
        }
      }
    }
    if (!flag)
      return;
    BossSceneController.Instance.BossHealthLookup[healthManager] = new BossSceneController.BossHealthDetails()
    {
      baseHP = baseHP,
      adjustedHP = adjustedHP
    };
  }

  public delegate void SetupEventDelegate(BossSceneController self);

  public struct BossHealthDetails
  {
    public int baseHP;
    public int adjustedHP;
  }
}
