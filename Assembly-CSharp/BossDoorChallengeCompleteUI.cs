// Decompiled with JetBrains decompiler
// Type: BossDoorChallengeCompleteUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class BossDoorChallengeCompleteUI : MonoBehaviour
{
  public float achievementShowDelay = 0.5f;
  public Animator animator;
  public float appearAnimDelay = 2f;
  public float appearEndWaitTime = 1f;
  public float bindingCapAnimDelay = 0.5f;
  public float bindingCapAppearDelay = 0.2f;
  public float completionCapAppearDelay = 0.75f;
  public float endAnimDelay = 2f;
  public AudioSource musicSource;
  public float musicDelay = 1f;
  [Space]
  public BossDoorChallengeCompleteUI.BindingIcon bindingCapNail;
  public BossDoorChallengeCompleteUI.BindingIcon bindingCapShell;
  public BossDoorChallengeCompleteUI.BindingIcon bindingCapCharm;
  public BossDoorChallengeCompleteUI.BindingIcon bindingCapSoul;
  public AudioSource audioSourcePrefab;
  public AudioEvent screenAppearSound;
  public AudioEvent bindingAppearSound;
  public float bindingAppearPitchIncrease = 0.05f;
  public AudioEvent bindingAllAppearSound;
  public AudioEvent coreAppearSound;
  [Space]
  public GameObject[] coreFlashEffects;
  public GameObject completeCore;
  public GameObject allBindingsCore;
  public GameObject noHitsCore;
  public GameObject allBindingsNoHitsCore;
  [Space]
  public CanvasGroup timerGroup;
  public float timerFadeDelay = 1f;
  public float timerFadeTime = 2f;
  public Text timerText;
  private bool waitingForInput;

  private void Start()
  {
    this.StartCoroutine((IEnumerator) this.Sequence());
    this.StartCoroutine((IEnumerator) this.ShowAchievements());
  }

  private void Update()
  {
    if (!this.waitingForInput || !InputHandler.Instance.gameController.AnyButtonWasPressed && !Input.anyKeyDown)
      return;
    this.waitingForInput = false;
  }

  private IEnumerator ShowAchievements()
  {
    yield return (object) new WaitForSeconds(this.achievementShowDelay);
    GameManager.instance.AwardQueuedAchievements();
  }

  private IEnumerator Sequence()
  {
    foreach (GameObject coreFlashEffect in this.coreFlashEffects)
      coreFlashEffect.SetActive(false);
    BossSequenceDoor.Completion completion = BossSequenceController.IsInSequence ? BossSequenceController.PreviousCompletion : BossSequenceDoor.Completion.None;
    bool boundNail = !BossSequenceController.IsInSequence || BossSequenceController.BoundNail;
    bool boundShell = !BossSequenceController.IsInSequence || BossSequenceController.BoundShell;
    bool boundCharms = !BossSequenceController.IsInSequence || BossSequenceController.BoundCharms;
    bool boundSoul = !BossSequenceController.IsInSequence || BossSequenceController.BoundSoul;
    bool knightDamaged = !BossSequenceController.IsInSequence || BossSequenceController.KnightDamaged;
    if ((bool) (UnityEngine.Object) this.completeCore)
      this.completeCore.SetActive(false);
    if ((bool) (UnityEngine.Object) this.allBindingsCore)
      this.allBindingsCore.SetActive(completion.allBindings);
    if ((bool) (UnityEngine.Object) this.noHitsCore)
      this.noHitsCore.SetActive(completion.noHits && !completion.allBindings);
    if ((bool) (UnityEngine.Object) this.allBindingsNoHitsCore)
      this.allBindingsNoHitsCore.SetActive(completion.noHits && completion.allBindings);
    if ((bool) (UnityEngine.Object) this.timerGroup)
      this.timerGroup.alpha = 0.0f;
    for (int index = 0; index < 4; ++index)
    {
      BossDoorChallengeCompleteUI.BindingIcon bindingIcon = (BossDoorChallengeCompleteUI.BindingIcon) null;
      bool flag = false;
      switch (index)
      {
        case 0:
          bindingIcon = this.bindingCapNail;
          flag = completion.boundNail;
          break;
        case 1:
          bindingIcon = this.bindingCapShell;
          flag = completion.boundShell;
          break;
        case 2:
          bindingIcon = this.bindingCapCharm;
          flag = completion.boundCharms;
          break;
        case 3:
          bindingIcon = this.bindingCapSoul;
          flag = completion.boundSoul;
          break;
      }
      bindingIcon?.SetAlreadyVisible(flag, completion.allBindings);
    }
    yield return (object) new WaitForSeconds(this.musicDelay);
    if ((bool) (UnityEngine.Object) this.musicSource)
      this.musicSource.Play();
    yield return (object) new WaitForSeconds(this.appearAnimDelay - this.musicDelay);
    if ((bool) (UnityEngine.Object) this.animator)
    {
      this.animator.Play("Appear");
      yield return (object) null;
      yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorStateInfo(0).length + this.appearEndWaitTime);
    }
    for (int i = 0; i < 4; ++i)
    {
      BossDoorChallengeCompleteUI.BindingIcon bindingIcon = this.GetBindingIcon(i);
      if (bindingIcon != null)
      {
        this.StartCoroutine((IEnumerator) bindingIcon.DoAppearAnim(this.bindingCapAppearDelay));
        float num = (float) i * this.bindingAppearPitchIncrease;
        new AudioEvent()
        {
          Clip = this.bindingAppearSound.Clip,
          PitchMin = (this.bindingAppearSound.PitchMin + num),
          PitchMax = (this.bindingAppearSound.PitchMax + num),
          Volume = this.bindingAppearSound.Volume
        }.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
        yield return (object) new WaitForSeconds(this.bindingCapAnimDelay);
      }
    }
    bool allBindings = boundNail & boundShell & boundCharms & boundSoul;
    if (allBindings)
    {
      for (int index = 0; index < 4; ++index)
      {
        BossDoorChallengeCompleteUI.BindingIcon bindingIcon = this.GetBindingIcon(index);
        if (bindingIcon != null)
          this.StartCoroutine((IEnumerator) bindingIcon.DoAllAppearAnim(this.bindingCapAppearDelay));
      }
      this.bindingAllAppearSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    }
    yield return (object) new WaitForSeconds(this.completionCapAppearDelay);
    foreach (GameObject coreFlashEffect in this.coreFlashEffects)
      coreFlashEffect.SetActive(true);
    this.coreAppearSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    yield return (object) new WaitForSeconds(this.bindingCapAppearDelay);
    if ((bool) (UnityEngine.Object) this.completeCore)
      this.completeCore.SetActive(!allBindings);
    if ((bool) (UnityEngine.Object) this.allBindingsCore & allBindings)
      this.allBindingsCore.SetActive(true);
    if ((bool) (UnityEngine.Object) this.noHitsCore && !knightDamaged && !allBindings)
      this.noHitsCore.SetActive(true);
    if ((bool) (UnityEngine.Object) this.allBindingsNoHitsCore && !knightDamaged & allBindings)
      this.allBindingsNoHitsCore.SetActive(true);
    if ((bool) (UnityEngine.Object) this.timerText)
    {
      int num = Mathf.RoundToInt(BossSequenceController.Timer);
      this.timerText.text = $"{num / 60:00}:{num % 60:00}";
      if ((bool) (UnityEngine.Object) this.timerGroup)
      {
        yield return (object) new WaitForSeconds(this.timerFadeDelay);
        for (float elapsed = 0.0f; (double) elapsed <= (double) this.timerFadeTime; elapsed += Time.deltaTime)
        {
          this.timerGroup.alpha = elapsed / this.timerFadeTime;
          yield return (object) null;
        }
      }
    }
    yield return (object) new WaitForSeconds(this.endAnimDelay);
    this.waitingForInput = true;
    while (this.waitingForInput)
      yield return (object) null;
    if ((bool) (UnityEngine.Object) this.animator)
    {
      this.animator.Play("Disappear");
      yield return (object) null;
      yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorStateInfo(0).length);
    }
    HeroController.instance.EnterWithoutInput(true);
    StaticVariableList.SetValue<bool>("finishedBossReturning", true);
    GameCameras.instance.cameraFadeFSM.SendEvent("FADE OUT INSTANT");
    yield return (object) null;
    BossSequenceController.RestoreBindings();
    GameManager.instance.BeginSceneTransition(new GameManager.SceneLoadInfo()
    {
      SceneName = BossSequenceController.ShouldUnlockGGMode ? "GG_Unlock" : GameManager.instance.playerData.GetString("dreamReturnScene"),
      EntryGateName = GameManager.instance.playerData.GetString("bossReturnEntryGate"),
      EntryDelay = 0.0f,
      Visualization = GameManager.SceneLoadVisualizations.Dream,
      PreventCameraFadeOut = true,
      WaitForSceneTransitionCameraFade = false,
      AlwaysUnloadUnusedAssets = true
    });
  }

  private BossDoorChallengeCompleteUI.BindingIcon GetBindingIcon(int index)
  {
    BossDoorChallengeCompleteUI.BindingIcon bindingIcon = (BossDoorChallengeCompleteUI.BindingIcon) null;
    switch (index)
    {
      case 0:
        if (BossSequenceController.BoundNail || !BossSequenceController.IsInSequence)
        {
          bindingIcon = this.bindingCapNail;
          break;
        }
        break;
      case 1:
        if (BossSequenceController.BoundShell || !BossSequenceController.IsInSequence)
        {
          bindingIcon = this.bindingCapShell;
          break;
        }
        break;
      case 2:
        if (BossSequenceController.BoundCharms || !BossSequenceController.IsInSequence)
        {
          bindingIcon = this.bindingCapCharm;
          break;
        }
        break;
      case 3:
        if (BossSequenceController.BoundSoul || !BossSequenceController.IsInSequence)
        {
          bindingIcon = this.bindingCapSoul;
          break;
        }
        break;
    }
    return bindingIcon;
  }

  [Serializable]
  public class BindingIcon
  {
    public Image icon;
    public Sprite allUnlockedSprite;
    public GameObject[] flashEffects;
    private bool alreadyVisible;

    public void SetAlreadyVisible(bool value, bool allUnlocked)
    {
      foreach (GameObject flashEffect in this.flashEffects)
        flashEffect.SetActive(false);
      if ((bool) (UnityEngine.Object) this.icon)
        this.icon.enabled = value;
      this.alreadyVisible = value;
      if (!allUnlocked)
        return;
      this.SetAllUnlocked();
    }

    public IEnumerator DoAppearAnim(float appearDelay)
    {
      if (!this.alreadyVisible && (bool) (UnityEngine.Object) this.icon)
        this.icon.enabled = false;
      foreach (GameObject flashEffect in this.flashEffects)
        flashEffect.SetActive(true);
      yield return (object) new WaitForSeconds(appearDelay);
      if ((bool) (UnityEngine.Object) this.icon)
        this.icon.enabled = true;
    }

    public IEnumerator DoAllAppearAnim(float appearDelay)
    {
      foreach (GameObject flashEffect in this.flashEffects)
      {
        flashEffect.SetActive(false);
        flashEffect.SetActive(true);
      }
      yield return (object) new WaitForSeconds(appearDelay);
      this.SetAllUnlocked();
    }

    private void SetAllUnlocked()
    {
      if (!(bool) (UnityEngine.Object) this.icon || !(bool) (UnityEngine.Object) this.allUnlockedSprite)
        return;
      this.icon.sprite = this.allUnlockedSprite;
    }
  }
}
