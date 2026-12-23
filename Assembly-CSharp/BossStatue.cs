// Decompiled with JetBrains decompiler
// Type: BossStatue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
public class BossStatue : MonoBehaviour
{
  [Header("Boss Data")]
  public BossScene bossScene;
  public BossScene dreamBossScene;
  [Header("Statue Data")]
  [FormerlySerializedAs("statueStateInt")]
  public string statueStatePD;
  public BossStatue.BossUIDetails bossDetails;
  [Space]
  [FormerlySerializedAs("dreamStatueStateInt")]
  public string dreamStatueStatePD;
  public BossStatue.BossUIDetails dreamBossDetails;
  [Space]
  public bool hasNoTiers;
  public bool dontCountCompletion;
  public bool isAlwaysUnlocked;
  public bool isAlwaysUnlockedDream;
  public float inspectCameraHeight = 5.5f;
  public bool isHidden;
  [Header("Prefab Stuff")]
  public PlayMakerFSM bossUIControlFSM;
  [Space]
  public GameObject[] disableIfLocked;
  public GameObject[] enableIfLocked;
  public BossStatueTrophyPlaque regularPlaque;
  public BossStatueTrophyPlaque altPlaqueL;
  public BossStatueTrophyPlaque altPlaqueR;
  public SpriteRenderer lockedPlaque;
  [Space]
  public GameObject dreamReturnGate;
  public TriggerEnterEvent lightTrigger;
  public CameraLockArea cameraLock;
  [Header("Animation")]
  public GameObject statueDisplay;
  public GameObject statueDisplayAlt;
  public ParticleSystem statueShakeParticles;
  public ParticleSystem statueUpParticles;
  public AudioSource statueShakeLoop;
  public AudioSource audioSourcePrefab;
  public AudioEvent statueDownSound;
  public float statueDownSoundDelay;
  public AudioEvent statueUpSound;
  public float statueUpSoundDelay = 0.3f;
  public float swapWaitTime = 0.25f;
  public float shakeTime = 1f;
  public float holdTime = 0.5f;
  public float upParticleDelay = 0.25f;
  private IBossStatueToggle dreamToggle;
  private bool wasUsingDreamVersion;

  public event BossStatue.StatueSwapEndEvent OnStatueSwapFinished;

  public event BossStatue.SeenNewStatueEvent OnSeenNewStatue;

  public bool UsingDreamVersion
  {
    get => this.StatueState.usingAltVersion;
    private set
    {
      this.StatueState = this.StatueState with
      {
        usingAltVersion = value
      };
    }
  }

  public BossStatue.Completion StatueState
  {
    get
    {
      if (string.IsNullOrEmpty(this.statueStatePD))
        return BossStatue.Completion.None;
      BossStatue.Completion playerDataVariable = GameManager.instance.GetPlayerDataVariable<BossStatue.Completion>(this.statueStatePD);
      if (!playerDataVariable.isUnlocked && (bool) (UnityEngine.Object) this.bossScene && (this.bossScene.IsUnlocked(BossSceneCheckSource.Statue) || this.isAlwaysUnlocked))
        playerDataVariable.isUnlocked = true;
      return playerDataVariable;
    }
    set
    {
      if (string.IsNullOrEmpty(this.statueStatePD))
        return;
      GameManager.instance.SetPlayerDataVariable<BossStatue.Completion>(this.statueStatePD, value);
    }
  }

  public BossStatue.Completion DreamStatueState
  {
    get
    {
      if (string.IsNullOrEmpty(this.dreamStatueStatePD))
        return BossStatue.Completion.None;
      BossStatue.Completion playerDataVariable = GameManager.instance.GetPlayerDataVariable<BossStatue.Completion>(this.dreamStatueStatePD);
      if (!playerDataVariable.isUnlocked && (bool) (UnityEngine.Object) this.dreamBossScene && (this.dreamBossScene.IsUnlocked(BossSceneCheckSource.Statue) || this.isAlwaysUnlockedDream))
        playerDataVariable.isUnlocked = true;
      return playerDataVariable;
    }
    set
    {
      if (string.IsNullOrEmpty(this.dreamStatueStatePD))
        return;
      GameManager.instance.SetPlayerDataVariable<BossStatue.Completion>(this.dreamStatueStatePD, value);
    }
  }

  public bool HasRegularVersion
  {
    get => (bool) (UnityEngine.Object) this.bossScene && !string.IsNullOrEmpty(this.statueStatePD);
  }

  public bool HasDreamVersion
  {
    get => (bool) (UnityEngine.Object) this.dreamBossScene && !string.IsNullOrEmpty(this.dreamStatueStatePD);
  }

  private void Awake()
  {
    this.dreamToggle = this.GetComponentInChildren<IBossStatueToggle>(false);
    if ((bool) (UnityEngine.Object) this.dreamReturnGate)
    {
      GameObject dreamReturnGate = this.dreamReturnGate;
      dreamReturnGate.name = $"{dreamReturnGate.name}_{this.gameObject.name}";
    }
    if (!(bool) (UnityEngine.Object) this.cameraLock)
      return;
    this.cameraLock.cameraYMin = this.cameraLock.cameraYMax = this.transform.position.y + this.inspectCameraHeight;
  }

  private void Start()
  {
    this.UpdateDetails();
    if (this.StatueState.isUnlocked)
    {
      foreach (GameObject gameObject in this.disableIfLocked)
      {
        if ((bool) (UnityEngine.Object) gameObject)
          gameObject.SetActive(true);
      }
      foreach (GameObject gameObject in this.enableIfLocked)
        gameObject.SetActive(false);
      if ((bool) (UnityEngine.Object) this.statueDisplay)
        this.statueDisplay.SetActive(true);
    }
    else
    {
      foreach (GameObject gameObject in this.disableIfLocked)
        gameObject.SetActive(false);
      foreach (GameObject gameObject in this.enableIfLocked)
        gameObject.SetActive(true);
      if ((bool) (UnityEngine.Object) this.statueDisplay)
        this.statueDisplay.SetActive(false);
    }
    if ((bool) (UnityEngine.Object) this.statueDisplayAlt)
      this.statueDisplayAlt.SetActive(false);
    if (this.dreamToggle != null)
      this.dreamToggle.SetOwner(this);
    if (this.DreamStatueState.isUnlocked)
    {
      if (this.dreamToggle != null)
        this.dreamToggle.SetState(true);
    }
    else if (this.dreamToggle != null)
      this.dreamToggle.SetState(false);
    Animator component1 = this.statueDisplay.GetComponent<Animator>();
    if ((bool) (UnityEngine.Object) component1)
      component1.enabled = false;
    Animator component2 = this.statueDisplayAlt.GetComponent<Animator>();
    if ((bool) (UnityEngine.Object) component2)
      component2.enabled = false;
    if ((bool) (UnityEngine.Object) this.lightTrigger)
      this.lightTrigger.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collision, sender) =>
      {
        bool flag = false;
        BossStatue.Completion statueState = this.StatueState;
        if (statueState.isUnlocked && !statueState.hasBeenSeen && !this.isAlwaysUnlocked)
        {
          statueState.hasBeenSeen = true;
          this.StatueState = statueState;
          flag = true;
        }
        BossStatue.Completion dreamStatueState = this.DreamStatueState;
        if (dreamStatueState.isUnlocked && !dreamStatueState.hasBeenSeen && !this.isAlwaysUnlockedDream)
        {
          dreamStatueState.hasBeenSeen = true;
          this.DreamStatueState = dreamStatueState;
          flag = true;
        }
        if (!flag || this.OnSeenNewStatue == null)
          return;
        this.OnSeenNewStatue();
      });
    this.SetPlaquesVisible(this.StatueState.isUnlocked && this.StatueState.hasBeenSeen || this.isAlwaysUnlocked);
  }

  public void SetPlaquesVisible(bool isEnabled)
  {
    this.regularPlaque.gameObject.SetActive(false);
    this.altPlaqueL.gameObject.SetActive(false);
    this.altPlaqueR.gameObject.SetActive(false);
    if (isEnabled)
    {
      if ((bool) (UnityEngine.Object) this.bossScene && !(bool) (UnityEngine.Object) this.dreamBossScene)
      {
        this.regularPlaque.gameObject.SetActive(true);
        this.SetPlaqueState(this.StatueState, this.regularPlaque, this.statueStatePD);
      }
      else if ((bool) (UnityEngine.Object) this.bossScene && (bool) (UnityEngine.Object) this.dreamBossScene)
      {
        this.altPlaqueL.gameObject.SetActive(true);
        this.altPlaqueR.gameObject.SetActive(true);
        this.SetPlaqueState(this.StatueState, this.altPlaqueL, this.statueStatePD);
        this.SetPlaqueState(this.DreamStatueState, this.altPlaqueR, this.dreamStatueStatePD);
      }
    }
    this.lockedPlaque.enabled = !isEnabled;
  }

  public void SetPlaqueState(
    BossStatue.Completion statueState,
    BossStatueTrophyPlaque plaque,
    string playerDataKey)
  {
    PlayerData playerData = GameManager.instance.playerData;
    if (string.IsNullOrEmpty(playerData.GetString("currentBossStatueCompletionKey")) || playerData.GetString("currentBossStatueCompletionKey") != playerDataKey)
    {
      plaque.SetDisplay(BossStatueTrophyPlaque.GetDisplayType(statueState));
    }
    else
    {
      BossStatueTrophyPlaque.DisplayType displayType = BossStatueTrophyPlaque.GetDisplayType(statueState);
      plaque.SetDisplay(displayType);
      plaque.DoTierCompleteEffect((BossStatueTrophyPlaque.DisplayType) playerData.GetInt("bossStatueTargetLevel"));
      playerData.SetStringSwappedArgs("", "currentBossStatueCompletionKey");
      playerData.SetIntSwappedArgs(-1, "bossStatueTargetLevel");
    }
  }

  public void SetDreamVersion(bool value, bool useAltStatue = false, bool doAnim = true)
  {
    this.UsingDreamVersion = value;
    if (useAltStatue && (bool) (UnityEngine.Object) this.statueDisplayAlt && (bool) (UnityEngine.Object) this.statueDisplay)
      this.StartCoroutine((IEnumerator) this.SwapStatues(doAnim));
    else if (this.OnStatueSwapFinished != null)
      this.OnStatueSwapFinished();
    this.wasUsingDreamVersion = value;
    this.UpdateDetails();
  }

  private void UpdateDetails()
  {
    if (!(bool) (UnityEngine.Object) this.bossUIControlFSM)
      return;
    BossStatue.BossUIDetails bossUiDetails = this.UsingDreamVersion ? this.dreamBossDetails : this.bossDetails;
    this.bossUIControlFSM.FsmVariables.FindFsmString("Boss Name Key").Value = bossUiDetails.nameKey;
    this.bossUIControlFSM.FsmVariables.FindFsmString("Boss Name Sheet").Value = bossUiDetails.nameSheet;
    this.bossUIControlFSM.FsmVariables.FindFsmString("Description Key").Value = bossUiDetails.descriptionKey;
    this.bossUIControlFSM.FsmVariables.FindFsmString("Description Sheet").Value = bossUiDetails.descriptionSheet;
  }

  private IEnumerator SwapStatues(bool doAnim)
  {
    GameObject current = this.wasUsingDreamVersion ? this.statueDisplayAlt : this.statueDisplay;
    GameObject next = this.wasUsingDreamVersion ? this.statueDisplay : this.statueDisplayAlt;
    if (doAnim)
    {
      if ((bool) (UnityEngine.Object) this.bossUIControlFSM)
        FSMUtility.SendEventToGameObject(this.bossUIControlFSM.gameObject, "NPC CONTROL OFF");
      yield return (object) new WaitForSeconds(this.swapWaitTime);
      if ((bool) (UnityEngine.Object) this.statueShakeParticles)
        this.statueShakeParticles.Play();
      if ((bool) (UnityEngine.Object) this.statueShakeLoop)
        this.statueShakeLoop.Play();
      yield return (object) this.StartCoroutine((IEnumerator) this.Jitter(this.shakeTime, 0.1f, current));
      if ((bool) (UnityEngine.Object) this.statueShakeLoop)
        this.statueShakeLoop.Stop();
      this.StartCoroutine((IEnumerator) this.PlayAudioEventDelayed(this.statueDownSound, this.statueDownSoundDelay));
      yield return (object) this.StartCoroutine((IEnumerator) this.PlayAnimWait(current.GetComponent<Animator>(), "Down", 0.0f));
    }
    current.SetActive(false);
    if (doAnim)
    {
      yield return (object) new WaitForSeconds(this.holdTime);
      this.StartCoroutine((IEnumerator) this.PlayParticlesDelay(this.statueUpParticles, this.upParticleDelay));
      this.StartCoroutine((IEnumerator) this.PlayAudioEventDelayed(this.statueUpSound, this.statueUpSoundDelay));
    }
    next.transform.position = current.transform.position;
    next.SetActive(true);
    if (doAnim)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.PlayAnimWait(next.GetComponent<Animator>(), "Up", 0.0f));
      if ((bool) (UnityEngine.Object) this.bossUIControlFSM)
        FSMUtility.SendEventToGameObject(this.bossUIControlFSM.gameObject, "CONVO CANCEL");
    }
    if (this.OnStatueSwapFinished != null)
      this.OnStatueSwapFinished();
  }

  private IEnumerator Jitter(float duration, float magnitude, GameObject obj)
  {
    Transform sprite = obj.transform;
    Vector3 initialPos = sprite.position;
    float elapsed = 0.0f;
    float half = magnitude / 2f;
    for (; (double) elapsed < (double) duration; elapsed += Time.deltaTime)
    {
      sprite.position = initialPos + new Vector3(UnityEngine.Random.Range(-half, half), UnityEngine.Random.Range(-half, half), 0.0f);
      yield return (object) null;
    }
    sprite.position = initialPos;
  }

  private IEnumerator PlayAnimWait(Animator animator, string stateName, float normalizedTime)
  {
    if ((bool) (UnityEngine.Object) animator)
    {
      animator.enabled = true;
      animator.Play(stateName, 0, normalizedTime);
      yield return (object) null;
      yield return (object) new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
      animator.enabled = false;
    }
  }

  private IEnumerator PlayParticlesDelay(ParticleSystem system, float delay)
  {
    if ((bool) (UnityEngine.Object) system)
    {
      yield return (object) new WaitForSeconds(delay);
      system.Play();
    }
  }

  private IEnumerator PlayAudioEventDelayed(AudioEvent audioEvent, float delay)
  {
    yield return (object) new WaitForSeconds(delay);
    audioEvent.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
  }

  private void OnDrawGizmosSelected()
  {
    Gizmos.color = Color.green;
    Gizmos.DrawWireSphere(this.transform.position + new Vector3(0.0f, this.inspectCameraHeight, 0.0f), 0.25f);
  }

  public delegate void StatueSwapEndEvent();

  public delegate void SeenNewStatueEvent();

  [Serializable]
  public struct Completion
  {
    public bool hasBeenSeen;
    public bool isUnlocked;
    public bool completedTier1;
    public bool completedTier2;
    public bool completedTier3;
    public bool seenTier3Unlock;
    public bool usingAltVersion;

    public static BossStatue.Completion None
    {
      get
      {
        return new BossStatue.Completion()
        {
          hasBeenSeen = false,
          isUnlocked = false,
          completedTier1 = false,
          completedTier2 = false,
          completedTier3 = false,
          seenTier3Unlock = false,
          usingAltVersion = false
        };
      }
    }
  }

  [Serializable]
  public struct BossUIDetails
  {
    public string nameKey;
    public string nameSheet;
    public string descriptionKey;
    public string descriptionSheet;
  }
}
