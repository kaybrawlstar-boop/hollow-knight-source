// Decompiled with JetBrains decompiler
// Type: BossSequenceDoor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BossSequenceDoor : MonoBehaviour
{
  [Header("Door-specific")]
  public string playerDataString;
  private BossSequenceDoor.Completion completion;
  public BossSequence bossSequence;
  [Space]
  public string titleSuperKey;
  public string titleSuperSheet;
  public string titleMainKey;
  public string titleMainSheet;
  public string descriptionKey;
  public string descriptionSheet;
  [Space]
  public BossSequenceDoor[] requiredComplete;
  [Header("Prefab")]
  public GameObject completedDisplay;
  public GameObject completedAllDisplay;
  public GameObject completedNoHitsDisplay;
  [Space]
  public GameObject boundNailDisplay;
  public GameObject boundHeartDisplay;
  public GameObject boundCharmsDisplay;
  public GameObject boundSoulDisplay;
  public GameObject boundAllDisplay;
  public GameObject boundAllBackboard;
  [Space]
  public GameObject lockSet;
  public GameObject lockInteractPrompt;
  public GameObject cameraLock;
  public GameObject unlockedSet;
  public PlayMakerFSM challengeFSM;
  public GameObject dreamReturnGate;
  [Header("Lock Break Effects")]
  public bool doLockBreakSequence = true;
  public GameObject lockBreakAnticEffects;
  public GameObject lockBreakRumbleSound;
  public SpriteRenderer[] glowSprites;
  public Material spriteFlashMaterial;
  public SpriteRenderer[] fadeSprites;
  public AnimationCurve glowCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public ParticleSystem glowParticles;
  public float lockBreakAnticTime = 3.3f;
  public GameObject lockBreakEffects;
  private bool doUnlockSequence;
  [Space]
  public GameObject lockedUIPrefab;
  private static BossDoorLockUI lockedUI;

  public BossSequenceDoor.Completion CurrentCompletion
  {
    get => this.completion;
    set
    {
      this.completion = value;
      this.SaveState();
    }
  }

  private void Start()
  {
    this.completion = string.IsNullOrEmpty(this.playerDataString) ? BossSequenceDoor.Completion.None : GameManager.instance.GetPlayerDataVariable<BossSequenceDoor.Completion>(this.playerDataString);
    if (this.IsUnlocked() || this.completion.canUnlock)
    {
      this.SetDisplayState(this.completion);
      if (this.completion.unlocked || !this.doLockBreakSequence)
      {
        if ((bool) (UnityEngine.Object) this.lockSet)
          this.lockSet.SetActive(false);
        if ((bool) (UnityEngine.Object) this.unlockedSet)
          this.unlockedSet.SetActive(true);
      }
      else
      {
        this.doUnlockSequence = true;
        if ((bool) (UnityEngine.Object) this.lockInteractPrompt)
          this.lockInteractPrompt.SetActive(false);
        if ((bool) (UnityEngine.Object) this.unlockedSet)
          this.unlockedSet.SetActive(false);
      }
    }
    else
    {
      this.SetDisplayState(BossSequenceDoor.Completion.None);
      if ((bool) (UnityEngine.Object) this.lockSet)
        this.lockSet.SetActive(true);
      if ((bool) (UnityEngine.Object) this.unlockedSet)
        this.unlockedSet.SetActive(false);
      if ((bool) (UnityEngine.Object) this.lockedUIPrefab && !(bool) (UnityEngine.Object) BossSequenceDoor.lockedUI)
      {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.lockedUIPrefab);
        BossSequenceDoor.lockedUI = gameObject.GetComponent<BossDoorLockUI>();
        gameObject.SetActive(false);
      }
    }
    if ((bool) (UnityEngine.Object) this.challengeFSM && (bool) (UnityEngine.Object) this.bossSequence && this.bossSequence.Count > 0)
      this.challengeFSM.FsmVariables.FindFsmString("To Scene").Value = this.bossSequence.GetSceneAt(0);
    if (!(bool) (UnityEngine.Object) this.dreamReturnGate)
      return;
    GameObject dreamReturnGate = this.dreamReturnGate;
    dreamReturnGate.name = $"{dreamReturnGate.name}_{this.gameObject.name}";
  }

  private void SaveState()
  {
    GameManager.instance.SetPlayerDataVariable<BossSequenceDoor.Completion>(this.playerDataString, this.completion);
  }

  private bool IsUnlocked()
  {
    return this.completion.unlocked || (bool) (UnityEngine.Object) this.bossSequence && this.bossSequence.IsUnlocked();
  }

  private void SetDisplayState(BossSequenceDoor.Completion completion)
  {
    if ((bool) (UnityEngine.Object) this.completedDisplay)
      this.completedDisplay.SetActive(completion.completed);
    if ((bool) (UnityEngine.Object) this.completedAllDisplay)
      this.completedAllDisplay.SetActive(completion.allBindings);
    if ((bool) (UnityEngine.Object) this.completedNoHitsDisplay)
      this.completedNoHitsDisplay.SetActive(completion.noHits);
    if ((bool) (UnityEngine.Object) this.boundAllDisplay)
      this.boundAllDisplay.SetActive(completion.allBindings);
    if ((bool) (UnityEngine.Object) this.boundAllBackboard)
      this.boundAllBackboard.SetActive(completion.allBindings);
    if ((bool) (UnityEngine.Object) this.boundNailDisplay)
      this.boundNailDisplay.SetActive(completion.boundNail && !completion.allBindings);
    if ((bool) (UnityEngine.Object) this.boundHeartDisplay)
      this.boundHeartDisplay.SetActive(completion.boundShell && !completion.allBindings);
    if ((bool) (UnityEngine.Object) this.boundCharmsDisplay)
      this.boundCharmsDisplay.SetActive(completion.boundCharms && !completion.allBindings);
    if (!(bool) (UnityEngine.Object) this.boundSoulDisplay)
      return;
    this.boundSoulDisplay.SetActive(completion.boundSoul && !completion.allBindings);
  }

  public void ShowLockUI(bool value)
  {
    if (!(bool) (UnityEngine.Object) BossSequenceDoor.lockedUI)
      return;
    if (value)
      BossSequenceDoor.lockedUI.Show(this);
    else
      BossSequenceDoor.lockedUI.Hide();
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.doUnlockSequence || !(collision.gameObject.tag == "Player") || !HeroController.instance.isHeroInPosition)
      return;
    foreach (BossSequenceDoor bossSequenceDoor in this.requiredComplete)
    {
      if (!bossSequenceDoor.CurrentCompletion.completed)
        return;
    }
    this.doUnlockSequence = false;
    this.completion.unlocked = true;
    this.SaveState();
    this.StartCoroutine((IEnumerator) this.DoorUnlockSequence());
  }

  private void StartShake()
  {
    FSMUtility.SetBool(GameCameras.instance.cameraShakeFSM, "RumblingMed", true);
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(HeroController.instance.gameObject, "Roar Lock");
    if ((bool) (UnityEngine.Object) fsmOnGameObject)
      fsmOnGameObject.FsmVariables.FindFsmGameObject("Roar Object").Value = this.gameObject;
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR ENTER");
  }

  private void StopShake()
  {
    FSMUtility.SetBool(GameCameras.instance.cameraShakeFSM, "RumblingMed", false);
    GameCameras.instance.cameraShakeFSM.SendEvent("StopRumble");
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR EXIT");
  }

  private IEnumerator DoorUnlockSequence()
  {
    this.StartShake();
    if ((bool) (UnityEngine.Object) this.cameraLock)
      this.cameraLock.SetActive(true);
    if ((bool) (UnityEngine.Object) this.lockBreakAnticEffects)
      this.lockBreakAnticEffects.SetActive(true);
    if ((bool) (UnityEngine.Object) this.lockBreakRumbleSound)
      this.lockBreakRumbleSound.SetActive(true);
    if ((bool) (UnityEngine.Object) this.glowParticles)
    {
      this.glowParticles.main.duration = this.lockBreakAnticTime;
      this.glowParticles.Play();
    }
    if (this.glowSprites.Length != 0)
    {
      Material mat = new Material(this.spriteFlashMaterial);
      foreach (Renderer glowSprite in this.glowSprites)
        glowSprite.sharedMaterial = mat;
      Color[] startColors = new Color[this.fadeSprites.Length];
      for (int index = 0; index < startColors.Length; ++index)
      {
        startColors[index] = this.fadeSprites[index].color;
        this.fadeSprites[index].color = Color.clear;
        this.fadeSprites[index].gameObject.SetActive(true);
      }
      for (float elapsed = 0.0f; (double) elapsed < (double) this.lockBreakAnticTime; elapsed += Time.deltaTime)
      {
        float num = this.glowCurve.Evaluate(elapsed / this.lockBreakAnticTime);
        mat.SetFloat("_FlashAmount", num);
        for (int index = 0; index < startColors.Length; ++index)
        {
          Color color = startColors[index];
          color.a *= num;
          this.fadeSprites[index].color = color;
        }
        yield return (object) null;
      }
      mat = (Material) null;
      startColors = (Color[]) null;
    }
    else
      yield return (object) new WaitForSeconds(this.lockBreakAnticTime);
    this.StopShake();
    if ((bool) (UnityEngine.Object) this.cameraLock)
      this.cameraLock.SetActive(false);
    if ((bool) (UnityEngine.Object) this.lockBreakRumbleSound)
      this.lockBreakRumbleSound.SetActive(false);
    if ((bool) (UnityEngine.Object) this.lockSet)
      this.lockSet.SetActive(false);
    if ((bool) (UnityEngine.Object) this.lockBreakEffects)
      this.lockBreakEffects.SetActive(true);
    if ((bool) (UnityEngine.Object) this.unlockedSet)
      this.unlockedSet.SetActive(true);
    GameCameras.instance.cameraShakeFSM.SendEvent("BigShake");
  }

  [Serializable]
  public struct Completion
  {
    public bool canUnlock;
    public bool unlocked;
    public bool completed;
    public bool allBindings;
    public bool noHits;
    public bool boundNail;
    public bool boundShell;
    public bool boundCharms;
    public bool boundSoul;
    public List<string> viewedBossSceneCompletions;

    public static BossSequenceDoor.Completion None
    {
      get
      {
        return new BossSequenceDoor.Completion()
        {
          canUnlock = false,
          unlocked = false,
          completed = false,
          allBindings = false,
          noHits = false,
          boundNail = false,
          boundShell = false,
          boundCharms = false,
          boundSoul = false,
          viewedBossSceneCompletions = new List<string>()
        };
      }
    }
  }
}
